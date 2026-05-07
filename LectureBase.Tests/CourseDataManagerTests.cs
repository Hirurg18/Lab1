using LectureBase.Core;
using Moq;
using System.Collections.Generic;
using System.Text.Json;
using Xunit;

namespace LectureBase.Tests
{
    public class CourseDataManagerTests
    {
        [Fact]
        public void ExportLectures_SortsByTitle_AndCallsFileService()
        {
            // 1. Arrange (Підготовка)
            // Створюємо Мок (підробку) файлового сервісу
            var mockFileService = new Mock<IFileService>();

            // Змінна, куди ми "перехопимо" JSON замість запису у файл
            string capturedJson = null;
            string testPath = "dummy.json";

            // Налаштовуємо мок: коли викликають WriteText, збережи контент у capturedJson
            mockFileService
                .Setup(fs => fs.WriteText(testPath, It.IsAny<string>()))
                .Callback<string, string>((path, content) => capturedJson = content);

            // Створюємо менеджер, передаючи йому наш мок
            var manager = new CourseDataManager(mockFileService.Object);

            var lecturer = new Lecturer("Іван", "Петренко", "ФПМ", "test@test.com", AcademicDegree.Assistant, 2);
            var course = new Course("Тест", "Опис");

            // Додаємо лекції НЕ за алфавітом, щоб перевірити сортування
            course.AddLecture(new Lecture("Яблуко", "Текст про яблука", lecturer));
            course.AddLecture(new Lecture("Абрикос", "Текст про абрикоси", lecturer));

            // 2. Act (Дія)
            manager.ExportLecturesSortedByTitle(course, testPath);

            // 3. Assert (Перевірки)
            // Перевіряємо, чи викликався метод WriteText рівно 1 раз
            mockFileService.Verify(fs => fs.WriteText(testPath, It.IsAny<string>()), Times.Once);

            // Десеріалізуємо перехоплений JSON і перевіряємо, чи відпрацювало сортування
            var deserialized = JsonSerializer.Deserialize<List<Lecture>>(capturedJson);
            Assert.Equal("Абрикос", deserialized[0].Title); // "Абрикос" має бути першим
            Assert.Equal("Яблуко", deserialized[1].Title);
        }

        [Fact]
        public void ImportLectures_ValidJson_ReturnsLectureList()
        {
            // 1. Arrange
            var mockFileService = new Mock<IFileService>();
            string testPath = "dummy.json";

            // Імітуємо зчитування з файлу, ДОДАВШИ об'єкт Author, 
            // щоб задовольнити сувору перевірку в конструкторі Lecture
            string fakeJsonContent = @"[{
        ""Title"": ""Тестова лекція"",
        ""Content"": ""Текст"",
        ""Author"": {
            ""FirstName"": ""Іван"",
            ""LastName"": ""Петренко"",
            ""Department"": ""ФПМ"",
            ""Email"": ""test@test.com"",
            ""Degree"": 1,
            ""ExperienceYears"": 2
        }
    }]";
            mockFileService.Setup(fs => fs.ReadText(testPath)).Returns(fakeJsonContent);

            var manager = new CourseDataManager(mockFileService.Object);

            // 2. Act
            var result = manager.ImportLectures(testPath);

            // 3. Assert
            Assert.Single(result);
            Assert.Equal("Тестова лекція", result[0].Title);
            Assert.NotNull(result[0].Author); // Додатково перевіряємо, що автор успішно розпізнався
            mockFileService.Verify(fs => fs.ReadText(testPath), Times.Once);
        }
    }
}