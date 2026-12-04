# Лабораторна робота №5

**Дисципліна:** Інженерія програмного забезпечення  
**Тема:** Методи та параметри в C#: передача даних і організація коду  
**Виконав:** Льовочкін Андрій Русланович  
**Група:** Кіб-1-23-4.0д

## Мета роботи

Навчитися створювати та викликати методи C#, передавати параметри, отримувати результати, використовувати модифікатори `ref` та `out`, організовувати код у повторно використовувані блоки.

## Середовище розробки

Visual Studio Code, C# Dev Kit, .NET SDK 8.0.428. Робота виконана як консольний застосунок без Unity.

## Теоретичні відомості

Метод — іменований блок коду, який може приймати параметри та повертати результат. Тип `void` означає відсутність значення, що повертається; `return` у методі з типом повернення, відмінним від `void` передає результат виклику. За замовчуванням аргументи передаються за значенням. Модифікатори `ref` і `out` дозволяють змінювати змінну викликача; `ref` вимагає попередньої ініціалізації, а `out` — обов'язкового присвоєння у методі перед нормальним завершенням.

## Структура проєкту та запуск

- [`Program.cs`](Program.cs) — точка входу.
- [`Lab5_Methods.cs`](Lab5_Methods.cs) — основна частина.
- [`IndependentTasks.cs`](IndependentTasks.cs) — самостійні завдання.
- [`Lab5_Methods.csproj`](Lab5_Methods.csproj) — конфігурація проєкту.
- `Screenshots/` — результати виконання.

```powershell
dotnet run
```

## Хід виконання

Створено консольний проєкт `Lab5_Methods`. Реалізовано методи без параметрів, з параметрами та зі значенням, що повертається. Окремо продемонстровано `out` і `ref`, обробку масиву та обчислення статистичних показників.

### 1. Основна частина — `Lab5_Methods.cs`

```csharp
using System;

public class Lab5_Methods
{
    // Метод без параметрів
    public static void Hello()
    {
        Console.WriteLine("Hello, World!");
    }

    // Метод з рядковим параметром
    public static void GreetUser(string name)
    {
        Console.WriteLine("Hello, " + name + "!");
    }

    // Повернення добутку
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    // Передача результату через out
    public static void Square(int value, out int result)
    {
        result = value * value;
    }

    // Зміна переданої змінної через ref
    public static void Increase(ref int value)
    {
        value += 10;
    }

    // Сума парних елементів масиву
    public static int SumEven(int[] numbers)
    {
        int sum = 0;
        foreach (int n in numbers)
        {
            if (n % 2 == 0)
            {
                sum += n;
            }
        }
        return sum;
    }

    // Мінімум, максимум та середнє трьох чисел
    public static int Minimum(int a, int b, int c)
    {
        return Math.Min(a, Math.Min(b, c));
    }

    public static int Maximum(int a, int b, int c)
    {
        return Math.Max(a, Math.Max(b, c));
    }

    public static double Average(int a, int b, int c)
    {
        return ((double)a + b + c) / 3;
    }

    // Демонстрація методів
    public static void Run()
    {
        Console.WriteLine("=== Method Without Parameters ===");
        Hello();
        Console.WriteLine("\n=== Method With Parameters ===");
        GreetUser("Andrii");
        GreetUser("Bohdan");
        GreetUser("Anna");
        Console.WriteLine("\n=== Returning a Value ===");
        int product = Multiply(7, 6);
        Console.WriteLine("7 * 6 = " + product);
        Console.WriteLine("\n=== OUT Parameter ===");
        Square(8, out int squared);
        Console.WriteLine("Square of 8: " + squared);
        Console.WriteLine("\n=== REF Parameter ===");
        int value = 20;
        Console.WriteLine("Before: " + value);
        Increase(ref value);
        Console.WriteLine("After: " + value);
        Console.WriteLine("\n=== Sum of Even Numbers ===");
        int[] numbers = { 4, 7, 12, 15, 20, 3 };
        Console.WriteLine("Array: " + string.Join(", ", numbers));
        Console.WriteLine("Sum: " + SumEven(numbers));
        Console.WriteLine("\n=== Additional Task ===");
        int a = 12, b = 30, c = 18;
        Console.WriteLine($"Numbers: {a}, {b}, {c}");
        Console.WriteLine("Minimum: " + Minimum(a, b, c));
        Console.WriteLine("Maximum: " + Maximum(a, b, c));
        Console.WriteLine("Average: " + Average(a, b, c));
    }
}
```

Метод `SumEven` використовує цикл `foreach` та перевірку остачі від ділення на 2. У `Average` перетворення на `double` запобігає цілочисельному діленню.

![Результат основної частини](Screenshots/01-main-result.png)

*Рисунок 1 — Виконання основних та поглиблених завдань.*

### 2. Самостійна робота — `IndependentTasks.cs`

