namespace lab8
{
    partial class addString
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.fioBox = new System.Windows.Forms.TextBox();
            this.creditType = new System.Windows.Forms.ComboBox();
            this.sizeOfCredit = new System.Windows.Forms.TextBox();
            this.dateOfCredit = new System.Windows.Forms.TextBox();
            this.buttonAdd = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.userChoice = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(152, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Куда добавить запись?";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.Location = new System.Drawing.Point(19, 49);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "ФИО:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label3.Location = new System.Drawing.Point(18, 84);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Тип кредита:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label4.Location = new System.Drawing.Point(19, 154);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Срок взятия(лет):";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label5.Location = new System.Drawing.Point(18, 120);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Сумма кредита:";
            // 
            // fioBox
            // 
            this.fioBox.Location = new System.Drawing.Point(68, 48);
            this.fioBox.Name = "fioBox";
            this.fioBox.Size = new System.Drawing.Size(326, 20);
            this.fioBox.TabIndex = 5;
            this.fioBox.TextChanged += new System.EventHandler(this.fioBox_TextChanged);
            this.fioBox.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.fioBox_KeyPress);
            // 
            // creditType
            // 
            this.creditType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.creditType.FormattingEnabled = true;
            this.creditType.Items.AddRange(new object[] {
            "Коммерческий",
            "Овердрафт",
            "Инвестиционный",
            "Лизинг"});
            this.creditType.Location = new System.Drawing.Point(111, 86);
            this.creditType.Name = "creditType";
            this.creditType.Size = new System.Drawing.Size(157, 21);
            this.creditType.TabIndex = 6;
            // 
            // sizeOfCredit
            // 
            this.sizeOfCredit.Location = new System.Drawing.Point(132, 121);
            this.sizeOfCredit.Name = "sizeOfCredit";
            this.sizeOfCredit.Size = new System.Drawing.Size(105, 20);
            this.sizeOfCredit.TabIndex = 7;
            this.sizeOfCredit.TextChanged += new System.EventHandler(this.sizeOfCredit_TextChanged);
            this.sizeOfCredit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.sizeOfCredit_KeyPress);
            // 
            // dateOfCredit
            // 
            this.dateOfCredit.Location = new System.Drawing.Point(141, 156);
            this.dateOfCredit.Name = "dateOfCredit";
            this.dateOfCredit.Size = new System.Drawing.Size(95, 20);
            this.dateOfCredit.TabIndex = 8;
            this.dateOfCredit.TextChanged += new System.EventHandler(this.dateOfCredit_TextChanged);
            this.dateOfCredit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dateOfCredit_KeyPress);
            // 
            // buttonAdd
            // 
            this.buttonAdd.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonAdd.Enabled = false;
            this.buttonAdd.Location = new System.Drawing.Point(252, 182);
            this.buttonAdd.Name = "buttonAdd";
            this.buttonAdd.Size = new System.Drawing.Size(102, 33);
            this.buttonAdd.TabIndex = 9;
            this.buttonAdd.Text = "Добавить";
            this.buttonAdd.UseVisualStyleBackColor = true;
            this.buttonAdd.Click += new System.EventHandler(this.buttonAdd_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(68, 182);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(102, 33);
            this.buttonCancel.TabIndex = 10;
            this.buttonCancel.Text = "Назад";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // userChoice
            // 
            this.userChoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.userChoice.FormattingEnabled = true;
            this.userChoice.Items.AddRange(new object[] {
            "В начало",
            "В конец",
            "По номеру"});
            this.userChoice.Location = new System.Drawing.Point(171, 15);
            this.userChoice.Name = "userChoice";
            this.userChoice.Size = new System.Drawing.Size(121, 21);
            this.userChoice.TabIndex = 11;
            this.userChoice.SelectedIndexChanged += new System.EventHandler(this.userChoice_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(298, 18);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(44, 13);
            this.label6.TabIndex = 12;
            this.label6.Text = "Номер:";
            this.label6.Visible = false;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(349, 15);
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.ReadOnly = true;
            this.numericUpDown1.Size = new System.Drawing.Size(44, 20);
            this.numericUpDown1.TabIndex = 13;
            this.numericUpDown1.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Visible = false;
            this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // addString
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(405, 227);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.userChoice);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonAdd);
            this.Controls.Add(this.dateOfCredit);
            this.Controls.Add(this.sizeOfCredit);
            this.Controls.Add(this.creditType);
            this.Controls.Add(this.fioBox);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "addString";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Добавить запись";
            this.Load += new System.EventHandler(this.addString_Load);
            this.TextChanged += new System.EventHandler(this.addString_TextChanged);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox fioBox;
        private System.Windows.Forms.ComboBox creditType;
        private System.Windows.Forms.TextBox sizeOfCredit;
        private System.Windows.Forms.TextBox dateOfCredit;
        private System.Windows.Forms.Button buttonAdd;
        private System.Windows.Forms.Button buttonCancel;
        private System.Windows.Forms.ComboBox userChoice;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
    }
}