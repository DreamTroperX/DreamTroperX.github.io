namespace Portfolio.Web.Data;

public sealed record BiText(string Uk, string En)
{
    public string Get(bool isUk) => isUk ? Uk : En;
}

public sealed record ContactLink(string Label, string Value, string Href, string Kind, bool IsPlaceholder = false);

public sealed record ProjectItem(
    string Id,
    BiText Title,
    BiText Category,
    BiText Status,
    string StatusKind,
    BiText Summary,
    List<BiText> Highlights,
    List<string> Tags,
    string? LiveDemoRoute = null,
    BiText? DemoButtonLabel = null,
    string? RepoUrl = null,
    bool IsFeatured = false,
    string? PreviewImage = null
);

public sealed record SkillGroup(
    BiText Title,
    string Code,
    List<string> Items
);

public sealed record TimelineItem(
    string Period,
    BiText Title,
    BiText Organization,
    BiText Description,
    string? Badge = null,
    string? LinkUrl = null,
    BiText? LinkLabel = null,
    string? CertificateImage = null
);

public sealed record ApproachItem(
    string Index,
    BiText Title,
    BiText Description
);

public static class PortfolioContent
{
    public const string FullNameUk = "Катерина Руденко";
    public const string FullNameEn = "Kateryna Rudenko";
    public const string Monogram = "KR";

    public static readonly List<ContactLink> Contacts =
    [
        new("GitHub", "github.com/DreamTroperX", "https://github.com/DreamTroperX", "github"),
        new("Email", "dreamtroperx@gmail.com", "mailto:dreamtroperx@gmail.com", "email"),
        new("Telegram", "@dreamtroperx", "https://t.me/dreamtroperx", "telegram")
    ];

