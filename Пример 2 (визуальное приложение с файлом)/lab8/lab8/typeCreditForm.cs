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
    public partial class typeCreditForm : Form
    {
        public static int userIndex;
        public typeCreditForm()
        {
            InitializeComponent();
        }

        private void typeCreditForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonGo_Click(object sender, EventArgs e)
        {
            userIndex = userType.SelectedIndex;
        }
    }
}
