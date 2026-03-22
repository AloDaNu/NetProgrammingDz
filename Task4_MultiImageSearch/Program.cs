using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

class Program
{
    const string SEARCHAPI_KEY = "an15DbRg8wamCMuDQP9tWr6P";
    
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Поиск изображений в нескольких системах ===");
        Console.WriteLine("Доступные системы: 1) Google  2) Bing");
        Console.Write("Выберите системы (например: 1,2): ");
        string input = Console.ReadLine() ?? "";
        
        var engines = new List<string>();
        if (input.Contains("1")) engines.Add("google");
        if (input.Contains("2")) engines.Add("bing");
        
        if (engines.Count == 0)
        {
            Console.WriteLine("Не выбрано ни одной системы");
            return;
        }
        
        Console.Write("Введите текст для поиска изображений: ");
        string query = Console.ReadLine() ?? "";

        var tasks = engines.Select(engine => SearchImages(query, engine));
        await Task.WhenAll(tasks);
    }

    static async Task SearchImages(string query, string engine)
    {
        string engineName = engine.ToUpper();
        
        string apiEngine = engine == "google" ? "google_images" : "bing_images";
        string url = $"https://www.searchapi.io/api/v1/search?q={Uri.EscapeDataString(query)}&api_key={SEARCHAPI_KEY}&engine={apiEngine}&num=5";
        
        using var client = new HttpClient();
        try
        {
            string json = await client.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            
            Console.WriteLine($"\n========== {engineName} IMAGES ==========\n");
            
            if (doc.RootElement.TryGetProperty("images", out var results))
            {
                int count = 0;
                foreach (var result in results.EnumerateArray())
                {
                    if (count >= 5) break;
                    
                    string title = result.TryGetProperty("title", out var t) 
                        ? t.GetString() ?? "" 
                        : "Без названия";
                    
                    string imageUrl = "";
                    if (result.TryGetProperty("original", out var orig) && 
                        orig.TryGetProperty("link", out var origLink))
                        imageUrl = origLink.GetString() ?? "";
                    
                    if (string.IsNullOrEmpty(imageUrl) && 
                        result.TryGetProperty("thumbnail", out var th))
                        imageUrl = th.GetString() ?? "";
                    
                    string sourceUrl = "";
                    if (result.TryGetProperty("source", out var src) && 
                        src.TryGetProperty("link", out var srcLink))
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
            else
            {
                Console.WriteLine("Изображения не найдены");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка {engineName}: {ex.Message}");
        }
    }
}