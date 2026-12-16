using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace BiLab_8
{
    // Форма "Добавить нового клиента"
    public partial class AddCreditDialog : Form
    {
        // Конструктор класса без параметров
        public AddCreditDialog()
        {
            InitializeComponent();
        }

        private void comboBox_creditType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            string comboBoxText = comboBox.Text;
            if (comboBoxText != "")
            {
                button_AddCredit.Enabled = true;
                switch (comboBoxText)
                {
                    case "Микрозайм":
                        numeric_countMonth.Value = 1;
                        break;
                    case "Потребительский":
                        numeric_countMonth.Value = 12;
                        break;
                    case "Ипотека":
                        numeric_countMonth.Value = 120;
                        break;
                }
            }
        }

        // Функция, проверяющая заполненность всех полей о кредите
        private bool CheckCredit()
        {
            string message = null;
            // Иначе, если не заполнено поле "Тип кредита" возвращаем false
            if (comboBox_creditType.Text == "")
                message = "Ошибка. Не указан тип кредита";
            
            // Иначе, если не заполнено поле "Сумма кредита" возвращаем false
            if (numeric_CreditSum.Value <= 0)
                message = "Ошибка. Не указана сумма кредита";

            // Иначе, если не заполнено поле "Дата выдачи" возвращаем false
            if (dateTimePickerFrom.Value == null)
                message = "Ошибка. Не указана дата выдачи кредита";

            // Иначе, если не заполнено поле "Срок кредита" возвращаем false
            if (numeric_countMonth.Value <= 0)
                message = "Ошибка. Не указан срок кредита";

            if (message == null)
                return true;

            MessageBox.Show(message, "Добавить Кредит", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        // Функция, описывающая событие "Сохранить"
        private void button_AddCredit_Click(object sender, EventArgs e)
        {
            // Если введены все поля о кредите
            if (CheckCredit())
            {
                // Создаем переменную-ссылку на основую форму (MainMenu)
                MainMenu menu = this.Owner as MainMenu;

                DataGridView creditGridView = menu.creditGridView;
                List<Creditor> creditors = menu.getCreditors();
                // Key
                String clientKey = menu.textBox_key.Text;

                //  Поиск клиента по ключу
                foreach (Creditor creditor in creditors)
                {
                    Client client = creditor.getClient();
                    if (client.getKey().Equals(clientKey))
                    {
                        // Создаем переменную класса Credit с данными из textBox'ах об кредите
                        Credit newCredit = new Credit(comboBox_creditType.Text,
                            numeric_CreditSum.Value, dateTimePickerFrom.Value, numeric_countMonth.Value);

                        // Добавляем в список кредитов новый кредит
                        List<Credit> credits = creditor.getCredits();
                        credits.Add(newCredit);

                        // Обновление списка кредитов
                        string[] creditItems = new string[] { comboBox_creditType.Text,
                            numeric_CreditSum.Value.ToString(), dateTimePickerFrom.Value.ToString(),
                            numeric_countMonth.Value.ToString() };
                        creditGridView.Rows.Add(creditItems);
                    }
                }

                // Обновление списка клиентов
                menu.clientGridViewUpdate();

                // Закрываем форму
                this.Hide();
            }
        }

        // Функция, описывающая событие "Отмена"
        private void button_Exit_Click(object sender, EventArgs e)
        {
            // Закрываем форму
            this.Hide();
        }
    }
}