namespace LAB09
{
    public class TextDocument : File
    {
        public string Author { get; set; }
        public int Pages { get; set; }

        public TextDocument(string name, string ext, double size, System.DateTime date, string content, string author, int pages)
            : base(name, ext, size, date, content)
        {
            Author = author;
            Pages = pages;
        }

        public override void Open()
        {
            base.Open();
            Console.WriteLine($"Текстовый документ. Автор: {Author}, Страниц: {Pages}");
            Console.WriteLine($"Содержимое: {Content}");
        }

        public override string ToString() => base.ToString() + $" [Текст: {Author}, {Pages} стр.]";
    }
}