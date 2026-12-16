namespace BiLab_8
{
    partial class AddCreditDialog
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
            this.HeadingCredits = new System.Windows.Forms.Label();
            this.HeadingCreditType = new System.Windows.Forms.Label();
            this.HeadingCreditSum = new System.Windows.Forms.Label();
            this.button_AddCredit = new System.Windows.Forms.Button();
            this.numeric_CreditSum = new System.Windows.Forms.NumericUpDown();
            this.dateTimePickerFrom = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.comboBox_creditType = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button_Exit = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.numeric_countMonth = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_CreditSum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_countMonth)).BeginInit();
            this.SuspendLayout();
            // 
            // HeadingCredits
            // 
            this.HeadingCredits.Font = new System.Drawing.Font("Century Gothic", 14.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HeadingCredits.Location = new System.Drawing.Point(-1, 197);
            this.HeadingCredits.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingCredits.Name = "HeadingCredits";
            this.HeadingCredits.Size = new System.Drawing.Size(331, 23);
            this.HeadingCredits.TabIndex = 4;
            this.HeadingCredits.Text = "Информация о кредите";
            this.HeadingCredits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // HeadingCreditType
            // 
            this.HeadingCreditType.AutoSize = true;
            this.HeadingCreditType.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HeadingCreditType.Location = new System.Drawing.Point(8, 221);
            this.HeadingCreditType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingCreditType.Name = "HeadingCreditType";
            this.HeadingCreditType.Size = new System.Drawing.Size(93, 19);
            this.HeadingCreditType.TabIndex = 31;
            this.HeadingCreditType.Text = "Тип кредита";
            // 
            // HeadingCreditSum
            // 
            this.HeadingCreditSum.AutoSize = true;
            this.HeadingCreditSum.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HeadingCreditSum.Location = new System.Drawing.Point(4, 264);
            this.HeadingCreditSum.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingCreditSum.Name = "HeadingCreditSum";
            this.HeadingCreditSum.Size = new System.Drawing.Size(124, 19);
            this.HeadingCreditSum.TabIndex = 33;
            this.HeadingCreditSum.Text = "Сумма кредита";
            // 
            // button_AddCredit
            // 
            this.button_AddCredit.BackColor = System.Drawing.Color.LemonChiffon;
            this.button_AddCredit.Enabled = false;
            this.button_AddCredit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_AddCredit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_AddCredit.Font = new System.Drawing.Font("Century Gothic", 13.8F);
            this.button_AddCredit.Location = new System.Drawing.Point(71, 135);
            this.button_AddCredit.Margin = new System.Windows.Forms.Padding(2);
            this.button_AddCredit.Name = "button_AddCredit";
            this.button_AddCredit.Size = new System.Drawing.Size(171, 32);
            this.button_AddCredit.TabIndex = 54;
            this.button_AddCredit.Text = "Сохранить";
            this.button_AddCredit.UseVisualStyleBackColor = false;
            this.button_AddCredit.Click += new System.EventHandler(this.button_AddCredit_Click);
            // 
            // numeric_CreditSum
            // 
            this.numeric_CreditSum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numeric_CreditSum.Location = new System.Drawing.Point(222, 46);
            this.numeric_CreditSum.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numeric_CreditSum.Name = "numeric_CreditSum";
            this.numeric_CreditSum.Size = new System.Drawing.Size(137, 22);
            this.numeric_CreditSum.TabIndex = 46;
            this.numeric_CreditSum.ThousandsSeparator = true;
            // 
            // dateTimePickerFrom
            // 
            this.dateTimePickerFrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.dateTimePickerFrom.Location = new System.Drawing.Point(222, 72);
            this.dateTimePickerFrom.Name = "dateTimePickerFrom";
            this.dateTimePickerFrom.Size = new System.Drawing.Size(137, 22);
            this.dateTimePickerFrom.TabIndex = 48;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(15, 75);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(101, 19);
            this.label2.TabIndex = 47;
            this.label2.Text = "Дата выдачи:";
            // 
            // comboBox_creditType
            // 
            this.comboBox_creditType.AllowDrop = true;
            this.comboBox_creditType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox_creditType.FormattingEnabled = true;
            this.comboBox_creditType.Items.AddRange(new object[] {
            "Микрозайм",
            "Потребительский",
            "Ипотека"});
            this.comboBox_creditType.Location = new System.Drawing.Point(71, 12);
            this.comboBox_creditType.Name = "comboBox_creditType";
            this.comboBox_creditType.Size = new System.Drawing.Size(289, 21);
            this.comboBox_creditType.TabIndex = 49;
            this.comboBox_creditType.SelectedIndexChanged += new System.EventHandler(this.comboBox_creditType_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(15, 14);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 19);
            this.label1.TabIndex = 50;
            this.label1.Text = "Тип:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(15, 101);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(187, 19);
            this.label3.TabIndex = 51;
            this.label3.Text = "Срок кредита (месяцев):";
            // 
            // button_Exit
            // 
            this.button_Exit.BackColor = System.Drawing.Color.LemonChiffon;
            this.button_Exit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_Exit.Font = new System.Drawing.Font("Century Gothic", 13.8F);
            this.button_Exit.Location = new System.Drawing.Point(246, 135);
            this.button_Exit.Margin = new System.Windows.Forms.Padding(2);
            this.button_Exit.Name = "button_Exit";
            this.button_Exit.Size = new System.Drawing.Size(113, 32);
            this.button_Exit.TabIndex = 55;
            this.button_Exit.Text = "Отмена";
            this.button_Exit.UseVisualStyleBackColor = false;
            this.button_Exit.Click += new System.EventHandler(this.button_Exit_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(15, 47);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(128, 19);
            this.label5.TabIndex = 56;
            this.label5.Text = "Сумма кредита:";
            // 
            // numeric_countMonth
            // 
            this.numeric_countMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.numeric_countMonth.Location = new System.Drawing.Point(222, 98);
            this.numeric_countMonth.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numeric_countMonth.Name = "numeric_countMonth";
            this.numeric_countMonth.Size = new System.Drawing.Size(137, 22);
            this.numeric_countMonth.TabIndex = 58;
            // 
            // AddCreditDialog
            // 
            this.BackColor = System.Drawing.Color.LightBlue;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.ClientSize = new System.Drawing.Size(373, 171);
            this.Controls.Add(this.numeric_countMonth);
            this.Controls.Add(this.numeric_CreditSum);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button_Exit);
            this.Controls.Add(this.button_AddCredit);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox_creditType);
            this.Controls.Add(this.dateTimePickerFrom);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Location = new System.Drawing.Point(1, 1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.MinimizeBox = false;
            this.Name = "AddCreditDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Кредит";
            ((System.ComponentModel.ISupportInitialize)(this.numeric_CreditSum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numeric_countMonth)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label HeadingCredits;
        private System.Windows.Forms.Label HeadingCreditType;
        private System.Windows.Forms.Label HeadingCreditSum;
        private System.Windows.Forms.NumericUpDown numeric_CreditSum;
        private System.Windows.Forms.DateTimePicker dateTimePickerFrom;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox_creditType;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_Exit;
        private System.Windows.Forms.Button button_AddCredit;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numeric_countMonth;
    }
}