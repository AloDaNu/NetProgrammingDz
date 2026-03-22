using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task2_MultiSearch;

class Program
{
    const string SEARCHAPI_KEY = "an15DbRg8wamCMuDQP9tWr6P";
    
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Поиск в нескольких поисковых системах ===");
        Console.WriteLine("Доступные системы: 1) Google  2) Bing  3) Yahoo");
        Console.Write("Выберите системы (например: 1,2): ");
        string input = Console.ReadLine() ?? "";
        
        var engines = new List<string>();
        if (input.Contains("1")) engines.Add("google");
        if (input.Contains("2")) engines.Add("bing");
        if (input.Contains("3")) engines.Add("yahoo");
        
        if (engines.Count == 0)
        {
            Console.WriteLine("Не выбрано ни одной системы");
            return;
        }
        
        Console.Write("Введите текст для поиска: ");
        string query = Console.ReadLine() ?? "";

        var tasks = engines.Select(engine => Search(query, engine));
        await Task.WhenAll(tasks);
    }

    static async Task Search(string query, string engine)
    {
        string engineName = engine.ToUpper();
        string url = $"https://www.searchapi.io/api/v1/search?q={Uri.EscapeDataString(query)}&api_key={SEARCHAPI_KEY}&engine=google&num=10";
        
        using var client = new HttpClient();
        try
        {
            string json = await client.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            
            Console.WriteLine($"\n========== {engineName} ==========\n");
            
            if (doc.RootElement.TryGetProperty("organic_results", out var results))
            {
                int count = 0;
                foreach (var result in results.EnumerateArray())
                {
                    if (count >= 5) break;
                    
                    string title = result.GetProperty("title").GetString() ?? "";
                    string link = result.GetProperty("link").GetString() ?? "";
                    
                    Console.WriteLine($"{count + 1}. {title}");
                    Console.WriteLine($"   {link}");
                    Console.WriteLine();
                    count++;
                }
            }
            else
            {
                Console.WriteLine("Результаты не найдены");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка {engineName}: {ex.Message}");
        }
    }
}