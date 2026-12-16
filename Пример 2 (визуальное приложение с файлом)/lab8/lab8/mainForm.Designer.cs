namespace lab8
{
    partial class mainForm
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
            this.buttonMakeDB = new System.Windows.Forms.Button();
            this.buttonAddString = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonUpdate = new System.Windows.Forms.Button();
            this.buttonExit = new System.Windows.Forms.Button();
            this.writeData = new System.Windows.Forms.DataGridView();
            this.number = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.name = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.type = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buttonCredit = new System.Windows.Forms.Button();
            this.buttonSort = new System.Windows.Forms.Button();
            this.buttonReturn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.writeData)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(13, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(269, 74);
            this.label1.TabIndex = 0;
            this.label1.Text = "В данной программе ведется учет людей, получивших кредит.\r\n\r\nВыберите действие:";
            // 
            // buttonMakeDB
            // 
            this.buttonMakeDB.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonMakeDB.Location = new System.Drawing.Point(12, 113);
            this.buttonMakeDB.Name = "buttonMakeDB";
            this.buttonMakeDB.Size = new System.Drawing.Size(270, 35);
            this.buttonMakeDB.TabIndex = 1;
            this.buttonMakeDB.Text = "Создать БД";
            this.buttonMakeDB.UseVisualStyleBackColor = true;
            this.buttonMakeDB.Click += new System.EventHandler(this.buttonMakeDB_Click);
            // 
            // buttonAddString
            // 
            this.buttonAddString.Enabled = false;
            this.buttonAddString.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonAddString.Location = new System.Drawing.Point(12, 165);
            this.buttonAddString.Name = "buttonAddString";
            this.buttonAddString.Size = new System.Drawing.Size(270, 35);
            this.buttonAddString.TabIndex = 2;
            this.buttonAddString.Text = "Добавить запись";
            this.buttonAddString.UseVisualStyleBackColor = true;
            this.buttonAddString.Click += new System.EventHandler(this.buttonAddString_Click);
            // 
            // buttonDelete
            // 
            this.buttonDelete.Enabled = false;
            this.buttonDelete.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonDelete.Location = new System.Drawing.Point(12, 273);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(270, 35);
            this.buttonDelete.TabIndex = 4;
            this.buttonDelete.Text = "Удалить запись";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            // 
            // buttonUpdate
            // 
            this.buttonUpdate.Enabled = false;
            this.buttonUpdate.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonUpdate.Location = new System.Drawing.Point(12, 220);
            this.buttonUpdate.Name = "buttonUpdate";
            this.buttonUpdate.Size = new System.Drawing.Size(270, 35);
            this.buttonUpdate.TabIndex = 5;
            this.buttonUpdate.Text = "Редактировать запись";
            this.buttonUpdate.UseVisualStyleBackColor = true;
            this.buttonUpdate.Click += new System.EventHandler(this.buttonUpdate_Click);
            // 
            // buttonExit
            // 
            this.buttonExit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonExit.Location = new System.Drawing.Point(94, 457);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(95, 35);
            this.buttonExit.TabIndex = 6;
            this.buttonExit.Text = "Выход";
            this.buttonExit.UseVisualStyleBackColor = true;
            this.buttonExit.Click += new System.EventHandler(this.buttonExit_Click);
            // 
            // writeData
            // 
            this.writeData.AllowUserToAddRows = false;
            this.writeData.AllowUserToDeleteRows = false;
            this.writeData.AllowUserToResizeColumns = false;
            this.writeData.AllowUserToResizeRows = false;
            this.writeData.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.writeData.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            this.writeData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.writeData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.number,
            this.name,
            this.type,
            this.sum,
            this.date});
            this.writeData.GridColor = System.Drawing.SystemColors.ActiveBorder;
            this.writeData.Location = new System.Drawing.Point(288, -1);
            this.writeData.MultiSelect = false;
            this.writeData.Name = "writeData";
            this.writeData.ReadOnly = true;
            this.writeData.RowHeadersVisible = false;
            this.writeData.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.writeData.ShowCellToolTips = false;
            this.writeData.ShowEditingIcon = false;
            this.writeData.Size = new System.Drawing.Size(593, 507);
            this.writeData.TabIndex = 7;
            this.writeData.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.writeData_CellContentClick);
            this.writeData.CellContextMenuStripChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.writeData_CellContextMenuStripChanged);
            this.writeData.SelectionChanged += new System.EventHandler(this.writeData_SelectionChanged);
            // 
            // number
            // 
            this.number.Frozen = true;
            this.number.HeaderText = "Номер";
            this.number.Name = "number";
            this.number.ReadOnly = true;
            this.number.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.number.Width = 50;
            // 
            // name
            // 
            this.name.Frozen = true;
            this.name.HeaderText = "ФИО";
            this.name.Name = "name";
            this.name.ReadOnly = true;
            this.name.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.name.Width = 280;
            // 
            // type
            // 
            this.type.Frozen = true;
            this.type.HeaderText = "Тип кредита";
            this.type.Name = "type";
            this.type.ReadOnly = true;
            this.type.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.type.Width = 90;
            // 
            // sum
            // 
            this.sum.Frozen = true;
            this.sum.HeaderText = "Сумма кредита";
            this.sum.Name = "sum";
            this.sum.ReadOnly = true;
            this.sum.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.sum.Width = 90;
            // 
            // date
            // 
            this.date.Frozen = true;
            this.date.HeaderText = "Срок кредита";
            this.date.Name = "date";
            this.date.ReadOnly = true;
            this.date.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.date.Width = 80;
            // 
            // buttonCredit
            // 
            this.buttonCredit.Enabled = false;
            this.buttonCredit.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonCredit.Location = new System.Drawing.Point(12, 325);
            this.buttonCredit.Name = "buttonCredit";
            this.buttonCredit.Size = new System.Drawing.Size(270, 35);
            this.buttonCredit.TabIndex = 8;
            this.buttonCredit.Text = "Отобразить определенный вид кредита";
            this.buttonCredit.UseVisualStyleBackColor = true;
            this.buttonCredit.Click += new System.EventHandler(this.buttonCredit_Click);
            // 
            // buttonSort
            // 
            this.buttonSort.Enabled = false;
            this.buttonSort.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonSort.Location = new System.Drawing.Point(12, 371);
            this.buttonSort.Name = "buttonSort";
            this.buttonSort.Size = new System.Drawing.Size(270, 35);
            this.buttonSort.TabIndex = 9;
            this.buttonSort.Text = "Сортировка по сумме кредита";
            this.buttonSort.UseVisualStyleBackColor = true;
            this.buttonSort.Click += new System.EventHandler(this.buttonSort_Click);
            // 
            // buttonReturn
            // 
            this.buttonReturn.Enabled = false;
            this.buttonReturn.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.buttonReturn.Location = new System.Drawing.Point(13, 418);
            this.buttonReturn.Name = "buttonReturn";
            this.buttonReturn.Size = new System.Drawing.Size(270, 35);
            this.buttonReturn.TabIndex = 10;
            this.buttonReturn.Text = "Показать исходную таблицу";
            this.buttonReturn.UseVisualStyleBackColor = true;
            this.buttonReturn.Click += new System.EventHandler(this.buttonReturn_Click);
            // 
            // mainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 504);
            this.Controls.Add(this.buttonReturn);
            this.Controls.Add(this.buttonSort);
            this.Controls.Add(this.buttonCredit);
            this.Controls.Add(this.writeData);
            this.Controls.Add(this.buttonExit);
            this.Controls.Add(this.buttonUpdate);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonAddString);
            this.Controls.Add(this.buttonMakeDB);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "mainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Банковский учет";
            this.Load += new System.EventHandler(this.mainForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.writeData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonMakeDB;
        private System.Windows.Forms.Button buttonAddString;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonUpdate;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.DataGridView writeData;
        private System.Windows.Forms.DataGridViewTextBoxColumn number;
        private System.Windows.Forms.DataGridViewTextBoxColumn name;
        private System.Windows.Forms.DataGridViewTextBoxColumn type;
        private System.Windows.Forms.DataGridViewTextBoxColumn sum;
        private System.Windows.Forms.DataGridViewTextBoxColumn date;
        private System.Windows.Forms.Button buttonCredit;
        private System.Windows.Forms.Button buttonSort;
        private System.Windows.Forms.Button buttonReturn;
    }
}