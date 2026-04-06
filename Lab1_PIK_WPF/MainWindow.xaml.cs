using System;
using System.IO;
using System.Windows;

namespace Lab1_WPF_RIK // Переконайтеся, що ця назва збігається з вашим проєктом
{
    public partial class MainWindow : Window
    {
        // Список питань
        string[] questions = {
            "1. Ваше ім'я.",
            "2. Ваш вік.",
            "3. Ваша стать.",
            "4. Яка ваша улюблена планета Сонячної системи?",
            "5. Чи вірите ви в існування позаземного життя? (Так/Ні)",
            "6. Куди б ви хотіли полетіти: на Місяць чи на Марс?",
            "7. Ваш улюблений фільм або книга про космос?",
            "8. Чи погодилися б ви на політ в один кінець заради колонізації Марса? (Так/Ні)",
            "9. Якби ви відкрили нову планету, як би ви її назвали?",
            "10. Через скільки років, на вашу думку, люди висадяться на Марс?",
            "11. Яка космічна компанія вам цікавіша: NASA чи SpaceX?",
            "12. Яке космічне явище вас найбільше захоплює (чорні діри, туманності тощо)?",
            "13. Чи варто людству витрачати великі кошти на дослідження космосу? (Так/Ні)"
        };

        int currentQuestionIndex = 0;
        string userName = "Невідомий";

        public MainWindow()
        {
            InitializeComponent();

            // Встановлюємо перше питання
            questionBlock.Text = questions[0];

            // Ставимо курсор у поле вводу одразу при запуску
            answerBox.Focus();
        }

        private void SaveAnswerToFile(string question, string answer)
        {
            string filePath = "results.txt"; // Файл створиться у папці з програмою
            string dataToSave = $"{DateTime.Now} | {userName}: {question} - {answer}\n";
            File.AppendAllText(filePath, dataToSave);
        }

        // Цей метод викликається при натисканні на кнопку або клавішу Enter
        private void nextButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentQuestionIndex < questions.Length)
            {
                // Запам'ятовуємо ім'я (перевіряємо, чи це перше питання)
                if (currentQuestionIndex == 0)
                {
                    if (string.IsNullOrWhiteSpace(answerBox.Text))
                    {
                        MessageBox.Show("Будь ласка, введіть своє ім'я!");
                        answerBox.Focus();
                        return; // Зупиняємо виконання
                    }
                    userName = answerBox.Text;
                }

                // Зберігаємо відповідь
                SaveAnswerToFile(questions[currentQuestionIndex], answerBox.Text);

                // Перехід до наступного питання
                currentQuestionIndex++;

                // Очищаємо поле і повертаємо туди курсор
                answerBox.Text = "";
                answerBox.Focus();

                // Якщо питання ще є, показуємо наступне
                if (currentQuestionIndex < questions.Length)
                {
                    questionBlock.Text = questions[currentQuestionIndex];
                }
                else
                {
                    // Фініш
                    questionBlock.Text = $"Дякуємо, {userName}! Опитування завершено.";
                    nextButton.Content = "Пройти ще раз";

                    // У WPF вимикаємо елементи так (через IsEnabled)
                    answerBox.IsEnabled = false;
                    nextButton.IsDefault = false; // Вимикаємо авто-натискання через Enter

                    MessageBox.Show("Ваші відповіді успішно збережено!");
                }
            }
            else
            {
                // Скидання програми для нового проходження
                currentQuestionIndex = 0;
                userName = "Невідомий";
                questionBlock.Text = questions[0];
                nextButton.Content = "Далі";

                // Вмикаємо елементи назад
                answerBox.IsEnabled = true;
                answerBox.Text = "";
                answerBox.Focus();
                nextButton.IsDefault = true;
            }
        }
    }
}