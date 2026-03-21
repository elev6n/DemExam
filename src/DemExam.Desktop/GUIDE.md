# GUIDE

Этот файл содержит подробное пояснение решения с разбором ключевых моментов

## Содержание

- [Структура проекта](#структура-проекта)
- [Рекомендации к решению](#рекомендации-к-решению)
    - [Шаблонные классы](#шаблонные-классы)
        - [InputControl](#inputcontrol)
        - [NotFoundException](#notfoundexception)
        - [NavigationService](#navigationservice)
        - [CaptchaService](#captchaservice)
        - [IParameterReceiver](#iparameterreceiver)
        - [ViewModelBase](#viewmodelbase)
        - [Styles](#styles)
    - [Классы зависимые от задания](#классы-зависимые-от-задания)
        - [Models и AppDbContext](#models-и-appdbcontext)
        - [ViewModels и View](#viewmodels-и-view)
    - [Классы частично зависимые от задания](#классы-частично-зависимые-от-задания)
        - [Session](#session)
        - [MainWindow](#mainwindow)
        - [CaptchaWindow](#captchawindow)
        - [App](#app)
- [Работа с базой данных](#работа-с-базой-данных)
    - [Предварительные требования](#предварительные-требования)
    - [Как использовать EF Core?](#как-использовать-ef-core)
        - [Scaffold DB Context](#scaffold-db-context)
            - [MS SQL Server](#для-ms-sql-server)
            - [PostgreSQL](#для-postgresql)
    - [Обзор сгенерированных классов](#обзор-сгенерированных-классов)
        - [Models](#models)
        - [Data](#data)
- [Dependency Injection](#dependency-injection)
    - [Жизненный цикл](#жизненный-цикл)
    - [Как регистрировать сервисы?](#как-регистрировать-сервисы)
    - [Как доставать сервисы из DI?](#как-доставать-сервисы-из-di)
- [MVVM](#mvvm)
    - [Model](#model)
    - [ViewModel](#viewmodel)
    - [View](#view)
    - [Регистрация классов](#регистрация-классов)

# Структура проекта

```text
DemExam.Desktop/
├── Data/                       # Контекст базы данных
│   └── AppDbContext.cs
├── Exceptions/                 # Кастомные исключения
│   └── NotFoundException.cs
├── Models/                     # Модели данных
│   ├── User.cs
│   ├── UserRole.cs
│   └── UserStatus.cs
├── Services/                   # Сервисы, общие для приложения
│   ├── INavigationService.cs
│   └── NavigationService.cs
├── Store/                      # Хранение состояния
│   └── Session.cs
├── ViewModels/                 # Логика для представлений
│   ├── AdminViewModel.cs
│   └── ViewModelBase.cs
├── Views/                      # Представления
│   ├── AdminView.xaml
│   ├── AdminView.xaml.cs
│   ├── CaptchaWindow.xaml
│   ├── CaptchaWindow.xaml.cs
│   ├── LoginWindow.xaml
│   ├── LoginWindow.xaml.cs
│   ├── MainWindow.xaml
│   └── MainWindow.xaml.cs
├── App.xaml                    # Точка входа в программу
├── App.xaml.cs
├── appsettings.json            # Конфигурация приложения
└── AssemblyInfo.cs
```

# Рекомендации к решению

На демонстрационном экзамене будет всего два дня. В первый день вы можете проверить работу оборудования, добавить
библиотеки, создать структуру проекта и базовые, шаблонные классы. Это отличная возможность для написания общей логики
которая сильно упростит дальнейшую разработку по заданию.

Для начала нужно разделить весь код на тот что относится к шаблонному и на тот что зависит от задания:

| Шаблонные классы     | Зависимые от задания | Частично зависимые |
|----------------------|----------------------|--------------------|
| `InputControl`       | `AppDbContext`       | `Session`          |
| `NotFoundException`  | Классы моделей       | `MainWindow`       |
| `NavigationService`  | Классы ViewModels    | `CaptchaWindow`    |
| `CaptchaService`     | Классы View          | `App`              |
| `IParameterReceiver` | -                    | -                  |
| `ViewModelBase`      | -                    | -                  |
| `Styles`             | -                    | -                  |

## Шаблонные классы

Классы, которые точно не изменяться от задания. Упрощают разработку конкретного функционала. Их можно просто выучить.

### InputControl

`InputControl` - [это компонент для ввода текста](Controls/InputControl.xaml),
включающий в себя заголовок (`Caption` - для чего нужно поле) и само текстовое поле (`Text` - поле для ввода).
Его использование может сэкономить кучу времени при создании формы
`CreateEdit...`.

### NotFoundException

`NotFoundException` - [кастомное исключение](Exceptions/NotFoundException.cs). Нужно для вброса и безопасного отлова
исключений. Необязательный класс.
Можно использовать любое другое решение для обработки ошибок _Not Found_ или вообще не разделять ошибки и обрабатывать
их едино, но, учитывая то, что файл содержит всего 3 строки, из которых вы пишете ручками только одну, а использование
упирается в конструкцию `try-catch`, такое решение must-have.

### NavigationService

`NavigationService` - [сервис навигации](Services/NavigationService.cs). Один из важнейших компонентов в проекте.
Реализует интерфейс `INavigationService`. Использование интерфейса необязательно, но рекомендуется, тогда везде где
используется вместо передачи интерфейса, используйте класс

Пример использования

```csharp
public abstract partial class ViewModelBase(AppDbContext context, NavigationService navigationService)
    : ObservableObject, IViewModel
{
    protected readonly AppDbContext Context = context;
    protected readonly NavigationService NavigationService = navigationService;
    
    ...
}        

```

Тогда, при регистрации сервиса в DI, используйте только класс

```csharp
private void ConfigureServices(IServiceCollection services)
{
    ...
        
    // Services
    services.AddSingleton<NavigationService>();
    
    ...
}
```

### CaptchaService

`CaptchaService` - [сервис для капчи](Services/CaptchaService.cs). Необязательный сервис, который абстрагирует логику
показа капчи. Кода немного, использование еще проще. Будет легче отлаживать, если при авторизации допустили какие-то
ошибки.

### IParameterReceiver

`IParameterReceiver` - [интерфейс, помечающий ViewModel как получателя параметра](ViewModels/IParameterReceiver.cs).
Класс, который будет отмечен таким интерфейсом, должен будет реализовать метод `OnNavigatedToAsync`. Этот метод
вызывается при переходе на конкретную `ViewModel`. Реализация метода должна содержать логику работы с параметром.

Пример

```csharp
public partial class CreateEditUserViewModel(AppDbContext context, INavigationService navigationService)
    : ViewModelBase(context, navigationService), IParameterReceiver
{
    ...
        
    public async Task OnNavigatedToAsync(object? parameter)
    {
        await LoadRolesAndStatusesAsync();

        if (parameter is int userId)
        {
            await LoadUser(userId);
            IsEditMode = true;
            Title = "Изменить пользователя";

            SelectedRole = Roles.First(r => r.Id == User.UserRole);
            SelectedStatus = Statuses.First(s => s.Id == User.UserStatus);
        }
        else
        {
            User = new User();
            IsEditMode = false;
            Title = "Добавить нового пользователя";

            SelectedRole = Roles.First();
            SelectedStatus = Statuses.First();
        }
    }
    
    ...
}

```

### ViewModelBase

`ViewModelBase` - [базовый класс всех ViewModels](ViewModels/ViewModelBase.cs). Этот класс нужен для уменьшения кода.  
Он определяет общие поля и методы для всех `ViewModels`.
Реализует интерфейс `IViewModel`. Использование интерфейса также необязательно, но рекомендуется.

### Styles

`Styles` - [общие, переиспользуемые стили для всего проект](Assets/Styles/Styles.xaml). Здесь я постарался описать
как можно более оптимальные стили. Можете описывать свои или вообще не использовать этот класс.

## Классы зависимые от задания

Классы, которые точно не получится описать до получения задания. Как правило, определяются по структуре базы данных.

### Models и AppDbContext

Это генерируемые классы. Генерируются они на основе базы данных. Писать их вручную, изменять, удалять не имеет никакого
смысла и может только навредить. О том как сгенерировать эти классы - [здесь](#работа-с-базой-данных). После того как
сгенерируете их, рекомендую иногда читать классы `Models` для понимания какие поля есть в ваших таблицах и какой тип
данных они имеют.

### ViewModels и View

Это единственные классы которые вам придется создавать с нуля на _боевом_ этапе демонстрационного экзамена. В них
необходимо описать сами компоненты и их логику, которые будут запрошены в задании. Как правило, это компонент таблицы с
`DataGrid` и кнопками `Create/Edit`, и компонент формы `Create/Edit`.
Создать эти компоненты заранее не получится, так как они зависят от моделей, то есть от структуры данных.
Компонент авторизации всегда будет один и тот же,
но он требует моделей `User`, `UserRole` и `UserStatus`, что тоже делает компонент зависимым от структуры данных.

Здесь и используется все то, что было создано в шаблонном коде.

## Классы частично зависимые от задания

Классы, которые могут писаться в _подготовительном_ дне и дописываться в _боевом_.

### Session

`Session` - [класс хранения сессии](Store/Session.cs). В моем решении он хранит текущего пользователя и количество
неудачных попыток входа. Поле `CurrentUser` создать не получится, потому что оно имеет тип данных модели `User`.
Поле `FailedAttempts` описать можно, так как оно `int`. В _подготовительном_ дне можно создать этот класс и поле
`FailedAttempts`, просто чтобы в _боевом_ не забыть его и не тратить на него много времени, а `CurrentUser` потом
дописать, когда модели будут сгенерированы.

### MainWindow

`MainWindow` - [класс главного окна приложения](Views/MainWindow.xaml). Оно создается автоматически. Сюда в
_подготовительном_ дне можно добавить параметр и поле `INavigationService`, а обработчик события `Loaded` дописать после
того как класс `AuthorizationViewModel` будет создан.

### CaptchaWindow

`CaptchaWindow` - [класс окна капчи](Views/CaptchaWindow.xaml). На самом деле его можно отнести к коду, что можно 
написать в _подготовительном_ дне, но шаблонным этот класс назвать нельзя. Он зависит от пазлов для капчи, что появятся 
вместе с заданием.

### App

`App` - [класс всего приложения](App.xaml). В нем собирается все приложение и в нем мы реализуем паттерн 
`DependencyInjection`. В _подготовительном_ дне в нем можно описать шаблонный код сборки, а в _боевом_ регистрировать
компоненты по мере их появления.

# Работа с базой данных

Работа с БД осуществляется с помощью ORM (_Object-Relational Mapping_) `Entity Framework Core`.
Все сложности с подключением и отправкой запросов забирает на себя именно `EF Core`,
позволяя нам сконцентрироваться на бизнес логике, а не на шаблонном и рутинном коде.
`EF Core` отлично работает с `LINQ`, что дает нам возможность писать запросы к таблице так,
будто она коллекция в нашем C# коде.

## Предварительные требования

Перед началом работы рекомендую установить `EF CLI` чтобы можно было работать с Entity Framework из терминала.
Установить `dotnet ef` можно так:

1. Откройте терминал (PowerShell, CMD, Bash)
2. В открывшимся окне введите

```powershell
# Глобальная установка dotnet ef
dotnet tool install --global dotnet-ef
```

3. Проверьте установку, введя

```powerhell
# Проверка установки
dotnet ef
```

4. Ответ должен быть примерно таким:

```powershell
PS C:\Users\elev6n> dotnet ef

                     _/\__
               ---==/    \\
         ___  ___   |.    \|\
        | __|| __|  |  )   \\\
        | _| | _|   \_/ |  //|\\
        |___||_|       /   \\\/\\

Entity Framework Core .NET Command-line Tools 10.0.3

Usage: dotnet ef [options] [command]

Options:
  --version        Show version information
  -h|--help        Show help information
  -v|--verbose     Show verbose output.
  --no-color       Don't colorize output.
  --prefix-output  Prefix output with level.

Commands:
  database    Commands to manage the database.
  dbcontext   Commands to manage DbContext types.
  migrations  Commands to manage migrations.

Use "dotnet ef [command] --help" for more information about a command.
```

_Теперь вы можете использовать `Entity Framework` прямо из терминала_

## Как использовать `EF Core`?

Есть несколько способов как можно подружить базу данных и программу,
но сюда лучше всего подойдет генерация C# кода на основе существующей базы данных.
С помощью ровно одной команды мы можем сгенерировать контекст и модели данных,
а потом той-же командой обновить сгенерированный код,
если в базе данных например добавилась новая таблица или новые атрибуты.

### Scaffold DB Context

Операция которую мы используем называется **Scaffold DB Context**, она сгенерирует наш контекст и модели данных.
Для этой операции нужно передать два аргумента:

1. `строка подключения` - это набор различных параметров необходимый для подключения к **базе данных**
2. `провайдер` - специальный инструмент предоставляющий удобные методы для настройки подключения к **базе данных**

Также у этой операции есть опциональные параметры, которые необязательные, но о них важно знать и полезно использовать.
Параметры, которые мы будем использовать:

1. `output dir` - директория в которую будут помещены модели данных
2. `context dir` - директория в которую будет помещен контекст данных (_по умолчанию `output dir`_)
3. `context` - позволяет установить имя контекста (_по умолчанию название базы данных_)

_Для выполнения этой команды вы можете использовать два интерфейса:
обычный терминал в папке с проектом или "Консоль диспетчера пакетов" из Visual Studio.
Я предоставлю примеры как для PowerShell, так и для консоли диспетчера пакетов.
Открыть эту консоль можно по этому пути: `Средства` > `Управление пакетами NuGet` > `Консоль диспетчера пакетов`._
_Также, для SQL Server важно отметить что рассматриваются только случаи с проверкой подлинности SQL Server_

#### Использование команды:

1. Для начала убедитесь в вашем клиенте СУБД, что у вас создана нужная вам база данных
2. Откройте интерфейс для работы с `dotnet ef`
3. Введите команду с аргументом и опциональными параметрами

###### Для MS SQL Server

_Консоль диспетчера пакетов_

```powershell
Scaffold-DbContext "Server=localhost;Database=имя_вашей_бд;TrustServerCertificate=True;User Id=логин;Password=пароль" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context AppDbContext
```

_Терминал_

```bash
dotnet ef dbcontext scaffold "Server=localhost;Database=имя_вашей_бд;TrustServerCertificate=True;User Id=логин;Password=пароль" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context-dir Data --context AppDbContext
```

###### Для PostgreSQL

_Консоль диспетчера пакетов_

```powershell
Scaffold-DbContext "Host=localhost;Port=5432;Database=имя_вашей_бд;Username=логин;Password=пароль" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -ContextDir Data -Context AppDbContext
```

_Терминал_

```bash
dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=имя_вашей_бд;Username=логин;Password=пароль" Npgsql.EntityFrameworkCore.PostgreSQL --output-dir Models --context-dir Data --context AppDbContext
```

###### _Если вы внесли изменения в базу данных и вам необходимо обновить контекст и модели, то достаточно еще раз
выполнить ту-же самую команду, но с флагом `--Force` и тогда все классы автоматически обновятся_

_Консоль диспетчера пакетов_

```powershell
Scaffold-DbContext "Server=localhost;Database=имя_вашей_бд;TrustServerCertificate=True;User Id=логин;Password=пароль" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -ContextDir Data -Context AppDbContext -Force
```

_Терминал_

```bash
dotnet ef dbcontext scaffold "Server=localhost;Database=имя_вашей_бд;TrustServerCertificate=True;User Id=логин;Password=пароль" Microsoft.EntityFrameworkCore.SqlServer --output-dir Models --context-dir Data --context AppDbContext --force
```

_Из этих команд наглядно видно что является аргументов, а что опциональным параметром:_

* `"Server=localhost;Database=имя_вашей_бд;TrustServerCertificate=True;User Id=логин;Password=пароль"` -
  `строка подключения`
* `Microsoft.EntityFrameworkCore.SqlServer` - `провайдер`
* `Models` - `output dir`
* `Data` - `context dir`
* `AppDbContext` - `context`

## Обзор сгенерированных классов

Теперь когда классы моделей и контекста сгенерированы важно понять для чего мы их создавали и как их использовать.

### Models

В папке `Models` находятся **модели данных**, то есть наши таблицы из БД, но на языке C#. **Модели данных** нужны для
того, чтобы задать тип данных объектам возвращаемыми базой данных. Главное приемущество в этом то, что **объекты базы
данных** становятся **объектами C#**, а значит имеют все то-же самое, что и любые другие объекты в C#.
Это повышает согласованность и безопасность кода.

Атрибуты таблиц в модели данных представляются как обычные **автосвойства**, а вшение ключи как **virtual
автосвойства** с типом данных **объект другой таблицы**. Благодаря таким virtual ссылкам мы можем обратиться к атрибуту
который является другой связной таблицей

```csharp
namespace DemExam.Desktop.Models;

public partial class User
{
    public int Id { get; set; } // Идентификатор

    public int UserRole { get; set; } // Атрибут INT NOT NULL

    public int UserStatus { get; set; }

    public string LastName { get; set; } = null!; // Атрибут VARCHAR NOT NULL

    public string FirstName { get; set; } = null!;

    public string? Patronymic { get; set; } // Атрибут VARCHAR (допускает NULL)

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual UserRole UserRoleNavigation { get; set; } = null!; // Внешний ключ (один из 1:М)

    public virtual UserStatus UserStatusNavigation { get; set; } = null!;
}

```

```csharp
namespace DemExam.Desktop.Models;

public partial class UserRole
{
    public int Id { get; set; } // Идентификатор
 
    public string Name { get; set; } = null!; // Атрибут VARCHAR NOT NULL

    public virtual ICollection<User> Users { get; set; } = new List<User>(); // Внешний ключ (многие из 1:М)
}

```

### Data

Контекст данных отвечает за доступ к БД через модели. Он забирает на себя большую часть рутинного кода работы с базой
данных. Также он отвечает за настройку базы данных: можно писать конфигурации для таблиц, а потом применять их в SQL БД,
такой подход называется **миграции**, он удобнее чем Scaffold, потому что позволяет разрабатывать бизнес-логику
параллельно с проектированием таблиц, но требует большего понимания и кода. Знать об этом полезно, но совсем
необязательно.

```csharp
using ...

namespace DemExam.Desktop.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<User> Users { get; set; } // Автосвойство = Таблица

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<UserStatus> UserStatuses { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) // Метод соединения с БД (хранить строку подключения в коде крайне небезопасно, но для дем экзамена проблем не вызовет)
         => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=имя_вашей_бд;Username=логин;Password=пароль");

    protected override void OnModelCreating(ModelBuilder modelBuilder) // Метод создания базы данных из кода
    {
        modelBuilder.Entity<User>(entity => // Обращение к таблице
        {
            entity.HasKey(e => e.Id).HasName("users_pkey"); // PRIMARY KEY

            entity.ToTable("users"); // CREATE TABLE

            entity.HasIndex(e => e.Login, "users_login_key").IsUnique(); // UNIQUE

            entity.Property(e => e.Id).HasColumnName("id"); 
            entity.Property(e => e.FirstName) // first_name VARCHAR(50)
                .HasMaxLength(50)
                .HasColumnName("first_name");
            entity.Property(e => e.LastName)
                .HasMaxLength(50)
                .HasColumnName("last_name");
            entity.Property(e => e.Login)
                .HasMaxLength(20)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(50)
                .HasColumnName("password");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(50)
                .HasColumnName("patronymic");
            entity.Property(e => e.UserRole).HasColumnName("user_role"); 
            entity.Property(e => e.UserStatus).HasColumnName("user_status");

            entity.HasOne(d => d.UserRoleNavigation).WithMany(p => p.Users) // REFERENCES user_roles (id) 
                .HasForeignKey(d => d.UserRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_user_role_fkey");

            entity.HasOne(d => d.UserStatusNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.UserStatus)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_user_status_fkey");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_roles_pkey");

            entity.ToTable("user_roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        modelBuilder.Entity<UserStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("user_statuses_pkey");

            entity.ToTable("user_statuses");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(20)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}

```

# Dependency Injection

**Dependency Injection (DI)** - это паттерн проектирования суть которого создать общий для всего
приложения **контейнер**, где регистрируются все компоненты.
_Killer Feature_ паттерна - это **управление жизненным циклом** компонентов.
Существуют сервисы, которые должны хранить состояние в течении всей жизни приложения, они инициализируются один раз и
потом этот один и тот-же объект получают все классы, а бывают компоненты с одним **Instance** на один запрос,
такие объекты инициализируются каждый раз когда к ним обращаются. Если бы мы контролировали жизненный цикл каждого
объекта вручную, то нам приходилось бы писать new для каждого класса в приложении, в случае с Singleton объектами нам
пришлось бы передавать его во все классы, создавая дерево из состояний. Такой код сложен в отладке и поддержке из-за
сильной связанности.
Использование такого подхода необязательно на дем экзамене, но я могу его рекомендовать, потому что тогда у вас будет
централизованное управление всеми экземплярами компонентов в приложении. При том времени на реализацию такого паттерна
тратиться совсем мало зато бонусов он дает невероятно много.

_Пространство имен `Microsoft.Extensions.DependencyInjection` по умолчанию подключено в проекты на **.NET 8.0** и выше,_
_но если вдруг его у вас нет, полезно знать как его подключить:_

```bash
dotnet add package Microsoft.Extensions.DependencyInjection --version 8.0.0
```

## Жизненный цикл

Как я и писал выше, у сервисов может быть разный **жизненный цикл**. Одни сервисы должны жить пока живет приложение,
а другие живут только пока к ним обращаются. Интерфейс `IServiceCollection` предоставляет удобные методы для регистрации
сервисов с разным жизненным циклом:

* Transient (`AddTransient()`) - новый экземпляр создается при каждом запросе, _подходит для сервисов не имеющих
  состояние_
* Scoped (`AddScoped()`) - один экземпляр на область (обычно HTTP-запрос), ~~_нам не нужен_~~, _пока нужен для сервиса
  навигации_
* Singleton (`AddSingleton()`) - один экземпляр на все приложение, _подходит для сервисов с состоянием_

## Как регистрировать сервисы?

Зависимости обычно регистрируются в точке входа в программу (_класс `Program`/`App`_), а тип, который регистрирует их,
реализует IServiceCollection. Для создания **DI** контейнера (_для последующего извлечения сервисов из него_)
нужен тип ServiceProvider. Ниже пример регистрации сервисов в нашем приложении:

```csharp
using ...

namespace DemExam.Desktop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider; // Поле для создания ServiceProvider

    public App()
    {
        var services = new ServiceCollection(); // Инициализация коллекции сервисов
        ConfigureServices(services); // Регистрация сервисов в коллекции
        _serviceProvider = services.BuildServiceProvider(); // Создание объекта ServiceProvider
    }

    // Метод для регистрации сервисов
    private void ConfigureServices(IServiceCollection services) 
    {
        // Строка подключения к БД 
        var connectionString = "Host=localhost;Port=5432;Database=имя_вашей_бд;Username=логин;Password=пароль";
        
        // Data
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));

        // Services
        services.AddScoped<INavigationService, NavigationService>(); // Scoped потому что начинает жить после Авторизации

        // ViewModels
        services.AddTransient<AdminViewModel>(); // Transient потому что живет только пока открыта страница Администратора

        // Views
        services.AddSingleton<MainWindow>();    // Singleton потому что это главное окно приложения, пока живет оно - живет приложение.
        services.AddTransient<LoginWindow>();   // Используем Transient для всех окон и страниц (кроме MainWindow) 
        services.AddTransient<CaptchaWindow>(); // так как их состояние нам нужно, пока они открыты.
        services.AddTransient<AdminView>();     
    }
}

```

## Как доставать сервисы из DI?

Для того чтобы использовать сервис в других достаточно указать его как параметр в конструкторе класса, а **DI**
сам подставит параметр при инициализации:

```csharp
using ...

namespace DemExam.Desktop.Views;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly INavigationService _navigationService; // Поле для использования сервиса в классе

    public MainWindow(INavigationService navigationService) // Конструктор с параметром
    {
        InitializeComponent();
        _navigationService = navigationService;             // Инициализация поля с состоянием сервиса из DI
    }
}

```

Это называется **внедрение зависимостей через конструктор**.
Но есть и другой способ получения сервиса из DI:

```csharp
using ...

namespace DemExam.Desktop;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly ServiceProvider _serviceProvider; // Поле ServiceProvider для получения сервисов из DI
    
    ...
        
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Получение NavigationService из DI через ServiceProvider
        var navigationService = _serviceProvider.GetRequiredService<INavigationService>();

        // Использование сервиса
        navigationService.RegisterView<AdminView, AdminViewModel>();                        

        // Получение LoginWindow из DI через ServiceProvider
        var loginWindow = _serviceProvider.GetRequiredService<LoginWindow>();
        
        // Использование окна логина
        loginWindow.Show(); 
    }
}
```

```csharp
using ...

namespace DemExam.Desktop.Views;

public partial class LoginWindow : Window
{
    private readonly IServiceProvider _serviceProvider; // Поле ServiceProvider для получения сервисов из DI

    public LoginWindow(AppDbContext context, IServiceProvider serviceProvider)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider; // Получение ServiceProvider из DI
    }
    
    private async void LoginButton_OnClick(object sender, RoutedEventArgs e)
    {
        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>(); // Получение MainWindow из DI через ServiceProvider 
        mainWindow.Show(); // Использование MainWindow

        Close();
    }
}
```

Второй подход рекомендуется использовать крайне редко, так как это повышает связность между классами.
Нужно это только если мы хотим **динамически создавать объекты в run-time**, во всех остальных случаях лучше
использовать **внедрение зависимостей через конструктор**.

# MVVM

**Model-View-ViewModel (MVVM)** - это современный подход к созданию клиентских приложений. Основная цель подхода -
разделить логику работы с данными и отображение данных. Эта архитектура считается эталонной и реализуется повсеместно.
В **.NET** есть библиотека предоставляющая удобные абстракции для генерации кода **MVVM**. Называется она
`CommunityToolkit.Mvvm`.

_Для решения демонстрационного экзамена использовать эту архитектуру и библиотеку абсолютно необязательно и может даже
навредить
если вы неподготовленный студент, но в руках знающего человека - это потрясающий инструмент, который может сильно
упростить жизнь_

## Model

**Model** - это модель данных которая является объектом для отображения. Это и есть наши модели
которые мы сгенерировали из базы данных. Нужны модели для описания **типа данных** который будет
использоваться нашей логикой и представлением.

```csharp
namespace DemExam.Desktop.Models;

public class User
{
    public int Id { get; set; }

    public int UserRole { get; set; }

    public int UserStatus { get; set; }

    public string LastName { get; set; } = null!;

    public string FirstName { get; set; } = null!;

    public string? Patronymic { get; set; }

    public string Login { get; set; } = null!;

    public string Password { get; set; } = null!;

    public virtual UserRole UserRoleNavigation { get; set; } = null!;

    public virtual UserStatus UserStatusNavigation { get; set; } = null!;
}

```

_Напомню, что эти модели мы пишем не сами, а генерируем их из уже существующих таблиц из базы данных_

## ViewModel

**ViewModel** - мост между **моделью** и **представлением**. Хранит в себе поля и методы используемые в представлении.
Отвечает за подготовку данных к представлению.

```csharp
using ...

namespace DemExam.Desktop.ViewModels;

// Для генерации кода и использования атрибутов класс ViewModel обязательно нужно отметить как partial
public partial class CreateEditUserViewModel(AppDbContext context, INavigationService navigationService)
    : ViewModelBase(context, navigationService), IParameterReceiver
{
    // Атрибут [ObservableProperty] помечает поле как используемое во View.
    // Генерерует из него свойство для использования в Binding.
    [ObservableProperty] private bool _isEditMode;

    [ObservableProperty] private ObservableCollection<UserRole> _roles = [];

    [ObservableProperty] private UserRole? _selectedRole;

    [ObservableProperty] private UserStatus? _selectedStatus;

    [ObservableProperty] private ObservableCollection<UserStatus> _statuses = [];
    
    [ObservableProperty] private User _user = null!;

    public async Task OnNavigatedToAsync(object? parameter)
    {
        await LoadRolesAndStatusesAsync();

        if (parameter is int userId)
        {
            await LoadUser(userId);
            IsEditMode = true;
            Title = "Изменить пользователя";

            SelectedRole = Roles.First(r => r.Id == User.UserRole);
            SelectedStatus = Statuses.First(s => s.Id == User.UserStatus);
        }
        else
        {
            User = new User();
            IsEditMode = false;
            Title = "Добавить нового пользователя";

            SelectedRole = Roles.First();
            SelectedStatus = Statuses.First();
        }
    }

    // Метод частично генерируемый атрибутом [ObservableProperty].
    // Указывает что должно произойти после изменения поля SelectedRole.
    partial void OnSelectedRoleChanged(UserRole? value)
    {
        if (value != null)
            User.UserRole = value.Id;
    }

    partial void OnSelectedStatusChanged(UserStatus? value)
    {
        if (value != null)
            User.UserStatus = value.Id;
    }

    private async Task LoadRolesAndStatusesAsync()
    {
        var roles = await Context.UserRoles.ToListAsync();
        var statuses = await Context.UserStatuses.ToListAsync();

        Roles = new ObservableCollection<UserRole>(roles);
        Statuses = new ObservableCollection<UserStatus>(statuses);
    }

    private async Task LoadUser(int userId)
    {
        try
        {
            User = await Context.Users.FindAsync(userId) ??
                   throw new NotFoundException($"Пользователь с ID: {userId} не найден");
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
    }

    // Атрибут [RelayCommand] помечает метод как команду которая используется во View.
    // Генерирует свойство с суфиксом Command, которое позволяет использовать метод в Binding.
    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(User.FirstName) ||
            string.IsNullOrWhiteSpace(User.LastName) ||
            string.IsNullOrWhiteSpace(User.Login) ||
            string.IsNullOrWhiteSpace(User.Password))
        {
            ErrorMessage = "Заполните все поля!";
            return;
        }

        try
        {
            if (IsEditMode)
                Context.Users.Update(User);
            else
                await Context.Users.AddAsync(User);

            await Context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
            MessageBox.Show(ex.Message);
        }
        finally
        {
            await NavigationService.NavigateToAsync<AdminViewModel>();
        }
    }

    [RelayCommand]
    private void Cancel()
    {
        User = new User();
        Roles.Clear();
        Statuses.Clear();
        NavigationService.NavigateToAsync<AdminViewModel>();
    }
}

```

## View

**View** _(представление)_ - это разметка, которая отображает наши данные. Хранит в себе только элементы графического
интерфейса. Отвечает за то как будут выглядеть наши данные. Для View лучше использовать `UserControl`, а не `Page` или
`Window`.

```xaml
<UserControl x:Class="DemExam.Desktop.Views.CreateEditUserView"
             xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             xmlns:controls="clr-namespace:DemExam.Desktop.Controls"
             xmlns:vm="clr-namespace:DemExam.Desktop.ViewModels"
             mc:Ignorable="d" d:DataContext="{d:DesignInstance {x:Type vm:CreateEditUserViewModel} }">
             <!-- В DataContext необходимо установить ViewModel для этого View, чтобы использовать подсказки в Binding -->

    <ScrollViewer Margin="5">
        <StackPanel MaxWidth="300">
            <TextBlock Text="{Binding Title}" Style="{StaticResource TitleTextBlockStyle}" />

            <StackPanel Style="{StaticResource FormStackPanelStyle}">
                <!-- Связываем наши поля для отображения во ViewModel с помощью Binding -->
                <controls:InputControl Caption="Фамилия:" Text="{Binding User.LastName}" Margin="5" />
                <controls:InputControl Caption="Имя:" Text="{Binding User.FirstName}" Margin="5" />
                <controls:InputControl Caption="Отчество:" Text="{Binding User.Patronymic}" Margin="5" />
                <controls:InputControl Caption="Логин:" Text="{Binding User.Login}" Margin="5" />
                <controls:InputControl Caption="Пароль:" Text="{Binding User.Password}" Margin="5" />

                <TextBlock Text="Роль" Margin="5,10,10,5" />
                <ComboBox ItemsSource="{Binding Roles}"
                          DisplayMemberPath="Name"
                          SelectedItem="{Binding SelectedRole}" />

                <TextBlock Text="Статус" Margin="5,10,10,5" />
                <ComboBox ItemsSource="{Binding Statuses}"
                          DisplayMemberPath="Name"
                          SelectedItem="{Binding SelectedStatus}" />
            </StackPanel>

            <TextBlock Text="{Binding ErrorMessage}" Style="{StaticResource ErrorTextBlockStyle}" />

            <StackPanel Style="{StaticResource HorizontalButtonPanelStyle}">
                <!-- Связываем наши команды для выполнения с помощью Binding -->
                <Button Content="Сохранить" Margin="5" Command="{Binding SaveCommand}" />
                <Button Content="Закрыть" Margin="5" Command="{Binding CancelCommand}" />
            </StackPanel>
        </StackPanel>
    </ScrollViewer>
</UserControl>

```

## Регистрация классов

В базовой архитектуре WPF для описания логики используется **code-behind**. Там регистрация ViewModel и View не
требуется, так как файл `*.xaml` и `*.xaml.cs` являются описанием одного и того же компонента (они являются одним и
тем же классом). Здесь же, с точки зрения языка, и ViewModel, и View являются разными классами. Поэтому необходимо
вручную связывать нашу логику и представление с помощью поля `DataTemplate`.

```xaml
<Window x:Class="DemExam.Desktop.Views.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
        xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
        xmlns:vm="clr-namespace:DemExam.Desktop.ViewModels"
        xmlns:views="clr-namespace:DemExam.Desktop.Views"
        xmlns:services="clr-namespace:DemExam.Desktop.Services"
        mc:Ignorable="d" d:DataContext="{d:DesignInstance {x:Type services:INavigationService}}"
        WindowStartupLocation="CenterScreen"
        Title="MainWindow" Height="500" Width="950">

    <Window.Resources>
        <DataTemplate DataType="{x:Type vm:AuthorizationViewModel}">
            <views:AuthorizationView />
        </DataTemplate>

        <DataTemplate DataType="{x:Type vm:AdminViewModel}">
            <views:AdminView />
        </DataTemplate>

        <DataTemplate DataType="{x:Type vm:CreateEditUserViewModel}">
            <views:CreateEditUserView />
        </DataTemplate>
    </Window.Resources>

    <StackPanel Margin="10">
        <Button Content="Выйти"
                x:Name="ExitButton"
                HorizontalAlignment="Right"
                Margin="0,0,0,10"
                Click="ExitButton_OnClick" />

        <ContentControl Content="{Binding CurrentViewModel}" />
    </StackPanel>
</Window>

```

_Отмечу, что нам не нужно регистрировать модели чтобы их использовать._
