# Store — Layered Architecture

![C#](https://img.shields.io/badge/C%23-.NET-512BD4?style=flat-square&logo=csharp&logoColor=white)
![Architecture](https://img.shields.io/badge/architecture-layered-0A0909?style=flat-square)

Командный проект курса: магазин, построенный по **слоистой архитектуре** с явным разделением ответственности между проектами в solution.

## Структура решения

| Проект | Слой |
| --- | --- |
| `Store.Domain` | Доменные модели и бизнес-правила |
| `Store.Application` | Сценарии использования, логика приложения |
| `Store.Infrastructure` | Доступ к данным, внешние зависимости |
| `Store.Common` | Общие утилиты |
| `Store.Presentation` | Точка входа, интерфейс пользователя |
| `Tests` | Тесты |

## Что демонстрирует

- Разделение домена, инфраструктуры и представления
- Зависимости, направленные строго внутрь (к Domain)
- Тестируемость бизнес-логики

## Запуск

```bash
git clone https://github.com/ZemNyux/Store.git
cd Store
dotnet run --project Store.Presentation
```

## Связанные проекты

- [ASP.NET-Core](https://github.com/ZemNyux/ASP.NET-Core) — курс, темы 9–10: Command Projects, Architecture
- [CheackoutServiceYAKOS](https://github.com/ZemNyux/CheackoutServiceYAKOS) — сервис оформления заказов с BLL/WebApi-слоями
