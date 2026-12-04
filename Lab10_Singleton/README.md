# Лабораторна робота №10

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Патерн Singleton: контроль єдиного екземпляра в системі  
**Виконав:** Льовочкін Андрій Русланович  
**Група:** Кіб-1-23-4.0д

## Мета роботи

Дослідити шаблон Singleton, механізм створення єдиного екземпляра та його застосування для керування рахунком, аудіо і налаштуваннями гри. Перевірити збереження стану при імітації переходу між сценами і відновлення налаштувань між запусками застосунку.

## Середовище та особливості реалізації

Використано Visual Studio Code, C# та .NET 8.0. Завдання адаптовано до консольного застосунку, а не виконано у Unity. Кнопки, завантаження сцен та відтворення аудіо імітуються програмними викликами й повідомленнями. Замість PlayerPrefs застосовано JSON-файл. Unity, MonoBehaviour, Awake, DontDestroyOnLoad та реальне відтворення звуку не тестувалися. Згенеровані макети Unity нижче є лише ілюстраціями можливої реалізації і не підтверджують її запуск.

## Запуск

У каталозі `Lab10_Singleton`:

```powershell
dotnet run
dotnet run -- --load-settings
```

Другу команду слід виконувати після першої, щоб файл `settings.json` уже існував.

## Теоретичні відомості

Singleton належить до породжувальних патернів. Він обмежує створення екземплярів класу і забезпечує спільну точку доступу до єдиного об'єкта. У класичній реалізації C# приватний конструктор унеможливлює звичайне створення об'єктів через `new` поза класом, а статична властивість `Instance` повертає спільний екземпляр. `Lazy<T>` забезпечує відкладену та за замовчуванням потокобезпечну ініціалізацію; це не означає автоматичної потокобезпечності всіх методів менеджера.

## Структура проєкту

| Файл | Призначення |
|---|---|
| [Scripts/GameManager.cs](Scripts/GameManager.cs) | Єдиний менеджер рахунку |
| [Scripts/GameUI.cs](Scripts/GameUI.cs) | Імітація кнопок |
| [Scripts/SceneManager.cs](Scripts/SceneManager.cs) | Моделювання переходу між сценами |
| [Scripts/AudioManager.cs](Scripts/AudioManager.cs) | Єдиний менеджер стану аудіо |
| [Scripts/SettingsManager.cs](Scripts/SettingsManager.cs) | Збереження та завантаження конфігурації |
| [Lab10_Singleton.cs](Lab10_Singleton.cs) | Основна демонстрація |
| [IndependentTasks.cs](IndependentTasks.cs) | Самостійна робота |
| [Program.cs](Program.cs) | Точка входу |
| `settings.json` | Файл, що створюється під час виконання |

## Хід виконання

### 1. GameManager та контроль єдиного екземпляра

Приватний конструктор і статичне поле `Lazy<GameManager>` забезпечують спільний менеджер. Методи `AddScore`, `ResetScore` і `ShowScore` працюють зі спільною властивістю `Score`. Перевірку ідентичності реалізовано за допомогою `ReferenceEquals`.

```csharp
public sealed class GameManager
{
    private static readonly Lazy<GameManager> instance =
        new Lazy<GameManager>(() => new GameManager());
    public static GameManager Instance => instance.Value;
    public int Score { get; private set; }

    private GameManager()
    {
        Score = 0;
        Console.WriteLine("[GameManager] Instance created.");
    }

    public void AddScore(int value)
    {
        Score += value;
        Console.WriteLine("Score added: +" + value);
    }

    public void ResetScore()
    {
        Score = 0;
        Console.WriteLine("Score reset.");
    }

    public void ShowScore()
    {
        Console.WriteLine("Current score: " + Score);
    }
}
```

### 2. Імітація UI та переходів між сценами

Клас `GameUI` звертається до спільного менеджера через `GameManager.Instance`. Клас `SceneManager` створює новий об'єкт інтерфейсу під час кожного виклику `LoadScene`, не створюючи нового менеджера.

```csharp
public class GameUI
{
    public void AddScoreButton()
    {
        Console.WriteLine("[UI] Add score button pressed.");
        GameManager.Instance.AddScore(10);
    }
    public void BonusButton()
    {
        Console.WriteLine("[UI] Bonus button pressed.");
        GameManager.Instance.AddScore(50);
    }
    public void ShowScoreButton()
    {
        Console.WriteLine("[UI] Show score button pressed.");
        GameManager.Instance.ShowScore();
    }
    public void ResetButton()
    {
        Console.WriteLine("[UI] Reset button pressed.");
        GameManager.Instance.ResetScore();
    }
}

public class SceneManager
{
    public GameUI LoadScene(string sceneName)
    {
        Console.WriteLine("Loading scene: " + sceneName);
        GameManager manager = GameManager.Instance;
        Console.WriteLine("GameManager is available.");
        Console.WriteLine("Saved score: " + manager.Score);
        return new GameUI();
    }
}
```

```mermaid
flowchart TD
    A[Scene Level_1: GameUI] --> G[GameManager.Instance]
    B[Scene Level_1: новий GameUI] --> G
    C[Scene Level_2: GameUI] --> G
    G --> D[Спільний Score]
```

