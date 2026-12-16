using System.Collections.Generic;
using System.Windows.Forms;

namespace BiLab_8
{
    public partial class Report1 : Form
    {
        public Report1()
        {
            InitializeComponent();
        }

        private void comboBox_creditType_SelectedIndexChanged(object sender, System.EventArgs e)
        {
            listBox1.Items.Clear();
            ComboBox comboBox = (ComboBox)sender;

            // Создаем переменную-ссылку на основую форму (MainMenu)
            MainMenu menu = this.Owner as MainMenu;

            List<Creditor> creditors = menu.getCreditors();

            //  Поиск клиента по ключу
            foreach (Creditor creditor in creditors)
            {
                bool flag = false;
                foreach (Credit credit in creditor.getCredits())
                {
                    if (credit.getCreditType().Equals(comboBox.Text))
                    {
                        flag = true;
                    }
                }
                if (flag)
                {
                    listBox1.Items.Add(creditor.getClientInfo());
                }
            }
        }
    }
}
