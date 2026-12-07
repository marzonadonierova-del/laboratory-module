using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace МодульЛаборатория
{
    public partial class ГлавнаяФорма : Form
    {
        private int _кодПользователя;
        private int _кодРоли;
        private bool _пройденИнструктаж;

        public ГлавнаяФорма(int кодПользователя, string фио, int кодРоли, string названиеРоли, bool пройденИнструктаж)
        {
            InitializeComponent();
            _кодПользователя = кодПользователя;
            _кодРоли = кодРоли;
            _пройденИнструктаж = пройденИнструктаж;

            string статусТБ = _пройденИнструктаж ? "Пройден" : "Не пройден";
            надписьПользователь.Text = $"Пользователь: {фио} | Роль: {названиеРоли} | Инструктаж ТБ: {статусТБ}";

            // Разграничение прав доступа по ролям (из ПР №5.1)
            кнопкаСохранитьРезультат.Visible = (_кодРоли == 1);      // Только Лаборант
            кнопкаЗабронировать.Visible = (_кодРоли == 1);           // Только Лаборант
            кнопкаОценить.Visible = (_кодРоли == 2 || _кодРоли == 3); // Преподаватель или Зав. лабораторией
            кнопкаАдминДобавитьОборудование.Visible = (_кодРоли == 4); // Только Администратор
            // Подписываемся на событие закрытия окна, чтобы программа полностью завершалась
            this.FormClosed += ГлавнаяФорма_FormClosed;

            ЗагрузитьДанные();
        }

        private void ЗагрузитьДанные()
        {
            using (MySqlConnection соединение = new MySqlConnection(Form1.СтрокаПодключения))
            {
                try
                {
                    // Загрузка лабораторных заданий
                    string запросЗадания = @"
                        SELECT з.код_задания AS `Код`, з.название AS `Задание`, п.фио AS `Лаборант`, 
                               з.результат_эксперимента AS `Результат эксперимента`, з.статус AS `Статус`, з.оценка AS `Оценка`
                        FROM лабораторные_задания з
                        JOIN пользователи п ON з.код_лаборанта = п.код_пользователя";
                    MySqlDataAdapter адаптерЗаданий = new MySqlDataAdapter(запросЗадания, соединение);
                    DataTable таблицаДанныхЗаданий = new DataTable();
                    адаптерЗаданий.Fill(таблицаДанныхЗаданий);
                    таблицаЗадания.DataSource = таблицаДанныхЗаданий;

                    // Загрузка оборудования
                    string запросОборудование = @"
                        SELECT код_оборудования AS `Код`, наименование AS `Оборудование`, 
                               инвентарный_номер AS `Инв. номер`, статус AS `Статус` 
                        FROM оборудование";
                    MySqlDataAdapter адаптерОборудования = new MySqlDataAdapter(запросОборудование, соединение);
                    DataTable таблицаДанныхОборудования = new DataTable();
                    адаптерОборудования.Fill(таблицаДанныхОборудования);
                    таблицаОборудование.DataSource = таблицаДанныхОборудования;
                }
                catch (Exception ошибка)
                {
                    MessageBox.Show("Ошибка загрузки данных: " + ошибка.Message);
                }
            }
        }

        // Прецедент П4: Внести результаты эксперимента
        private void кнопкаСохранитьРезультат_Click(object sender, EventArgs e)
        {
            if (!_пройденИнструктаж)
            {
                MessageBox.Show("Доступ запрещён: не пройден инструктаж по технике безопасности!", "Ошибка допуска", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (таблицаЗадания.CurrentRow == null || string.IsNullOrWhiteSpace(полеВвода.Text))
            {
                MessageBox.Show("Выберите лабораторное задание и введите результаты эксперимента!");
                return;
            }

            int кодЗадания = Convert.ToInt32(таблицаЗадания.CurrentRow.Cells["Код"].Value);

            using (MySqlConnection соединение = new MySqlConnection(Form1.СтрокаПодключения))
            {
                соединение.Open();
                string запрос = "UPDATE лабораторные_задания SET результат_эксперимента = @рез, статус = 'На проверке' WHERE код_задания = @код";
                MySqlCommand команда = new MySqlCommand(запрос, соединение);
                команда.Parameters.AddWithValue("@рез", полеВвода.Text.Trim());
                команда.Parameters.AddWithValue("@код", кодЗадания);
                команда.ExecuteNonQuery();
            }

            MessageBox.Show("Результаты эксперимента сохранены и отправлены на проверку!");
            полеВвода.Clear();
            ЗагрузитьДанные();
        }

        // Прецедент П3: Забронировать оборудование
        private void кнопкаЗабронировать_Click(object sender, EventArgs e)
        {
            if (!_пройденИнструктаж)
            {
                MessageBox.Show("Доступ запрещён: не пройден инструктаж по технике безопасности!");
                return;
            }

            if (таблицаОборудование.CurrentRow == null) return;

            string статус = таблицаОборудование.CurrentRow.Cells["Статус"].Value.ToString();
            if (статус != "Свободно")
            {
                MessageBox.Show("Выбранное оборудование уже занято или находится на ремонте!");
                return;
            }

            int кодОборудования = Convert.ToInt32(таблицаОборудование.CurrentRow.Cells["Код"].Value);

            using (MySqlConnection соединение = new MySqlConnection(Form1.СтрокаПодключения))
            {
                соединение.Open();
                string запросБронь = "INSERT INTO бронирование (код_пользователя, код_оборудования, статус_утверждения) VALUES (@польз, @обор, 'На утверждении')";
                MySqlCommand команда1 = new MySqlCommand(запросБронь, соединение);
                команда1.Parameters.AddWithValue("@польз", _кодПользователя);
                команда1.Parameters.AddWithValue("@обор", кодОборудования);
                команда1.ExecuteNonQuery();

                string запросОбновить = "UPDATE оборудование SET статус = 'Забронировано' WHERE код_оборудования = @обор";
                MySqlCommand команда2 = new MySqlCommand(запросОбновить, соединение);
                команда2.Parameters.AddWithValue("@обор", кодОборудования);
                команда2.ExecuteNonQuery();
            }

            MessageBox.Show("Заявка на бронирование оборудования успешно создана!");
            ЗагрузитьДанные();
        }

        // Прецедент П8: Выставление оценки преподавателем
        private void кнопкаОценить_Click(object sender, EventArgs e)
        {
            if (таблицаЗадания.CurrentRow == null || string.IsNullOrWhiteSpace(полеВвода.Text))
            {
                MessageBox.Show("Выберите лабораторную работу в таблице и введите оценку в текстовое поле!");
                return;
            }

            int кодЗадания = Convert.ToInt32(таблицаЗадания.CurrentRow.Cells["Код"].Value);

            using (MySqlConnection соединение = new MySqlConnection(Form1.СтрокаПодключения))
            {
                соединение.Open();
                string запрос = "UPDATE лабораторные_задания SET оценка = @оценка, статус = 'Проверено' WHERE код_задания = @код";
                MySqlCommand команда = new MySqlCommand(запрос, соединение);
                команда.Parameters.AddWithValue("@оценка", полеВвода.Text.Trim());
                команда.Parameters.AddWithValue("@код", кодЗадания);
                команда.ExecuteNonQuery();
            }

            MessageBox.Show("Оценка успешно выставлена!");
            полеВвода.Clear();
            ЗагрузитьДанные();
        }

        private void ГлавнаяФорма_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void кнопкаАдминДобавитьОборудование_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(полеВвода.Text))
            {
                MessageBox.Show("Введите в текстовое поле название нового оборудования!", "Подсказка администратору", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Генерируем случайный инвентарный номер, например ИНВ-4582
            string инвНомер = "ИНВ-" + new Random().Next(1004, 9999);

            using (MySqlConnection соединение = new MySqlConnection(Form1.СтрокаПодключения))
            {
                соединение.Open();
                string запрос = "INSERT INTO оборудование (наименование, инвентарный_номер, статус) VALUES (@назв, @инв, 'Свободно')";
                MySqlCommand команда = new MySqlCommand(запрос, соединение);
                команда.Parameters.AddWithValue("@назв", полеВвода.Text.Trim());
                команда.Parameters.AddWithValue("@инв", инвНомер);
                команда.ExecuteNonQuery();
            }

            MessageBox.Show($"Новое оборудование успешно добавлено в базу с номером {инвНомер}!");
            полеВвода.Clear();
            ЗагрузитьДанные();
        }


        private void ГлавнаяФорма_Load(object sender, EventArgs e)
        {

        }
    }
}
