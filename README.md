# Calculator Web API

[Русская версия ↓](#на-русском)

A small ASP.NET Core minimal API for integer arithmetic.

## What it demonstrates

`GET /api/v1/calculator` accepts `a`, `b`, and `operation`; invalid operations and division by zero return a bad request.

## How to explore

Start with `Program.cs` and follow the referenced components. This repository targets .NET 8. Projects using databases require local development configuration; do not commit credentials.

## Scope

This is a learning project. Runtime behavior and deployment have not been independently verified for this documentation update.

## На русском

Минимальный API на ASP.NET Core для целочисленной арифметики. `GET /api/v1/calculator` принимает `a`, `b` и `operation`. Деление на ноль и неизвестные операции возвращают ошибку запроса.

### Как посмотреть

Начни с `Program.cs` и связанных компонентов. Проект рассчитан на .NET 8. Если нужна база данных, настрой локальное окружение и не добавляй учётные данные в Git. Запуск и развёртывание отдельно не проверялись.
