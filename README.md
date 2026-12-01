# C_Sharp_AsyncLoaders

## C#_AsyncLoaders

### Задание «Контрольная точка №46 — Простые асинхронные сценарии»

Вариант 1. Параллельные загрузки
1. Реализованы 5 независимых асинхронных методов с разной задержкой (`Task.Delay`): `LoadWeatherAsync`, `LoadNewsAsync`, `LoadStockAsync`, `LoadUserProfileAsync`, `LoadNotificationsAsync`[cite: 14].
2. Запуск всех задач через `Task.WhenAll` для параллельного выполнения за время максимальной задержки.
3. Обработка случайных ошибок (например, падение `LoadStockAsync` с `HttpRequestException`) через `try/catch` без обрушения общей программы.
4. Добавлена отмена по таймауту 400 мс через `CancellationToken`.

---

### Результаты и проверочные ключи:

<img width="1251" height="282" alt="изображение" src="https://github.com/user-attachments/assets/c81a9dc4-beb0-485a-9df8-18934fd175b5" />


### Результат работы программы:

<img width="1584" height="705" alt="изображение" src="https://github.com/user-attachments/assets/f8640360-779d-41b8-8a22-994b32c357d9" />

