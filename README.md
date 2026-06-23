# TicketDesk

Desktop-приложение на WPF для обработки заявок клиентов. Pet-версия задачи,
с которой я работал на C#/WPF (учёт заявок, статусы, база данных).

## Стек

- C# / WPF (.NET 10), паттерн MVVM
- CommunityToolkit.Mvvm (ObservableObject, RelayCommand)
- Entity Framework Core + SQLite (база хранится в `%AppData%/TicketDesk`)

## Возможности

- Список заявок с клиентом, темой и статусом
- Создание новой заявки
- Перевод заявки по статусам: Открыта → В работе → Решена → Закрыта
- Удаление заявки

## Запуск

```bash
cd src/TicketDesk
dotnet run
```

База данных SQLite создаётся автоматически при первом запуске.

## Структура

```
src/TicketDesk/
  Models/       - Ticket, TicketStatus
  Data/         - TicketDbContext
  Services/     - TicketRepository
  ViewModels/   - MainViewModel (MVVM, CommunityToolkit.Mvvm)
  MainWindow.xaml(.cs) - UI
```