Після двох додавань по 10 та бонусу 50 рахунок становить 70. Під час повторного завантаження Level_1 значення не змінюється; після додавання 10 у Level_2 воно дорівнює 80. Це перевірка в межах одного процесу .NET, а не фактичної зміни сцен Unity.

### 3. AudioManager

Окремий Singleton зберігає назву композиції, рівень гучності та логічний стан відтворення. Метод `SetVolume` обмежує значення діапазоном 0–100. Звук не відтворюється фізично.

```csharp
public sealed class AudioManager
{
    private static readonly Lazy<AudioManager> instance =
        new Lazy<AudioManager>(() => new AudioManager());
    public static AudioManager Instance => instance.Value;
    public int Volume { get; private set; }
    public string CurrentTrack { get; private set; }
    public bool IsPlaying { get; private set; }

    private AudioManager()
    {
        Volume = 100;
        CurrentTrack = "None";
        IsPlaying = false;
        Console.WriteLine("[AudioManager] Instance created.");
    }
    public void PlayMusic(string track)
    {
        CurrentTrack = track;
        IsPlaying = true;
        Console.WriteLine("Playing music: " + track);
    }
    public void SetVolume(int volume)
    {
        Volume = Math.Clamp(volume, 0, 100);
        Console.WriteLine("Music volume: " + Volume + "%");
    }
    public void StopMusic()
    {
        IsPlaying = false;
        Console.WriteLine("Music stopped.");
    }
    public void ShowInfo()
    {
        Console.WriteLine("Current track: " + CurrentTrack);
        Console.WriteLine("Volume: " + Volume + "%");
        Console.WriteLine("Is playing: " + IsPlaying);
    }
}
```

## Самостійна робота: SettingsManager

Створено клас даних `GameSettings` та єдиний менеджер конфігурації. Методи `Save` і `Load` записують та читають файл JSON через `System.Text.Json`. У навчальному прикладі не реалізовано обробку пошкодженого JSON чи помилок доступу до файлу.

```csharp
using System;
using System.IO;
using System.Text.Json;

public class GameSettings
{
    public int Volume { get; set; } = 100;
    public string GraphicsQuality { get; set; } = "Medium";
    public bool Fullscreen { get; set; } = false;
}

public sealed class SettingsManager
{
    private static readonly Lazy<SettingsManager> instance =
        new Lazy<SettingsManager>(() => new SettingsManager());
    public static SettingsManager Instance => instance.Value;
    private readonly string filePath = "settings.json";
    public GameSettings Settings { get; private set; }

    private SettingsManager()
    {
        Settings = new GameSettings();
        Console.WriteLine("[SettingsManager] Instance created.");
    }
    public void SetVolume(int volume)
    {
        Settings.Volume = Math.Clamp(volume, 0, 100);
    }
    public void SetGraphics(string quality)
    {
        Settings.GraphicsQuality = quality;
    }
    public void SetFullscreen(bool fullscreen)
    {
        Settings.Fullscreen = fullscreen;
    }
    public void Save()
    {
        string json = JsonSerializer.Serialize(Settings,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
        Console.WriteLine("Settings saved successfully.");
    }
    public void Load()
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            Settings = JsonSerializer.Deserialize<GameSettings>(json)
                       ?? new GameSettings();
            Console.WriteLine("Settings loaded successfully.");
        }
        else
        {
            Console.WriteLine("Settings file not found.");
        }
    }
    public void ShowSettings()
    {
        Console.WriteLine("Volume: " + Settings.Volume + "%");
        Console.WriteLine("Graphics: " + Settings.GraphicsQuality);
        Console.WriteLine("Fullscreen: " + Settings.Fullscreen);
    }
}
```

### Взаємодія менеджерів

```mermaid
classDiagram
    class GameManager {
        -Lazy~GameManager~ instance$
        +GameManager Instance$
        +int Score
        +AddScore(int value)
        +ResetScore()
        +ShowScore()
    }
    class AudioManager {
        +AudioManager Instance$
        +int Volume
        +string CurrentTrack
        +bool IsPlaying
        +PlayMusic(string track)
        +SetVolume(int volume)
    }
    class SettingsManager {
        +SettingsManager Instance$
        +Save()
        +Load()
        +ShowSettings()
    }
    class GameSettings {
        +int Volume
        +string GraphicsQuality
        +bool Fullscreen
    }
    class GameUI
    class IndependentTasks
    GameUI ..> GameManager
    SettingsManager --> GameSettings
    IndependentTasks ..> SettingsManager
    IndependentTasks ..> AudioManager
```

```mermaid
flowchart LR
    A[Зміна параметрів] --> B[Save]
    B --> C[settings.json]
    C --> D[Load]
    D --> E[Відновлені параметри]
    E --> F[AudioManager.SetVolume]
```

Приклад формату JSON, відповідний перевіреним значенням:

```json
{
  "Volume": 65,
  "GraphicsQuality": "High",
  "Fullscreen": true
}
```

