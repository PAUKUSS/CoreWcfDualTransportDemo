# CoreWcfDualTransportDemo

Учебный проект по CoreWCF на **C# / .NET 8**.

## Что реализовано

- CoreWCF-служба, размещённая в **ASP.NET Core**
- Одновременная поддержка двух транспортов:
  - **HTTP**
  - **TCP**
- Отдельный клиент для **HTTP**
- Отдельный клиент для **TCP**

## Структура решения

- `Contracts` — общая библиотека контрактов
- `CoreWcfService` — CoreWCF-сервис
- `HttpClientTester` — консольный HTTP-клиент
- `TcpClientTester` — консольный TCP-клиент

## Endpoint'ы

- HTTP: `http://localhost:8080/CalculatorService/basic`
- TCP: `net.tcp://localhost:8090/CalculatorService/nettcp`
- WSDL: `http://localhost:8080/CalculatorService/basic?wsdl`

## Как запустить

1. Открыть решение в **Visual Studio 2022**
2. Восстановить NuGet-пакеты
3. Собрать решение
4. Запустить несколько проектов сразу:
   - `CoreWcfService`
   - `HttpClientTester`
   - `TcpClientTester`

## Результат проверки

- сервис успешно запускается в браузере
- HTTP-клиент успешно вызывает методы сервиса
- TCP-клиент успешно вызывает методы сервиса

## Скриншоты

Добавьте сюда скриншоты:
<img width="2873" height="1408" alt="image" src="https://github.com/user-attachments/assets/2d9c1e4d-7573-4180-8c59-d272af7cf321" />

<img width="2879" height="1647" alt="image" src="https://github.com/user-attachments/assets/f87a86de-3426-4b5b-962a-809d3cb5c88b" />

<img width="772" height="509" alt="image" src="https://github.com/user-attachments/assets/572cfd26-cbf3-45bf-be4c-c06d7d9d669c" />

<img width="844" height="552" alt="image" src="https://github.com/user-attachments/assets/5e7f8f3c-af9e-4d82-9540-63378feb000a" />
