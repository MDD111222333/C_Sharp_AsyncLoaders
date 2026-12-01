using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Async_Loaders_Demo
{
    public class DataFetcher
    {
        public async Task<string> LoadWeatherAsync(CancellationToken ct)
        {
            await Task.Delay(150, ct);
            return "Погода: +22°C, облачно";
        }

        public async Task<string> LoadNewsAsync(CancellationToken ct)
        {
            await Task.Delay(300, ct);
            return "Новости: Вышел новый релиз .NET 10";
        }

        public async Task<string> LoadStockAsync(CancellationToken ct)
        {
            await Task.Delay(200, ct);
            if (DateTime.Now.Second % 2 == 0)
            {
                throw new HttpRequestException("Биржа недоступна");
            }
            return "Акции: MSFT +1.8%";
        }

        public async Task<string> LoadUserProfileAsync(CancellationToken ct)
        {
            await Task.Delay(100, ct);
            return "Профиль: Администратор";
        }

        public async Task<string> LoadNotificationsAsync(CancellationToken ct)
        {
            await Task.Delay(450, ct);
            return "Уведомления: 5 непрочитанных писем";
        }
    }
}