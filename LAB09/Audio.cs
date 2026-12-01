namespace LAB09
{
    public class Audio : File, IEncrypted
    {
        public int DurationSec { get; set; }
        public int Bitrate { get; set; }
        public string Password { get; set; }

        public Audio(string name, string ext, double size, System.DateTime date, string content, int dur, int bit, string pass)
            : base(name, ext, size, date, content)
        {
            DurationSec = dur; Bitrate = bit; Password = pass;
        }

        public override void Open()
        {
            System.Console.Write("Введите пароль для аудио: ");
            if (System.Console.ReadLine() == Password)
            {
                base.Open();
                System.Console.WriteLine($"Аудио: {Bitrate} kbps, {DurationSec} сек. Содержимое: {Content}");
            }
            else System.Console.WriteLine("Неверный пароль!");
        }

        public override string ToString() => base.ToString() + $" [Аудио: {Bitrate} kbps]";
    }
}