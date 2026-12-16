using System.Windows.Forms;

namespace lab8
{
    public partial class Form2 : Form
    {
        public Form2(string message)
        {
            InitializeComponent();
            info.Text = message;
        }
    }
}
