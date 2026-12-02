# Лабораторная работа №6 — Модульное тестирование

Решение `GameLab2.slnx`:

| Проект | Что это |
|---|---|
| `Lab6Functions` | `MathFunctions`: дюймы → см, проверка на чётность, максимум массива, остаток от деления. Ошибки — `ArgumentException` |
| `Lab6Tests` | Тесты NUnit (`[TestFixture]`, `[TestCase]`, `Assert.Throws` с проверкой текста) для всех функций и для `BigNumber` из ЛР2 |

Запуск: Тест → Обозреватель тестов → «Выполнить все» (или `dotnet test`). 56 тестов.

Ветки: `math-functions` (TwoDashPlay31), `unit-tests` (Geperi).
