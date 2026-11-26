
using StudentProject.Interfaces;
using System.Text.Json;

namespace StudentProject.Services;

internal class JsonFileUtils : IFileUtils
{
    private readonly JsonSerializerOptions _options = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public void Write(string path, string data)
    {
        try
        {
            using var doc = JsonDocument.Parse(data);
            string prettyJson = JsonSerializer.Serialize(doc, _options);

            using StreamWriter writer = new(path);
            writer.Write(prettyJson);
        }
        catch
        {
            using StreamWriter writer = new(path);
            writer.Write(data);
        }
    }

    public void Write<T>(string path, T data)
    {
        string jsonString = JsonSerializer.Serialize(data, _options);

        using StreamWriter writer = new(path);
        writer.Write(jsonString);
    }

    public string Read(string path)
    {
        if (!File.Exists(path))
            return string.Empty;

        using StreamReader reader = new(path);
        return reader.ReadToEnd();
    }

    public T? Read<T>(string path)
    {
        if (!File.Exists(path))
            return default;

        using StreamReader reader = new(path);

        string jsonString = reader.ReadToEnd();

        if (string.IsNullOrWhiteSpace(jsonString))
            return default;

        return JsonSerializer.Deserialize<T>(jsonString, _options);
    }
}
