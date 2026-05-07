using System;

namespace LectureBase.Core
{
    public class Lecture
    {
        // Властивості (геттери та сеттери)
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Content { get; private set; }
        public Lecturer Author { get; set; } // Зв'язок з класом викладача
        public DateTime CreationDate { get; set; }

        public Lecture(string title, string content, Lecturer author)
        {
            Id = Guid.NewGuid();
            CreationDate = DateTime.Now; // Фіксуємо час створення об'єкта

            Title = title ?? throw new ArgumentNullException(nameof(title), "Назва лекції не може бути порожньою.");
            Content = content ?? throw new ArgumentNullException(nameof(content), "Контент лекції не може бути порожнім.");
            Author = author ?? throw new ArgumentNullException(nameof(author), "Лекція повинна мати автора.");
        }

        // --- БІЗНЕС-ЛОГІКА (Методи для яких будуть писатися юніт-тести) ---

        // 1. Оцінка часу на читання лекції (у хвилинах)
        // Ідеально для тестування: можна передати текст на 400 слів і очікувати, що метод поверне 2.
        public int EstimateReadingTimeMinutes()
        {
            if (string.IsNullOrWhiteSpace(Content))
            {
                return 0;
            }

            // Рахуємо кількість слів, розділяючи за пробілами та знаками пунктуації
            char[] delimiters = new char[] { ' ', '\r', '\n', '\t', '.', ',', ';', '!', '?', '-' };
            int wordCount = Content.Split(delimiters, StringSplitOptions.RemoveEmptyEntries).Length;

            // Середня швидкість читання студента ~200 слів за хвилину
            int wordsPerMinute = 200;
            return (int)Math.Ceiling((double)wordCount / wordsPerMinute);
        }

        // 2. Метод для безпечного додавання нового контенту до лекції
        // Тестуватиметься генерація винятку при порожньому рядку та правильне злиття рядків
        public void AppendContent(string additionalText)
        {
            if (string.IsNullOrWhiteSpace(additionalText))
            {
                throw new ArgumentException("Доданий текст не може бути порожнім.", nameof(additionalText));
            }

            Content += "\n\n" + additionalText;
        }

        // 3. Метод для створення короткого опису (анонсу) лекції для списку
        // Тестуватимуться межові значення (maxLength <= 0, текст менший за maxLength тощо)
        public string GetSummary(int maxLength = 100)
        {
            if (maxLength <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxLength), "Довжина анонсу має бути більшою за 0.");
            }

            if (string.IsNullOrWhiteSpace(Content))
            {
                return string.Empty;
            }

            if (Content.Length <= maxLength)
            {
                return Content;
            }

            // Обрізаємо рядок і додаємо три крапки
            return Content.Substring(0, maxLength) + "...";
        }

        // --- ОБОВ'ЯЗКОВІ МЕТОДИ ЗГІДНО З ЗАВДАННЯМ ---

        // Перевизначення Equals (порівнюємо лекції за їхнім унікальним ідентифікатором)
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Lecture other = (Lecture)obj;
            return Id == other.Id;
        }

        // Перевизначення GetHashCode (обов'язково в парі з Equals)
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}