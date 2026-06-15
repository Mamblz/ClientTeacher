# 🎓 ClientTeacher — Десктопное приложение для образовательной платформы

ClientTeacher — это кроссплатформенное десктопное приложение для управления образовательной платформой, разработанное на Avalonia UI с использованием реактивного программирования. Приложение предоставляет полнофункциональный интерфейс для администраторов и наставников: управление курсами, студентами, группами, заданиями, проверка работ и обмен сообщениями с дашбордом аналитики в реальном времени.

## ✨ Возможности

### Панель управления (Дашборд)
- Статистика в реальном времени: количество курсов, студентов, заданий на проверке
- Средний балл успеваемости
- График активности студентов (Line Chart)
- Круговая диаграмма распределения оценок
- Список активных курсов с прогрессом выполнения
- Последние сообщения и уведомления

### Управление курсами и группами
- Создание, редактирование и удаление курсов
- Создание и управление учебными группами
- Фильтрация и поиск по курсам и группам
- Отображение статистики: количество модулей и заданий в курсе, количество студентов в группе

### Управление уроками и заданиями
- Создание и редактирование уроков с разными типами контента (текст, видео, код)
- Создание тестов и практических заданий
- Привязка уроков к модулям и курсам
- Настройка ограничений по времени и максимальных баллов
- Поиск и фильтрация по названию

### Проверка работ
- Просмотр отправленных студентами заданий
- Оценивание работ с комментариями
- Отслеживание статуса проверки (ожидает, одобрено, отклонено)

### Управление пользователями
- Управление сотрудниками (администраторы, наставники)
- Управление студентами с распределением по группам
- Редактирование профилей, смена паролей
- Фильтрация по имени, email, группе

### Система сообщений
- Чат между пользователями в реальном времени
- Автоматический опрос новых сообщений (polling)
- Отображение непрочитанных сообщений
- Поиск по контактам

### Аутентификация
- Вход по email и паролю
- Хеширование паролей через BCrypt
- Разграничение доступа по ролям

## 🛠 Технологический стек

- **Фреймворк**: Avalonia UI
- **Язык**: C# 12, .NET 8.0
- **Реактивность**: ReactiveUI
- **MVVM**: Model-View-ViewModel + Dependency Injection
- **Графики**: LiveChartsCore.SkiaSharpView
- **HTTP клиент**: HttpClient + Newtonsoft.Json
- **Диалоговые окна**: MessageBox.Avalonia
- **Хеширование**: BCrypt.Net
- **Бэкенд**: ServerTeacher API (ASP.NET Core)
- **Тестирование**: xUnit + Moq
- **Кроссплатформенность**: Windows, macOS, Linux

## 📁 Структура проекта

```
ClientTeacher/
├── Models/
│   ├── AnswerOption.cs              — Модель варианта ответа
│   ├── Assignment.cs                — Модель задания
│   ├── Course.cs                    — Модель курса
│   ├── Group.cs                     — Модель группы
│   ├── Lesson.cs                    — Модель урока
│   ├── LessonProgress.cs            — Модель прогресса урока
│   ├── Message.cs                   — Модель сообщения
│   ├── Module.cs                    — Модель модуля
│   ├── Notification.cs              — Модель уведомления
│   ├── Question.cs                  — Модель вопроса
│   ├── Role.cs                      — Модель роли
│   ├── Submission.cs                — Модель отправленного задания
│   └── User.cs                      — Модель пользователя
├── Services/
│   └── RestClient.cs                — HTTP клиент для взаимодействия с API
├── ViewModels/
│   ├── ViewModelBase.cs             — Базовый класс ViewModel
│   ├── MainWindowViewModel.cs       — ViewModel главного окна
│   ├── AuthPageViewModel.cs         — Авторизация
│   ├── MainPageViewModel.cs         — Дашборд с аналитикой
│   ├── CoursePageViewModel.cs       — Управление курсами и группами
│   ├── LessonsPageViewModel.cs      — Управление уроками и заданиями
│   ├── StudentsPageViewModel.cs     — Управление студентами
│   ├── SettingsPageViewModel.cs     — Управление сотрудниками
│   ├── MessagePageViewModel.cs      — Система сообщений
│   ├── AddEditCoursePageViewModel.cs       — Создание/редактирование курса
│   ├── AddEditExercisePageViewModel.cs     — Создание/редактирование задания
│   ├── AddEditGroupPageViewModel.cs        — Создание/редактирование группы
│   ├── AddEditLessonPageViewModel.cs       — Создание/редактирование урока
│   ├── AddEditStaffPageViewModel.cs        — Создание/редактирование сотрудника
│   └── AddEditStudentPageViewModel.cs      — Создание/редактирование студента
├── Views/
│   ├── MainWindow.axaml              — Главное окно приложения
│   ├── AuthPage.axaml                — Страница авторизации
│   ├── MainPage.axaml                — Дашборд
│   ├── CoursePage.axaml              — Курсы и группы
│   ├── LessonsPage.axaml             — Уроки и задания
│   ├── StudentsPage.axaml            — Студенты
│   ├── SettingsPage.axaml            — Сотрудники
│   ├── MessagePage.axaml             — Сообщения
│   ├── AddEditCoursePage.axaml       — Форма курса
│   ├── AddEditExercisePage.axaml     — Форма задания
│   ├── AddEditGroupPage.axaml        — Форма группы
│   ├── AddEditLessonPage.axaml       — Форма урока
│   ├── AddEditStaffPage.axaml        — Форма сотрудника
│   └── AddEditStudentPage.axaml      — Форма студента
└── Tests/
    └── MainPageViewModelTests.cs     — Модульные тесты
```

