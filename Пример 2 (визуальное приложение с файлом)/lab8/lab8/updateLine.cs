using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab8
{
    public partial class updateLine : Form
    {
        public static string fio;
        public static int typeCredit;
        public static double sum;
        public static int date;
        public static int userNumber;
        public updateLine()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void newFIO_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void updateLine_Load(object sender, EventArgs e)
        {
            
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            numericUpDown1.Maximum = mainForm.count;
        }

        private void newFIO_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if ((number < 'А' || number > 'я') && number != 32 && number != 8)
            {
                e.Handled = true;
            }
        }

        private void newSum_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8 && number != 44)
            {
                e.Handled = true;
            }
        }

        private void newData_TextChanged(object sender, EventArgs e)
        {

        }

        private void newData_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8)
            {
                e.Handled = true;
            }
        }

        private void buttonOK_Click(object sender, EventArgs e)
        {
            fio = newFIO.Text;
            typeCredit = newType.SelectedIndex;
            sum = Convert.ToDouble(newSum.Text);
            date = Convert.ToInt32(newData.Text);
            userNumber = Convert.ToInt32(numericUpDown1.Value);
        }
}
}
