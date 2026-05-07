using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace LectureBase.Core
{
    public class CourseDataManager
    {
        private readonly IFileService _fileService;

        // Передаємо сервіс через конструктор. У тестах сюди передамо Мок-об'єкт!
        public CourseDataManager(IFileService fileService)
        {
            _fileService = fileService;
        }

        // Експорт із сортуванням за назвою лекції (задовольняє вимогу лаби)
        public void ExportLecturesSortedByTitle(Course course, string filePath)
        {
            // 1. Сортуємо лекції за алфавітом
            var sortedLectures = course.Lectures.OrderBy(l => l.Title).ToList();

            // 2. Налаштовуємо красиве форматування JSON
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(sortedLectures, options);

            // 3. Зберігаємо через наш сервіс 
            _fileService.WriteText(filePath, json);
        }

        // Імпорт даних
        public List<Lecture> ImportLectures(string filePath)
        {
            string json = _fileService.ReadText(filePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            return JsonSerializer.Deserialize<List<Lecture>>(json, options) ?? new List<Lecture>();
        }
    }
}