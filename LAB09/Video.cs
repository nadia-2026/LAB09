namespace LAB09
{
    public class Video : File, IEncrypted
    {
        public int DurationSec { get; set; }
        public string Resolution { get; set; }
        public string Password { get; set; }

        public Video(string name, string ext, double size, System.DateTime date, string content, int dur, string res, string pass)
            : base(name, ext, size, date, content)
        {
            DurationSec = dur; Resolution = res; Password = pass;
        }

        public override void Open()
        {
            System.Console.Write("Введите пароль для видео: ");
            if (System.Console.ReadLine() == Password)
            {
                base.Open();
                System.Console.WriteLine($"Видео: {Resolution}, {DurationSec} сек. Содержимое: {Content}");
            }
            else System.Console.WriteLine("Неверный пароль!");
        }

        public override string ToString() => base.ToString() + $" [Видео: {DurationSec} сек.]";
    }
}