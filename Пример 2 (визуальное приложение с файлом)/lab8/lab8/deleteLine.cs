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
    public partial class deleteLine : Form
    {
        public static int number;
        public deleteLine()
        {
            InitializeComponent();
        }

        private void deleteLine_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            number = Convert.ToInt32(userNumber.Value);
        }

        private void userNumber_ValueChanged(object sender, EventArgs e)
        {
            userNumber.Maximum = mainForm.size;
        }
    }
}