    public static readonly List<ProjectItem> Projects =
    [
        new(
            Id: "architecture-analyzer",
            Title: new("ArchitectureAnalyzer.UI", "ArchitectureAnalyzer.UI"),
            Category: new("Магістерський проєкт · .NET, Roslyn & ML", "Master's Project · .NET, Roslyn & ML"),
            Status: new("Живий прототип", "Live Prototype"),
            StatusKind: "live",
            Summary: new(
                "Десктопна система, яка автоматично оцінює складність архітектури .NET-проєктів. Я зібрала датасет зі 125 реальних репозиторіїв, витягнула метрики напряму з Roslyn AST і побудувала статистичну модель із пошуком аномалій, кластеризацією та регресією.",
                "Desktop tool that automatically evaluates the architectural complexity of .NET repositories. Built on a dataset of 125 real projects using Roslyn AST metric extraction, anomaly detection, clustering, and regression."
            ),
            Highlights:
            [
                new("Вибірка зі 125 .NET-репозиторіїв (116 після відсіву аномалій при α = 0,005), точність класифікації на LOOCV — 98,28%–99,15%.",
                    "Dataset of 125 real .NET repos (116 after outlier filtering at α = 0.005), achieving 98.28%–99.15% LOOCV accuracy."),
                new("Статистичний пайплайн з нуля: ln(X) / Box-Cox, Z-Score, тест Мардії, еліпсоїд Махаланобіса (χ² = 12,838), детермінований K-Means і множинна лінійна регресія.",
                    "Full statistical pipeline: ln(X) / Box-Cox, Z-Score, Mardia normality test, Mahalanobis ellipsoid (χ² = 12.838), deterministic K-Means, and multiple linear regression."),
                new("У веб-прототипі працює справжній Roslyn AST — можна вставити власний C#-код і порахувати WMC, RFC, LCOM, обсяг Холстеда V та індекс MI.",
                    "The web demo runs real Roslyn AST inside WebAssembly — paste any C# code to calculate WMC, RFC, LCOM, Halstead V, and Maintainability Index.")
            ],
            Tags: ["C#", ".NET 9", "Roslyn AST", "Statistics", "K-Means", "Mahalanobis", "LOOCV", "Regression"],
            LiveDemoRoute: "demo/arch-analyzer",
            DemoButtonLabel: new("Відкрити прототип", "Open Prototype"),
            RepoUrl: null,
            IsFeatured: true
        ),
        new(
            Id: "lakepark-hms",
            Title: new("LakePark — Система управління готелем", "LakePark — Hotel Management System"),
            Category: new("Бакалаврська робота · Web, Bot & PostgreSQL", "B.Sc. Thesis · Web, Bot & PostgreSQL"),
            Status: new("Живий прототип · Впроваджено", "Live Prototype · Implemented"),
            StatusKind: "live",
            Summary: new(
                "Повноцінна система для заміського комплексу Lake Park: вебсайт на Blazor/ASP.NET, Telegram-бот на Python і спільна нормалізована база даних PostgreSQL. Проєкт має офіційний акт впровадження.",
                "Full reservation platform for the Lake Park resort complex: an ASP.NET/Blazor website, a Python Telegram bot, and a shared normalized PostgreSQL database. Supported by an official implementation certificate."
            ),
            Highlights:
            [
                new("Реляційна БД у 3NF (Clients, Rooms, Reservations, Services, ReservationServices) із перевіркою перетину дат бронювання.",
                    "3NF relational schema (Clients, Rooms, Reservations, Services, ReservationServices) with date-overlap validation."),
                new("Окремий Telegram-бот (pyTelegramBotAPI + psycopg2), який пише й читає бронювання з тієї ж PostgreSQL-бази.",
                    "Companion Telegram bot (pyTelegramBotAPI + psycopg2) reading and writing bookings to the same PostgreSQL database."),
                new("У прототипі можна переглянути номери, забронювати дати з перевіркою конфліктів і подивитися структуру таблиць.",
                    "Interactive demo includes room browsing, live booking with conflict checks, and real-time table counters.")
            ],
            Tags: ["C#", "ASP.NET / Blazor", "PostgreSQL", "EF Core", "Python", "Telegram Bot"],
            LiveDemoRoute: "demo/lakepark",
            DemoButtonLabel: new("Відкрити сайт-прототип", "Open Website Prototype"),
            RepoUrl: null,
            IsFeatured: false
        ),
        new(
            Id: "ui-widgets-engine",
            Title: new("Бібліотека UI-компонентів і Regex-рушій", "Custom UI Components & Regex Engine"),
            Category: new("Frontend UI · HTML/CSS/SVG & LLM Parsing", "Frontend UI · HTML/CSS/SVG & LLM Parsing"),
            Status: new("70+ компонентів · Жива галерея", "70+ Components · Live Gallery"),
            StatusKind: "live",
            Summary: new(
                "Колекція з понад 70 власних інтерактивних UI-елементів на чистому HTML, CSS, SVG та Vanilla JS. Спочатку писала їх для перетворення структурованих відповідей LLM на живі картки в реальному часі — кожен компонент працює без жодних фреймворків.",
                "A collection of 70+ interactive micro-UIs built from scratch in HTML, CSS, SVG, and Vanilla JS. Originally created to turn structured LLM output tokens into live visual cards in real time without any UI frameworks."
            ),
            Highlights:
            [
                new("3D-телеметрія, голографічні картки розкладу, інтерактивні чернетки, екрани дзвінків, сканери інвентарю та SVG-фільтри feTurbulence.",
                    "3D telemetry HUDs, holographic schedule cards, click-to-expand drafts, mobile call screens, scanners, and SVG feTurbulence effects."),
                new("Власний протокол структурованих тегів + Regex-парсер, який безпечно перетворює текст на DOM-елементи.",
                    "Custom structured-tag protocol paired with a regex parser that turns raw model text into interactive DOM components."),
                new("У галереї нижче можна поклацати реальні компоненти й одразу відредагувати їхні вхідні токени наживо.",
                    "Click through live working components in the gallery and edit their raw tokens in the built-in regex playground.")
            ],
            Tags: ["HTML5", "CSS3 Animations", "SVG Filters", "Vanilla JS", "Regex", "Prompt Protocols"],
            LiveDemoRoute: "demo/ui-widgets",
            DemoButtonLabel: new("Відкрити галерею UI", "Open UI Gallery"),
            RepoUrl: null,
            IsFeatured: false
        ),
        new(
            Id: "smartcart-ua",
            Title: new("SmartCartUA — AI-помічник покупок і рецептів", "SmartCartUA — AI Grocery & Recipe App"),
            Category: new("Мобільний застосунок + API · .NET MAUI & AI", "Mobile + Web API · .NET MAUI & AI"),
            Status: new("У розробці · Архітектура MVP", "In Progress · MVP Architecture"),
            StatusKind: "wip",
            Summary: new(
                "Кросплатформний мобільний застосунок для порівняння цін, генерації рецептів під бюджет і збору списку покупок в українських супермаркетах (Сільпо, АТБ, Аврора) на Clean Architecture.",
                "Cross-platform mobile app for price comparison, budget-aware AI recipe generation, and smart shopping lists across Ukrainian supermarkets (Silpo, ATB, Aurora) built on Clean Architecture."
            ),
            Highlights:
            [
                new("Чотиримодульна архітектура на C#/.NET: SmartCartUA.Mobile (.NET MAUI + MVVM + SQLite офлайн-кеш), ASP.NET Core Web API, PostgreSQL із pg_trgm та фоновий Scraper Worker (Hangfire / Quartz.NET, HttpClient + Playwright).",
                    "4-module C#/.NET solution: SmartCartUA.Mobile (.NET MAUI, CommunityToolkit.Mvvm, SQLite offline lists), ASP.NET Core Web API, PostgreSQL + pg_trgm, and daily Scraper Worker (Hangfire/Quartz.NET, HttpClient + Playwright)."),
                new("AI-пайплайн із Polly-фолбеком (Gemini Flash → OpenRouter): суворий JSON-контракт рецепту, нечіткий триграмний пошук реальних товарів у БД та нормалізація ціни за кг/л з урахуванням акцій.",
                    "Polly-backed AI fallback chain (Gemini Flash → OpenRouter): strict JSON recipe contract, PostgreSQL trigram product matching, and unit-price normalization prioritizing active store discounts.")
            ],
            Tags: ["C#", ".NET MAUI", "ASP.NET Core", "PostgreSQL", "pg_trgm", "Playwright", "Polly", "Gemini / OpenRouter"],
            LiveDemoRoute: null,
            RepoUrl: null,
            IsFeatured: false
        ),
        new(
            Id: "quest-life",
            Title: new("QuestLife — RPG-трекер звичок із ШІ", "QuestLife — AI RPG Habit Tracker"),
            Category: new("Мобільний + веб застосунок · .NET MAUI & AI", "Mobile + Web App · .NET MAUI & AI"),
            Status: new("У розробці", "In Progress"),
            StatusKind: "wip",
            Summary: new(
                "Кросплатформний трекер звичок, який перетворює рутинні справи на RPG-квести. Написала спільне ядро на C#, яке працює і на мобільних (.NET MAUI Blazor Hybrid), і у браузері (Blazor WebAssembly).",
                "Cross-platform habit tracker turning everyday tasks into RPG quests. Built around a shared C# core powering both mobile (.NET MAUI Blazor Hybrid) and web (Blazor WebAssembly)."
            ),
            Highlights:
            [
                new("Двоетапний AI-майстер (AiQuestWizard): спершу перевіряє, чи не надто абстрактне завдання, ставить уточнення й розбиває його на щоденні мікро-квести через Gemini / OpenRouter API.",
                    "Two-step AiQuestWizard: catches vague goals, asks clarifying questions, and breaks them into daily micro-quests via Gemini / OpenRouter APIs."),
                new("Анімоване SVG «Колесо Фортуни», три гілки навичок персонажа, кімната героя з трофеями та колекція досягнень.",
                    "Animated SVG Wheel of Fortune, three skill-tree branches, virtual hero room with trophies, and collectible achievement cards.")
            ],
            Tags: ["C#", ".NET 8", ".NET MAUI", "Blazor Hybrid", "Gemini API", "OpenRouter"],
            LiveDemoRoute: null,
            RepoUrl: null,
            IsFeatured: false
        ),
        new(
            Id: "unity-tamagotchi",
            Title: new("Тамагочі-аксолотль (2D мобільна гра на Unity)", "Axolotl Tamagotchi (2D Unity Mobile Game)"),
            Category: new("GameDev · Unity & C# (Android)", "GameDev · Unity & C# (Android)"),
            Status: new("Завершено", "Completed"),
            StatusKind: "done",
            Summary: new(
                "2D мобільна гра-тамагочі для Android на Unity. Працювали у парі з ілюстраторкою: я повністю розробила весь C#-код, ігрову логіку, систему збереження стану та перемикання сцен.",
                "2D Android Tamagotchi game built in Unity. Working alongside an artist who drew the visuals, I wrote 100% of the C# gameplay code, persistence system, animations, and scene transitions."
            ),
            Highlights:
            [
                new("Збереження прогресу в JSON (pet.json, NeedsController, DatabaseManager) з фіксацією реального часу (TimeManager), щоб показники сну, їжі, настрою та чистоти оновлювалися між запусками.",
                    "JSON state persistence (pet.json, NeedsController, DatabaseManager) storing real timestamps (TimeManager) so sleep, food, mood, and hygiene update accurately between sessions."),
                new("Інтерактивні анімації взаємодії (ласка, годування, купання, сон), хмарки думок персонажа, перемикач освітлення та керування звуком.",
                    "Interactive care animations (petting, feeding, bath, sleep), pet thought bubbles, lighting toggle, and audio manager.")
            ],
            Tags: ["Unity", "C#", "Android", "JSON Persistence", "2D Animation", "State Machine"],
            LiveDemoRoute: null,
            RepoUrl: null,
            IsFeatured: false,
            PreviewImage: "images/unity_tamagotchi.png"
        ),
        new(
            Id: "it-academy-rpg",
            Title: new("IT Academy RPG (Telegram Mini App)", "IT Academy RPG (Telegram Mini App)"),
            Category: new("Технологічна практика · IT Sprout", "Internship Project · IT Sprout"),
            Status: new("Завершено · 2024", "Completed · 2024"),
            StatusKind: "done",
            Summary: new(
                "Гейміфікований Telegram Mini App для вивчення ІТ-навичок, над яким я працювала під час технологічної практики у фонді IT Sprout («ІТ Паросток»). Гравці обирають ІТ-клас, проходять квести та взаємодіють із менторами.",
                "Gamified Telegram Mini App for learning IT skills built during my 2024 internship at IT Sprout. Users pick an IT career class, complete quests, earn levels, and connect with mentors."
            ),
            Highlights:
            [
                new("Спроєктувала структуру бази даних, ER-модель і навігаційну схему міні-застосунку.",
                    "Designed the relational database schema, entity relationships, and full app navigation flow."),
                new("Реалізувала Telegram-бота на Python (aiogram) із запуском WebApp та базову веб-обгортку Telegram Mini Apps API.",
                    "Built the Python (aiogram) Telegram bot launching the WebApp alongside the Telegram Mini Apps frontend integration.")
            ],
            Tags: ["Python", "aiogram", "Telegram Mini App", "SQL", "DB Design", "JavaScript"],
            LiveDemoRoute: null,
            RepoUrl: null,
            IsFeatured: false
        ),
        new(
            Id: "python-ml-stats",
            Title: new("Python: ML-класифікація та чисельне моделювання", "Python: ML Classification & Statistical Modeling"),
            Category: new("Data Science · Алгоритми та статистика", "Data Science · Algorithms & Statistics"),
            Status: new("Дослідницькі модулі", "Research Modules"),
            StatusKind: "done",
            Summary: new(
                "Серія практичних модулів на Python, де я реалізовувала математичні та ML-алгоритми руками: від дерев рішень і кредитного скорингу до багатовимірного перетворення Бокса-Кокса та 3D-візуалізації метрик.",
                "Collection of hands-on Python data science and numerical modeling scripts — from credit-scoring decision trees to multivariate Box-Cox optimization and 3D metric plotting."
            ),
            Highlights:
            [
                new("Кредитний скоринг і класифікація: підготовка табличних даних, дерева рішень, перевірка якості моделей.",
                    "Credit-scoring classification: tabular feature preparation, decision trees, and model validation."),
                new("Багатовимірна статистика (NumPy / SciPy): пошук оптимальних λ Бокса-Кокса, оцінка викидів, бенчмарки матричних обчислень і СЛАР.",
                    "Multivariate statistics (NumPy / SciPy): Box-Cox maximum-likelihood λ optimization, outlier analysis, and linear algebra benchmarks.")
            ],
            Tags: ["Python", "NumPy", "Pandas", "SciPy", "Matplotlib", "Decision Trees"],
            LiveDemoRoute: null,
            RepoUrl: null,
            IsFeatured: false
        ),
        new(
            Id: "go-bot-and-tools",
            Title: new("Go Telegram-бот та 3D-переглядач моделей", "Go Telegram Bot & 3D Mesh Viewer"),
            Category: new("Backend утиліти · Go & Python", "Backend & Graphics Tools · Go & Python"),
            Status: new("Пет-проєкти", "Side Projects"),
            StatusKind: "done",
            Summary: new(
                "Невеликі технічні утиліти на різних мовах поза основним .NET-стеком: легкий бот сповіщень і генерації кодів підтвердження на Go та десктопний переглядач 3D OBJ-моделей на Python.",
                "Compact technical tools built outside my main .NET stack: a lightweight notification & verification-code Telegram bot in Go and a 3D .obj mesh viewer in Python."
            ),
            Highlights:
            [
                new("Go-бот із конфігурацією через Viper, логуванням у файл (Logrus) та масовою розсилкою по списку chat ID.",
                    "Go bot using Viper config loading, Logrus file logging, and multi-chat verification message dispatch."),
                new("Досвід роботи з комп'ютерною графікою: парсинг геометрії .obj, рендеринг 3D-сіток у Python та проєкти на Java/Maven.",
                    "Hands-on graphics work: .obj geometry parsing and 3D wireframe/mesh rendering in Python plus Java/Maven coursework.")
            ],
            Tags: ["Go", "Telegram API", "Viper", "Logrus", "Python", "3D Graphics", "Java"],
            LiveDemoRoute: null,
            RepoUrl: null,
            IsFeatured: false
        )
    ];

