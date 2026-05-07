using LectureBase.Core;
using System;
using System.Linq;
using Xunit;

namespace LectureBase.Tests
{
    public class LectureTests
    {
        // 4. Тест на математичну логіку (розрахунок часу на читання)
        [Fact]
        public void EstimateReadingTimeMinutes_201Words_Returns2Minutes()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            // Генеруємо текст із 201 слова (200 слів - 1 хвилина, 201 - вже 2 хвилини)
            string content = string.Join(" ", Enumerable.Repeat("слово", 201));
            var lecture = new Lecture("Вступ", content, lecturer);

            int time = lecture.EstimateReadingTimeMinutes();

            Assert.Equal(2, time);
        }

        // 5. Тест на виняткову ситуацію при додаванні порожнього тексту
        [Fact]
        public void AppendContent_EmptyString_ThrowsArgumentException()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            var lecture = new Lecture("Вступ", "Базовий текст.", lecturer);

            Assert.Throws<ArgumentException>(() => lecture.AppendContent("   "));
        }

        // 6. Тест на гілку коду, де текст довший за ліміт (має обрізатися)
        [Fact]
        public void GetSummary_TextLongerThanMaxLength_ReturnsTruncatedStringWithEllipsis()
        {
            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "valid@test.com", AcademicDegree.Assistant, 2);
            var lecture = new Lecture("Вступ", "Це дуже довгий текст лекції для тестування.", lecturer);

            // Просимо обрізати до 10 символів
            string summary = lecture.GetSummary(10);

            Assert.Equal("Це дуже до...", summary);
        }
    }
}