namespace LAB09
{
    public class Photo : File, IEncrypted
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public string Password { get; set; }

        public Photo(string name, string ext, double size, System.DateTime date, string content, int w, int h, string pass)
            : base(name, ext, size, date, content)
        {
            Width = w; Height = h; Password = pass;
        }

        public override void Open()
        {
            System.Console.Write("Введите пароль для фото: ");
            if (System.Console.ReadLine() == Password)
            {
                base.Open();
                System.Console.WriteLine($"Фото: {Width}x{Height}. Содержимое: {Content}");
            }
            else System.Console.WriteLine("Неверный пароль!");
        }

        public override string ToString() => base.ToString() + $" [Фото: {Width}x{Height}]";
    }
}