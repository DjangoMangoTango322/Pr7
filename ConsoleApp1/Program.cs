using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using HtmlAgilityPack;

namespace HttpNewsPAT1
{
    public class Program
    {
        static void Main(string[] args)
        {
            SetupDebugOutputToFile();
            Console.WriteLine("Парсинг цитат с сайта quotes.toscrape.com\n");

            try
            {
                Console.WriteLine("Запрос данных с сайта...");

                string html = GetContent();

                if (string.IsNullOrEmpty(html))
                {
                    Console.WriteLine("Не удалось получить данные с сайта.");
                    UseSampleData();
                }
                else
                {
                    ParsingHtml(html);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Критическая ошибка: " + ex.Message);
                UseSampleData();
            }

            Console.WriteLine("\nНажмите любую клавишу для завершения...");
            Console.ReadKey();
        }

        public static string GetContent()
        {
            try
            {
                string url = "http://quotes.toscrape.com/";

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "GET";
                request.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36";

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    Debug.WriteLine($"[GET] Успешно: {response.StatusCode}");
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[GET] Ошибка: {ex.Message}");
                Console.WriteLine("Ошибка при подключении: " + ex.Message);
                return null;
            }
        }

        public static void ParsingHtml(string htmlCode)
        {
            if (string.IsNullOrEmpty(htmlCode)) return;

            var html = new HtmlDocument();
            html.LoadHtml(htmlCode);

            var quoteDivs = html.DocumentNode.SelectNodes("//div[@class='quote']");

            if (quoteDivs == null || quoteDivs.Count == 0)
            {
                Console.WriteLine("Цитаты не найдены (теги не совпадают).");
                return;
            }

            Console.WriteLine($"\nНайдено цитат: {quoteDivs.Count}\n");

            foreach (var div in quoteDivs)
            {
                var textNode = div.SelectSingleNode(".//span[@class='text']");
                string quoteText = textNode?.InnerText.Trim() ?? "Нет текста";

                var authorNode = div.SelectSingleNode(".//small[@class='author']");
                string author = authorNode?.InnerText.Trim() ?? "Неизвестный автор";

                var tagsNodes = div.SelectNodes(".//div[@class='tags']/a");
                List<string> tagsList = new List<string>();
                if (tagsNodes != null)
                {
                    foreach (var tag in tagsNodes)
                    {
                        tagsList.Add(tag.InnerText);
                    }
                }
                string tags = tagsList.Count > 0 ? string.Join(", ", tagsList) : "нет тегов";

                quoteText = WebUtility.HtmlDecode(quoteText);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Автор: " + author);
                Console.ResetColor();
                Console.WriteLine("Цитата: " + quoteText);
                Console.WriteLine("Теги: " + tags);
                Console.WriteLine(new string('-', 50));
            }
        }

        static void UseSampleData()
        {
            Console.WriteLine("\nИспользуется пример данных (офлайн режим):");
            string sample = @"
                <div class='quote'>
                    <span class='text'>“The world as we have created it is a process of our thinking. It cannot be changed without changing our thinking.”</span>
                    <span>by <small class='author'>Albert Einstein</small></span>
                    <div class='tags'>
                        <a class='tag'>change</a>
                        <a class='tag'>deep-thoughts</a>
                        <a class='tag'>thinking</a>
                        <a class='tag'>world</a>
                    </div>
                </div>
                <div class='quote'>
                    <span class='text'>“It is our choices, Harry, that show what we truly are, far more than our abilities.”</span>
                    <span>by <small class='author'>J.K. Rowling</small></span>
                    <div class='tags'>
                        <a class='tag'>abilities</a> 
                        <a class='tag'>choices</a>
                    </div>
                </div>";

            ParsingHtml(sample);
        }

        private static void SetupDebugOutputToFile()
        {
            var listener = new TextWriterTraceListener("debug_log.txt");
            Debug.Listeners.Clear();
            Debug.Listeners.Add(listener);
            Debug.AutoFlush = true;
            Debug.WriteLine($"=== Парсинг Quotes | Запуск: {DateTime.Now:yyyy-MM-dd HH:mm:ss} ===");
        }
    }
}