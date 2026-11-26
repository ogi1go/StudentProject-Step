namespace StudentProject.Interfaces;

internal interface IFileUtils
{
    void Write(string path, string data);
    string Read(string path);
}