# Учёт материально-технического обеспечения учебного процесса

Индивидуальный проект по ПОПАС, тема № 7. Модуль ведёт реестр аудиторий и размещённого в них имущества. Поддерживаются оборудование, мебель и программное обеспечение.

## Локальный запуск

Понадобится [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0). На Mac с Apple Silicon выберите версию SDK для Arm64. При первой сборке нужен доступ к NuGet для восстановления EF Core SQLite.

Выполните из каталога, где лежит `TeachingInventory.sln`:

```sh
dotnet --version
dotnet restore TeachingInventory.sln
dotnet build TeachingInventory.sln -c Release --no-restore
```

В первом терминале в том же каталоге запустите API:

```sh
dotnet run --project TeachingInventory.API/TeachingInventory.API.csproj -c Release --no-build --no-launch-profile
```

Во втором терминале запустите интерфейс:

```sh
dotnet run --project TeachingInventory.Front/TeachingInventory.Front.csproj -c Release --no-build --no-launch-profile
```

Откройте веб-интерфейс по адресу `http://127.0.0.1:5181`. API слушает `http://127.0.0.1:5180`. Для быстрой проверки API выполните `curl -i http://127.0.0.1:5180/api/rooms`.

При первом запуске API создаёт файл `TeachingInventory.API/Data/teaching-inventory.db`. Можно задать другой путь переменной окружения `Inventory__DatabasePath`. Веб-интерфейс берёт адрес API из настройки `Api__BaseUrl`. После остановки обоих процессов данные останутся в выбранном файле базы. Для повторного запуска используйте те же команды и путь к базе.

## Сценарий работы

1. Откройте страницу «Аудитории» и добавьте аудиторию.
2. Откройте страницу «Имущество», добавьте карточку и выберите её аудиторию.
3. Откройте карточку, затем измените её сведения или перенесите в другую аудиторию.
4. Удалите карточку имущества. Аудиторию можно удалить, когда к ней не привязано имущество.

## Решение

| Проект | Назначение |
|---|---|
| `TeachingInventory.Domain` | Сущности и правила учёта |
| `TeachingInventory.Infrastructure` | EF Core, SQLite и репозитории |
| `TeachingInventory.API` | Контроллеры и прикладные HTTP-контракты |
| `TeachingInventory.Front` | Blazor Web App с Interactive Server и HTTP-клиентом API |

Маршруты API одинаково организованы для ресурсов `rooms` и `assets`.

| Метод | Путь | Результат |
|---|---|---|
| GET | `/api/{ресурс}` | Список |
| GET | `/api/{ресурс}/{id}` | Карточка |
| POST | `/api/{ресурс}` | Созданная карточка и заголовок `Location` |
| PUT | `/api/{ресурс}/{id}` | Обновлённая карточка |
| DELETE | `/api/{ресурс}/{id}` | Удаление |
