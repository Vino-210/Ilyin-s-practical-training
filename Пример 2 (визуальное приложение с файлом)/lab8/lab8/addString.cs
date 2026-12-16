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
    public partial class addString : Form
    {
        public static string fio;
        public static int typeCredit;
        public static double sum;
        public static int date;
        public static int userChoiceGlobal;
        public static int userNumberGlobal;

        public addString()
        {
            InitializeComponent();
        }

        private void sizeOfCredit_TextChanged(object sender, EventArgs e)
        {

        }

        private void sizeOfCredit_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8 && number != 44)
            {
                e.Handled = true;
            }
        }

        private void dateOfCredit_TextChanged(object sender, EventArgs e)
        {
            if (dateOfCredit != null) buttonAdd.Enabled = true;
        }

        private void dateOfCredit_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8)
            {
                e.Handled = true;
            }
        }

        private void userNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if (!Char.IsDigit(number) && number != 8)
            {
                e.Handled = true;
            }
        }

        private void fioBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            char number = e.KeyChar;
            if ((number < 'А' || number > 'я') && number != 32 && number != 8)
            {
                e.Handled = true;
            }
        }

        private void userChoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (userChoice.SelectedIndex == 2)
            {
                label6.Visible = true;
                numericUpDown1.Visible = true;
            }
        }

        private void addString_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            fio = fioBox.Text;
            typeCredit = creditType.SelectedIndex;
            sum = Convert.ToDouble(sizeOfCredit.Text);
            date = Convert.ToInt32(dateOfCredit.Text);
            userChoiceGlobal = userChoice.SelectedIndex;
            if (userChoice.SelectedIndex == 2)
            {              
                userNumberGlobal = Convert.ToInt32(numericUpDown1.Value);
            }
    }

        private void addString_Load(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            numericUpDown1.Maximum = mainForm.count + 1;
        }

        private void fioBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
