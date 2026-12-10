using System.Text.Json;

namespace IoTPlatform.Infrastructure.SeedData;

public static class JsonSeedLoader
{
    public static async Task<T?> LoadAsync<T>(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return default;
        }

        var json = await File.ReadAllTextAsync(filePath);

        return JsonSerializer.Deserialize<T>(
            json,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
    }
}