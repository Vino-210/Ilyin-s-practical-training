using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
namespace lab8
{
    public partial class mainForm : Form
    {
        public static string[] vars = new string[4] { "Коммерческий", "Овердрафт" , "Инвестиционный" , "Лизинг" };
        public static int numberUser = -1;
        public static int count = 0;
        public static string road = @"test.txt";
        public static int size;
        public static string inputStr;
        public mainForm()
        {
            InitializeComponent();
        }

        private void mainForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonMakeDB_Click(object sender, EventArgs e)
        {
            Сlients makeDB = new Сlients();
            makeDB.makeDatabase();
            sussefulDB show = new sussefulDB();
            show.ShowDialog();
            if (show.DialogResult == DialogResult.OK)
            {
                buttonAddString.Enabled = true;
                buttonMakeDB.Enabled = false;
            }
        }

        private void buttonAddString_Click(object sender, EventArgs e)
        {
            buttonUpdate.Enabled = true;
            buttonDelete.Enabled = true;
            buttonSort.Enabled = true;
            buttonCredit.Enabled = true;
            buttonReturn.Enabled = true;
            addString add = new addString();
            add.ShowDialog();
            if (add.DialogResult == DialogResult.OK)
            {
//=======================================добавление в конец==============================================================================
                if (addString.userChoiceGlobal == 1)
                {
                    numberUser++;
                    count++;
                    string var = vars[addString.typeCredit];
                    Сlients.users[numberUser] = new Сlients(addString.fio, addString.sum, var, addString.date);
                    File.Create(road).Close();
                    FileStream write = new FileStream(road, FileMode.Append);
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        formatter.Serialize(write, Сlients.users);
                    }
                    write.Close();
                    writeData.Rows.Add(numberUser, Сlients.users[numberUser].Name, Сlients.users[numberUser].CreditType, Сlients.users[numberUser].CreditSize, Сlients.users[numberUser].CreditDate);
                    for (int i = 0; i < count; i++)
                    {
                        writeData[0, i].Value = i + 1;

                    }
                }
//=====================================добавление в начало================================================================================
                if (addString.userChoiceGlobal == 0)
                {
                    count++;
                    Сlients tmp = new Сlients();
                    for (int i = count+1; i > 0; i--)
                    {
                        Сlients.users[i] = Сlients.users[i - 1];
                    }
                    string var = vars[addString.typeCredit];
                    Сlients.users[0] = new Сlients(addString.fio, addString.sum, var, addString.date);
                    writeData.Rows.Insert(0, 1, Сlients.users[0].Name, Сlients.users[0].CreditType, Сlients.users[0].CreditSize, Сlients.users[0].CreditDate);
                    for (int i = 0; i < count; i++)
                    {
                        writeData[0, i].Value = i + 1;

                    }
                    File.Create(road).Close();
                    FileStream write = new FileStream(road, FileMode.Append);
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        formatter.Serialize(write, Сlients.users);
                    }
                    write.Close();
                }
//=======================================================добавление по номеру========================================================================================
                if (addString.userChoiceGlobal == 2)
                {
                    count++;
                    int number = addString.userNumberGlobal - 1;
                    for (int i = count+1; i > number; i--)
                    {
                        Сlients.users[i] = Сlients.users[i - 1];
                    }
                    string var = vars[addString.typeCredit];
                    Сlients.users[number] = new Сlients(addString.fio, addString.sum, var, addString.date);
                    writeData.Rows.Insert(number, number+1, Сlients.users[number].Name, Сlients.users[number].CreditType, Сlients.users[number].CreditSize, Сlients.users[number].CreditDate);
                    for (int i = 0; i < count; i++)
                    {
                        writeData[0, i].Value = i + 1;

                    }
                    File.Create(road).Close();
                    FileStream write = new FileStream(road, FileMode.Append);
                    {
                        BinaryFormatter formatter = new BinaryFormatter();
                        formatter.Serialize(write, Сlients.users);
                    }
                    write.Close();
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void writeData_SelectionChanged(object sender, EventArgs e)
        {
            this.writeData.ClearSelection();
        }

        private void writeData_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void writeData_CellContextMenuStripChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            updateLine update = new updateLine();
            update.ShowDialog();
            if (update.DialogResult == DialogResult.OK)
            {
                int number = updateLine.userNumber -1;
                string type = vars[updateLine.typeCredit];
                Сlients.users[number].Name = updateLine.fio;
                Сlients.users[number].CreditSize = updateLine.sum;
                Сlients.users[number].CreditDate = updateLine.date;
                Сlients.users[number].CreditType = type;
                File.Create(road).Close();
                FileStream write = new FileStream(road, FileMode.Append);
                {
                    BinaryFormatter formatter = new BinaryFormatter();
                    formatter.Serialize(write, Сlients.users);
                }
                write.Close();
                writeData[1, number].Value = Сlients.users[number].Name;
                writeData[2, number].Value = Сlients.users[number].CreditType;
                writeData[3, number].Value = Сlients.users[number].CreditSize;
                writeData[4, number].Value = Сlients.users[number].CreditDate;
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            size = writeData.Rows.Count;
            deleteLine del = new deleteLine();
            del.ShowDialog();
            if (del.DialogResult == DialogResult.OK)
            {
                int number = deleteLine.number - 1;
                for (int i = number; i < count - 1; i++)
                {
                    Сlients.users[i] = Сlients.users[i + 1];
                }
                writeData.Rows.RemoveAt(number);
                for (int i = 0; i < size-1; i++)
                {
                    writeData[0, i].Value = i + 1;

                }
            }
            if (writeData.Rows.Count == 0)
            {
                Сlients.users = null;
                Сlients.users = new Сlients[100];
                numberUser = -1;
                count = 0;
            }
            File.Create(road).Close();
            FileStream write = new FileStream(road, FileMode.Append);
            {
                BinaryFormatter formatter = new BinaryFormatter();
                formatter.Serialize(write, Сlients.users);
            }
            write.Close();
        }

        private void buttonCredit_Click(object sender, EventArgs e)
        {
            typeCreditForm res = new typeCreditForm();
            res.ShowDialog();
            if (res.DialogResult == DialogResult.OK)
            {
                inputStr = vars[typeCreditForm.userIndex];
                writeData.Rows.Clear();
                for (int i = 0; i < count; i++)
                {
                    if (Сlients.users[i].CreditType == inputStr)
                    {
                        writeData.Rows.Add(i + 1, Сlients.users[i].Name, Сlients.users[i].CreditType, Сlients.users[i].CreditSize, Сlients.users[i].CreditDate);
                    }
                }
            }

        }

        private void buttonSort_Click(object sender, EventArgs e)
        {
            Сlients temp = new Сlients();
            Сlients[] sort = new Сlients[100];
            for (int i = 0; i < 100; i++)
            {
                sort[i] = Сlients.users[i];
            }
            for (int i = 0; i < count - 1; i++)
            {
                for (int j = i + 1; j < count; j++)
                {
                    if (sort[i].CreditSize < sort[j].CreditSize)
                    {
                        temp = sort[i];
                        sort[i] = sort[j];
                        sort[j] = temp;
                    }
                }
            }
            writeData.Rows.Clear();
            for (int i = 0; i < count; i++)
            {
                writeData.Rows.Add(i + 1, sort[i].Name, sort[i].CreditType, sort[i].CreditSize, sort[i].CreditDate);
            }
        }

        private void buttonReturn_Click(object sender, EventArgs e)
        {
            writeData.Rows.Clear();
            for (int i = 0; i < count; i++)
            {
                writeData.Rows.Add(i + 1, Сlients.users[i].Name, Сlients.users[i].CreditType, Сlients.users[i].CreditSize, Сlients.users[i].CreditDate);
            }
        }
    }
    [Serializable]
    public class Сlients
    {
        string name;
        double creditSize;
        string creditType;
        int creditDate;
        //string road = @"E:\test.txt";
        string road = @"test.txt";
        #region свойства
        public string Name
        {
            get
            {
                return name;
            }
            set
            {
                if (value.Length > 0)
                {
                    name = value;
                }
            }
        }
        public double CreditSize
        {
            get
            {
                return creditSize;
            }
            set
            {
                if (value < 0)
                {
                    creditSize = 0;
                }
                else creditSize = value;
            }
        }
        public string CreditType
        {
            get
            {
                return creditType;
            }
            set
            {
                if (value.Length > 0)
                {
                    creditType = value;
                }
            }
        }
        public int CreditDate
        {
            get
            {
                return creditDate;
            }
            set
            {
                if (value > 0)
                {
                    creditDate = value;
                }
                else creditDate = 0;
            }
        }
        #endregion
        #region конструкторы
        public Сlients()
        {
            name = null;
            creditSize = 0;
            creditType = null;
            creditDate = 0;
        }
        public Сlients(string name, double sizeCr, string type, int date)
        {
            Name = name;
            CreditSize = sizeCr;
            CreditType = type;
            CreditDate = date;
        }
        #endregion
        public void makeDatabase()
        {
            File.Create(road).Close();
        }
        public static Сlients[] users = new Сlients[100];
    }
}
