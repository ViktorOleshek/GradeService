# GradeService

Мікросервіс для управління оцінками студентів з інтеграцією з NotificationService через RabbitMQ.

## Функціональність

- **Управління оцінками**: додавання, оновлення, видалення оцінок
- **Валідація**: перевірка прав викладача на курс
- **Сповіщення**: надсилання повідомлень у RabbitMQ для NotificationService
- **gRPC інтеграція**: взаємодія з CourseService та UserService

## Архітектура

```
┌─────────────────┐    ┌─────────────────┐    ┌─────────────────┐
│   GradeService  │    │ NotificationService │    │   RabbitMQ     │
│      (API)      │    │     (Worker)     │    │                 │
└─────────┬───────┘    └─────────┬───────┘    └─────────┬───────┘
          │                      │                      │
          │ 1. Add/Update Grade  │                      │
          ├─────────────────────►│                      │
          │                      │                      │
          │                      │ 2. Send Notification │
          │                      ├─────────────────────►│
          │                      │                      │
          │                      │ 3. Queue Message     │
          │                      │◄─────────────────────┤
          │                      │                      │
          │                      │ 4. Process Message   │
          │                      ├─────────────────────►│
          │                      │                      │
          │                      │ 5. Send Email        │
          │                      ├─────────────────────►│
          │                      │                      │
```

### Слої архітектури

- `GradeService.Domain` - сутності та абстракції
- `GradeService.Application` - бізнес-логіка (CQRS з MediatR)
- `GradeService.Infrastructure` - зовнішні сервіси (RabbitMQ, gRPC)
- `GradeService.Persistence` - доступ до бази даних
- `GradeService.Api` - Web API контролери

## Інтеграція з NotificationService

GradeService виступає як **Producer** для RabbitMQ:

### Сповіщення про додавання оцінки

При додаванні нової оцінки надсилається сповіщення з інформацією:
- Email студента
- Ім'я викладача
- Назва предмету
- Значення оцінки
- Дата виставлення

### Сповіщення про оновлення оцінки

При оновленні оцінки надсилається сповіщення з інформацією:
- Email студента
- Ім'я викладача
- Назва предмету
- Попереднє значення оцінки
- Нове значення оцінки
- Дата оновлення

## Конфігурація

### RabbitMQ налаштування (appsettings.json)

```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "ExchangeName": "grade_exchange",
    "RoutingKey": "grade.notification"
  }
}
```

### Development конфігурація

```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": 5672,
    "UserName": "guest",
    "Password": "guest",
    "ExchangeName": "grade_exchange_dev",
    "RoutingKey": "grade.notification"
  }
}
```

## Запуск

```bash
dotnet run --project GradeService.Api
```

## API Endpoints

### POST /api/grades
Додати нову оцінку

```json
{
  "studentId": 1,
  "courseId": 2,
  "teacherUserId": 3,
  "value": 85
}
```

### PUT /api/grades/{id}
Оновити оцінку

```json
{
  "teacherUserId": 3,
  "newValue": 90
}
```

### DELETE /api/grades/{id}
Видалити оцінку

### GET /api/grades/student/{studentId}
Отримати оцінки студента

### GET /api/grades/course/{courseId}
Отримати оцінки по курсу

## Технічні деталі

### Залежності

- RabbitMQ.Client 7.1.2
- Newtonsoft.Json 13.0.3
- MediatR 12.4.1
- FluentResults 3.17.0

### NotificationPublisher

Сервіс для надсилання повідомлень у RabbitMQ:
- Thread-safe ініціалізація з `SemaphoreSlim`
- Автоматичне створення exchange при ініціалізації
- Обробка помилок без впливу на основну операцію
- Правильне управління ресурсами

### Command Handlers

- `AddGradeCommandHandler` - додає оцінку та надсилає сповіщення
- `UpdateGradeCommandHandler` - оновлює оцінку та надсилає сповіщення
- `DeleteGradeCommandHandler` - видаляє оцінку (без сповіщень)

## Логування

Всі операції з RabbitMQ логуються:
- Успішне надсилання повідомлень
- Помилки під час надсилання
- Ініціалізація сервісів

## Обробка помилок

- Помилки надсилання сповіщень не впливають на основну операцію
- Всі помилки логуються для діагностики
- Graceful degradation при недоступності RabbitMQ
