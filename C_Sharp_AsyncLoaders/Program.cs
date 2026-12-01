using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace Async_Loaders_Demo
{
    class Program
    {
        static async Task Main(string[] args)
        {
            DataFetcher fetcher = new DataFetcher();

            while (true)
            {
                try
                {
                    Console.WriteLine("=== Контрольная точка №46 — Вариант 1 (Параллельные загрузки) ===");
                    Console.WriteLine("1. Запустить загрузку с Task.WhenAll, обработкой ошибок и таймаутом");
                    Console.WriteLine("2. Выход");
                    Console.Write("Выберите действие: ");
                    string? choice = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(choice) || choice.Trim().ToLower() == "stop" || choice == "2")
                    {
                        break;
                    }

                    if (choice == "1")
                    {
                        using var cts = new CancellationTokenSource(400);
                        Stopwatch sw = Stopwatch.StartNew();

                        Task<string>[] tasks = new Task<string>[]
                        {
                            SafeExecuteAsync(() => fetcher.LoadWeatherAsync(cts.Token), "Погода"),
                            SafeExecuteAsync(() => fetcher.LoadNewsAsync(cts.Token), "Новости"),
                            SafeExecuteAsync(() => fetcher.LoadStockAsync(cts.Token), "Акции"),
                            SafeExecuteAsync(() => fetcher.LoadUserProfileAsync(cts.Token), "Профиль"),
                            SafeExecuteAsync(() => fetcher.LoadNotificationsAsync(cts.Token), "Уведомления")
                        };

                        try
                        {
                            string[] results = await Task.WhenAll(tasks);
                            sw.Stop();

                            Console.WriteLine($"\nВсе задачи завершены за {sw.ElapsedMilliseconds} мс:");
                            foreach (var res in results)
                            {
                                Console.WriteLine($"- {res}");
                            }
                        }
                        catch (OperationCanceledException)
                        {
                            sw.Stop();
                            Console.WriteLine($"\nОперация прервана по тайм-ауту через {sw.ElapsedMilliseconds} мс (CancellationToken).");
                        }
                        Console.WriteLine();
                    }
                    else
                    {
                        Console.WriteLine("Неверный выбор. Попробуйте снова.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }

        private static async Task<string> SafeExecuteAsync(Func<Task<string>> taskFunc, string name)
        {
            try
            {
                return await taskFunc();
            }
            catch (Exception ex)
            {
                return $"[{name}] Ошибка: {ex.Message}";
            }
        }
    }
}