## 🔄 Архитектура

Приложение построено по паттерну **MVVM** (Model-View-ViewModel) с использованием реактивного программирования:

### Models
- Содержат структуры данных
- Используются для сериализации/десериализации JSON
- Соответствуют моделям из ServerTeacher API

### Views (Avalonia XAML)
- Декларативное описание интерфейса
- Привязка данных через `{Binding}`
- Data Templates для списков
- Стилизация через селекторы

### ViewModels (ReactiveUI)
- Управление состоянием через `RaiseAndSetIfChanged`
- Реактивные команды через `ReactiveCommand`
- Автоматическое реагирование на изменения свойств
- Асинхронная загрузка данных

### Services
- `RestClient` — единая точка взаимодействия с API
- Поддержка всех CRUD операций
- Обработка ошибок и логирование

## 🚀 Начало работы

### Предварительные требования

- .NET 8.0 SDK или выше
- Avalonia UI (устанавливается через NuGet)
- ServerTeacher API должен быть запущен
- Windows 10/11, macOS 11+, или Linux

### Установка

1. Клонируйте репозиторий

```
git clone https://github.com/Mamblz/ClientTeacher.git
cd ClientTeacher
```

2. Восстановите зависимости

```
dotnet restore
```

3. Настройте URL API

Отредактируйте базовый URL в файле `ViewModels/ViewModelBase.cs`:

```csharp
protected RestClient client = new RestClient("https://localhost:7113");
```

Замените на URL вашего ServerTeacher API.

4. Запустите приложение

```
dotnet run
```

### Сборка для production

```
dotnet publish -c Release -r win-x64 --self-contained true
```

Для других платформ замените `win-x64` на `osx-x64` или `linux-x64`.

## 📡 Взаимодействие с API

Приложение взаимодействует с ServerTeacher API через `RestClient`:

| Метод | Эндпоинт | Описание |
|-------|----------|----------|
| POST | /login | Аутентификация пользователя |
| GET | /users | Получение списка пользователей |
| POST | /users | Создание пользователя |
| PUT | /users | Обновление пользователя |
| DELETE | /users/{id} | Удаление пользователя |
| GET | /courses | Получение списка курсов |
| POST | /courses | Создание курса |
| PUT | /courses | Обновление курса |
| DELETE | /courses/{id} | Удаление курса |
| GET | /lessons | Получение списка уроков |
| POST | /lessons | Создание урока |
| PUT | /lessons | Обновление урока |
| DELETE | /lessons/{id} | Удаление урока |
| GET | /assignments | Получение списка заданий |
| POST | /assignments | Создание задания |
| PUT | /assignments | Обновление задания |
| DELETE | /assignments/{id} | Удаление задания |
| GET | /submissions | Получение списка работ |
| PUT | /submissions | Обновление работы (оценка) |
| GET | /messages/conversation/{id1}/{id2} | Получение переписки |
| POST | /messages | Отправка сообщения |
| PUT | /messages/{id}/read | Отметка о прочтении |

