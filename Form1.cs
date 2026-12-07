using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace МодульЛаборатория
{
    public partial class Form1 : Form
    {
        // Строка подключения к локальному серверу (OpenServer / XAMPP)
        public static string СтрокаПодключения = "Server=localhost;Port=3306;Database=university_lab;Uid=root;Pwd=;Charset=utf8mb4;";


        public Form1()
        {
            InitializeComponent();
        }

        private void кнопкаВойти_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(полеЛогин.Text) || string.IsNullOrWhiteSpace(полеПароль.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (MySqlConnection соединение = new MySqlConnection(СтрокаПодключения))
            {
                try
                {
                    соединение.Open();
                    string запрос = @"SELECT п.код_пользователя, п.фио, п.код_роли, р.название_роли, п.инструктаж_тб 
                                      FROM пользователи п 
                                      JOIN роли р ON п.код_роли = р.код_роли 
                                      WHERE п.логин = @логин AND п.пароль = @пароль";

                    MySqlCommand команда = new MySqlCommand(запрос, соединение);
                    команда.Parameters.AddWithValue("@логин", полеЛогин.Text.Trim());
                    команда.Parameters.AddWithValue("@пароль", полеПароль.Text.Trim());

                    MySqlDataReader читатель = команда.ExecuteReader();
                    if (читатель.Read())
                    {
                        int кодПользователя = Convert.ToInt32(читатель["код_пользователя"]);
                        string фио = читатель["фио"].ToString();
                        int кодРоли = Convert.ToInt32(читатель["код_роли"]);
                        string названиеРоли = читатель["название_роли"].ToString();
                        bool пройденИнструктаж = Convert.ToBoolean(читатель["инструктаж_тб"]);

                        ГлавнаяФорма главная = new ГлавнаяФорма(кодПользователя, фио, кодРоли, названиеРоли, пройденИнструктаж);
                        главная.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ошибка)
                {
                    MessageBox.Show("Ошибка подключения к базе данных: " + ошибка.Message);
                }
            }
        }
    }
}
