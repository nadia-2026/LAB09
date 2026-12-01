using LAB09;

Folder folder1 = new Folder("1234");
Folder folder2 = new Folder("5678");

// Создаем файлы
TextDocument txt = new TextDocument("Документ", "txt", 1.5, DateTime.Now, "Текст", "Иван", 5);
Photo photo = new Photo("Фото", "jpg", 5.0, DateTime.Now, "Изображение", 1920, 1080, "pass123");
Video video = new Video("Клип", "mp4", 150.0, DateTime.Now, "Видео", 120, "1920x1080", "secret");
Audio audio = new Audio("Песня", "mp3", 8.0, DateTime.Now, "Аудио", 320, 192, "music");

// Добавляем в папку 1
folder1.AddFile(txt);
folder1.AddFile(photo);
folder1.AddFile(video);
folder1.AddFile(audio);
folder1.AddFile(txt); // Дубликат - не добавится

// В папку 2 добавим меньше
folder2.AddFile(txt);

Console.WriteLine("--- Открытие папки 1 ---");
folder1.OpenFolder();

Console.WriteLine("\n--- Все видео в папке 1 ---");
var videos = folder1.GetAllVideos();
foreach (var v in videos) Console.WriteLine(v);

Console.WriteLine($"\nСравнение папок по весу: {folder1 == folder2}"); // False