using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public delegate int Metod(int a, int b);
        //список для хранения чисел
        private List<int> chuclo = new List<int>();


        private void Cpucok()
        {
            // Проверяем, есть ли элементы в списке
            if (chuclo.Count == 0)
            {
                Label1.Content = "В списке ничего нет ";
                return;
            }

            // Формируем строку для отображения
            string text1 = $"Чисел: {chuclo.Count}\n";
            text1 += "Список чисел: ";
            text1 += string.Join(", ", chuclo);

            // Обновляем содержимое Label
            Label1.Content = text1;
        }

        private void Button1_Click(object sender, RoutedEventArgs e)
        {
            string znat = textBox1.Text.Trim();

            // Проверяем, не пустая ли строка
            if (string.IsNullOrEmpty(znat))
            {
                MessageBox.Show("Ошибка ввидите число");
                return;
            }

            //преобразуем строку в число 
            if (int.TryParse(znat, out int number))
            {
                // Добавляем в список
                chuclo.Add(number);

                // Очищаем TextBox для ввода следующего числа
                textBox1.Clear();

                // Устанавливаем фокус обратно на TextBox для удобства
                //textBox1.Focus();

                // Обновляем отображение списка
                Cpucok();

                // Сортируем и отображаем списки
                List<int> sad = Sort(chuclo, Vozr);
                Vuvod(sad, "По возрастанию:");

                List<int> fgd = Sort(chuclo, Ybuv);
                Vuvod(fgd, "По убыванию:");
            }
            else
            {
                MessageBox.Show("Ошибка введите число");
            }
        }

        private List<int> Sort(List<int> list, Metod compare)
        {
            // Создаем копию списка
            List<int> sortedList = new List<int>(list);

            //Cортировки пузырьком 
            for (int i = 0; i < sortedList.Count - 1; i++)
            {
                for (int j = 0; j < sortedList.Count - i - 1; j++)
                {
                    // Если результат сравнения больше нуля, меняем местами
                    if (compare(sortedList[j], sortedList[j + 1]) > 0)
                    {
                        // Меняем местами элементы
                        int temp = sortedList[j];
                        sortedList[j] = sortedList[j + 1];
                        sortedList[j + 1] = temp;
                    }
                }
            }
            return sortedList;
        }
        //по Возрастанию
        private int Vozr(int a, int b)
        {
            return a - b;
        }

        // по Убыванию
        private int Ybuv(int a, int b)
        {
            return b - a;
        }

        private void Vuvod(List<int> sortedList, string title)
        {
            string displayText = $"{title}\n";
            displayText += string.Join(", ", sortedList);

            if (title.Contains("возрастанию"))
                Label2.Content = displayText;
            else if (title.Contains("убыванию"))
                Label3.Content = displayText;
        }
    }
}


