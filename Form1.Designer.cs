namespace МодульЛаборатория
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.полеЛогин = new System.Windows.Forms.TextBox();
            this.полеПароль = new System.Windows.Forms.TextBox();
            this.кнопкаВойти = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(98, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Вход с систему лаборатории";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(64, 113);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 18);
            this.label2.TabIndex = 1;
            this.label2.Text = "Логин:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(67, 206);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 18);
            this.label3.TabIndex = 2;
            this.label3.Text = "Пароль:";
            // 
            // полеЛогин
            // 
            this.полеЛогин.Location = new System.Drawing.Point(134, 99);
            this.полеЛогин.Multiline = true;
            this.полеЛогин.Name = "полеЛогин";
            this.полеЛогин.Size = new System.Drawing.Size(161, 49);
            this.полеЛогин.TabIndex = 3;
            // 
            // полеПароль
            // 
            this.полеПароль.Location = new System.Drawing.Point(134, 188);
            this.полеПароль.Multiline = true;
            this.полеПароль.Name = "полеПароль";
            this.полеПароль.Size = new System.Drawing.Size(161, 52);
            this.полеПароль.TabIndex = 4;
            this.полеПароль.UseSystemPasswordChar = true;
            // 
            // кнопкаВойти
            // 
            this.кнопкаВойти.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.кнопкаВойти.Location = new System.Drawing.Point(152, 299);
            this.кнопкаВойти.Name = "кнопкаВойти";
            this.кнопкаВойти.Size = new System.Drawing.Size(143, 51);
            this.кнопкаВойти.TabIndex = 5;
            this.кнопкаВойти.Text = "Войти";
            this.кнопкаВойти.UseVisualStyleBackColor = true;
            this.кнопкаВойти.Click += new System.EventHandler(this.кнопкаВойти_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(437, 424);
            this.Controls.Add(this.кнопкаВойти);
            this.Controls.Add(this.полеПароль);
            this.Controls.Add(this.полеЛогин);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Авторизация — Модуль «Лаборатория»";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox полеЛогин;
        private System.Windows.Forms.TextBox полеПароль;
        private System.Windows.Forms.Button кнопкаВойти;
    }
}

