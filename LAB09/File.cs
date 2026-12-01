namespace LAB09
{
    public class File
    {
        public string Name { get; set; }
        public string Extension { get; set; } //расширение
        public double SizeMB { get; set; }
        public DateTime CreatedDate { get; set; } //содержимое
        public string Content { get; set; }

        public File(string name, string extension, double sizeMB, DateTime createdDate, string content)
        {
            Name = name;
            Extension = extension;
            SizeMB = sizeMB;
            CreatedDate = createdDate;
            Content = content;
        }

        public virtual void Open()
        {
            Console.WriteLine($"Открыт файл: {Name}.{Extension}, Размер: {SizeMB} MB, Дата: {CreatedDate.ToShortDateString()}");
        }

        public override string ToString() => $"{Name}.{Extension} ({SizeMB} MB, {CreatedDate.ToShortDateString()})";
    }
}