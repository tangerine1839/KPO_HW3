
## Архитектура

Проект реализован в виде трёх микросервисов и API Gateway, развёрнутых в Docker‑контейнерах с общей БД PostgreSQL.

### FileStorageService

- Хранит исходные файлы работ в PostgreSQL (таблица `Files`)
- Сохраняет:
  - `WorkId` (GUID работы);
  - `StudentId` (идентификатор студента);
  - `AssignmentId` (идентификатор задания);
  - время сдачи (`SubmittedAtUtc`);
  - имя файла (`FileName`);
  - хеш содержимого файла (`ContentHash`);
  - бинарный контент (`Content`).

### FileAnalysisService

- Хранит отчёты анализа в таблице `AnalysisReports`
- Выполняет простой анализ на плагиат и помечает отчёты полем `IsPlagiarism`. 
- Предоставляет:
  - отчёт по конкретной работе (`WorkId`);
  - список отчётов по всем работам для конкретного задания (`AssignmentId`).

### ApiGateway

- Принимает все HTTP‑запросы клиента
- Через `HttpClient` вызывает FileStorageService и FileAnalysisService

### База данных

- Используется PostgreSQL в отдельном контейнере
- Доступна всем микросервисам по docker‑сети; схема создаётся через EF Core миграции при запуске

## Алгоритм определения плагиата

Алгоритм соответствует упрощённому требованию из задания.

1. При сохранении работы FileStorageService считает хеш содержимого файла (SHA‑256) и сохраняет его в поле `ContentHash`.  
2. При запуске анализа FileAnalysisService:
   - ищет более ранние работы с тем же `AssignmentId` и тем же `ContentHash`;
   - если такая работа существует и она принадлежит другому студенту, то данная работа помечается как плагиат;
3. В отчёте также сохраняется статус анализа (`Status`) и текстовое сообщение (`Message`), описывающее результат проверки.


## Пользовательские сценарии

### 1. Загрузка работы студентом

1. Клиент отправляет запрос `POST /api/works/upload` на ApiGateway с формой (`multipart/form-data`):  
   - `file` — загружаемый файл;  
   - `studentId` — идентификатор студента;  
   - `assignmentId` — идентификатор задания.[file:120]
2. ApiGateway:
   - читает файл в память;
   - формирует `StoreFileRequest` и вызывает FileStorageService для сохранения файла;
   - после успешного сохранения вызывает FileAnalysisService для запуска анализа по `WorkId`.
3. В ответ возвращается `SubmitWorkResponse` с идентификатором работы и метаданными.  

### 2. Скачивание сохранённой работы

1. Клиент отправляет `GET /api/works/download?id={workId}`.  
2. ApiGateway запрашивает файл в FileStorageService.  
3. При успехе в ответ возвращается бинарный контент файла с именем из `FileName`.  
4. Если файл не найден, то возвращается 404.  

### 3. Получение отчёта по конкретной работе

1. Клиент отправляет `GET /api/works/{workId}/reports`.  
2. ApiGateway запрашивает отчёт в FileAnalysisService.  
3. В ответ возвращается `AnalysisReportDto` со статусом, флагом `IsPlagiarism` и сообщением.  

### 4. Получение отчётов по заданию

1. Клиент отправляет `GET /api/works/assignment/{assignmentId}/reports`.  
2. ApiGateway получает от FileAnalysisService список отчётов по всем работам с данным `AssignmentId`.  
3. Клиент получает список `AnalysisReportDto`, в котором есть отчеты по всем сданным работам по по заданию с номером assignmentId.

## Запуск через Docker

Требования: установлен Docker Desktop.

1. Клонировать репозиторий: https://github.com/tangerine1839/KPO_HW3
2. Собрать и запустить все сервисы: docker compose up --build
3. Swagger UI доступен по адресу: http://localhost:8080/swagger

   Через Swagger можно вызвать:

- POST /api/works/upload — загрузка новой работы;  
- GET /api/works/download?id={workId} — скачивание работы;  
- GET /api/works/{workId}/reports — отчёт по конкретной работе;  
- GET /api/works/assignment/{assignmentId}/reports — отчёты по заданию.
