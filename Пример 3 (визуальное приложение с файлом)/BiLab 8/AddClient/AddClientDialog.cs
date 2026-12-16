using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BiLab_8
{
    // Форма "Добавить нового клиента"
    public partial class AddClientDialog : Form
    {
        // Конструктор класса без параметров
        public AddClientDialog()
        {
            InitializeComponent();
        }

        // Конструктор класса с параметрами, для редатирования клиента
        public AddClientDialog(string key, string lastName, string firstName, string middleName)
        {
            InitializeComponent();

            textBox_key.Text = key;
            textBox_Family.Text = lastName;
            textBox_Name.Text = firstName;
            textBox_Patronymic.Text = middleName;
        }

        // Процедура, описывающее событие "Отмена"
        private void button_Exit_Click(object sender, EventArgs e)
        {
            // Закрываем форму
            this.Hide();
        }

        // Процедура добавления информации о клиенте
        private void button_AddClient_Click(object sender, EventArgs e)
        {
            // Если введены все поля о клиенте, то
            if (CheckCreditor())
            {
                // Создаем переменную-ссылку на основую форму (MainMenu)
                MainMenu menu = this.Owner as MainMenu;

                Creditor creditorRecord = null;
                List<Creditor> creditors = menu.getCreditors();
                if (textBox_key.Text == "")
                {
                    // Создаем Нового клиента
                    Client client = new Client(textBox_Name.Text, textBox_Family.Text, textBox_Patronymic.Text);
                    // Добавление в структуру данных
                    creditorRecord = new Creditor(client);
                } else
                {
                    int indexCreditor = 0;
                    int indexRemove = -1;
                    //  Поиск клиента по ключу
                    foreach (Creditor creditor in creditors)
                    {
                        if (creditor.getClient().getKey().Equals(textBox_key.Text))
                        {
                            Client client = creditor.getClient();
                            // Обновление данных о клиенте
                            client.setLastName(textBox_Family.Text);
                            client.setFirstName(textBox_Name.Text);
                            client.setMiddleName(textBox_Patronymic.Text);

                            // Добавление в структуру данных
                            creditorRecord = new Creditor(client);
                            creditorRecord.setCredits(creditor.getCredits());

                            indexRemove = indexCreditor;
                        }
                        indexCreditor++;
                    }
                    // Удаление клиента из данных
                    creditors.RemoveAt(indexRemove);
                }
 
                // Вставка клиента в начало списка
                if (clientRadioButton1.Checked)
                {
                    creditors.Insert(0, creditorRecord);
                }
                // Вставка клиента в начало списка
                else if (clientRadioButton2.Checked)
                {
                    if (creditors.Count >= numericUpDown_index.Value)
                    {
                        creditors.Insert((int) numericUpDown_index.Value, creditorRecord);
                    } else
                    {
                        creditors.Add(creditorRecord);
                    }
                }
                // Добавление клиента в конец списка
                else if (clientRadioButton3.Checked)
                {
                    creditors.Add(creditorRecord);
                }
                
                // Сброс полей "Информация о клиенте"
                AddClientDialog dialog = this.Owner as AddClientDialog;
                menu.textBox_key.Text = "";
                menu.textBox_LastName.Text = "";
                menu.textBox_FirstName.Text = "";
                menu.textBox_MiddleName.Text = "";
                // Отключение кнопок редактирования "Информации о клиенте"
                menu.button_redact.Enabled = false;
                menu.button_delete.Enabled = false;
                menu.button_create_credit.Enabled = false;

                // Обновление списка клиентов
                menu.clientGridViewUpdate();

                // Закрываем форму
                this.Hide();
            }
        }

        // Функция, проверяющая заполненность всех полей о клиенте
        private bool CheckCreditor()
        {
            string message = null;
            // Если не заполнено поле "Фамилия" возвращаем false
            if (textBox_Family.Text == "")
                message = "Ошибка. Не указана Фамилия клиента";

            // Иначе, если не заполнено поле "Имя" возвращаем false
            if (textBox_Name.Text == "")
                message = "Ошибка. Не указано Имя клиента";

            // Иначе, если не заполнено поле "Отчество" возвращаем false
            if (textBox_Patronymic.Text == "")
                message = "Ошибка. Не указано Отчество клиента";

            if (message == null)
                return true;

            MessageBox.Show(message, "Добавить клиента", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        private void clientRadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown_index.Enabled = false;
        }

        private void clientRadioButton2_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown_index.Enabled = true;
        }

        private void clientRadioButton3_CheckedChanged(object sender, EventArgs e)
        {
            numericUpDown_index.Enabled = false;
        }
    }
}