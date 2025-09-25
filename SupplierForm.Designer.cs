namespace Практика
{
    partial class SupplierForm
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.buttonПоискПоставщики = new System.Windows.Forms.Button();
            this.textBoxПоискПоставщики = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.comboBoxПредоплата = new System.Windows.Forms.ComboBox();
            this.comboBoxСтатус = new System.Windows.Forms.ComboBox();
            this.buttonОдобрить = new System.Windows.Forms.Button();
            this.dataGridViewПозиции = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.buttonДобавитьЗаявку = new System.Windows.Forms.Button();
            this.dataGridViewПоставки = new System.Windows.Forms.DataGridView();
            this.textBoxСумма = new System.Windows.Forms.TextBox();
            this.textBoxIDЗаявки = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.buttonПоиск = new System.Windows.Forms.Button();
            this.textBoxПоиск = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.dataGridViewМояЗаявка = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.buttonПоискПозиций = new System.Windows.Forms.Button();
            this.textBoxIDПозиций = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dataGridViewпПозицииЗаявокНаПоставку = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewПозиции)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewПоставки)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewМояЗаявка)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewпПозицииЗаявокНаПоставку)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.tabControl1.Location = new System.Drawing.Point(17, 10);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1781, 851);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.buttonПоискПоставщики);
            this.tabPage1.Controls.Add(this.textBoxПоискПоставщики);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.comboBoxПредоплата);
            this.tabPage1.Controls.Add(this.comboBoxСтатус);
            this.tabPage1.Controls.Add(this.buttonОдобрить);
            this.tabPage1.Controls.Add(this.dataGridViewПозиции);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.buttonДобавитьЗаявку);
            this.tabPage1.Controls.Add(this.dataGridViewПоставки);
            this.tabPage1.Controls.Add(this.textBoxСумма);
            this.tabPage1.Controls.Add(this.textBoxIDЗаявки);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.tabPage1.Location = new System.Drawing.Point(4, 40);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1773, 807);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Создание заявки";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // buttonПоискПоставщики
            // 
            this.buttonПоискПоставщики.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.buttonПоискПоставщики.Location = new System.Drawing.Point(242, 730);
            this.buttonПоискПоставщики.Name = "buttonПоискПоставщики";
            this.buttonПоискПоставщики.Size = new System.Drawing.Size(151, 71);
            this.buttonПоискПоставщики.TabIndex = 36;
            this.buttonПоискПоставщики.Text = "Поиск";
            this.buttonПоискПоставщики.UseVisualStyleBackColor = false;
            this.buttonПоискПоставщики.Click += new System.EventHandler(this.buttonПоискПоставщики_Click);
            // 
            // textBoxПоискПоставщики
            // 
            this.textBoxПоискПоставщики.Location = new System.Drawing.Point(111, 750);
            this.textBoxПоискПоставщики.Name = "textBoxПоискПоставщики";
            this.textBoxПоискПоставщики.Size = new System.Drawing.Size(103, 38);
            this.textBoxПоискПоставщики.TabIndex = 35;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(15, 753);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 31);
            this.label6.TabIndex = 34;
            this.label6.Text = "Поиск";
            // 
            // comboBoxПредоплата
            // 
            this.comboBoxПредоплата.FormattingEnabled = true;
            this.comboBoxПредоплата.Location = new System.Drawing.Point(546, 48);
            this.comboBoxПредоплата.Name = "comboBoxПредоплата";
            this.comboBoxПредоплата.Size = new System.Drawing.Size(121, 39);
            this.comboBoxПредоплата.TabIndex = 33;
            // 
            // comboBoxСтатус
            // 
            this.comboBoxСтатус.FormattingEnabled = true;
            this.comboBoxСтатус.Location = new System.Drawing.Point(196, 114);
            this.comboBoxСтатус.Name = "comboBoxСтатус";
            this.comboBoxСтатус.Size = new System.Drawing.Size(121, 39);
            this.comboBoxСтатус.TabIndex = 32;
            // 
            // buttonОдобрить
            // 
            this.buttonОдобрить.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.buttonОдобрить.Location = new System.Drawing.Point(1380, 695);
            this.buttonОдобрить.Name = "buttonОдобрить";
            this.buttonОдобрить.Size = new System.Drawing.Size(370, 71);
            this.buttonОдобрить.TabIndex = 31;
            this.buttonОдобрить.Text = "Одобрить заявку";
            this.buttonОдобрить.UseVisualStyleBackColor = false;
            // 
            // dataGridViewПозиции
            // 
            this.dataGridViewПозиции.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewПозиции.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewПозиции.Location = new System.Drawing.Point(13, 445);
            this.dataGridViewПозиции.Name = "dataGridViewПозиции";
            this.dataGridViewПозиции.RowHeadersWidth = 51;
            this.dataGridViewПозиции.RowTemplate.Height = 24;
            this.dataGridViewПозиции.Size = new System.Drawing.Size(1180, 270);
            this.dataGridViewПозиции.TabIndex = 29;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(7, 393);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(106, 31);
            this.label7.TabIndex = 14;
            this.label7.Text = "Позиции";
            // 
            // buttonДобавитьЗаявку
            // 
            this.buttonДобавитьЗаявку.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.buttonДобавитьЗаявку.Location = new System.Drawing.Point(52, 265);
            this.buttonДобавитьЗаявку.Name = "buttonДобавитьЗаявку";
            this.buttonДобавитьЗаявку.Size = new System.Drawing.Size(151, 71);
            this.buttonДобавитьЗаявку.TabIndex = 13;
            this.buttonДобавитьЗаявку.Text = "Добавить";
            this.buttonДобавитьЗаявку.UseVisualStyleBackColor = false;
            this.buttonДобавитьЗаявку.Click += new System.EventHandler(this.buttonДобавитьЗаявку_Click);
            // 
            // dataGridViewПоставки
            // 
            this.dataGridViewПоставки.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewПоставки.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewПоставки.Location = new System.Drawing.Point(831, 52);
            this.dataGridViewПоставки.Name = "dataGridViewПоставки";
            this.dataGridViewПоставки.RowHeadersWidth = 51;
            this.dataGridViewПоставки.RowTemplate.Height = 24;
            this.dataGridViewПоставки.Size = new System.Drawing.Size(919, 270);
            this.dataGridViewПоставки.TabIndex = 12;
            // 
            // textBoxСумма
            // 
            this.textBoxСумма.Location = new System.Drawing.Point(197, 169);
            this.textBoxСумма.Name = "textBoxСумма";
            this.textBoxСумма.Size = new System.Drawing.Size(121, 38);
            this.textBoxСумма.TabIndex = 9;
            // 
            // textBoxIDЗаявки
            // 
            this.textBoxIDЗаявки.Location = new System.Drawing.Point(196, 56);
            this.textBoxIDЗаявки.Name = "textBoxIDЗаявки";
            this.textBoxIDЗаявки.ReadOnly = true;
            this.textBoxIDЗаявки.Size = new System.Drawing.Size(122, 38);
            this.textBoxIDЗаявки.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(400, 56);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(140, 31);
            this.label5.TabIndex = 4;
            this.label5.Text = "Предоплата";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(7, 176);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 31);
            this.label4.TabIndex = 3;
            this.label4.Text = "Сумма";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(7, 117);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(156, 31);
            this.label3.TabIndex = 2;
            this.label3.Text = "Статус заявки";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 63);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(114, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "ID Заявки";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Заявка";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.buttonПоиск);
            this.tabPage2.Controls.Add(this.textBoxПоиск);
            this.tabPage2.Controls.Add(this.label15);
            this.tabPage2.Controls.Add(this.dataGridViewМояЗаявка);
            this.tabPage2.Location = new System.Drawing.Point(4, 40);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1773, 807);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Заявки на поставку";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // buttonПоиск
            // 
            this.buttonПоиск.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.buttonПоиск.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.buttonПоиск.Location = new System.Drawing.Point(312, 718);
            this.buttonПоиск.Name = "buttonПоиск";
            this.buttonПоиск.Size = new System.Drawing.Size(151, 71);
            this.buttonПоиск.TabIndex = 14;
            this.buttonПоиск.Text = "Поиск";
            this.buttonПоиск.UseVisualStyleBackColor = false;
            // 
            // textBoxПоиск
            // 
            this.textBoxПоиск.Location = new System.Drawing.Point(120, 735);
            this.textBoxПоиск.Name = "textBoxПоиск";
            this.textBoxПоиск.Size = new System.Drawing.Size(100, 38);
            this.textBoxПоиск.TabIndex = 2;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.label15.Location = new System.Drawing.Point(7, 738);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(78, 31);
            this.label15.TabIndex = 1;
            this.label15.Text = "Поиск";
            // 
            // dataGridViewМояЗаявка
            // 
            this.dataGridViewМояЗаявка.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewМояЗаявка.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewМояЗаявка.Location = new System.Drawing.Point(7, 6);
            this.dataGridViewМояЗаявка.Name = "dataGridViewМояЗаявка";
            this.dataGridViewМояЗаявка.RowHeadersWidth = 51;
            this.dataGridViewМояЗаявка.RowTemplate.Height = 24;
            this.dataGridViewМояЗаявка.Size = new System.Drawing.Size(1700, 681);
            this.dataGridViewМояЗаявка.TabIndex = 0;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.buttonПоискПозиций);
            this.tabPage3.Controls.Add(this.textBoxIDПозиций);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.dataGridViewпПозицииЗаявокНаПоставку);
            this.tabPage3.Location = new System.Drawing.Point(4, 40);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1773, 807);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Позиции заявок";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // buttonПоискПозиций
            // 
            this.buttonПоискПозиций.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(232)))), ((int)(((byte)(211)))));
            this.buttonПоискПозиций.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.buttonПоискПозиций.Location = new System.Drawing.Point(337, 724);
            this.buttonПоискПозиций.Name = "buttonПоискПозиций";
            this.buttonПоискПозиций.Size = new System.Drawing.Size(151, 71);
            this.buttonПоискПозиций.TabIndex = 18;
            this.buttonПоискПозиций.Text = "Поиск";
            this.buttonПоискПозиций.UseVisualStyleBackColor = false;
            // 
            // textBoxIDПозиций
            // 
            this.textBoxIDПозиций.Location = new System.Drawing.Point(149, 741);
            this.textBoxIDПозиций.Name = "textBoxIDПозиций";
            this.textBoxIDПозиций.Size = new System.Drawing.Size(100, 38);
            this.textBoxIDПозиций.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(103)))), ((int)(((byte)(186)))), ((int)(((byte)(128)))));
            this.label8.Location = new System.Drawing.Point(36, 744);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(78, 31);
            this.label8.TabIndex = 16;
            this.label8.Text = "Поиск";
            // 
            // dataGridViewпПозицииЗаявокНаПоставку
            // 
            this.dataGridViewпПозицииЗаявокНаПоставку.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridViewпПозицииЗаявокНаПоставку.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewпПозицииЗаявокНаПоставку.Location = new System.Drawing.Point(36, 12);
            this.dataGridViewпПозицииЗаявокНаПоставку.Name = "dataGridViewпПозицииЗаявокНаПоставку";
            this.dataGridViewпПозицииЗаявокНаПоставку.RowHeadersWidth = 51;
            this.dataGridViewпПозицииЗаявокНаПоставку.RowTemplate.Height = 24;
            this.dataGridViewпПозицииЗаявокНаПоставку.Size = new System.Drawing.Size(1700, 681);
            this.dataGridViewпПозицииЗаявокНаПоставку.TabIndex = 15;
            // 
            // SupplierForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1814, 870);
            this.Controls.Add(this.tabControl1);
            this.Name = "SupplierForm";
            this.Text = "Поставщик";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewПозиции)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewПоставки)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewМояЗаявка)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewпПозицииЗаявокНаПоставку)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button buttonОдобрить;
        private System.Windows.Forms.DataGridView dataGridViewПозиции;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button buttonДобавитьЗаявку;
        private System.Windows.Forms.DataGridView dataGridViewПоставки;
        private System.Windows.Forms.TextBox textBoxIDЗаявки;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Button buttonПоиск;
        private System.Windows.Forms.TextBox textBoxПоиск;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.DataGridView dataGridViewМояЗаявка;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.ComboBox comboBoxПредоплата;
        private System.Windows.Forms.ComboBox comboBoxСтатус;
        private System.Windows.Forms.TextBox textBoxСумма;
        private System.Windows.Forms.Button buttonПоискПоставщики;
        private System.Windows.Forms.TextBox textBoxПоискПоставщики;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonПоискПозиций;
        private System.Windows.Forms.TextBox textBoxIDПозиций;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView dataGridViewпПозицииЗаявокНаПоставку;
    }
}