    public static readonly List<SkillGroup> SkillGroups =
    [
        new(
            Title: new("Мови та фреймворки", "Languages & Frameworks"),
            Code: "01 // DEV",
            Items: ["C# / .NET 8–10", "Blazor (WASM & Server)", "ASP.NET Core", ".NET MAUI", "Unity (C#)", "Python", "SQL / PostgreSQL", "HTML5 / CSS3 / JS", "ocStore / OpenCart", "Go (basics)", "Java & C++"]
        ),
        new(
            Title: new("Data Science, ML і статистика", "Data Science, ML & Statistics"),
            Code: "02 // DATA & ML",
            Items: ["NumPy / Pandas / SciPy", "Box-Cox / ln(X) / Z-Score", "Mahalanobis Distance", "K-Means Clustering", "Multiple Linear Regression", "LOOCV & Silhouette", "Decision Trees", "Anomaly Detection"]
        ),
        new(
            Title: new("Бази даних і статичний аналіз", "Databases & Static Analysis"),
            Code: "03 // DATA & AST",
            Items: ["Relational DB Design (3NF)", "EF Core", "PostgreSQL / pg_trgm", "SQLite", "Roslyn API (AST)", "CK Metrics (WMC/RFC/LCOM)", "Halstead & Maintainability Index"]
        ),
        new(
            Title: new("AI-інтеграції та робочі інструменти", "AI Integration & Tooling"),
            Code: "04 // AI & TOOLS",
            Items: ["Gemini & OpenRouter APIs", "Polly Fallback Policies", "Structured Prompts & JSON", "Regex Output Parsing", "Playwright / Scraping", "Telegram Bots & Mini Apps", "JetBrains Rider & PyCharm", "Git & GitHub Actions"]
        )
    ];

