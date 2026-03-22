using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task3_Movie;

class Program
{
    const string API_KEY = "8c1db829";
    
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Поиск информации о фильме ===");
        Console.Write("Введите название фильма: ");
        string movie = Console.ReadLine() ?? "";

        await GetMovieInfo(movie);
    }

    static async Task GetMovieInfo(string title)
    {
        string url = $"http://www.omdbapi.com/?t={Uri.EscapeDataString(title)}&apikey={API_KEY}";
        
        using var client = new HttpClient();
        try
        {
            string json = await client.GetStringAsync(url);
            using var doc = JsonDocument.Parse(json);
            
            var root = doc.RootElement;
            
            if (root.TryGetProperty("Error", out var error))
            {
                Console.WriteLine($"❌ {error.GetString()}");
                return;
            }
            
            string movieTitle = root.GetProperty("Title").GetString() ?? "";
            string year = root.GetProperty("Year").GetString() ?? "";
            string rated = root.TryGetProperty("Rated", out var r) ? r.GetString() ?? "" : "N/A";
            string released = root.TryGetProperty("Released", out var rel) ? rel.GetString() ?? "" : "N/A";
            string runtime = root.TryGetProperty("Runtime", out var rt) ? rt.GetString() ?? "" : "N/A";
            string genre = root.TryGetProperty("Genre", out var g) ? g.GetString() ?? "" : "N/A";
            string director = root.TryGetProperty("Director", out var d) ? d.GetString() ?? "" : "N/A";
            string actors = root.TryGetProperty("Actors", out var a) ? a.GetString() ?? "" : "N/A";
            string plot = root.TryGetProperty("Plot", out var p) ? p.GetString() ?? "" : "N/A";
            string imdbRating = root.TryGetProperty("imdbRating", out var imdb) ? imdb.GetString() ?? "" : "N/A";
            
            Console.WriteLine($"\n🎬 {movieTitle} ({year})");
            Console.WriteLine($"⭐ IMDb рейтинг: {imdbRating}/10");
            Console.WriteLine($"🎭 Жанр: {genre}");
            Console.WriteLine($"⏱️  Длительность: {runtime}");
            Console.WriteLine($"📅 Дата выхода: {released}");
            Console.WriteLine($"🎥 Режиссёр: {director}");
            Console.WriteLine($"👥 Актёры: {actors}");
            Console.WriteLine($"📝 Описание: {plot}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }
}