# C_Sharp_AsyncLoaders

## C#_AsyncLoaders

### Задание «Контрольная точка №46 — Простые асинхронные сценарии»[cite: 14]

Вариант 1. Параллельные загрузки[cite: 14]
1. Реализованы 5 независимых асинхронных методов с разной задержкой (`Task.Delay`): `LoadWeatherAsync`, `LoadNewsAsync`, `LoadStockAsync`, `LoadUserProfileAsync`, `LoadNotificationsAsync`[cite: 14].
2. Запуск всех задач через `Task.WhenAll` для параллельного выполнения за время максимальной задержки[cite: 14].
3. Обработка случайных ошибок (например, падение `LoadStockAsync` с `HttpRequestException`) через `try/catch` без обрушения общей программы[cite: 14].
4. Добавлена отмена по таймауту 400 мс через `CancellationToken`[cite: 14].

---

### Результаты и проверочные ключи:

<img width="1251" height="282" alt="изображение" src="https://github.com/user-attachments/assets/c81a9dc4-beb0-485a-9df8-18934fd175b5" />


### Результат работы программы:

<img width="1350" height="297" alt="изображение" src="https://github.com/user-attachments/assets/b78cb101-2481-454f-94b3-af492ff42cd2" />
