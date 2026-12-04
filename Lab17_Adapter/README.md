# Лабораторна робота №17

**Дисципліна:** Інженерія програмного забезпечення

**Тема:** Патерн Adapter: забезпечення сумісності між різними системами

**Автор:** Льовочкін Андрій Русланович, Кіб-1-23-4.0д

## Мета, теорія та хід роботи

Мета — забезпечити сумісність старої системи вводу і нової логіки керування без редагування гравця.

1. IInputController задає цільовий інтерфейс; OldInputSystem імітує старий API з окремими станами клавіш. LegacyInputAdapter перетворює їх на знаковий напрямок.
2. Player отримує залежність через інтерфейс. Заміна джерела вводу під час виконання не змінює алгоритм Move().
3. AudioAdapter адаптує PlaySound до PlayWav та відхиляє непідтримуваний формат, не видаючи його за перетворений аудіофайл.
4. Самостійна робота: UnityAudioAdapter і FmodAudioAdapter показують різні інтерфейси відтворення. У прикладі FMOD ім'я файла відображається у шлях події; реальне відтворення потребує налаштованого банку подій.
5. Приклади застосування: в Unity — обгортка старого Input.GetKey за єдиним контрактом вводу; в Unreal — обгортка Enhanced Input за інтерфейсом ігрових команд; у Godot — перетворення Input actions у команди гравця. Це приклади можливих адаптерів, а не твердження про внутрішній код конкретної гри.

## Архітектура

```mermaid
flowchart LR
  Player --> IInputController
  IInputController -.-> LegacyInputAdapter --> OldInputSystem
  IInputController -.-> NewInputSystem
```

## Програмна реалізація

[Класи патерна](Scripts/Patterns.cs) · [Головна програма та перевірки](Program.cs).

```csharp
public interface IInputController { int ReadDirection(); }
// Legacy API reports separate key states.
public sealed class OldInputSystem(bool forward, bool backward)
{
    public bool GetKey(string key) => key switch { "W" => forward, "S" => backward, _ => false };
}
public sealed class LegacyInputAdapter(OldInputSystem input) : IInputController
{
    public int ReadDirection() => (input.GetKey("W") ? 1 : 0) - (input.GetKey("S") ? 1 : 0);
}
// Modern API provides a signed axis.
public sealed class NewInputSystem(int axis) : IInputController
{
    public int ReadDirection() => Math.Clamp(axis, -1, 1);
}
public sealed class Player(IInputController input)
{
    private IInputController controller = input;
    public int Position { get; private set; }
    public void SetInput(IInputController next) => controller = next;
    public void Move() { Position += controller.ReadDirection(); Console.WriteLine($"Player position: {Position}"); }
}
public interface IAudioPlayer { void PlaySound(string file); }
public sealed class LegacySoundSystem
{
    public void PlayWav(string file) => Console.WriteLine("Playing WAV file: " + file);
}
public sealed class AudioAdapter(LegacySoundSystem legacy) : IAudioPlayer
{
    public void PlaySound(string file)
    {
        if (!file.EndsWith(".wav", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("Only WAV supported");
        legacy.PlayWav(file);
    }
}
// Simulated APIs: no Unity or FMOD dependencies.
public sealed class UnityAudio { public void PlayClip(string clip) => Console.WriteLine("UnityAudio: " + clip); }
public sealed class FmodAudio { public void StartEvent(string path) => Console.WriteLine("FMOD event: " + path); }
public sealed class UnityAudioAdapter(UnityAudio api) : IAudioPlayer
{
    public void PlaySound(string file) => api.PlayClip(file);
}
public sealed class FmodAudioAdapter(FmodAudio api) : IAudioPlayer
{
    public void PlaySound(string file) => api.StartEvent("event:/" + Path.GetFileNameWithoutExtension(file));
}
```

## Запуск та перевірка

```powershell
dotnet run --project Lab17_Adapter
```

Команда виконується з кореня репозиторію. [Очікуваний результат](ExpectedResults.md). Автоматичні перевірки в програмі завершуються помилкою, якщо результат не відповідає очікуваному. Фактичний запуск цього коду ще не підтверджено.

## Ілюстрації та межі реалізації


(Screenshots/Lab17_Unity_mockup.png)



## Контрольні запитання

**1. У чому суть Adapter?**

Перетворити несумісний інтерфейс на очікуваний клієнтом.

**2. Основні елементи?**

Target, Adaptee, Adapter і Client.

**3. Коли корисний?**

Інтеграція старих модулів, різних пристроїв вводу або SDK.

**4. Відмінність від Decorator і Facade?**

Adapter змінює інтерфейс; Decorator додає поведінку; Facade спрощує доступ до кількох компонентів.

**5. Як допомагає інтегрувати SDK?**

Локалізує перетворення викликів в одному класі, ізолюючи решту програми.

## Висновки

Adapter ізолює різницю між API та дозволяє замінювати джерела вводу без зміни клієнта. Для реальних SDK потрібні окремі інтеграційні тести. 

[Додатковий код інтеграції Unity Input System](UnityExamples/InputAdapterDemo.cs) · [Налаштування](UnityExamples/README.md).