## 🎯 Роли пользователей

| Роль | Доступ |
|------|--------|
| **Администратор** | Полный доступ ко всем разделам |
| **Наставник** | Курсы, уроки, задания, проверка работ, сообщения |
| **Студент** | Отдельное приложение (не входит в ClientTeacher) |

## 🧪 Тестирование

Запуск модульных тестов:

```
dotnet test
```

Тесты покрывают:

- Фильтрацию списков
- Навигацию между страницами
- Вспомогательные методы (GetInitials, GetNotificationIcon)
- Реактивное поведение ViewModel

## 🎨 Интерфейс

### Основные экраны

| Экран | Описание |
|-------|----------|
| **AuthPage** | Страница входа с полями email и пароля |
| **MainPage** | Дашборд с аналитикой, графиками и статистикой |
| **CoursePage** | Управление курсами и группами |
| **LessonsPage** | Управление уроками, заданиями и проверка работ |
| **StudentsPage** | Список студентов с фильтрацией по группам |
| **SettingsPage** | Управление сотрудниками (администраторы, наставники) |
| **MessagePage** | Система личных сообщений с реальным временем |

### Диалоговые окна

| Окно | Описание |
|------|----------|
| **AddEditCoursePage** | Создание/редактирование курса |
| **AddEditExercisePage** | Создание/редактирование задания |
| **AddEditGroupPage** | Создание/редактирование группы |
| **AddEditLessonPage** | Создание/редактирование урока |
| **AddEditStaffPage** | Создание/редактирование сотрудника |
| **AddEditStudentPage** | Создание/редактирование студента |

## 📦 Зависимости

Основные NuGet пакеты:

```xml
<PackageReference Include="Avalonia" Version="11.0.0" />
<PackageReference Include="Avalonia.Desktop" Version="11.0.0" />
<PackageReference Include="Avalonia.ReactiveUI" Version="11.0.0" />
<PackageReference Include="ReactiveUI" Version="19.5.0" />
<PackageReference Include="LiveChartsCore.SkiaSharpView.Avalonia" Version="2.0.0-rc2" />
<PackageReference Include="Newtonsoft.Json" Version="13.0.3" />
<PackageReference Include="BCrypt.Net-Next" Version="4.0.3" />
<PackageReference Include="MessageBox.Avalonia" Version="3.1.5" />
<PackageReference Include="xUnit" Version="2.6.0" />
<PackageReference Include="Moq" Version="4.20.0" />
```

## ⚠️ Важные замечания

- **Сертификат SSL**: При использовании HTTPS локально добавлен обработчик `DangerousAcceptAnyServerCertificateValidator`. Для production замените на валидный сертификат
- **Безопасность паролей**: Пароли хешируются через BCrypt перед отправкой на сервер
- **Polling сообщений**: Используется таймер с интервалом 5 секунд для проверки новых сообщений. При масштабировании рекомендуется перейти на WebSocket
- **Состояние пользователя**: Текущий пользователь хранится в статическом свойстве `MainWindowViewModel.CurrentUser`

## 🔗 Связанные проекты

- [ServerTeacher API](https://github.com/Mamblz/ServerTeacher) — Бэкенд API на ASP.NET Core
- [ServerTeacher Bot](https://github.com/Mamblz/ServerTeacher) — Телеграм-бот для помощи с серверными технологиями

## 🤝 Участие в разработке

Мы приветствуем ваш вклад в проект!

1. Сделайте форк репозитория
2. Создайте ветку для вашей функции (`git checkout -b feature/новая-фича`)
3. Зафиксируйте изменения (`git commit -m 'Добавил новую фичу'`)
4. Отправьте изменения в ветку (`git push origin feature/новая-фича`)
5. Откройте Pull Request

## 🙏 Благодарности

- Команда Avalonia UI за кроссплатформенный UI фреймворк
- ReactiveUI за реактивные расширения
- LiveCharts за библиотеку графиков
