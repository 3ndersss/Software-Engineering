# Лабораторна робота №16

**Дисципліна:** Інженерія програмного забезпечення

**Тема:** Патерн Decorator: розширення функціональності без зміни вихідного коду

**Автор:** Льовочкін Андрій Русланович, Кіб-1-23-4.0д

## Мета, теорія та хід роботи

Мета — реалізувати динамічне розширення поведінки зброї та броні без зміни базових класів.

1. Оголошено IWeapon і BasicWeapon, що формують спільний контракт.
2. FireDecorator додає 10 одиниць шкоди; IceDecorator — 5 одиниць та повідомлення про уповільнення. Декоратори послідовно делегують виклик внутрішній зброї.
3. Самостійна робота: BasicArmor, MagicShield і HealingArmor утворюють аналогічний ланцюг. ArmorController дозволяє вмикати та вимикати ефекти; `dotnet run --project Lab16_Decorator -- --interactive` відкриває консольне меню.
4. Перевірки порівнюють базові та комбіновані характеристики. Числові бонуси обрано для навчального прикладу.

## Архітектура

```mermaid
flowchart TD
  IceDecorator --> FireDecorator --> BasicWeapon
  HealingArmor --> MagicShield --> BasicArmor
```

## Програмна реалізація

[Класи патерна](Scripts/Patterns.cs) · [Головна програма та перевірки](Program.cs).

```csharp
public interface IWeapon { int Damage { get; } void Attack(); }
public sealed class BasicWeapon : IWeapon
{
    public int Damage => 20;
    public void Attack() => Console.WriteLine("Sword attack!");
}
public abstract class WeaponDecorator(IWeapon weapon) : IWeapon
{
    protected IWeapon Weapon { get; } = weapon;
    public virtual int Damage => Weapon.Damage;
    public virtual void Attack() => Weapon.Attack();
}
public sealed class FireDecorator(IWeapon weapon) : WeaponDecorator(weapon)
{
    public override int Damage => base.Damage + 10;
    public override void Attack() { base.Attack(); Console.WriteLine("...and adds fire damage!"); }
}
public sealed class IceDecorator(IWeapon weapon) : WeaponDecorator(weapon)
{
    public override int Damage => base.Damage + 5;
    public override void Attack() { base.Attack(); Console.WriteLine("...and slows the enemy!"); }
}
public interface IArmor { int Protection { get; } int Healing { get; } void Describe(); }
public sealed class BasicArmor : IArmor
{
    public int Protection => 10;
    public int Healing => 0;
    public void Describe() => Console.WriteLine("Basic armor");
}
public abstract class ArmorDecorator(IArmor armor) : IArmor
{
    protected IArmor Armor { get; } = armor;
    public virtual int Protection => Armor.Protection;
    public virtual int Healing => Armor.Healing;
    public virtual void Describe() => Armor.Describe();
}
public sealed class MagicShield(IArmor armor) : ArmorDecorator(armor)
{
    public override int Protection => base.Protection + 15;
    public override void Describe() { base.Describe(); Console.WriteLine("Magic shield active"); }
}
public sealed class HealingArmor(IArmor armor) : ArmorDecorator(armor)
{
    public override int Healing => base.Healing + 5;
    public override void Describe() { base.Describe(); Console.WriteLine("HP regeneration active"); }
}
// A console equivalent of two UI toggle buttons.
public sealed class ArmorController
{
    public bool Shield { get; private set; }
    public bool Regeneration { get; private set; }
    public void ToggleShield() => Shield = !Shield;
    public void ToggleRegeneration() => Regeneration = !Regeneration;
    public IArmor Build()
    {
        IArmor armor = new BasicArmor();
        if (Shield) armor = new MagicShield(armor);
        if (Regeneration) armor = new HealingArmor(armor);
        return armor;
    }
}
```

## Запуск та перевірка

```powershell
dotnet run --project Lab16_Decorator
```

Команда виконується з кореня репозиторію. [Очікуваний результат](ExpectedResults.md). Автоматичні перевірки в програмі завершуються помилкою, якщо результат не відповідає очікуваному. Фактичний запуск цього коду ще не підтверджено.

## Ілюстрації та межі реалізації

![скріншот окремого запуску Unity: загальна сцена](Screenshots/10_Lab16_decorator_scene.png)



![скріншот Unity: об’єкт WeaponVisual](Screenshots/12_Lab16_weaponvisual.png)


## Контрольні запитання

**1. Яку проблему вирішує Decorator?**

Дозволяє додавати поведінку об’єкту динамічно через композицію.

**2. Чим відрізняється від наслідування?**

Наслідування задає поведінку класу, а декоратор обгортає конкретний екземпляр.

**3. Як поєднуються ефекти?**

Кожен декоратор реалізує той самий контракт і делегує виклик вкладеному компоненту.

**4. Де корисний у Unity?**

Модифікатори зброї, броні, здібностей та візуальних ефектів.

**5. Які ризики?**

Довгі ланцюги ускладнюють діагностику, порядок ефектів може мати значення.

## Висновки

Decorator дозволяє комбінувати ефекти через композицію, залишаючи базовий клас незмінним. Порядок обгортання та кількість декораторів потребують контролю. 
