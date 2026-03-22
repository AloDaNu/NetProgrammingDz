using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace Task3_Movie;

class Program
{
    const string API_KEY = "8c1db829";

    static async Task Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("=== Поиск информации о фильме ===");
        Console.Write("Введите название фильма: ");
        string movie = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrEmpty(movie))
        {
            Console.WriteLine("❌ Название фильма не может быть пустым");
            return;
        }

        string? result = await GetMovieInfo(movie);

        if (result == null)
            return;

        Console.Write("\n📧 Отправить результат на почту? (да/нет): ");
        string answer = Console.ReadLine()?.Trim().ToLower() ?? "";

        if (answer == "да" || answer == "y" || answer == "yes" || answer == "д")
        {
            await SendEmailWithResults(result, movie);
        }
    }

    static async Task<string?> GetMovieInfo(string title)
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
                return null;
            }

            string movieTitle  = GetField(root, "Title");
            string year        = GetField(root, "Year");
            string rated       = GetField(root, "Rated");
            string released    = GetField(root, "Released");
            string runtime     = GetField(root, "Runtime");
            string genre       = GetField(root, "Genre");
            string director    = GetField(root, "Director");
            string actors      = GetField(root, "Actors");
            string plot        = GetField(root, "Plot");
            string imdbRating  = GetField(root, "imdbRating");
            string country     = GetField(root, "Country");
            string language    = GetField(root, "Language");
            string awards      = GetField(root, "Awards");

            var sb = new StringBuilder();
            sb.AppendLine("══════════════════════════════════════");
            sb.AppendLine($"  Информация о фильме");
            sb.AppendLine("══════════════════════════════════════");
            sb.AppendLine($"  Название:      {movieTitle} ({year})");
            sb.AppendLine($"  IMDb рейтинг:  {imdbRating}/10");
            sb.AppendLine($"  Жанр:          {genre}");
            sb.AppendLine($"  Длительность:  {runtime}");
            sb.AppendLine($"  Дата выхода:   {released}");
            sb.AppendLine($"  Возрастной:    {rated}");
            sb.AppendLine($"  Страна:        {country}");
            sb.AppendLine($"  Язык:          {language}");
            sb.AppendLine($"  Режиссёр:      {director}");
            sb.AppendLine($"  Актёры:        {actors}");
            sb.AppendLine($"  Награды:       {awards}");
            sb.AppendLine($"  Описание:      {plot}");
            sb.AppendLine("══════════════════════════════════════");
            sb.AppendLine($"  Дата поиска:   {DateTime.Now:dd.MM.yyyy HH:mm}");
            sb.AppendLine("══════════════════════════════════════");

            string result = sb.ToString();

            Console.WriteLine($"\n🎬 {movieTitle} ({year})");
            Console.WriteLine($"⭐ IMDb рейтинг: {imdbRating}/10");
            Console.WriteLine($"🎭 Жанр: {genre}");
            Console.WriteLine($"⏱️  Длительность: {runtime}");
            Console.WriteLine($"📅 Дата выхода: {released}");
            Console.WriteLine($"🌍 Страна: {country}");
            Console.WriteLine($"🎥 Режиссёр: {director}");
            Console.WriteLine($"👥 Актёры: {actors}");
            Console.WriteLine($"🏆 Награды: {awards}");
            Console.WriteLine($"📝 Описание: {plot}");

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Ошибка: {ex.Message}");
            return null;
        }
    }

    static async Task SendEmailWithResults(string resultText, string movieTitle)
    {
        Console.WriteLine("Отправка на почту....");

        Console.WriteLine("\n--- Данные отправителя ---");
        string senderEmail = "";
        while (string.IsNullOrWhiteSpace(senderEmail))
        {
            Console.Write("Ваш email (Gmail/Yandex/Mail.ru): ");
            senderEmail = Console.ReadLine()?.Trim() ?? "";
        }

        Console.Write("Пароль приложения: ");
        string senderPassword = ReadPassword();

        Console.WriteLine("\n--- Данные письма ---");

        string recipientEmail = "";
        while (string.IsNullOrWhiteSpace(recipientEmail))
        {
            Console.Write("Email получателя: ");
            recipientEmail = Console.ReadLine()?.Trim() ?? "";
        }

        Console.Write($"Заголовок письма (Enter = \"Фильм: {movieTitle}\"): ");
        string subject = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(subject))
            subject = $"Фильм: {movieTitle}";

        Console.Write("Текст письма (Enter = стандартный): ");
        string bodyText = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrEmpty(bodyText))
            bodyText = $"Здравствуйте!\n\nВо вложении — результаты поиска фильма \"{movieTitle}\".\n\nОтправлено из приложения Movie Search.";

        if (string.IsNullOrEmpty(senderEmail) || string.IsNullOrEmpty(recipientEmail))
        {
            Console.WriteLine("❌ Email адреса не могут быть пустыми");
            return;
        }

        string fileName = $"movie_{movieTitle.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
        string filePath = Path.Combine(Path.GetTempPath(), fileName);
        await File.WriteAllTextAsync(filePath, resultText, Encoding.UTF8);

        Console.WriteLine($"\n📄 Файл создан: {fileName}");
        Console.Write("📤 Отправка...");

        try
        {
            var (smtpHost, smtpPort) = GetSmtpSettings(senderEmail);

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Movie Search App", senderEmail));
            message.To.Add(new MailboxAddress("", recipientEmail));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder();
            bodyBuilder.TextBody = bodyText;
            bodyBuilder.Attachments.Add(filePath);

            message.Body = bodyBuilder.ToMessageBody();

            using var smtpClient = new SmtpClient();
            await smtpClient.ConnectAsync(smtpHost, smtpPort, SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(senderEmail, senderPassword);
            await smtpClient.SendAsync(message);
            await smtpClient.DisconnectAsync(true);

            Console.WriteLine(" ✅ Готово!");
            Console.WriteLine($"\n📬 Письмо отправлено на: {recipientEmail}");
            Console.WriteLine($"📎 Вложение: {fileName}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Ошибка отправки: {ex.Message}");
            Console.WriteLine("\n💡 Подсказки:");
            Console.WriteLine("   • Gmail: создайте 'Пароль приложения' в настройках аккаунта");
            Console.WriteLine("     https://myaccount.google.com/apppasswords");
            Console.WriteLine("   • Yandex: включите 'Пароли приложений' в настройках");
            Console.WriteLine("   • Mail.ru: включите SMTP в настройках почты");
        }
        finally
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
    
    static (string host, int port) GetSmtpSettings(string email)
    {
        string domain = email.Split('@').Last().ToLower();

        return domain switch
        {
            "gmail.com"                          => ("smtp.gmail.com", 587),
            "yandex.ru" or "yandex.com" or
            "ya.ru"                              => ("smtp.yandex.ru", 587),
            "mail.ru" or "inbox.ru" or
            "list.ru" or "bk.ru"                 => ("smtp.mail.ru", 587),
            "outlook.com" or "hotmail.com" or
            "live.com"                           => ("smtp-mail.outlook.com", 587),
            _                                    => ($"smtp.{domain}", 587)
        };
    }

    static string GetField(JsonElement root, string property)
    {
        return root.TryGetProperty(property, out var val)
            ? val.GetString() ?? "N/A" 
            : "N/A";
    }

    static string ReadPassword()
    {
        var password = new StringBuilder();
        ConsoleKeyInfo key;

        while (true)
        {
            key = Console.ReadKey(intercept: true);

            if (key.Key == ConsoleKey.Enter)
            {
                Console.WriteLine();
                break;
            }
            else if (key.Key == ConsoleKey.Backspace)
            {
                if (password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b");
                }
            }
            else
            {
                password.Append(key.KeyChar);
                Console.Write("*");
            }
        }
        while (Console.KeyAvailable)
        {
            Console.ReadKey(intercept: true);
        }

        return password.ToString();
    }

}