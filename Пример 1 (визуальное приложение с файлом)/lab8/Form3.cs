using System;
using System.Windows.Forms;

namespace lab8
{
    public partial class Form3 : Form
    {
        public Form3(string title, string[] inf)
        {
            InitializeComponent();
            this.Text = title;
            foreach (string s in inf) info.AppendText(s + "\n");
        }
        public Form3(string title, string[] inf, double avg)
        {
            InitializeComponent();
            this.Text = title;
            info.Text = $"Средний доход всей фирмы за 5 лет = {Math.Round(avg, 2)}\n---------------------------------\n";
            foreach (string s in inf) info.AppendText(s + "\n");
        }
    }
}