    public static readonly List<TimelineItem> EducationAndAchievements =
    [
        new(
            Period: "2025 — 2026",
            Title: new("Магістратура (121 ІПЗ) та наукові конференції", "M.Sc. in Software Engineering & Conferences"),
            Organization: new("НУК ім. Адмірала Макарова · 2 наукові публікації", "Admiral Makarov NUS · 2 Conference Publications"),
            Description: new(
                "Дослідження автоматизованого оцінювання складності ОО-архітектури .NET-застосунків. Апробація та публікація тез на 26-й Всеукраїнській науково-технічній конференції в ОНТУ (м. Одеса, 2026) та VII Міжнародній конференції ITMAS-2026 (м. Миколаїв, 2026), а також конкурсна наукова робота.",
                "Research on automated complexity evaluation of .NET OO architectures. Presented and published papers at the 26th All-Ukrainian Conference at ONTU (Odesa, 2026) and the VII International Conference ITMAS-2026 (Mykolaiv, 2026), plus a national student research competition paper."
            ),
            Badge: "M.Sc. · ITMAS"
        ),
        new(
            Period: "2025 — 2026",
            Title: new("ICPC — Міжнародна студентська олімпіада з програмування", "ICPC — International Collegiate Programming Contest"),
            Organization: new("Команда NUS_RAM_Eaters · Honorable Mention", "Team NUS_RAM_Eaters · Honorable Mention"),
            Description: new(
                "Участь у командних олімпіадах ICPC у складі команди NUS_RAM_Eaters (НУК). Certificate of Achievement (Honorable Mention) на The 2026 ICPC 1/8 Final / 2025 ICPC Ukraine National Programming Contest (Southern Region, I Stage).",
                "Competed in ICPC collegiate algorithmic contests with team NUS_RAM_Eaters (NUS). Awarded Certificate of Achievement (Honorable Mention) at The 2026 ICPC 1/8 Final / 2025 ICPC Ukraine Southern Region Stage I."
            ),
            Badge: "ICPC",
            LinkUrl: "images/icpc_2025_certificate.jpg",
            LinkLabel: new("Відкрити сертифікат ICPC", "View ICPC Certificate"),
            CertificateImage: "images/icpc_2025_certificate.jpg"
        ),
        new(
            Period: "Комерційний досвід",
            Title: new("Приватні веб-проєкти (NDA)", "Commercial Web Projects (NDA)"),
            Organization: new("Acryloff (ocStore) · Система обміну валют", "Acryloff (ocStore) · Currency Exchange Management"),
            Description: new(
                "Два приватні комерційні замовлення (без публікації вихідного коду через NDA): розробка сайту на ocStore для виробника акрилових виробів Acryloff та розробка вебсайту і системи управління для компанії з обміну валют.",
                "Two private client projects (source code under NDA): an ocStore e-commerce website for acrylic manufacturer Acryloff, and a web portal & internal management system for a currency exchange business."
            ),
            Badge: "Commercial · NDA"
        ),
        new(
            Period: "2024",
            Title: new("Технологічна практика · Telegram Mini App", "Technology Internship · Telegram Mini App"),
            Organization: new("IT Sprout («ІТ Паросток»)", "IT Sprout Foundation"),
            Description: new(
                "Проєктувала базу даних, навігаційну схему та модулі Telegram-бота (aiogram) для освітнього RPG-мінізастосунку IT Academy RPG.",
                "Designed the relational database, navigation schema, and Python (aiogram) Telegram bot modules for the gamified IT Academy RPG mini-app."
            ),
            Badge: "Practice"
        ),
        new(
            Period: "2021 — 2025",
            Title: new("Бакалаврат · 121 «Інженерія програмного забезпечення»", "B.Sc. in Software Engineering (121)"),
            Organization: new("НУК ім. Адмірала Макарова", "Admiral Makarov NUS"),
            Description: new(
                "Дипломна система управління готелем LakePark (ASP.NET/Blazor, Python Telegram-бот і PostgreSQL) отримала офіційний акт практичного впровадження.",
                "Bachelor's thesis LakePark Hotel Management System (ASP.NET/Blazor, Python Telegram bot, and PostgreSQL) backed by an official practical implementation certificate."
            ),
            Badge: "B.Sc."
        ),
        new(
            Period: "2019 — 2020",
            Title: new("Призерка обласного етапу Всеукраїнських олімпіад з інформатики та ІТ", "Regional Prize-Winner — National Informatics & IT Olympiads"),
            Organization: new("Миколаївська область · м. Вознесенськ", "Mykolaiv Region · Voznesensk"),
            Description: new(
                "Призові місця на обласному етапі Всеукраїнських олімпіад з інформатики та інформаційних технологій (2019–2020 н.р., Руденко Катерина, Вознесенськ).",
                "Prize-winning placements at the regional round of the All-Ukrainian Olympiads in Informatics and Information Technologies (2019–2020 academic year)."
            ),
            Badge: "Olympiad",
            LinkUrl: "https://it.moippo.mk.ua/konkursy-olimpiady-turniry/olimpiady/vseukrainska-olimpiada-z-informaty/",
            LinkLabel: new("Офіційні результати (МОІППО)", "Official Results (MOIPPO)")
        )
    ];

