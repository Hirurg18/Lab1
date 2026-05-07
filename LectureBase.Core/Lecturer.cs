using System;
using System.Text.RegularExpressions;

namespace LectureBase.Core
{
    // Перелічення для наукового ступеня
    public enum AcademicDegree
    {
        None,
        Assistant,
        SeniorLecturer,
        Docent,
        Professor
    }

    public class Lecturer
    {
        // Властивості (геттери та сеттери)
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Department { get; set; }
        public string Email { get; private set; }
        public AcademicDegree Degree { get; set; }
        public int ExperienceYears { get; set; }

        public Lecturer(string firstName, string lastName, string department, string email, AcademicDegree degree, int experienceYears)
        {
            Id = Guid.NewGuid(); // Автоматично генеруємо унікальний ID при створенні об'єкта

            // Перевірка на null
            FirstName = firstName ?? throw new ArgumentNullException(nameof(firstName));
            LastName = lastName ?? throw new ArgumentNullException(nameof(lastName));
            Department = department ?? throw new ArgumentNullException(nameof(department));

            SetEmail(email);
            Degree = degree;

            // Валідація досвіду
            if (experienceYears < 0)
            {
                throw new ArgumentException("Досвід роботи не може бути від'ємним.", nameof(experienceYears));
            }
            ExperienceYears = experienceYears;
        }

        // --- БІЗНЕС-ЛОГІКА (Методи для яких будуть писатися юніт-тести) ---

        // 1. Метод з валідацією вхідних даних (тестуватиметься гілка успіху та гілки помилок)
        public void SetEmail(string newEmail)
        {
            if (string.IsNullOrWhiteSpace(newEmail))
            {
                throw new ArgumentException("Електронна пошта не може бути порожньою.", nameof(newEmail));
            }

            // Проста перевірка формату пошти за допомогою регулярного виразу
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(newEmail, emailPattern))
            {
                throw new FormatException("Некоректний формат електронної пошти.");
            }

            Email = newEmail;
        }

        // 2. Аналітичний метод (чи може викладач бути куратором дипломних робіт)
        public bool CanSuperviseThesis()
        {
            // За правилами, керувати дипломами можуть доценти/професори, 
            // або старші викладачі з досвідом більше 5 років
            if (Degree == AcademicDegree.Professor || Degree == AcademicDegree.Docent)
            {
                return true;
            }

            if (Degree == AcademicDegree.SeniorLecturer && ExperienceYears >= 5)
            {
                return true;
            }

            return false;
        }

        // 3. Форматування даних (безпечно, без виводу в консоль)
        public string GetFullName()
        {
            return FirstName + " " + LastName;
        }

        // --- ОБОВ'ЯЗКОВІ МЕТОДИ ЗГІДНО З ЗАВДАННЯМ ---

        // Перевизначення Equals (порівнюємо викладачів саме за їхнім унікальним ідентифікатором)
        public override bool Equals(object obj)
        {
            // Перевірка на null та точний збіг типів
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            Lecturer other = (Lecturer)obj;
            return Id == other.Id;
        }

        // Перевизначення GetHashCode (обов'язково в парі з Equals)
        public override int GetHashCode()
        {
            return Id.GetHashCode();
        }
    }
}