```csharp
using System;

public class IndependentTasks
{
    // Перевірка числа на простоту
    public static bool IsPrime(int number)
    {
        if (number < 2)
            return false;
        for (int i = 2; i <= number / i; i++)
        {
            if (number % i == 0)
                return false;
        }
        return true;
    }

    // Пошук максимального елемента непорожнього масиву
    public static int FindMax(int[] numbers)
    {
        int max = numbers[0];
        foreach (int number in numbers)
        {
            if (number > max)
                max = number;
        }
        return max;
    }

    // Підрахунок англійських та українських голосних
    public static int CountVowels(string text)
    {
        string vowels = "aeiouаеєиіїоуюя";
        int count = 0;
        foreach (char letter in text.ToLowerInvariant())
        {
            if (vowels.Contains(letter))
                count++;
        }
        return count;
    }

    // Виведення таблиці множення
    public static void MultiplicationTable(int number)
    {
        for (int i = 1; i <= 10; i++)
        {
            Console.WriteLine($"{number} x {i} = {number * i}");
        }
    }

    // Демонстрація самостійних завдань
    public static void Run()
    {
        Console.WriteLine("\n=== Task 1: Prime Numbers ===");
        int[] testNumbers = { 7, 12, 17, 25 };
        foreach (int number in testNumbers)
        {
            Console.WriteLine($"{number} is prime: {IsPrime(number)}");
        }
        Console.WriteLine("\n=== Task 2: Maximum Value ===");
        int[] numbers = { 15, 42, 8, 67, 23 };
        Console.WriteLine("Array: " + string.Join(", ", numbers));
        Console.WriteLine("Maximum: " + FindMax(numbers));
        Console.WriteLine("\n=== Task 3: Counting Vowels ===");
        string text = "Software Engineering";
        Console.WriteLine("Text: " + text);
        Console.WriteLine("Vowels: " + CountVowels(text));
        Console.WriteLine("\n=== Task 4: Multiplication Table ===");
        MultiplicationTable(7);
    }
}
```

Для перевірки простоти достатньо перевіряти дільники до квадратного кореня числа; умова `i <= number / i` реалізує цю межу без множення лічильника. Метод підрахунку голосних ігнорує регістр. `FindMax` передбачає непорожній масив.

![Результат самостійної роботи](Screenshots/02-independent-result.png)

*Рисунок 2 — Виконання чотирьох самостійних завдань.*

### 3. Точка входу — `Program.cs`

```csharp
// Послідовний запуск обох частин роботи
Lab5_Methods.Run();
IndependentTasks.Run();
```

## Результати виконання

| Метод | Вхідні дані | Фактичний результат |
|---|---|---|
| `Hello()` | Без параметрів | Hello, World! |
| `GreetUser()` | Andrii, Bohdan, Anna | Три привітання |
| `Multiply()` | 7, 6 | 42 |
| `Square()` | 8 | 64 |
| `Increase()` | 20 | 30 |
| `SumEven()` | 4, 7, 12, 15, 20, 3 | 36 |
| `Minimum()` | 12, 30, 18 | 12 |
| `Maximum()` | 12, 30, 18 | 30 |
| `Average()` | 12, 30, 18 | 20 |
| `IsPrime()` | 7, 12, 17, 25 | True, False, True, False |
| `FindMax()` | 15, 42, 8, 67, 23 | 67 |
| `CountVowels()` | Software Engineering | 8 |
| `MultiplicationTable()` | 7 | 7, 14, …, 70 |

Результати підтверджено скріншотами запуску. Окреме тестування порожнього масиву та інших граничних випадків не проводилося.

## Додаткові скріншоти з Unity 6

> Зображення надані користувачем як матеріали окремого спільного тестового запуску скриптів у Unity 6. Вони не є підтвердженням запуску саме наведеного в цьому репозиторії консольного коду. На кадрах можуть бути повідомлення інших лабораторних.

Приклади виклику методів, повернення значень, передачі параметрів і підрахунків. Тестові аргументи відрізняються від консольної реалізації.

![Демонстраційний вивід результатів викликів методів.](Screenshots/Unity/04_Lab05_console.png)

*Демонстраційний вивід результатів викликів методів.*

## Контрольні запитання

1. **Що таке метод у C# і для чого він використовується?** Іменований блок коду для виконання певної дії, який можна викликати повторно.
2. **Яка різниця між типами `void` і `int` у методах?** `void` не повертає значення, а метод типу `int` повертає ціле число.
3. **Як передати значення у метод і отримати результат назад?** Передати аргументи під час виклику та використати `return` або параметр `out` для отримання результату.
4. **У чому різниця між `ref` та `out`?** Змінна для `ref` має бути ініціалізована до виклику, а для `out` попередня ініціалізація не потрібна; метод зобов'язаний присвоїти значення параметру `out` перед нормальним завершенням.
5. **Чи може метод викликати інший метод?** Так, це дозволяє розділяти складні операції на менші та повторно використовувати логіку.
6. **Як методи допомагають структурувати код?** Зменшують дублювання, розділяють відповідальність, полегшують читання, тестування й супровід.

## Висновки

У ході роботи реалізовано методи без параметрів, із параметрами та з поверненням значень. Продемонстровано використання `ref` і `out`, обробку масивів, перевірку простоти чисел, підрахунок голосних і формування таблиці множення. За результатами консольного запуску підтверджено правильність обчислень для вибраних тестових даних. Закріплено навички побудови структурованого коду на C#.
