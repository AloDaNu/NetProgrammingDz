using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace Task1_Weather;

class Program
{
    const string API_KEY = "46deb6a895fde6abb402204f7bdfee43";

    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Погода на сегодня ===");
        Console.Write("Введите название города: ");
        string city = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrEmpty(city))
        {
            Console.WriteLine("❌ Название города не может быть пустым");
            return;
        }

        await GetWeather(city);
    }

    static async Task GetWeather(string city)
    {
        string url = $"https://api.openweathermap.org/data/2.5/weather"
                   + $"?q={Uri.EscapeDataString(city)}"
                   + $"&appid={API_KEY}"
                   + $"&units=metric"
                   + $"&lang=ru";

        using var client = new HttpClient();
        try
        {
            var response = await client.GetAsync(url);

            Console.WriteLine($"\n[DEBUG] Статус ответа: {(int)response.StatusCode} {response.StatusCode}");

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();

                switch ((int)response.StatusCode)
                {
                    case 401:
                        Console.WriteLine("❌ API-ключ не активирован или неверный!");
                        Console.WriteLine("   Новый ключ активируется от 10 мин до 2 часов.");
                        Console.WriteLine("   Подождите и попробуйте снова.");
                        break;
                    case 404:
                        Console.WriteLine($"❌ Город \"{city}\" не найден.");
                        Console.WriteLine("   Попробуйте: Moscow, London, Kyiv");
                        break;
                    case 429:
                        Console.WriteLine("❌ Превышен лимит запросов. Подождите минуту.");
                        break;
                    default:
                        Console.WriteLine($"❌ Ошибка сервера: {errorBody}");
                        break;
                }
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);

            var root = doc.RootElement;
            string name       = root.GetProperty("name").GetString() ?? "";
            double temp        = root.GetProperty("main").GetProperty("temp").GetDouble();
            double feelsLike   = root.GetProperty("main").GetProperty("feels_like").GetDouble();
            int    humidity    = root.GetProperty("main").GetProperty("humidity").GetInt32();
            double windSpeed   = root.GetProperty("wind").GetProperty("speed").GetDouble();
            string description = root.GetProperty("weather")[0]
                                     .GetProperty("description").GetString() ?? "";

            Console.WriteLine($"\n📍 Город: {name}");
            Console.WriteLine($"🌡️  Температура: {temp:F1}°C (ощущается как {feelsLike:F1}°C)");
            Console.WriteLine($"☁️  Описание: {description}");
            Console.WriteLine($"💧 Влажность: {humidity}%");
            Console.WriteLine($"💨 Скорость ветра: {windSpeed} м/с");
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"❌ Ошибка сети: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
        }
    }
}