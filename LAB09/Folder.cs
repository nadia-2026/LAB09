using System;
using System.Collections.Generic;

namespace LAB09
{
    public class Folder : IFolder
    {
        public string Password { get; set; }
        private List<File> files;

        public Folder(string password)
        {
            Password = password; 
            files = new List<File>();
        }

        public void AddFile(File file)
        {
            foreach (var f in files)
            {
                if (f.Name == file.Name && f.Extension == file.Extension)
                {
                    Console.WriteLine($"Файл {file.Name} уже есть в папке.");
                    return;
                }
            }
            files.Add(file);
        }

        public void DeleteFile(File file) => files.Remove(file);

        public double CalculateTotalCapacity() 
        {
            double total = 0;
            foreach (var f in files) total += f.SizeMB;
            return total;
        }

        public List<File> GetAllVideos()
        {
            List<File> videos = new List<File>();
            foreach (var f in files) if (f is Video) videos.Add(f);
            return videos;
        }

        public void OpenFolder()
        {
            Console.Write("Введите пароль для открытия папки: ");
            if (Console.ReadLine() == Password)
            {
                Console.WriteLine("--- Содержимое папки ---");
                foreach (var f in files) Console.WriteLine(f);
            }
            else Console.WriteLine("Неверный пароль!");
        }
        public static bool operator ==(Folder f1, Folder f2) => f1.CalculateTotalCapacity() == f2.CalculateTotalCapacity();
        public static bool operator !=(Folder f1, Folder f2) => !(f1 == f2);
    }
}