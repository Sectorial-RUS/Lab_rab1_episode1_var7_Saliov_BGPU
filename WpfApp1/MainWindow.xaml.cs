
using System;
using System.Windows;

namespace Wpf_1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        // Проверка введённых данных и создание объекта книги
        private bool TryGetBook(out Book book)
        {
            book = null!;

            string title = TitleTextBox.Text.Trim();
            string author = AuthorTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show(
                    "Введите название книги.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                TitleTextBox.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show(
                    "Введите автора книги.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                AuthorTextBox.Focus();
                return false;
            }

            if (!int.TryParse(YearTextBox.Text, out int year))
            {
                MessageBox.Show(
                    "Введите корректный год издания.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                YearTextBox.Focus();
                return false;
            }

            if (year < 1 || year > DateTime.Today.Year)
            {
                MessageBox.Show(
                    "Год издания должен быть от 1 до текущего года.",
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                YearTextBox.Focus();
                return false;
            }

            book = new Book(title, author, year);
            return true;
        }

        // Кнопка вычисления возраста книги
        private void CalculateAgeButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetBook(out Book book))
                return;

            int age = book.CalculateAge();

            ResultText.Text =
                "Название: " + book.Title + "\n" +
                "Автор: " + book.Author + "\n" +
                "Год издания: " + book.PublicationYear + "\n\n" +
                "Возраст книги: " + age + " лет.";
        }

        // Кнопка вычисления количества дней
        private void CalculateDaysButton_Click(object sender, RoutedEventArgs e)
        {
            if (!TryGetBook(out Book book))
                return;

            int days = book.CalculateDaysSincePublication();

            ResultText.Text =
                "Название: " + book.Title + "\n" +
                "Автор: " + book.Author + "\n" +
                "Год издания: " + book.PublicationYear + "\n\n" +
                "Количество прошедших дней: " + days + ".";
        }
    }
}
