using System;
using System.Collections.Generic;

namespace BiLab_8
{
    // Структура "Полное имя(ФИО)"
    [Serializable]
    public struct Client
    {
        private string key;
        public string Key
        {
            set { key = value; }
            get { return key; }
        }
        public string getKey()
        {
            return key;
        }

        // Свойство структуры: Имя
        private string firstName;
        public string FirstName
        {
            set { firstName = value; }
            get { return firstName; }
        }
        public string getFirstName()
        {
            return firstName;
        }
        public void setFirstName(string firstName)
        {
            this.firstName = firstName;
        }

        // Свойство структуры: Фамилия
        private string lastName;
        public string LastName
        {
            set { lastName = value; }
            get { return lastName; }
        }
        public string getLastName()
        {
            return lastName;
        }
        public void setLastName(string lastName)
        {
            this.lastName = lastName;
        }

        // Свойство структуры: Отчество
        private string middleName;
        public string MiddleName
        {
            set { middleName = value; }
            get { return middleName; }
        }
        public string getMiddleName()
        {
            return middleName;
        }
        public void setMiddleName(string middleName)
        {
            this.middleName = middleName;
        }

        // Конструктор стурктуры с параметрами
        public Client(string _firstName, string _lastName, string _middleName)
        {
            this.key = DateTime.Now.Ticks.ToString();
            this.firstName = _firstName;
            this.lastName = _lastName;
            this.middleName = _middleName;
        }

        // Информация о клиенте
        public string getClientKey()
        {
            return key;
        }
    }

    // Класс "Кредит"
    [Serializable]
    public class Credit
    {
        // Свойство класса: Тип кредита
        private string creditType;
        public string getCreditType()
        {
            return creditType;
        }

        // Свойство класса: Сумма кредита
        private decimal creditSum;
        public decimal getCreditSum()
        {
            return creditSum;
        }

        // Свойства класса: Дата займа
        private DateTime fromData;
        public DateTime getFromData()
        {
            return fromData;
        }

        // Свойства класса: Дата погашения
        private decimal countMonth;
        public decimal getCountMonth()
        {
            return countMonth;
        }

        // Констуктор класса с параметрами
        public Credit(string _creditType, decimal _creditSum, DateTime _fromData, decimal _countMonth)
        {
            this.creditType = _creditType;
            this.creditSum = _creditSum;
            this.fromData = _fromData;
            this.countMonth = _countMonth;
        }
    }

    // Класс "Кредитор"
    [Serializable]
    public class Creditor
    {
        // Свойство класса: Полное имя (ФИО)
        private Client client;
        public Client clients { get { return client; } set { client = value; } }

        public Client getClient()
        {
            return client;
        }
        public void setClient(Client client)
        {
            this.client = client;
        }

        // Свйоство класса: Список кредитов
        private List<Credit> credits;
        public List<Credit> Credits { get { return credits; } set { credits = value; } }

        public List<Credit> getCredits()
        {
            return credits;
        }
        public void setCredits(List<Credit> credits)
        {
            this.credits = credits;
        }

        // Конструктор класса
        public Creditor(Client _client)
        {
            this.client = _client;
            this.credits = new List<Credit>();
        }

        // Информация о клиенте
        public string getClientInfo()
        {
            // Создаем текстовую переменную "Фаимилия И.О."
            return client.getLastName() + " " + client.getFirstName() + " " + client.getMiddleName();
        }

        // Количество кредитов
        public int getClientCreditCount()
        {
            return credits.Count;
        }
    }
}
