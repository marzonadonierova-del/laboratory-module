namespace МодульЛаборатория
{
    partial class ГлавнаяФорма
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.надписьПользователь = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.таблицаЗадания = new System.Windows.Forms.DataGridView();
            this.таблицаОборудование = new System.Windows.Forms.DataGridView();
            this.полеВвода = new System.Windows.Forms.TextBox();
            this.кнопкаСохранитьРезультат = new System.Windows.Forms.Button();
            this.кнопкаЗабронировать = new System.Windows.Forms.Button();
            this.кнопкаОценить = new System.Windows.Forms.Button();
            this.кнопкаАдминДобавитьОборудование = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.таблицаЗадания)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.таблицаОборудование)).BeginInit();
            this.SuspendLayout();
            // 
            // надписьПользователь
            // 
            this.надписьПользователь.AutoSize = true;
            this.надписьПользователь.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.надписьПользователь.Location = new System.Drawing.Point(348, 9);
            this.надписьПользователь.Name = "надписьПользователь";
            this.надписьПользователь.Size = new System.Drawing.Size(181, 13);
            this.надписьПользователь.TabIndex = 0;
            this.надписьПользователь.Text = "Информация о пользователе";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(399, 88);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(130, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Лабораторные задания:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(399, 283);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(151, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Оборудование лаборатории:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(261, 468);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(431, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Введите результат эксперимента (для лаборанта) или оценку (для преподавателя):";
            // 
            // таблицаЗадания
            // 
            this.таблицаЗадания.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.таблицаЗадания.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.таблицаЗадания.Location = new System.Drawing.Point(84, 113);
            this.таблицаЗадания.Name = "таблицаЗадания";
            this.таблицаЗадания.ReadOnly = true;
            this.таблицаЗадания.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.таблицаЗадания.Size = new System.Drawing.Size(790, 148);
            this.таблицаЗадания.TabIndex = 4;
            // 
            // таблицаОборудование
            // 
            this.таблицаОборудование.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.таблицаОборудование.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.таблицаОборудование.Location = new System.Drawing.Point(84, 309);
            this.таблицаОборудование.Name = "таблицаОборудование";
            this.таблицаОборудование.ReadOnly = true;
            this.таблицаОборудование.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.таблицаОборудование.Size = new System.Drawing.Size(790, 145);
            this.таблицаОборудование.TabIndex = 5;
            // 
            // полеВвода
            // 
            this.полеВвода.Location = new System.Drawing.Point(84, 494);
            this.полеВвода.Multiline = true;
            this.полеВвода.Name = "полеВвода";
            this.полеВвода.Size = new System.Drawing.Size(790, 85);
            this.полеВвода.TabIndex = 6;
            // 
            // кнопкаСохранитьРезультат
            // 
            this.кнопкаСохранитьРезультат.Location = new System.Drawing.Point(84, 607);
            this.кнопкаСохранитьРезультат.Name = "кнопкаСохранитьРезультат";
            this.кнопкаСохранитьРезультат.Size = new System.Drawing.Size(205, 23);
            this.кнопкаСохранитьРезультат.TabIndex = 7;
            this.кнопкаСохранитьРезультат.Text = "Внести результат эксперимента";
            this.кнопкаСохранитьРезультат.UseVisualStyleBackColor = true;
            this.кнопкаСохранитьРезультат.Click += new System.EventHandler(this.кнопкаСохранитьРезультат_Click);
            // 
            // кнопкаЗабронировать
            // 
            this.кнопкаЗабронировать.Location = new System.Drawing.Point(322, 607);
            this.кнопкаЗабронировать.Name = "кнопкаЗабронировать";
            this.кнопкаЗабронировать.Size = new System.Drawing.Size(181, 23);
            this.кнопкаЗабронировать.TabIndex = 8;
            this.кнопкаЗабронировать.Text = "Забронировать оборудование";
            this.кнопкаЗабронировать.UseVisualStyleBackColor = true;
            this.кнопкаЗабронировать.Click += new System.EventHandler(this.кнопкаЗабронировать_Click);
            // 
            // кнопкаОценить
            // 
            this.кнопкаОценить.Location = new System.Drawing.Point(528, 607);
            this.кнопкаОценить.Name = "кнопкаОценить";
            this.кнопкаОценить.Size = new System.Drawing.Size(120, 23);
            this.кнопкаОценить.TabIndex = 9;
            this.кнопкаОценить.Text = "Поставить оценку";
            this.кнопкаОценить.UseVisualStyleBackColor = true;
            this.кнопкаОценить.Click += new System.EventHandler(this.кнопкаОценить_Click);
            // 
            // кнопкаАдминДобавитьОборудование
            // 
            this.кнопкаАдминДобавитьОборудование.Location = new System.Drawing.Point(708, 607);
            this.кнопкаАдминДобавитьОборудование.Name = "кнопкаАдминДобавитьОборудование";
            this.кнопкаАдминДобавитьОборудование.Size = new System.Drawing.Size(147, 23);
            this.кнопкаАдминДобавитьОборудование.TabIndex = 10;
            this.кнопкаАдминДобавитьОборудование.Text = "Добавить Оборудование\n";
            this.кнопкаАдминДобавитьОборудование.UseVisualStyleBackColor = true;
            this.кнопкаАдминДобавитьОборудование.Click += new System.EventHandler(this.кнопкаАдминДобавитьОборудование_Click);
            // 
            // ГлавнаяФорма
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(985, 659);
            this.Controls.Add(this.кнопкаАдминДобавитьОборудование);
            this.Controls.Add(this.кнопкаОценить);
            this.Controls.Add(this.кнопкаЗабронировать);
            this.Controls.Add(this.кнопкаСохранитьРезультат);
            this.Controls.Add(this.полеВвода);
            this.Controls.Add(this.таблицаОборудование);
            this.Controls.Add(this.таблицаЗадания);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.надписьПользователь);
            this.Name = "ГлавнаяФорма";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Программный модуль «Лаборатория»";
            this.Load += new System.EventHandler(this.ГлавнаяФорма_Load);
            ((System.ComponentModel.ISupportInitialize)(this.таблицаЗадания)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.таблицаОборудование)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label надписьПользователь;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView таблицаЗадания;
        private System.Windows.Forms.DataGridView таблицаОборудование;
        private System.Windows.Forms.TextBox полеВвода;
        private System.Windows.Forms.Button кнопкаСохранитьРезультат;
        private System.Windows.Forms.Button кнопкаЗабронировать;
        private System.Windows.Forms.Button кнопкаОценить;
        private System.Windows.Forms.Button кнопкаАдминДобавитьОборудование;
    }
}