using System;
using System.Collections.Generic;
using LectureBase.Core;

namespace LectureBase.ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            // Налаштовуємо консоль для правильного відображення української мови
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            // 1. ІНІЦІАЛІЗАЦІЯ БАЗОВИХ ДАНИХ (для демонстрації)
            IFileService fileService = new FileService();
            CourseDataManager dataManager = new CourseDataManager(fileService);
            Course course = new Course("Основи C# та .NET", "Курс для студентів 2-го курсу ФПМ");

            Lecturer docent = new Lecturer("Олександр", "Шевченко", "Кафедра ПЗКС", "shevchenko@fpm.kpi.ua", AcademicDegree.Docent, 10);
            Lecturer assistant = new Lecturer("Андрій", "Северін", "Кафедра ПЗКС", "severin@fpm.kpi.ua", AcademicDegree.Assistant, 3);

            course.AddLecture(new Lecture("Вступ до платформи .NET", "Це дуже важлива лекція про те, як працює CLR та компіляція в проміжний код IL.", docent));
            course.AddLecture(new Lecture("Основи ООП в C#", "Сьогодні ми поговоримо про класи, об'єкти, інкапсуляцію, поліморфізм та успадкування.", assistant));

            string exportFilePath = "lectures_export.json";

            // 2. ГОЛОВНИЙ ЦИКЛ ПРОГРАМИ
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"=== ЕЛЕКТРОННА БАЗА ЛЕКЦІЙ: {course.Title} ===");
                Console.WriteLine("1. Показати всі лекції");
                Console.WriteLine("2. Додати нову лекцію");
                Console.WriteLine("3. Знайти лекцію за ключовим словом");
                Console.WriteLine("4. Показати загальний час на вивчення курсу");
                Console.WriteLine("5. Експортувати дані у файл (JSON)");
                Console.WriteLine("6. Імпортувати дані з файлу (JSON)");
                Console.WriteLine("7. Читати лекцію повністю");
                Console.WriteLine("0. Вийти");
                Console.Write("\nОберіть дію: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            ShowAllLectures(course);
                            break;
                        case "2":
                            AddNewLecture(course, assistant);
                            break;
                        case "3":
                            SearchLectures(course);
                            break;
                        case "4":
                            Console.WriteLine($"\nЗагальний орієнтовний час на читання всіх лекцій: {course.GetTotalReadingTimeMinutes()} хв.");
                            break;
                        case "5":
                            dataManager.ExportLecturesSortedByTitle(course, exportFilePath);
                            Console.WriteLine($"\nУспіх! Лекції відсортовано за назвою та збережено у файл: {exportFilePath}");
                            break;
                        case "6":
                            List<Lecture> imported = dataManager.ImportLectures(exportFilePath);

                            int addedCount = 0;
                            foreach (var l in imported)
                            {
                                try
                                {
                                    // Намагаємося додати лекцію до курсу
                                    course.AddLecture(l);
                                    addedCount++;
                                }
                                catch (InvalidOperationException)
                                {
                                    // Якщо лекція вже є (дублікат), метод AddLecture викине помилку.
                                    // Ми її просто "ловимо" тут і нічого не робимо, 
                                    // програма спокійно йде далі до наступної лекції.
                                }
                            }

                            Console.WriteLine($"\nУспіх! З файлу прочитано лекцій: {imported.Count}");
                            Console.WriteLine($"Додано до поточної бази: {addedCount} (дублікати проігноровано)");

                            foreach (var l in imported)
                            {
                                Console.WriteLine($"- {l.Title}");
                            }
                            break;
                        case "7":
                            ReadLecture(course);
                            break;
                        case "0":
                            Console.WriteLine("\nДякую за використання програми! Натисніть будь-яку клавішу...");
                            Console.ReadKey();
                            return;
                        default:
                            Console.WriteLine("\nНевідома команда. Спробуйте ще раз.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    // Демонстрація того, як відловлюються винятки з нашої бізнес-логіки
                    Console.WriteLine($"\n[ПОМИЛКА]: {ex.Message}");
                }

                Console.WriteLine("\nНатисніть Enter для продовження...");
                Console.ReadLine();
            }
        }

        // --- ДОПОМІЖНІ МЕТОДИ ДЛЯ МЕНЮ ---

        static void ShowAllLectures(Course course)
        {
            Console.WriteLine($"\n--- Список лекцій ({course.Lectures.Count} шт.) ---");
            foreach (var lecture in course.Lectures)
            {
                Console.WriteLine($"\n[ID: {lecture.Id.ToString().Substring(0, 8)}...] {lecture.Title}");
                Console.WriteLine($"Автор: {lecture.Author.GetFullName()}");
                Console.WriteLine($"Час читання: ~{lecture.EstimateReadingTimeMinutes()} хв.");
                Console.WriteLine($"Анонс: {lecture.GetSummary(40)}");
            }
        }

        static void AddNewLecture(Course course, Lecturer author)
        {
            Console.WriteLine("\n--- Додавання нової лекції ---");
            Console.Write("Введіть назву: ");
            string title = Console.ReadLine();

            Console.Write("Введіть текст лекції: ");
            string content = Console.ReadLine();

            // Створюємо об'єкт і викликаємо бізнес-логіку (може викинути виняток, який зловить try-catch)
            Lecture newLecture = new Lecture(title, content, author);
            course.AddLecture(newLecture);

            Console.WriteLine("Лекцію успішно додано до курсу!");
        }

        static void SearchLectures(Course course)
        {
            Console.Write("\nВведіть слово для пошуку: ");
            string keyword = Console.ReadLine();

            var results = course.FindLecturesByKeyword(keyword);

            Console.WriteLine($"\nЗнайдено результатів: {results.Count}");
            foreach (var r in results)
            {
                Console.WriteLine($"- {r.Title}");
            }
        }

        static void ReadLecture(Course course)
        {
            Console.Write("\nВведіть назву лекції (або частину слова) для читання: ");
            string searchKeyword = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(searchKeyword))
            {
                Console.WriteLine("Назва не може бути порожньою.");
                return;
            }

            // Шукаємо лекцію за допомогою LINQ
            var lectureToRead = course.Lectures
                .FirstOrDefault(l => l.Title.Contains(searchKeyword, StringComparison.OrdinalIgnoreCase));

            if (lectureToRead == null)
            {
                Console.WriteLine("\nЛекцію з такою назвою не знайдено.");
            }
            else
            {
                Console.WriteLine("\n==================================================");
                Console.WriteLine($" ТЕМА: {lectureToRead.Title}");
                Console.WriteLine($" АВТОР: {lectureToRead.Author.GetFullName()}");
                Console.WriteLine($" ЧАС НА ЧИТАННЯ: ~{lectureToRead.EstimateReadingTimeMinutes()} хв.");
                Console.WriteLine("==================================================\n");

                // Виводимо повний текст лекції
                Console.WriteLine(lectureToRead.Content);

                Console.WriteLine("\n==================================================");
            }
        }
    }
}