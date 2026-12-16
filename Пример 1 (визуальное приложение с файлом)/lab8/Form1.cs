using System;
using System.IO;
using System.Windows.Forms;
using System.Runtime.Serialization.Formatters.Binary;

namespace lab8
{
    public partial class Form1 : Form
    {
        bool addFirst = true, addLast = false, addCustom = false;
        string filename = "";
        Firm[] firms = new Firm[0];

        // Находит запись с заданным id
        int IdSearch(ulong id, Firm[] firms)
        {
            for (int i = 0; i < firms.Length; i++) if (firms[i].id == id) return i;
            return -1;
        }
        // Удаляет элемент с заданной позицией
        void Remove(ref Firm[] firms, int pos)
        {
            for (int i = pos; i < firms.Length - 1; i++) firms[i] = firms[i + 1];
            Array.Resize(ref firms, firms.Length - 1);
        }

        // Добавляет элемент на заданную позицию
        void Add(ref Firm[] firms, Firm newFirm, int pos)
        {
            Array.Resize(ref firms, firms.Length + 1);
            for (int i = firms.Length - 1 ; i >= pos; i--) firms[i] = firms[i - 1];
            firms[pos - 1] = newFirm;
        }

        // Считывает из файла все данные
        // Если файл пуст, то возвращает массив нулевой длины
        Firm[] ReadFile(ref string filename)
        {
            try
            {
                using (FileStream file = new FileStream(filename, FileMode.Open))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    return (Firm[])bf.Deserialize(file);
                }                    
            }
            catch (FileNotFoundException)
            {
                Form2 error = new Form2("Файл не существует!");
                error.ShowDialog();
                filename = "";
                return new Firm[0];
            }
            catch
            {
                return new Firm[0];
            }
        }

