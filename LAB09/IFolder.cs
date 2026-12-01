namespace LAB09
{
    public interface IFolder
    {
        void AddFile(File file);
        void DeleteFile(File file);
        double CalculateTotalCapacity();
        List<File> GetAllVideos();
        void OpenFolder();
    }
}