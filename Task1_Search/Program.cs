using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task1_Search;

class Program
{
    const string SEARCHAPI_KEY = "an15DbRg8wamCMuDQP9tWr6P";
    
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Поиск в Google ===");
        Console.Write("Введите текст для поиска: ");
        string query = Console.ReadLine() ?? "";

        await SearchGoogle(query);
    }

    static async Task SearchGoogle(string query)
    {
        string url = $"https://www.searchapi.io/api/v1/search?q={Uri.EscapeDataString(query)}&api_key={SEARCHAPI_KEY}&engine=google&num=10";
        
        using var client = new HttpClient();
        try
        {
            string json = await client.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            
            Console.WriteLine("\n--- Результаты поиска Google ---\n");
            
            if (doc.RootElement.TryGetProperty("organic_results", out var results))
            {
                int count = 0;
                foreach (var result in results.EnumerateArray())
                {
                    if (count >= 10) break;
                    
                    string title = result.GetProperty("title").GetString() ?? "";
                    string link = result.GetProperty("link").GetString() ?? "";
                    string snippet = result.TryGetProperty("snippet", out var s) ? s.GetString() ?? "" : "";
                    
                    Console.WriteLine($"{count + 1}. {title}");
                    Console.WriteLine($"   URL: {link}");
                    if (!string.IsNullOrEmpty(snippet))
                        Console.WriteLine($"   {snippet}");
                    Console.WriteLine();
                    count++;
                }
                
                if (count == 0)
                    Console.WriteLine("Результаты не найдены");
            }
            else
            {
                Console.WriteLine("Результаты не найдены или ошибка API");
                if (doc.RootElement.TryGetProperty("error", out var error))
                    Console.WriteLine($"Ошибка: {error.GetString()}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
            Console.WriteLine("Проверьте, что вы указали правильный API ключ");
        }
    }
}