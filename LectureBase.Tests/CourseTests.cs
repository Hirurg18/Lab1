using LectureBase.Core;
using System;
using Xunit;

namespace LectureBase.Tests
{
    public class CourseTests
    {
        // 7. Тест на унікальність даних (спроба додати дублікат викликає виняток)
        [Fact]
        public void AddLecture_DuplicateLecture_ThrowsInvalidOperationException()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            var lecture = new Lecture("Тема 1", "Текст", lecturer);
            var course = new Course("Основи C#", "Опис курсу");

            course.AddLecture(lecture); // Додаємо перший раз (успішно)

            // Спроба додати ту саму лекцію вдруге
            Assert.Throws<InvalidOperationException>(() => course.AddLecture(lecture));
        }

        // 8. Тест на пошук без урахування регістру
        [Fact]
        public void FindLecturesByKeyword_CaseInsensitiveMatch_ReturnsCorrectLectures()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            var lecture1 = new Lecture("Основи ПРОГРАМУВАННЯ", "Текст 1", lecturer);
            var lecture2 = new Lecture("Бази даних", "Текст про програмування", lecturer);

            var course = new Course("Курс", "Опис");
            course.AddLecture(lecture1);
            course.AddLecture(lecture2);

            // Шукаємо за словом у нижньому регістрі
            var results = course.FindLecturesByKeyword("програмування");

            Assert.Equal(2, results.Count); // Має знайти обидві лекції
        }

        // 9. Тест на агрегацію (розрахунок загального часу курсу)
        [Fact]
        public void GetTotalReadingTimeMinutes_MultipleLectures_ReturnsSumOfTimes()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            // 201 слово = 2 хвилини
            var lecture1 = new Lecture("Тема 1", string.Join(" ", Enumerable.Repeat("текст", 201)), lecturer);
            // 401 слово = 3 хвилини
            var lecture2 = new Lecture("Тема 2", string.Join(" ", Enumerable.Repeat("текст", 401)), lecturer);

            var course = new Course("Курс", "Опис");
            course.AddLecture(lecture1);
            course.AddLecture(lecture2);

            int totalMinutes = course.GetTotalReadingTimeMinutes();

            Assert.Equal(5, totalMinutes); // 2 + 3 = 5
        }
    }
}