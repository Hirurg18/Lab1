using LectureBase.Core;
using System;
using Xunit;

namespace LectureBase.Tests
{
    public class LecturerTests
    {
        // 1. Тест на обробку виняткової ситуації (невалідний email)
        [Fact]
        public void SetEmail_InvalidEmailFormat_ThrowsFormatException()
        {
            // Arrange (Підготовка)
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);

            // Act & Assert (Дія та Перевірка винятку)
            Assert.Throws<FormatException>(() => lecturer.SetEmail("not-an-email"));
        }

        // 2. Тест на успішне оновлення пошти (валідна гілка)
        [Fact]
        public void SetEmail_ValidEmail_UpdatesEmailSuccessfully()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            lecturer.SetEmail("new.email@test.com");

            Assert.Equal("new.email@test.com", lecturer.Email);
        }

        // 3. Тест на бізнес-логіку (перевірка різних гілок для кураторства)
        [Fact]
        public void CanSuperviseThesis_SeniorLecturerWith6Years_ReturnsTrue()
        {
            // Старший викладач з досвідом > 5 років має право керувати дипломом
            var lecturer = new Lecturer("Олена", "Коваленко", "ФПМ", "olena@test.com", AcademicDegree.SeniorLecturer, 6);

            bool result = lecturer.CanSuperviseThesis();

            Assert.True(result);
        }
    }
}