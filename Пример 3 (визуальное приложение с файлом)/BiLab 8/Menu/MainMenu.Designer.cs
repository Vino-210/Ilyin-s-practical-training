namespace BiLab_8
{
    partial class MainMenu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainMenu));
            this.CreditType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreditSum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreditFromData = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CreditTerm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.button_redact = new System.Windows.Forms.Button();
            this.HeadingCredits = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.textBox_MiddleName = new System.Windows.Forms.TextBox();
            this.textBox_FirstName = new System.Windows.Forms.TextBox();
            this.textBox_LastName = new System.Windows.Forms.TextBox();
            this.HeadingPatronymic = new System.Windows.Forms.Label();
            this.HeadingName = new System.Windows.Forms.Label();
            this.HeadingFamily = new System.Windows.Forms.Label();
            this.button_dowland = new System.Windows.Forms.Button();
            this.button_save = new System.Windows.Forms.Button();
            this.button_create_client = new System.Windows.Forms.Button();
            this.button_delete = new System.Windows.Forms.Button();
            this.button_report1 = new System.Windows.Forms.Button();
            this.button_report2 = new System.Windows.Forms.Button();
            this.button_exit = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.clientGridView = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.textBox_key = new System.Windows.Forms.TextBox();
            this.button_create_credit = new System.Windows.Forms.Button();
            this.creditGridView = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clientGridView)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.creditGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // CreditType
            // 
            this.CreditType.HeaderText = "Тип кредита";
            this.CreditType.Name = "CreditType";
            this.CreditType.ReadOnly = true;
            this.CreditType.Width = 120;
            // 
            // CreditSum
            // 
            this.CreditSum.HeaderText = "Сумма кредита";
            this.CreditSum.Name = "CreditSum";
            this.CreditSum.ReadOnly = true;
            this.CreditSum.Width = 80;
            // 
            // CreditFromData
            // 
            this.CreditFromData.HeaderText = "Дата займа";
            this.CreditFromData.Name = "CreditFromData";
            this.CreditFromData.ReadOnly = true;
            // 
            // CreditTerm
            // 
            this.CreditTerm.HeaderText = "Срок кредита (месяцев)";
            this.CreditTerm.Name = "CreditTerm";
            this.CreditTerm.ReadOnly = true;
            // 
            // button_redact
            // 
            this.button_redact.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.button_redact.Enabled = false;
            this.button_redact.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_redact.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_redact.Font = new System.Drawing.Font("Century Gothic", 13.8F);
            this.button_redact.Location = new System.Drawing.Point(133, 128);
            this.button_redact.Margin = new System.Windows.Forms.Padding(2);
            this.button_redact.Name = "button_redact";
            this.button_redact.Size = new System.Drawing.Size(171, 33);
            this.button_redact.TabIndex = 27;
            this.button_redact.Text = "Редактировать";
            this.button_redact.UseVisualStyleBackColor = false;
            this.button_redact.Click += new System.EventHandler(this.button_redact_Click);
            // 
            // HeadingCredits
            // 
            this.HeadingCredits.Font = new System.Drawing.Font("Century Gothic", 13.8F);
            this.HeadingCredits.Location = new System.Drawing.Point(8, 171);
            this.HeadingCredits.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingCredits.Name = "HeadingCredits";
            this.HeadingCredits.Size = new System.Drawing.Size(262, 23);
            this.HeadingCredits.TabIndex = 4;
            this.HeadingCredits.Text = "Информация о кредитах";
            this.HeadingCredits.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(9, 23);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(115, 138);
            this.pictureBox1.TabIndex = 10;
            this.pictureBox1.TabStop = false;
            // 
            // textBox_MiddleName
            // 
            this.textBox_MiddleName.Location = new System.Drawing.Point(222, 97);
            this.textBox_MiddleName.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_MiddleName.Name = "textBox_MiddleName";
            this.textBox_MiddleName.ReadOnly = true;
            this.textBox_MiddleName.Size = new System.Drawing.Size(238, 22);
            this.textBox_MiddleName.TabIndex = 9;
            // 
            // textBox_FirstName
            // 
            this.textBox_FirstName.Location = new System.Drawing.Point(222, 68);
            this.textBox_FirstName.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_FirstName.Name = "textBox_FirstName";
            this.textBox_FirstName.ReadOnly = true;
            this.textBox_FirstName.Size = new System.Drawing.Size(238, 22);
            this.textBox_FirstName.TabIndex = 8;
            // 
            // textBox_LastName
            // 
            this.textBox_LastName.Location = new System.Drawing.Point(222, 41);
            this.textBox_LastName.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_LastName.Name = "textBox_LastName";
            this.textBox_LastName.ReadOnly = true;
            this.textBox_LastName.Size = new System.Drawing.Size(238, 22);
            this.textBox_LastName.TabIndex = 7;
            // 
            // HeadingPatronymic
            // 
            this.HeadingPatronymic.AutoSize = true;
            this.HeadingPatronymic.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HeadingPatronymic.Location = new System.Drawing.Point(139, 99);
            this.HeadingPatronymic.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingPatronymic.Name = "HeadingPatronymic";
            this.HeadingPatronymic.Size = new System.Drawing.Size(71, 19);
            this.HeadingPatronymic.TabIndex = 6;
            this.HeadingPatronymic.Text = "Отчество";
            // 
            // HeadingName
            // 
            this.HeadingName.AutoSize = true;
            this.HeadingName.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HeadingName.Location = new System.Drawing.Point(139, 72);
            this.HeadingName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingName.Name = "HeadingName";
            this.HeadingName.Size = new System.Drawing.Size(41, 19);
            this.HeadingName.TabIndex = 5;
            this.HeadingName.Text = "Имя:";
            // 
            // HeadingFamily
            // 
            this.HeadingFamily.AutoSize = true;
            this.HeadingFamily.Font = new System.Drawing.Font("Century Gothic", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.HeadingFamily.Location = new System.Drawing.Point(139, 44);
            this.HeadingFamily.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HeadingFamily.Name = "HeadingFamily";
            this.HeadingFamily.Size = new System.Drawing.Size(79, 19);
            this.HeadingFamily.TabIndex = 4;
            this.HeadingFamily.Text = "Фамилия:";
            // 
            // button_dowland
            // 
            this.button_dowland.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.button_dowland.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_dowland.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_dowland.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_dowland.Location = new System.Drawing.Point(26, 18);
            this.button_dowland.Margin = new System.Windows.Forms.Padding(2);
            this.button_dowland.Name = "button_dowland";
            this.button_dowland.Size = new System.Drawing.Size(124, 43);
            this.button_dowland.TabIndex = 5;
            this.button_dowland.Text = "Загрузить";
            this.button_dowland.UseVisualStyleBackColor = false;
            this.button_dowland.Click += new System.EventHandler(this.button_dowland_Click);
            // 
            // button_save
            // 
            this.button_save.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.button_save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_save.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_save.Location = new System.Drawing.Point(154, 18);
            this.button_save.Margin = new System.Windows.Forms.Padding(2);
            this.button_save.Name = "button_save";
            this.button_save.Size = new System.Drawing.Size(124, 43);
            this.button_save.TabIndex = 6;
            this.button_save.Text = "Сохранить";
            this.button_save.UseVisualStyleBackColor = false;
            this.button_save.Click += new System.EventHandler(this.button_save_Click);
            // 
            // button_create_client
            // 
            this.button_create_client.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button_create_client.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_create_client.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_create_client.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_create_client.Location = new System.Drawing.Point(6, 383);
            this.button_create_client.Margin = new System.Windows.Forms.Padding(2);
            this.button_create_client.Name = "button_create_client";
            this.button_create_client.Size = new System.Drawing.Size(164, 30);
            this.button_create_client.TabIndex = 7;
            this.button_create_client.Text = "Добавить клиента";
            this.button_create_client.UseVisualStyleBackColor = false;
            this.button_create_client.Click += new System.EventHandler(this.button_create_Click);
            // 
            // button_delete
            // 
            this.button_delete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button_delete.Enabled = false;
            this.button_delete.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_delete.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_delete.Location = new System.Drawing.Point(308, 128);
            this.button_delete.Margin = new System.Windows.Forms.Padding(2);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(152, 33);
            this.button_delete.TabIndex = 8;
            this.button_delete.Text = "Удалить клиента";
            this.button_delete.UseVisualStyleBackColor = false;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // button_report1
            // 
            this.button_report1.BackColor = System.Drawing.Color.White;
            this.button_report1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_report1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_report1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_report1.Location = new System.Drawing.Point(285, 18);
            this.button_report1.Margin = new System.Windows.Forms.Padding(2);
            this.button_report1.Name = "button_report1";
            this.button_report1.Size = new System.Drawing.Size(124, 43);
            this.button_report1.TabIndex = 9;
            this.button_report1.Text = "Отчет 1";
            this.button_report1.UseVisualStyleBackColor = false;
            this.button_report1.Click += new System.EventHandler(this.button_report1_Click);
            // 
            // button_report2
            // 
            this.button_report2.BackColor = System.Drawing.Color.White;
            this.button_report2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_report2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_report2.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_report2.Location = new System.Drawing.Point(413, 18);
            this.button_report2.Margin = new System.Windows.Forms.Padding(2);
            this.button_report2.Name = "button_report2";
            this.button_report2.Size = new System.Drawing.Size(124, 43);
            this.button_report2.TabIndex = 10;
            this.button_report2.Text = "Отчет 2";
            this.button_report2.UseVisualStyleBackColor = false;
            this.button_report2.Click += new System.EventHandler(this.button_report2_Click);
            // 
            // button_exit
            // 
            this.button_exit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.button_exit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_exit.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_exit.Location = new System.Drawing.Point(541, 18);
            this.button_exit.Margin = new System.Windows.Forms.Padding(2);
            this.button_exit.Name = "button_exit";
            this.button_exit.Size = new System.Drawing.Size(124, 43);
            this.button_exit.TabIndex = 11;
            this.button_exit.Text = "Выход";
            this.button_exit.UseVisualStyleBackColor = false;
            this.button_exit.Click += new System.EventHandler(this.button_exit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.clientGridView);
            this.groupBox1.Controls.Add(this.button_create_client);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox1.Location = new System.Drawing.Point(15, 91);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(316, 418);
            this.groupBox1.TabIndex = 14;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "База клиентов";
            // 
            // clientGridView
            // 
            this.clientGridView.BackgroundColor = System.Drawing.Color.White;
            this.clientGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.clientGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            this.clientGridView.Location = new System.Drawing.Point(6, 21);
            this.clientGridView.MultiSelect = false;
            this.clientGridView.Name = "clientGridView";
            this.clientGridView.ReadOnly = true;
            this.clientGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.clientGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.clientGridView.Size = new System.Drawing.Size(304, 358);
            this.clientGridView.TabIndex = 29;
            this.clientGridView.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.clientGridView_CellMouseClick);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "ИД";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Visible = false;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "№";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 25;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            this.dataGridViewTextBoxColumn2.Width = 25;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "ФИО";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 130;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            this.dataGridViewTextBoxColumn3.Width = 130;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Кредиты";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 70;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            this.dataGridViewTextBoxColumn4.Width = 70;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_exit);
            this.groupBox2.Controls.Add(this.button_dowland);
            this.groupBox2.Controls.Add(this.button_report2);
            this.groupBox2.Controls.Add(this.button_save);
            this.groupBox2.Controls.Add(this.button_report1);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox2.Location = new System.Drawing.Point(15, 11);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(678, 74);
            this.groupBox2.TabIndex = 15;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Меню";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.button1);
            this.groupBox3.Controls.Add(this.textBox_key);
            this.groupBox3.Controls.Add(this.button_create_credit);
            this.groupBox3.Controls.Add(this.button_redact);
            this.groupBox3.Controls.Add(this.button_delete);
            this.groupBox3.Controls.Add(this.creditGridView);
            this.groupBox3.Controls.Add(this.pictureBox1);
            this.groupBox3.Controls.Add(this.HeadingCredits);
            this.groupBox3.Controls.Add(this.HeadingFamily);
            this.groupBox3.Controls.Add(this.textBox_MiddleName);
            this.groupBox3.Controls.Add(this.HeadingName);
            this.groupBox3.Controls.Add(this.HeadingPatronymic);
            this.groupBox3.Controls.Add(this.textBox_FirstName);
            this.groupBox3.Controls.Add(this.textBox_LastName);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.groupBox3.Location = new System.Drawing.Point(337, 92);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(489, 417);
            this.groupBox3.TabIndex = 16;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Информация о клиенете";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.button1.Enabled = false;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button1.Location = new System.Drawing.Point(166, 382);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(147, 30);
            this.button1.TabIndex = 30;
            this.button1.Text = "Удалить кредит";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // textBox_key
            // 
            this.textBox_key.Location = new System.Drawing.Point(222, 17);
            this.textBox_key.Margin = new System.Windows.Forms.Padding(2);
            this.textBox_key.Name = "textBox_key";
            this.textBox_key.ReadOnly = true;
            this.textBox_key.Size = new System.Drawing.Size(238, 22);
            this.textBox_key.TabIndex = 17;
            // 
            // button_create_credit
            // 
            this.button_create_credit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button_create_credit.Enabled = false;
            this.button_create_credit.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button_create_credit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button_create_credit.Font = new System.Drawing.Font("Century Gothic", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.button_create_credit.Location = new System.Drawing.Point(9, 382);
            this.button_create_credit.Margin = new System.Windows.Forms.Padding(2);
            this.button_create_credit.Name = "button_create_credit";
            this.button_create_credit.Size = new System.Drawing.Size(153, 30);
            this.button_create_credit.TabIndex = 29;
            this.button_create_credit.Text = "Добавить кредит";
            this.button_create_credit.UseVisualStyleBackColor = false;
            this.button_create_credit.Click += new System.EventHandler(this.button_create_credit_Click);
            // 
            // creditGridView
            // 
            this.creditGridView.BackgroundColor = System.Drawing.Color.White;
            this.creditGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.creditGridView.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CreditType,
            this.CreditSum,
            this.CreditFromData,
            this.CreditTerm});
            this.creditGridView.Cursor = System.Windows.Forms.Cursors.Default;
            this.creditGridView.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            this.creditGridView.ImeMode = System.Windows.Forms.ImeMode.Off;
            this.creditGridView.Location = new System.Drawing.Point(9, 203);
            this.creditGridView.MultiSelect = false;
            this.creditGridView.Name = "creditGridView";
            this.creditGridView.ReadOnly = true;
            this.creditGridView.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.creditGridView.RowTemplate.ReadOnly = true;
            this.creditGridView.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.creditGridView.Size = new System.Drawing.Size(474, 175);
            this.creditGridView.TabIndex = 28;
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SkyBlue;
            this.ClientSize = new System.Drawing.Size(838, 521);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "MainMenu";
            this.Text = "ИС \"КредитБанк\"";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.clientGridView)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.creditGridView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        public System.Windows.Forms.Button button_redact;
        private System.Windows.Forms.Label HeadingCredits;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.TextBox textBox_MiddleName;
        public System.Windows.Forms.TextBox textBox_FirstName;
        public System.Windows.Forms.TextBox textBox_LastName;
        private System.Windows.Forms.Label HeadingPatronymic;
        private System.Windows.Forms.Label HeadingName;
        private System.Windows.Forms.Label HeadingFamily;
        public System.Windows.Forms.DataGridView creditGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditType;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditSum;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditFromData;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreditTerm;
        private System.Windows.Forms.Button button_dowland;
        private System.Windows.Forms.Button button_save;
        private System.Windows.Forms.Button button_create_client;
        public System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.Button button_report1;
        private System.Windows.Forms.Button button_report2;
        private System.Windows.Forms.Button button_exit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        public System.Windows.Forms.Button button_create_credit;
        public System.Windows.Forms.DataGridView clientGridView;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        public System.Windows.Forms.TextBox textBox_key;
        public System.Windows.Forms.Button button1;
    }
}

