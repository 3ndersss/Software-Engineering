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
