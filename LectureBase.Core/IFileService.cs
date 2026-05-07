namespace LectureBase.Core
{
    // Інтерфейс-посередник
    public interface IFileService
    {
        void WriteText(string filePath, string content);
        string ReadText(string filePath);
    }

    // Реальна реалізація, яка дійсно записує на диск
    public class FileService : IFileService
    {
        public void WriteText(string filePath, string content)
        {
            System.IO.File.WriteAllText(filePath, content);
        }

        public string ReadText(string filePath)
        {
            return System.IO.File.ReadAllText(filePath);
        }
    }
}