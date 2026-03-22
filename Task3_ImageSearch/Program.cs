using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task3_ImageSearch;

class Program
{
    const string SEARCHAPI_KEY = "an15DbRg8wamCMuDQP9tWr6P";
    
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Поиск изображений в Google ===");
        Console.Write("Введите текст для поиска изображений: ");
        string query = Console.ReadLine() ?? "";

        await SearchImages(query);
    }

    static async Task SearchImages(string query)
    {
        string url = $"https://www.searchapi.io/api/v1/search?q={Uri.EscapeDataString(query)}&api_key={SEARCHAPI_KEY}&engine=google_images&num=10";
        
        using var client = new HttpClient();
        try
        {
            string json = await client.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            
            Console.WriteLine("\n--- Результаты поиска изображений Google ---\n");
            
            if (doc.RootElement.TryGetProperty("images", out var results))
            {
                int count = 0;
                foreach (var result in results.EnumerateArray())
                {
                    if (count >= 10) break;
        
                    string title = result.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "Без названия";
        
                    string imageUrl = "";
                    if (result.TryGetProperty("original", out var orig) && orig.TryGetProperty("link", out var origLink))
                        imageUrl = origLink.GetString() ?? "";
        
                    string sourceUrl = "";
                    if (result.TryGetProperty("source", out var src) && src.TryGetProperty("link", out var srcLink))
                        sourceUrl = srcLink.GetString() ?? "";
        
                    Console.WriteLine($"{count + 1}. {title}");
                    Console.WriteLine($"   Изображение: {imageUrl}");
                    Console.WriteLine($"   Источник: {sourceUrl}");
                    Console.WriteLine();
                    count++;
                }
    
                if (count == 0)
                    Console.WriteLine("Изображения не найдены");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }
}