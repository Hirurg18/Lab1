using System;
using System.Collections.Generic;
using System.Linq;

namespace LectureBase.Core
{
    public class Course
    {
        // Властивості (геттери та сеттери)
        public Guid Id { get; private set; }
        public string Title { get; set; }
        public string Description { get; set; }

        // Зберігаємо справжній список приватно, а назовні віддаємо IReadOnlyList.
        // Це гарантує, що лекції можна додавати/видаляти ТІЛЬКИ через наші методи бізнес-логіки.
        private readonly List<Lecture> _lectures;
        public IReadOnlyList<Lecture> Lectures => _lectures.AsReadOnly();

        public Course(string title, string description)
        {
            Id = Guid.NewGuid();
            Title = title ?? throw new ArgumentNullException(nameof(title), "Назва курсу не може бути порожньою.");
            Description = description ?? throw new ArgumentNullException(nameof(description), "Опис курсу не може бути порожнім.");

            _lectures = new List<Lecture>();
        }

        // --- БІЗНЕС-ЛОГІКА (Методи для яких будуть писатися юніт-тести) ---

        // 1. Безпечне додавання лекції з перевіркою на дублікати
        // У тестах можна перевірити як успішне додавання, так і викидання InvalidOperationException
        public void AddLecture(Lecture lecture)
        {
            if (lecture == null)
            {
                throw new ArgumentNullException(nameof(lecture), "Неможливо додати порожню лекцію.");
            }

            // Перевіряємо за допомогою Equals, який ми перевизначили в класі Lecture
            if (_lectures.Contains(lecture))
            {
                throw new InvalidOperationException("Ця лекція вже існує у даному курсі.");
            }

            _lectures.Add(lecture);
        }

        // 2. Видалення лекції за її ідентифікатором
        // Тестуватимемо успішне видалення та KeyNotFoundException, якщо лекції не існує
        public void RemoveLecture(Guid lectureId)
        {
            var lectureToRemove = _lectures.FirstOrDefault(l => l.Id == lectureId);

            if (lectureToRemove == null)
            {
                throw new KeyNotFoundException("Лекцію з таким ідентифікатором не знайдено в курсі.");
            }

            _lectures.Remove(lectureToRemove);
        }

        // 3. Підрахунок загального часу на вивчення курсу (у хвилинах)
        // Використовуємо LINQ для агрегації результатів методу з класу Lecture
        public int GetTotalReadingTimeMinutes()
        {
            if (!_lectures.Any())
            {
                return 0;
            }

            return _lectures.Sum(l => l.EstimateReadingTimeMinutes());
        }

        // 4. Пошук лекцій за ключовим словом у назві або контенті
        // У тестах можна перевірити регістронезалежний пошук та пошук за відсутності збігів
        public List<Lecture> FindLecturesByKeyword(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                throw new ArgumentException("Ключове слово для пошуку не може бути порожнім.", nameof(keyword));
            }

            // StringComparison.OrdinalIgnoreCase дозволяє шукати без урахування регістру (велика/мала літера)
            return _lectures.Where(l =>
                l.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                l.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }

        // --- ОБОВ'ЯЗКОВІ МЕТОДИ ЗГІДНО З ЗАВДАННЯМ ---

        // Перевизначення Equals (порівнюємо курси за їхнім унікальним ідентифікатором)
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Course other = (Course)obj;
            return Id == other.Id;
        }

        // Перевизначення GetHashCode (обов'язково в парі з Equals)
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}