    public static readonly List<ApproachItem> EngineeringApproach =
    [
        new(
            Index: "01",
            Title: new("Спираюся на дані, а не здогадки", "Data Over Guesswork"),
            Description: new(
                "Якщо модель або метрика виглядає гарно, я все одно перевіряю її на викиди, нормальність розподілу й крос-валідацію — саме так народжуються надійні рішення.",
                "Even when a metric looks promising, I check outliers, distributions, and cross-validation first so the conclusions actually hold up."
            )
        ),
        new(
            Index: "02",
            Title: new("Проєктую під реальні задачі", "Built for Real Workflows"),
            Description: new(
                "Досвід роботи з обліком у малому бізнесі та приватними комерційними замовленнями навчив мене робити схеми БД і інтерфейси зрозумілими для звичайних людей.",
                "Hands-on experience with small-business operations and commercial client work taught me to keep database schemas and UIs clear for everyday users."
            )
        ),
        new(
            Index: "03",
            Title: new("Поєдную бекенд, ШІ та живий UI", "Bridging Backend, AI & UI"),
            Description: new(
                "Мені однаково цікаво проєктувати SQL-таблиці, налаштовувати фолбек-ланцюжки для LLM API та верстати нестандартні інтерактивні компоненти на чистому CSS/SVG.",
                "I enjoy working across the stack — from SQL schemas and resilient LLM API fallback chains to custom interactive CSS/SVG interfaces."
            )
        ),
        new(
            Index: "04",
            Title: new("Англійська", "English"),
            Description: new(
                "Спокійно читаю документацію, наукові статті й дивлюся технічні доповіді в оригіналі (B2); розмовна зараз на рівні B1, продовжую підтягувати.",
                "Comfortable reading technical docs, papers, and watching talks without translation (B2); spoken English is B1 and actively improving."
            )
        )
    ];
}