        // Записывает все данные в файл
        void WriteFile(string filename, Firm[] firms)
        {
            try
            {
                using (FileStream file = new FileStream(filename, FileMode.CreateNew))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(file, firms);
                }
            }
            catch (IOException)
            {
                using (FileStream file = new FileStream(filename, FileMode.Truncate))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(file, firms);
                }
            }
            
        }

        // Выводим содержимое файла
        void ShowInfo(string filename, Firm[] firms)
        {
            if (filename == "") info.Text = "ФАЙЛ НЕ ОТКРЫТ";
            else info.Text = "ОТКРЫТ ФАЙЛ: " + filename;
            info.AppendText("\n********************************************************************\n");
            if (firms.Length == 0)
            {
                info.AppendText("Нет записей!");
                return;
            }
            int i = 1;
            foreach (Firm firm in firms)
            {
                info.AppendText($"ЗАПИСЬ №{i++}\n");
                info.AppendText($"ID: {firm.id}\n");
                info.AppendText($"НАЗВАНИЕ ПОДРАЗДЕЛЕНИЯ: {firm.title}\n");
                info.AppendText($"ГОД: {firm.year}\n");
                info.AppendText($"МЕСЯЦ: {firm.MonthStr()}\n");
                info.AppendText($"ДОХОД: {firm.profit}\n");
                info.AppendText("-----------------------------------------------------------------------------------\n");
            }
        }

        // Находит среднее доход всех опделений за 5 лет
        // Возвращает массив строк формата: "название_отделения: средний доход"
        string[] AverageInfo(Firm[] firms)
        {
            int i = 0;
            string[] allTitles = Firm.GetAllTitles(firms);
            string[] result = new string[allTitles.Length];
            foreach (string s in allTitles)
            {
                int sum = 0;
                foreach (Firm f in firms) if (s == f.title) sum += f.profit;
                result[i++] = s + ": " + Math.Round((double)sum / 60, 2);
            }
            return result;
        }

        // Считает средний доход всей фирмы за 5 лет
        double TotalAverage(Firm[] firms)
        {
            int total = 0;
            foreach (Firm firm in firms) total += firm.profit;
            return (double)total / 60;
        }

        // Находит доход фирмы за пять лет по месяцам
        int[] FirmProfit(Firm[] firms, string firmTitle)
        {
            int[] result = new int[60];
            foreach (Firm f in firms) if (f.title == firmTitle) result[(f.year - 2014) * f.month - 1] = f.profit;
            return result;
        }

        // Находит наиболее длинный период, когда средний доход отделения был ниже среднего дохода всей фирмы
        // Возвращает массив строк формата: "название_отделения: период(средний доход) *если есть*"
        string[] WortsPeriodsInfo(Firm[] firms, out double av)
        {
            int i = 0;
            string[] allTitles = Firm.GetAllTitles(firms);
            string[] result = new string[allTitles.Length];
            av = TotalAverage(firms);
            foreach (string s in allTitles)
            {
                int[] profit = FirmProfit(firms, s);
                int start, finish;
                double min = -1;
                int[] period = { -1, -1 };
                for (start = 0; start < 60; start++)
                {
                    int sum = 0;
                    double tmp = -1;
                    for (finish = start; finish < 60; finish++)
                    {
                        sum += profit[finish];
                        tmp = (double)sum / (finish - start + 1);
                        if (period[1] - period[0] <= finish - start || min == -1)
                        {
                            if (tmp < av)
                            {
                                period[0] = start;
                                period[1] = finish;
                                min = tmp;
                            }
                        }
                    }
                    if (59 - start < period[1] - period[0] + 1) break;
                }
                if (min == -1) result[i++] = s + ": средний доход отделения всегда больше среднего дохода всей фирмы";
                else result[i++] = s + $": {(period[0] % 12) + 1}.{period[0] / 12 + 2015} - {(period[1] % 12) + 1}.{period[1] / 12 + 2015} (средний доход: {Math.Round(min, 2)})";
            }
            return result;
        }

        // Добавляет запись в массив записей
        // Если открыт файл, то добавляет и в файл
        private void Add_Click(object sender, EventArgs e)
        {
            if (newProfit.TextLength == 0 || newName.TextLength == 0)
            {
                Form2 error = new Form2("Заполните все необходимые поля!");
                error.ShowDialog();
                return;
            }
            Firm tmp = new Firm(newName.Text, (int)newYear.Value, (int)newMonth.Value, int.Parse(newProfit.Text));
            if (tmp.FindIn(firms) != -1)
            {
                Form2 error = new Form2("Данная запись уже существует!");
                error.ShowDialog();
            }
            else
            {
                if (addFirst)
                {
                    Add(ref firms, tmp, 1);
                    ShowInfo(filename, firms);
                }
                if (addLast)
                {
                    Add(ref firms, tmp, firms.Length + 1);
                    ShowInfo(filename, firms);
                }
                if (addCustom)
                {
                    if ((int)customNumber.Value > firms.Length)
                    {
                        Form2 error = new Form2("Невозможно добавить запись с данным номером!");
                        error.ShowDialog();
                        return;
                    }
                    Add(ref firms, tmp, (int)customNumber.Value);
                    ShowInfo(filename, firms);
                }
                if (filename != "") WriteFile(filename, firms);
            }
            
        }

        // Изменяет запись в массиве записей
        // Если открыт файл, то сохраняет изменения в нём
        private void Change_Click(object sender, EventArgs e)
        {
            if (firms.Length == 0)
            {
                Form2 error = new Form2("Ни одна запись не создана!");
                error.ShowDialog();
                return;
            }
            if (changeTitle.TextLength == 0 || changeProfit.TextLength == 0)
            {
                Form2 error = new Form2("Заполните все необходимые поля!");
                error.ShowDialog();
                return;
            }
            Firm tmp = new Firm(changeTitle.Text, (int)changeYear.Value, (int)changeMonth.Value, int.Parse(changeProfit.Text));
            int check = tmp.FindIn(firms);
            if (changeByNum.Checked)
            {
                if ((int)changeNumber.Value > firms.Length)
                {
                    Form2 error = new Form2("Записи с данным номером не существует!");
                    error.ShowDialog();
                    return;
                }
                if (check != -1 && check != (int)changeNumber.Value - 1)
                {
                    Form2 error = new Form2("Данная запись уже существует!");
                    error.ShowDialog();
                    return;
                }         
                firms[(int)changeNumber.Value - 1].Change(tmp.title, tmp.year, tmp.month, tmp.profit);
            }
            if (changeById.Checked)
            {                
                int index = IdSearch(ulong.Parse(changeId.Text), firms);
                if (index == -1)
                {
                    Form2 error = new Form2("Записи с данным ID не существует!");
                    error.ShowDialog();
                    return;
                }
                if (check != -1 && firms[check].id != ulong.Parse(changeId.Text))
                {
                    Form2 error = new Form2("Данная запись уже существует!");
                    error.ShowDialog();
                    return;
                }
                firms[index].Change(tmp.title, tmp.year, tmp.month, tmp.profit);
            }
            if (filename != "") WriteFile(filename, firms);
            ShowInfo(filename, firms);
        }

        // Удаляет запись из массива записей
        // Если файл открыт и удалена уже больше половины записей, то записи удаляются из него 
        private void RemoveInfo_Click(object sender, EventArgs e)
        {
            if (firms.Length == 0)
            {
                Form2 error = new Form2("Ни одна запись не создана!");
                error.ShowDialog();
                return;
            }
            if (removeByNum.Checked)
            {
                if ((int)removeNumber.Value > firms.Length)
                {
                    Form2 error = new Form2("Записи с данным номером не существует!");
                    error.ShowDialog();
                    return;
                }
                Remove(ref firms, (int)removeNumber.Value - 1);             
            }
            if (removeById.Checked)
            {
                int index = IdSearch(ulong.Parse(removeId.Text), firms);
                if (index == -1)
                {
                    Form2 error = new Form2("Записи с данным ID не существует!");
                    error.ShowDialog();
                    return;
                }
                Remove(ref firms, index);
            }
            if (filename != "" && firms.Length <= ReadFile(ref filename).Length / 2) WriteFile(filename, firms);
            ShowInfo(filename, firms);
        }

        // Обработка события нахождения среднего дохода подразделений
        private void Average_Click(object sender, EventArgs e)
        {
            if (firms.Length == 0)
            {
                Form2 error = new Form2("Ни одна запись не создана!");
                error.ShowDialog();
                return;
            }
            Form3 f3 = new Form3("Средний доход подразделений", AverageInfo(firms));
            f3.ShowDialog();
        }

        // Обработка события нахождения "худших" периодов
        private void WorstPeriod_Click(object sender, EventArgs e)
        {
            if (firms.Length == 0)
            {
                Form2 error = new Form2("Ни одна запись не создана!");
                error.ShowDialog();
                return;
            }
            double totalAvg;
            string[] worstPeriods = WortsPeriodsInfo(firms, out totalAvg);
            Form3 f3 = new Form3("\"Худшие\" периоды подразделений", worstPeriods, totalAvg);
            f3.ShowDialog();


        }
        // Обработка ввода значения дохода при добавлении записи
        private void NewProfit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar.Equals((char)8)) return;
            e.Handled = true;
        }

        // Обработка ввода значения дохода при изменении записи
        private void ChangeProfit_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar.Equals((char)8)) return;
            e.Handled = true;
        }

        private void ChangeId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar.Equals((char)8)) return;
            e.Handled = true;
        }

        private void RemoveId_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar >= '0' && e.KeyChar <= '9' || e.KeyChar.Equals((char)8)) return;
            e.Handled = true;
        }

        // Обработка открытия файла
        private void OpenFile_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.Cancel) return;
            filename = openFileDialog1.FileName;
            firms = ReadFile(ref filename);
            ShowInfo(filename, firms);
        }

        // Обработка сохранения в файл
        private void SaveFile_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.Cancel) return;
            filename = saveFileDialog1.FileName;
            WriteFile(filename, firms);
            ShowInfo(filename, firms);
        }

        // Изменения радио-кнопок
        // --------------------------------------------------------------
        private void First_CheckedChanged(object sender, EventArgs e)
        {
            addFirst = true;
            addLast = addCustom = customNumber.Enabled = false;
        }

        private void Last_CheckedChanged(object sender, EventArgs e)
        {
            addLast = true;
            addFirst = addCustom = customNumber.Enabled = false;
        }

        private void ChangeByNum_CheckedChanged(object sender, EventArgs e)
        {
            changeId.Enabled = false;
            changeNumber.Enabled = true;
        }

        private void ChangeById_CheckedChanged(object sender, EventArgs e)
        {
            changeNumber.Enabled = false;
            changeId.Enabled = true;
        }

        private void RemoveById_CheckedChanged(object sender, EventArgs e)
        {
            removeNumber.Enabled = false;
            removeId.Enabled = true;
        }

        private void RemoveByNum_CheckedChanged(object sender, EventArgs e)
        {
            removeNumber.Enabled = true;
            removeId.Enabled = false;
        }

        private void Custom_CheckedChanged(object sender, EventArgs e)
        {
            addCustom = customNumber.Enabled = true;
            addFirst = addLast = false;
        }
        // --------------------------------------------------------------

        // Конструктор
        public Form1()
        {
            InitializeComponent();
            ShowInfo(filename, firms);
        }

    }
    [Serializable]
    class Firm
    {
        public string title;
        public int year, month, profit;
        public ulong id;

        // Конструктор
        public Firm(string t, int y, int m, int p)
        {
            title = t;
            year = y;
            month = m;
            profit = p;
            id = ID();
        }

        // Возвращает название месяца по его порядковому номеру
        public string MonthStr()
        {
            string[] months = { "Январь", "Февраль", "Март", "Апрель", "Май", "Июнь", "Июль", "Август", "Сентябрь", "Октябрь", "Ноябрь", "Декабрь" };
            return months[month - 1];
        }

        // Ищет запись в массиве записей
        public int FindIn(Firm[] firms)
        {
            for (int i = 0; i < firms.Length; i++) if (firms[i].title == this.title && firms[i].year == this.year && firms[i].month == this.month) return i;
            return -1;
        }

        // Меняет значения полей названия, года, месяца и дохода
        public void Change(string t, int y, int m, int p)
        {
            title = t;
            year = y;
            month = m;
            profit = p;
        }

        // Возвращает все существующие названия подразделений фирмы
        static public string[] GetAllTitles(Firm[] firms)
        {
            string[] result = new string[0];
            bool[] check = new bool[firms.Length];
            for (int i = 0; i < firms.Length; i++)
            {
                if (check[i]) continue;
                for (int j = 0; j < firms.Length; j++)
                {
                    if (firms[i].title == firms[j].title) check[j] = true;
                }
                Array.Resize(ref result, result.Length + 1);
                result[result.Length - 1] = firms[i].title;
            }
            return result;
        }

        // Возвращает ключ записи
        private ulong ID()
        {
            DateTime m = DateTime.UtcNow.AddYears(-2019);
            return (ulong)m.Ticks/100000;
        }
    }
}
