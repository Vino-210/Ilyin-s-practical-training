using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace BiLab_8
{
    public partial class MainMenu : Form
    {
        // Список Кредиторов
        private List<Creditor> creditors = new List<Creditor>();

        public MainMenu()
        {
            InitializeComponent();
        }

        // Кнопка "Создать клиента"
        private void button_create_Click(object sender, EventArgs e)
        {
            AddClientDialog addWindow = new AddClientDialog();
            addWindow.Owner = this;
            addWindow.ShowDialog();
        }

        // Кнопка "Создать кредит"
        private void button_create_credit_Click(object sender, EventArgs e)
        {
            AddCreditDialog addCreditDialog = new AddCreditDialog();
            addCreditDialog.Owner = this;
            addCreditDialog.ShowDialog();
        }

        public List<Creditor> getCreditors()
        {
            return creditors;
        }

        private void button_redact_Click(object sender, EventArgs e)
        {
            AddClientDialog addWindow = new AddClientDialog(textBox_key.Text,
                textBox_LastName.Text, textBox_FirstName.Text, textBox_MiddleName.Text);
            addWindow.Owner = this;
            addWindow.ShowDialog();
        }

        // Кнопка "Удалить" клиента
        private void button_delete_Click(object sender, EventArgs e)
        {
            // Предварительная чистка списка клиентов
            clientGridView.Rows.Clear();
            //  Поиск клиента по ключу
            int indexCreditor = 0;
            int indexRemove = -1;
            foreach (Creditor creditor in creditors)
            {
                Client client = creditor.getClient();
                if (!client.getKey().Equals(textBox_key.Text))
                {
                    // Обновление списка клиентов
                    string[] items = new string[] { client.getClientKey(), creditor.getClientInfo(),
                        creditor.getClientCreditCount().ToString() };
                    clientGridView.Rows.Add(items);
                    creditor.setClient(client);
                    indexRemove = indexCreditor;
                }
                indexCreditor++;
            }

            // Удаление клиента из данных
            creditors.RemoveAt(indexRemove);
            // Предварительная чистка списка кредитов
            creditGridView.Rows.Clear();

            // Чистка полей "Информация о клиенте"
            textBox_key.Text = "";
            textBox_LastName.Text = "";
            textBox_FirstName.Text = "";
            textBox_MiddleName.Text = "";
            // Деактивация кнопок
            button_redact.Enabled = false;
            button_delete.Enabled = false;
            button_create_credit.Enabled = false;
        }

        // Кнопка "Выход", завершение приложения
        private void button_exit_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.Application.Exit();
        }

        // Кнопка "Сохранить"
        private void button_save_Click(object sender, EventArgs e)
        {
            FileStream f1 = new FileStream("Demo.bin", FileMode.Create);
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(f1, creditors); // сохранение объекта в потоке f1
            f1.Close();
            MessageBox.Show("Данные сохранены.", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Кнопка "Загрузить"
        private void button_dowland_Click(object sender, EventArgs e)
        {
            FileStream f2 = new FileStream("Demo.bin", FileMode.Open);
            BinaryFormatter bf = new BinaryFormatter();
            creditors = (List<Creditor>) bf.Deserialize(f2); // восстановление объекта
            f2.Close();

            // Предварительная чистка списка клиентов
            clientGridView.Rows.Clear();
            int index = 0;
            foreach (Creditor creditor in creditors)
            {
                Client client = creditor.getClient();
                // Обновление списка клиентов
                string[] items = new string[] { client.getClientKey(), index.ToString(),
                    creditor.getClientInfo(), creditor.getClientCreditCount().ToString() };
                clientGridView.Rows.Add(items);
                index++;
            }

            // Предварительная чистка списка кредитов
            creditGridView.Rows.Clear();

            // Чистка полей "Информация о клиенте"
            textBox_key.Text = "";
            textBox_LastName.Text = "";
            textBox_FirstName.Text = "";
            textBox_MiddleName.Text = "";
            // Активация кнопок
            button_redact.Enabled = false;
            button_delete.Enabled = false;
            button_create_credit.Enabled = false;

            MessageBox.Show("Данные загружены.", "Загрузка", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Заполнение списка клиентов
        public void clientGridViewUpdate()
        {
            int index = 0;
            clientGridView.Rows.Clear();
            foreach (Creditor creditor in creditors) {
                index++;
                Client client = creditor.getClient();
                string[] items = new string[] { client.getClientKey(), index.ToString(),
                    creditor.getClientInfo(), creditor.getClientCreditCount().ToString() };
                clientGridView.Rows.Add(items);
            }
        }

        // событие "CellMouseClick" возникает при щелчке на любую ячейку
        private void clientGridView_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            object key = clientGridView.Rows[e.RowIndex].Cells[0].Value;
            if (key is DBNull)
            {
                return;
            }
            foreach (Creditor creditor in creditors)
            {
                if (creditor.getClient().getKey().Equals(key))
                {
                    // Чистка полей "Информация о клиенте"
                    textBox_key.Text = creditor.getClient().getKey();
                    textBox_LastName.Text = creditor.getClient().getLastName();
                    textBox_FirstName.Text = creditor.getClient().getFirstName();
                    textBox_MiddleName.Text = creditor.getClient().getMiddleName();
                    // Активация кнопок
                    button_redact.Enabled = true;
                    button_delete.Enabled = true;
                    button_create_credit.Enabled = true;

                    // Предварительная чистка списка кредитов
                    creditGridView.Rows.Clear();
                    foreach (Credit credit in creditor.getCredits())
                    {
                        // Обновление списка клиентов
                        string[] items = new string[] { credit.getCreditType(), credit.getCreditSum().ToString(),
                        credit.getFromData().ToString(), credit.getCountMonth().ToString() };
                        creditGridView.Rows.Add(items);
                    }
                }
            }
        }

        // Кнопка "Отчет 1"
        private void button_report1_Click(object sender, EventArgs e)
        {
            Report1 report1 = new Report1();
            report1.Owner = this;
            report1.ShowDialog();
        }

        // Кнопка "Отчет 2"
        private void button_report2_Click(object sender, EventArgs e)
        {
            decimal creditSumMax = 0;
            string fioClient = "";
            //  Поиск клиента по ключу
            foreach (Creditor creditor in creditors)
            {
                decimal creditSum = 0;
                foreach (Credit credit in creditor.getCredits())
                {
                    creditSum += credit.getCreditSum();
                }
                if (creditSumMax < creditSum)
                {
                    creditSumMax = creditSum;
                    fioClient = creditor.getClientInfo();
                }
            }
            if (creditSumMax != 0)
            {
                string message = "Клиент " + fioClient + " взял самый большой суммарный кредит, в размере " + creditSumMax + " рублей.";
                MessageBox.Show(message, "Отчет 2", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
