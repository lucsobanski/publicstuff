using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json; // Potrzebna biblioteka Newtonsoft.Json (JSON.NET)

namespace BAADTokenBroker
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string command = null;

            // Parsowanie argumentów wiersza poleceń
            for (int i = 0; i < args.Length; i++)
            {
                if (args[i].StartsWith("-"))
                {
                    string argName = args[i].Substring(1).ToLower();
                    if (i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                    {
                        switch (argName)
                        {
                            case "command":
                                command = args[i + 1];
                                break;
                        }
                        i++; // Pomiń następny argument, ponieważ został już przetworzony
                    }
                }
            }

            if (string.IsNullOrEmpty(command))
            {
                Console.WriteLine("Brak wymaganego argumentu '-command'.");
                Console.WriteLine("Dostępne komendy: Request-PRTCookie");
                return;
            }

            switch (command.ToLower())
            {
                case "request-prtcookie":
                    await RequestPRTCookie();
                    break;
                default:
                    Console.WriteLine($"Nieznana komenda: {command}");
                    Console.WriteLine("Dostępne komendy: Request-PRTCookie");
                    break;
            }
        }

        static async Task RequestPRTCookie()
        {
            Console.WriteLine("Rozpoczynanie procesu Request-PRTCookie...");

            // Utworzenie tymczasowego katalogu, jeśli nie istnieje
            string tempDir = Path.Combine(Path.GetTempPath(), "BAADTokenBroker");
            Directory.CreateDirectory(tempDir);
            Console.WriteLine($"Używany tymczasowy katalog: {tempDir}");

            string prtCookiePath = Path.Combine(tempDir, "prt.cookie");
            string tokenPath = Path.Combine(tempDir, "token.json");

            // Sprawdzenie, czy plik prt.cookie istnieje
            if (!File.Exists(prtCookiePath))
            {
                Console.WriteLine($"Plik '{prtCookiePath}' nie istnieje. Nie można kontynuować.");
                return;
            }

            // Wczytanie zawartości pliku prt.cookie
            string prtCookieContent = await File.ReadAllTextAsync(prtCookiePath);
            Console.WriteLine($"Wczytano zawartość pliku '{prtCookiePath}'.");

            // Sprawdzenie, czy plik token.json istnieje
            if (!File.Exists(tokenPath))
            {
                Console.WriteLine($"Plik '{tokenPath}' nie istnieje. Nie można kontynuować.");
                return;
            }

            // Wczytanie zawartości pliku token.json
            string tokenJsonContent = await File.ReadAllTextAsync(tokenPath);
            Console.WriteLine($"Wczytano zawartość pliku '{tokenPath}'.");

            // Parsowanie zawartości token.json
            dynamic tokenData;
            try
            {
                tokenData = JsonConvert.DeserializeObject(tokenJsonContent);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Błąd podczas parsowania pliku '{tokenPath}': {ex.Message}");
                return;
            }

            string refreshToken = tokenData?.refreshToken;
            if (string.IsNullOrEmpty(refreshToken))
            {
                Console.WriteLine($"Nie znaleziono 'refreshToken' w pliku '{tokenPath}'.");
                return;
            }
            Console.WriteLine("Pomyślnie odczytano 'refreshToken'.");

            // Tworzenie nowego żądania HTTP
            using (var httpClient = new HttpClient())
            {
                // Ustawienie nagłówka Content-Type
                httpClient.DefaultRequestHeaders.TryAddWithoutValidation("Content-Type", "application/json");

                // Przygotowanie danych do wysłania
                var requestBody = new
                {
                    refreshToken = refreshToken,
                    // Tutaj można dodać inne wymagane pola, jeśli występują w rzeczywistym żądaniu
                };

                string requestBodyJson = JsonConvert.SerializeObject(requestBody);
                var content = new StringContent(requestBodyJson, Encoding.UTF8, "application/json");

                string url = "https://login.microsoftonline.com/common/oauth2/v2.0/token"; // Domyślny URL, może wymagać dostosowania

                Console.WriteLine($"Wysyłanie żądania POST do: {url}");
                Console.WriteLine($"Treść żądania: {requestBodyJson}");

                try
                {
                    HttpResponseMessage response = await httpClient.PostAsync(url, content);
                    response.EnsureSuccessStatusCode(); // Rzuca wyjątek dla błędnych kodów odpowiedzi HTTP

                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Pomyślnie odebrano odpowiedź.");
                    Console.WriteLine($"Odpowiedź serwera: {responseBody}");

                    // Tutaj możesz przetworzyć odpowiedź, np. zapisać nowy token dostępu
                    // Jeśli chcesz zapisać odpowiedź do pliku token.json, możesz to zrobić w następujący sposób:
                    // await File.WriteAllTextAsync(tokenPath, responseBody);
                    // Console.WriteLine($"Zaktualizowano plik '{tokenPath}' z nowymi danymi tokenu.");

                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Błąd podczas wysyłania żądania HTTP: {e.Message}");
                    if (e.StatusCode.HasValue)
                    {
                        Console.WriteLine($"Kod statusu: {e.StatusCode}");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine($"Wystąpił nieoczekiwany błąd: {e.Message}");
                }
            }
        }
    }
}
