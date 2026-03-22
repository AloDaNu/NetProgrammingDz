using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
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
        Console.WriteLine("=== Прогноз погоды на 5 дней ===");
        Console.Write("Введите название города: ");
        string city = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrEmpty(city))
        {
            Console.WriteLine("❌ Название города не может быть пустым");
            return;
        }

        await GetForecast(city);
    }

    static async Task GetForecast(string city)
    {
        string url = $"https://api.openweathermap.org/data/2.5/forecast"
                   + $"?q={Uri.EscapeDataString(city)}"
                   + $"&appid={API_KEY}"
                   + $"&units=metric"
                   + $"&lang=ru";

        using var client = new HttpClient();
        try
        {
            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                switch ((int)response.StatusCode)
                {
                    case 401:
                        Console.WriteLine("❌ API-ключ не активирован или неверный!");
                        Console.WriteLine("   Новый ключ активируется от 10 мин до 2 часов.");
                        break;
                    case 404:
                        Console.WriteLine($"❌ Город \"{city}\" не найден.");
                        break;
                    case 429:
                        Console.WriteLine("❌ Превышен лимит запросов.");
                        break;
                    default:
                        Console.WriteLine($"❌ Ошибка: {response.StatusCode}\n{errorBody}");
                        break;
                }
                return;
            }

            string json = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            string cityName = root.GetProperty("city").GetProperty("name").GetString() ?? "";
            var list = root.GetProperty("list");

            var dailyData = new Dictionary<string, List<JsonElement>>();

            foreach (var item in list.EnumerateArray())
            {
                string dtTxt = item.GetProperty("dt_txt").GetString() ?? "";
                string date = dtTxt.Split(' ')[0]; // "2025-01-15"

                if (!dailyData.ContainsKey(date))
                    dailyData[date] = new List<JsonElement>();

                dailyData[date].Add(item.Clone());
            }

            Console.WriteLine($"\n📍 Прогноз для города: {cityName}");
            Console.WriteLine(new string('═', 50));

            var ruCulture = new CultureInfo("ru-RU");
            int dayNumber = 0;

            foreach (var day in dailyData)
            {
                dayNumber++;
                var items = day.Value;

                double minTemp = items.Min(i =>
                    i.GetProperty("main").GetProperty("temp_min").GetDouble());
                double maxTemp = items.Max(i =>
                    i.GetProperty("main").GetProperty("temp_max").GetDouble());

                double avgHumidity = items.Average(i =>
                    i.GetProperty("main").GetProperty("humidity").GetInt32());

                double avgWind = items.Average(i =>
                    i.GetProperty("wind").GetProperty("speed").GetDouble());

                JsonElement descItem = items[0];
                foreach (var item in items)
                {
                    string dt = item.GetProperty("dt_txt").GetString() ?? "";
                    if (dt.Contains("12:00:00"))
                    {
                        descItem = item;
                        break;
                    }
                }
                string description = descItem
                    .GetProperty("weather")[0]
                    .GetProperty("description").GetString() ?? "";

                DateTime date = DateTime.Parse(day.Key);
                string dayOfWeek = date.ToString("dddd", ruCulture);
                string dateStr = date.ToString("dd MMMM", ruCulture);

                dayOfWeek = char.ToUpper(dayOfWeek[0]) + dayOfWeek[1..];

                Console.WriteLine($"\n📅 День {dayNumber}: {dayOfWeek}, {dateStr}");
                Console.WriteLine($"   🌡️  Температура: {minTemp:F1}°C ... {maxTemp:F1}°C");
                Console.WriteLine($"   ☁️  Погода:      {description}");
                Console.WriteLine($"   💧 Влажность:   {avgHumidity:F0}%");
                Console.WriteLine($"   💨 Ветер:       {avgWind:F1} м/с");
                Console.WriteLine($"   ─────────────────────────────");
            }

            Console.WriteLine($"\n✅ Показано дней: {dayNumber}");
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