Точка входу дозволяє окремо перевірити збереження конфігурації між процесами:

```csharp
if (args.Length > 0 && args[0] == "--load-settings")
{
    SettingsManager.Instance.Load();
    SettingsManager.Instance.ShowSettings();
}
else
{
    Lab10_Singleton.Run();
    IndependentTasks.Run();
}
```

Єдиний менеджер зручний для синхронізації спільного стану та централізованої конфігурації. При цьому Singleton не є обов'язковим рішенням: у складніших системах ін'єкція залежностей може зменшувати глобальну зв'язаність та спрощувати тестування.

## Фактичні результати виконання

| Перевірка | Зафіксований результат |
|---|---|
| Початковий рахунок | 0 |
| Рахунок першої сцени | 70 |
| Рахунок після повторного завантаження | 70 |
| Ідентичність GameManager після повторного завантаження | True |
| Рахунок другої сцени | 80 |
| Збереження налаштувань | Settings saved successfully |
| Тимчасові налаштування | 20%, Low, False |
| Відновлені налаштування | 65%, High, True |
| Застосування налаштувань аудіо | 65%, Background Theme, Is playing: True (симуляція) |
| Окремий повторний запуск | 65%, High, True |

Початкові перевірки ідентичності AudioManager та SettingsManager і скидання рахунку не потрапили в надані скріншоти; вони передбачені кодом, але окремо не задокументовані. [Текстовий витяг з фактичних скріншотів](Results/console-output.txt).

![Фактичний скріншот консолі: імітація сцен](Screenshots/01-scene-simulation.png)

*Рисунок 1 — Виконання консольної програми та збереження рахунку під час імітації переходу між сценами.*

![Фактичний скріншот консолі: збереження налаштувань](Screenshots/02-settings-persistence.png)

*Рисунок 2 — Збереження, відновлення налаштувань і повторний запуск програми.*

## Ілюстрації можливої реалізації в Unity

**Обидва зображення створені генеративним ШІ. Це концептуальні макети, а не скріншоти фактично виконаного Unity-проєкту.** Відображені у них панелі, журнали, сцени та значення призначені для пояснення можливого перенесення консольної логіки до Unity.

![Згенерований макет Unity з ігровим інтерфейсом](Illustrations/01-unity-generated-concept.png)

*Рисунок 3 — Згенерована ілюстрація можливого UI, GameManager, AudioManager і SettingsManager.*

![Згенерований макет Unity зі сценою](Illustrations/02-unity-generated-concept.png)

*Рисунок 4 — Згенерована ілюстрація можливої 3D-сцени та інтерфейсу рахунку.*

## Додаткові скріншоти з Unity 6

> Зображення надані користувачем як матеріали окремого спільного тестового запуску скриптів у Unity 6. Вони не є підтвердженням запуску саме наведеного в цьому репозиторії консольного коду. На кадрах можуть бути повідомлення інших лабораторних.

Вивід завантаження налаштувань, рахунку та перевірки єдиного екземпляра. Також видно повідомлення Observer з іншої роботи. Значення налаштувань і рахунку відрізняються від консольного прикладу; цей кадр не підтверджує перевірку переходу між сценами чи PlayerPrefs саме для коду цього репозиторію.

![Загальний вигляд сцени та вивід налаштувань і Singleton.](Screenshots/Unity/08_Lab10_singleton_console.png)

*Загальний вигляд сцени та вивід налаштувань і Singleton.*

![Детальний вигляд консолі з повідомленнями Singleton.](Screenshots/Unity/09_Lab10_console.png)

*Детальний вигляд консолі з повідомленнями Singleton.*

## Контрольні запитання

1. **Для чого використовується Singleton?** Для обмеження кількості екземплярів класу одним і надання спільної точки доступу до нього.
2. **Як контролюється створення екземпляра?** Приватним конструктором, статичним полем і властивістю `Instance`; у цій програмі використано `Lazy<T>`.
3. **Коли Singleton може бути шкідливим?** Коли глобальний стан створює приховані залежності, ускладнює модульне тестування, паралельну роботу і заміну компонентів.
4. **Чим відрізняється Singleton у Unity від класичного C#?** Компоненти `MonoBehaviour` створює рушій, тому типовий контроль дублювання здійснюють в `Awake`, а не приватним конструктором. Для збереження об'єкта між сценами застосовують `DontDestroyOnLoad`.
5. **Як запобігти дублюванню між сценами?** У Unity перевіряти `Instance` в `Awake`, знищувати зайві екземпляри через `Destroy(gameObject)` і позначати оригінальний кореневий об'єкт через `DontDestroyOnLoad(gameObject)`. Цей механізм описано теоретично, без перевірки у рушії.

## Висновки

Реалізовано три Singleton-менеджери на C# та перевірено спільний стан рахунку, збереження конфігурації у JSON і її відновлення між окремими запусками. Продемонстровано принцип централізованого керування ігровими параметрами. Практична частина виконана у консольному середовищі; механізми Unity розглянуто теоретично та проілюстровано згенерованими макетами. Для повної відповідності вихідній методичці необхідне окреме виконання завдання в Unity із реальними скріншотами.
