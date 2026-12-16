namespace lab8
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
            this.openFile = new System.Windows.Forms.Button();
            this.saveFile = new System.Windows.Forms.Button();
            this.info = new System.Windows.Forms.RichTextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.changeNumber = new System.Windows.Forms.NumericUpDown();
            this.removeInfo = new System.Windows.Forms.Button();
            this.average = new System.Windows.Forms.Button();
            this.worstPeriod = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.newName = new System.Windows.Forms.TextBox();
            this.newProfit = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.newMonth = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.newYear = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.add = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.customNumber = new System.Windows.Forms.NumericUpDown();
            this.custom = new System.Windows.Forms.RadioButton();
            this.last = new System.Windows.Forms.RadioButton();
            this.first = new System.Windows.Forms.RadioButton();
            this.change = new System.Windows.Forms.Button();
            this.changeProfit = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.changeMonth = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.changeYear = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.removeId = new System.Windows.Forms.TextBox();
            this.removeById = new System.Windows.Forms.RadioButton();
            this.removeByNum = new System.Windows.Forms.RadioButton();
            this.removeNumber = new System.Windows.Forms.NumericUpDown();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.changeId = new System.Windows.Forms.TextBox();
            this.changeById = new System.Windows.Forms.RadioButton();
            this.changeByNum = new System.Windows.Forms.RadioButton();
            this.changeTitle = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.changeNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.newMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.newYear)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.changeMonth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.changeYear)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.removeNumber)).BeginInit();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFile
            // 
            this.openFile.Location = new System.Drawing.Point(898, 21);
            this.openFile.Name = "openFile";
            this.openFile.Size = new System.Drawing.Size(233, 40);
            this.openFile.TabIndex = 0;
            this.openFile.Text = "Открыть файл";
            this.openFile.UseVisualStyleBackColor = true;
            this.openFile.Click += new System.EventHandler(this.OpenFile_Click);
            // 
            // saveFile
            // 
            this.saveFile.Location = new System.Drawing.Point(898, 74);
            this.saveFile.Name = "saveFile";
            this.saveFile.Size = new System.Drawing.Size(233, 40);
            this.saveFile.TabIndex = 1;
            this.saveFile.Text = "Сохранить в файл";
            this.saveFile.UseVisualStyleBackColor = true;
            this.saveFile.Click += new System.EventHandler(this.SaveFile_Click);
            // 
            // info
            // 
            this.info.BackColor = System.Drawing.SystemColors.Window;
            this.info.Location = new System.Drawing.Point(12, 21);
            this.info.Name = "info";
            this.info.ReadOnly = true;
            this.info.Size = new System.Drawing.Size(446, 498);
            this.info.TabIndex = 2;
            this.info.Text = "";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.DefaultExt = "bin";
            this.openFileDialog1.Filter = "Бинарные файлы(*.bin)|*.bin";
            this.openFileDialog1.Title = "Выбор файла";
            // 
            // changeNumber
            // 
            this.changeNumber.Location = new System.Drawing.Point(186, 30);
            this.changeNumber.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.changeNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.changeNumber.Name = "changeNumber";
            this.changeNumber.ReadOnly = true;
            this.changeNumber.Size = new System.Drawing.Size(59, 26);
            this.changeNumber.TabIndex = 6;
            this.changeNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // removeInfo
            // 
            this.removeInfo.Location = new System.Drawing.Point(8, 116);
            this.removeInfo.Name = "removeInfo";
            this.removeInfo.Size = new System.Drawing.Size(233, 35);
            this.removeInfo.TabIndex = 7;
            this.removeInfo.Text = "Удалить запись";
            this.removeInfo.UseVisualStyleBackColor = true;
            this.removeInfo.Click += new System.EventHandler(this.RemoveInfo_Click);
            // 
            // average
            // 
            this.average.Location = new System.Drawing.Point(898, 131);
            this.average.Name = "average";
            this.average.Size = new System.Drawing.Size(233, 48);
            this.average.TabIndex = 10;
            this.average.Text = "Определить средний доход подразделений";
            this.average.UseVisualStyleBackColor = true;
            this.average.Click += new System.EventHandler(this.Average_Click);
            // 
            // worstPeriod
            // 
            this.worstPeriod.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.worstPeriod.Location = new System.Drawing.Point(898, 190);
            this.worstPeriod.Name = "worstPeriod";
            this.worstPeriod.Size = new System.Drawing.Size(233, 48);
            this.worstPeriod.TabIndex = 11;
            this.worstPeriod.Text = "Найти \"худший\" период каждого подразделения";
            this.worstPeriod.UseVisualStyleBackColor = true;
            this.worstPeriod.Click += new System.EventHandler(this.WorstPeriod_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(2, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(212, 20);
            this.label3.TabIndex = 12;
            this.label3.Text = "Название подразделения:";
            // 
            // newName
            // 
            this.newName.Location = new System.Drawing.Point(223, 119);
            this.newName.MaxLength = 15;
            this.newName.Name = "newName";
            this.newName.Size = new System.Drawing.Size(173, 26);
            this.newName.TabIndex = 13;
            // 
            // newProfit
            // 
            this.newProfit.Location = new System.Drawing.Point(69, 189);
            this.newProfit.MaxLength = 10;
            this.newProfit.Name = "newProfit";
            this.newProfit.Size = new System.Drawing.Size(119, 26);
            this.newProfit.TabIndex = 19;
            this.newProfit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.NewProfit_KeyPress);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(2, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 20);
            this.label4.TabIndex = 18;
            this.label4.Text = "Доход:";
            // 
            // newMonth
            // 
            this.newMonth.Location = new System.Drawing.Point(206, 151);
            this.newMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.newMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.newMonth.Name = "newMonth";
            this.newMonth.ReadOnly = true;
            this.newMonth.Size = new System.Drawing.Size(45, 26);
            this.newMonth.TabIndex = 17;
            this.newMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(139, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 20);
            this.label5.TabIndex = 16;
            this.label5.Text = "Месяц:";
            // 
            // newYear
            // 
            this.newYear.Location = new System.Drawing.Point(50, 151);
            this.newYear.Maximum = new decimal(new int[] {
            2019,
            0,
            0,
            0});
            this.newYear.Minimum = new decimal(new int[] {
            2015,
            0,
            0,
            0});
            this.newYear.Name = "newYear";
            this.newYear.ReadOnly = true;
            this.newYear.Size = new System.Drawing.Size(64, 26);
            this.newYear.TabIndex = 15;
            this.newYear.Value = new decimal(new int[] {
            2015,
            0,
            0,
            0});
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(2, 153);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(42, 20);
            this.label6.TabIndex = 14;
            this.label6.Text = "Год:";
            // 
            // add
            // 
            this.add.Location = new System.Drawing.Point(232, 185);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(164, 34);
            this.add.TabIndex = 21;
            this.add.Text = "Добавить запись";
            this.add.UseVisualStyleBackColor = true;
            this.add.Click += new System.EventHandler(this.Add_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.customNumber);
            this.groupBox1.Controls.Add(this.custom);
            this.groupBox1.Controls.Add(this.last);
            this.groupBox1.Controls.Add(this.first);
            this.groupBox1.Controls.Add(this.newYear);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.newMonth);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.newProfit);
            this.groupBox1.Controls.Add(this.add);
            this.groupBox1.Controls.Add(this.newName);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(472, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(409, 239);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Добавление: ";
            // 
            // customNumber
            // 
            this.customNumber.Enabled = false;
            this.customNumber.Location = new System.Drawing.Point(206, 85);
            this.customNumber.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.customNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.customNumber.Name = "customNumber";
            this.customNumber.ReadOnly = true;
            this.customNumber.Size = new System.Drawing.Size(59, 26);
            this.customNumber.TabIndex = 9;
            this.customNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // custom
            // 
            this.custom.AutoSize = true;
            this.custom.Location = new System.Drawing.Point(6, 85);
            this.custom.Name = "custom";
            this.custom.Size = new System.Drawing.Size(194, 24);
            this.custom.TabIndex = 2;
            this.custom.Text = "С заданным номером:";
            this.custom.UseVisualStyleBackColor = true;
            this.custom.CheckedChanged += new System.EventHandler(this.Custom_CheckedChanged);
            // 
            // last
            // 
            this.last.AutoSize = true;
            this.last.Location = new System.Drawing.Point(6, 55);
            this.last.Name = "last";
            this.last.Size = new System.Drawing.Size(86, 24);
            this.last.TabIndex = 1;
            this.last.Text = "В конец";
            this.last.UseVisualStyleBackColor = true;
            this.last.CheckedChanged += new System.EventHandler(this.Last_CheckedChanged);
            // 
            // first
            // 
            this.first.AutoSize = true;
            this.first.Checked = true;
            this.first.Location = new System.Drawing.Point(6, 25);
            this.first.Name = "first";
            this.first.Size = new System.Drawing.Size(97, 24);
            this.first.TabIndex = 0;
            this.first.TabStop = true;
            this.first.Text = "В начало";
            this.first.UseVisualStyleBackColor = true;
            this.first.CheckedChanged += new System.EventHandler(this.First_CheckedChanged);
            // 
            // change
            // 
            this.change.Location = new System.Drawing.Point(206, 187);
            this.change.Name = "change";
            this.change.Size = new System.Drawing.Size(181, 34);
            this.change.TabIndex = 31;
            this.change.Text = "Изменить запись";
            this.change.UseVisualStyleBackColor = true;
            this.change.Click += new System.EventHandler(this.Change_Click);
            // 
            // changeProfit
            // 
            this.changeProfit.Location = new System.Drawing.Point(73, 191);
            this.changeProfit.MaxLength = 10;
            this.changeProfit.Name = "changeProfit";
            this.changeProfit.Size = new System.Drawing.Size(112, 26);
            this.changeProfit.TabIndex = 29;
            this.changeProfit.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ChangeProfit_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 194);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(61, 20);
            this.label7.TabIndex = 28;
            this.label7.Text = "Доход:";
            // 
            // changeMonth
            // 
            this.changeMonth.Location = new System.Drawing.Point(206, 145);
            this.changeMonth.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.changeMonth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.changeMonth.Name = "changeMonth";
            this.changeMonth.ReadOnly = true;
            this.changeMonth.Size = new System.Drawing.Size(45, 26);
            this.changeMonth.TabIndex = 27;
            this.changeMonth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(139, 147);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 20);
            this.label8.TabIndex = 26;
            this.label8.Text = "Месяц:";
            // 
            // changeYear
            // 
            this.changeYear.Location = new System.Drawing.Point(54, 145);
            this.changeYear.Maximum = new decimal(new int[] {
            2019,
            0,
            0,
            0});
            this.changeYear.Minimum = new decimal(new int[] {
            2015,
            0,
            0,
            0});
            this.changeYear.Name = "changeYear";
            this.changeYear.ReadOnly = true;
            this.changeYear.Size = new System.Drawing.Size(64, 26);
            this.changeYear.TabIndex = 25;
            this.changeYear.Value = new decimal(new int[] {
            2015,
            0,
            0,
            0});
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(6, 147);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(42, 20);
            this.label9.TabIndex = 24;
            this.label9.Text = "Год:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.removeId);
            this.groupBox2.Controls.Add(this.removeById);
            this.groupBox2.Controls.Add(this.removeByNum);
            this.groupBox2.Controls.Add(this.removeNumber);
            this.groupBox2.Controls.Add(this.removeInfo);
            this.groupBox2.Location = new System.Drawing.Point(890, 276);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(257, 171);
            this.groupBox2.TabIndex = 32;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Удаление: ";
            // 
            // removeId
            // 
            this.removeId.Enabled = false;
            this.removeId.Location = new System.Drawing.Point(89, 67);
            this.removeId.MaxLength = 20;
            this.removeId.Name = "removeId";
            this.removeId.Size = new System.Drawing.Size(152, 26);
            this.removeId.TabIndex = 40;
            this.removeId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.RemoveId_KeyPress);
            // 
            // removeById
            // 
            this.removeById.AutoSize = true;
            this.removeById.Location = new System.Drawing.Point(6, 67);
            this.removeById.Name = "removeById";
            this.removeById.Size = new System.Drawing.Size(77, 24);
            this.removeById.TabIndex = 39;
            this.removeById.TabStop = true;
            this.removeById.Text = "По ID: ";
            this.removeById.UseVisualStyleBackColor = true;
            this.removeById.CheckedChanged += new System.EventHandler(this.RemoveById_CheckedChanged);
            // 
            // removeByNum
            // 
            this.removeByNum.AutoSize = true;
            this.removeByNum.Checked = true;
            this.removeByNum.Location = new System.Drawing.Point(6, 30);
            this.removeByNum.Name = "removeByNum";
            this.removeByNum.Size = new System.Drawing.Size(170, 24);
            this.removeByNum.TabIndex = 38;
            this.removeByNum.TabStop = true;
            this.removeByNum.Text = "По номеру записи: ";
            this.removeByNum.UseVisualStyleBackColor = true;
            this.removeByNum.CheckedChanged += new System.EventHandler(this.RemoveByNum_CheckedChanged);
            // 
            // removeNumber
            // 
            this.removeNumber.Location = new System.Drawing.Point(182, 30);
            this.removeNumber.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.removeNumber.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.removeNumber.Name = "removeNumber";
            this.removeNumber.ReadOnly = true;
            this.removeNumber.Size = new System.Drawing.Size(59, 26);
            this.removeNumber.TabIndex = 37;
            this.removeNumber.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.changeId);
            this.groupBox3.Controls.Add(this.changeById);
            this.groupBox3.Controls.Add(this.changeByNum);
            this.groupBox3.Controls.Add(this.changeTitle);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.change);
            this.groupBox3.Controls.Add(this.changeNumber);
            this.groupBox3.Controls.Add(this.changeProfit);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.changeMonth);
            this.groupBox3.Controls.Add(this.changeYear);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Location = new System.Drawing.Point(472, 276);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(409, 243);
            this.groupBox3.TabIndex = 10;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Изменение: ";
            // 
            // changeId
            // 
            this.changeId.Enabled = false;
            this.changeId.Location = new System.Drawing.Point(93, 67);
            this.changeId.MaxLength = 20;
            this.changeId.Name = "changeId";
            this.changeId.Size = new System.Drawing.Size(152, 26);
            this.changeId.TabIndex = 36;
            this.changeId.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ChangeId_KeyPress);
            // 
            // changeById
            // 
            this.changeById.AutoSize = true;
            this.changeById.Location = new System.Drawing.Point(10, 67);
            this.changeById.Name = "changeById";
            this.changeById.Size = new System.Drawing.Size(77, 24);
            this.changeById.TabIndex = 35;
            this.changeById.TabStop = true;
            this.changeById.Text = "По ID: ";
            this.changeById.UseVisualStyleBackColor = true;
            this.changeById.CheckedChanged += new System.EventHandler(this.ChangeById_CheckedChanged);
            // 
            // changeByNum
            // 
            this.changeByNum.AutoSize = true;
            this.changeByNum.Checked = true;
            this.changeByNum.Location = new System.Drawing.Point(10, 30);
            this.changeByNum.Name = "changeByNum";
            this.changeByNum.Size = new System.Drawing.Size(170, 24);
            this.changeByNum.TabIndex = 34;
            this.changeByNum.TabStop = true;
            this.changeByNum.Text = "По номеру записи: ";
            this.changeByNum.UseVisualStyleBackColor = true;
            this.changeByNum.CheckedChanged += new System.EventHandler(this.ChangeByNum_CheckedChanged);
            // 
            // changeTitle
            // 
            this.changeTitle.Location = new System.Drawing.Point(223, 103);
            this.changeTitle.MaxLength = 15;
            this.changeTitle.Name = "changeTitle";
            this.changeTitle.Size = new System.Drawing.Size(173, 26);
            this.changeTitle.TabIndex = 22;
            // 
            // label10
            // 
            this.label10.Location = new System.Drawing.Point(6, 106);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(245, 26);
            this.label10.TabIndex = 33;
            this.label10.Text = "Название подразделения:";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.CreatePrompt = true;
            this.saveFileDialog1.DefaultExt = "bin";
            this.saveFileDialog1.Filter = "Бинарные файлы(*.bin)|*.bin";
            this.saveFileDialog1.Title = "Сохранение в файл";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1159, 534);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.worstPeriod);
            this.Controls.Add(this.average);
            this.Controls.Add(this.info);
            this.Controls.Add(this.saveFile);
            this.Controls.Add(this.openFile);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Фирма \"Феникс\"";
            ((System.ComponentModel.ISupportInitialize)(this.changeNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.newMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.newYear)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.customNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.changeMonth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.changeYear)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.removeNumber)).EndInit();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button openFile;
        private System.Windows.Forms.Button saveFile;
        private System.Windows.Forms.RichTextBox info;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.NumericUpDown changeNumber;
        private System.Windows.Forms.Button removeInfo;
        private System.Windows.Forms.Button average;
        private System.Windows.Forms.Button worstPeriod;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox newName;
        private System.Windows.Forms.TextBox newProfit;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown newMonth;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown newYear;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button add;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.NumericUpDown customNumber;
        private System.Windows.Forms.RadioButton custom;
        private System.Windows.Forms.RadioButton last;
        private System.Windows.Forms.RadioButton first;
        private System.Windows.Forms.Button change;
        private System.Windows.Forms.TextBox changeProfit;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown changeMonth;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown changeYear;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox changeTitle;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.TextBox changeId;
        private System.Windows.Forms.RadioButton changeById;
        private System.Windows.Forms.RadioButton changeByNum;
        private System.Windows.Forms.TextBox removeId;
        private System.Windows.Forms.RadioButton removeById;
        private System.Windows.Forms.RadioButton removeByNum;
        private System.Windows.Forms.NumericUpDown removeNumber;
    }
}

