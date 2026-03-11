using System;
using System.Collections.Generic;

public interface IAttackInterface
{
    void Attack(Character player, Character target);
}

public interface IItem
{
    string Name { get; }
    void Use(Character player);
}

public interface IEnemyFactory
{
    Enemy CreateEnemy();
}

public interface IStatModifier
{
    string Name { get; }
    int ModifyAttack();
    int ModifyHealth();
}

public interface IGameEventListener
{
    void OnAttack(Character attacker, Character target, int damage);
    void OnLevelUp(Player player);

    void OnBattleStart(Enemy enemy);
    void OnEnemyDefeated(Enemy enemy);
    void OnPlayerDefeated(Player player);

    void OnItemUsed(Character user, IItem item);
    void OnEquipmentPutOn(IStatModifier item);

    void OnShowStats(Player player);
    void OnShowInventory(List<IItem> items);
    void OnShowEquipment(IStatModifier[] items);
}

public class ConsoleLogger : IGameEventListener
{
    public void OnAttack(Character attacker, Character target, int damage)
    {
        Console.WriteLine($"{attacker.Name} atakuje {target.Name} za {damage}. HP celu: {target.Health}");
    }

    public void OnLevelUp(Player player)
    {
        Console.WriteLine($"LEVEL UP! {player.Name} osiągnął poziom {player.Level}!");
    }

    public void OnBattleStart(Enemy enemy)
    {
        Console.WriteLine($"Walka z {enemy.Name}!");
    }

    public void OnEnemyDefeated(Enemy enemy)
    {
        Console.WriteLine($"Pokonałeś {enemy.Name}!");
    }

    public void OnPlayerDefeated(Player player)
    {
        Console.WriteLine($"{player.Name} poległ. Git Gut.");
    }

    public void OnItemUsed(Character user, IItem item)
    {
        Console.WriteLine($"{user.Name} używa {item.Name}");
    }

    public void OnEquipmentPutOn(IStatModifier item)
    {
        Console.WriteLine("Założono: " + item.Name);
    }

    public void OnShowStats(Player player)
    {
        Console.WriteLine($"HP: {player.Health}/{player.MaxHealth} | Atak: {player.AttackPower} | Level: {player.Level}");
    }

    public void OnShowInventory(List<IItem> items)
    {
        Console.WriteLine("\n--- Przedmioty ---");
        if (items.Count == 0)
        {
            Console.WriteLine("Brak przedmiotów.");
            return;
        }

        for (int i = 0; i < items.Count; i++)
            Console.WriteLine($"{i}. {items[i].Name}");
    }

    public void OnShowEquipment(IStatModifier[] items)
    {
        Console.WriteLine("\n--- Założone przedmioty ---");

        bool empty = true;
        foreach (var m in items)
        {
            if (m != null)
            {
                Console.WriteLine("- " + m.Name);
                empty = false;
            }
        }

        if (empty)
            Console.WriteLine("Brak założonych przedmiotów.");
    }
}

public class GoblinFactory : IEnemyFactory
{
    public Enemy CreateEnemy()
        => new Enemy("Goblin", 45, 45, 5, 1, 15, new MeleeAttack());
}

public class MageFactory : IEnemyFactory
{
    public Enemy CreateEnemy()
        => new Enemy("Mage", 20, 20, 15, 1, 34, new MagicAttack());
}

public class OrkFactory : IEnemyFactory
{
    public Enemy CreateEnemy()
        => new Enemy("Ork", 80, 80, 30, 1, 34, new MeleeAttack());
}

public class Factory
{
    private readonly Random rand = new Random();

    private readonly IEnemyFactory[] factories =
    {
        new GoblinFactory(),
        new MageFactory(),
        new OrkFactory()
    };

    public Enemy Spawn()
    {
        return factories[rand.Next(factories.Length)].CreateEnemy();
    }
}

public class MeleeAttack : IAttackInterface
{
    public void Attack(Character player, Character target)
    {
            int damage = player.AttackPower;
            target.Health -= damage;
        
    }
}

public class MagicAttack : IAttackInterface
{
    public void Attack(Character player, Character target)
    {
        int damage = player.AttackPower + 5;
        target.Health -= damage;
    }
}

public class HPotion : IItem
{
    public string Name { get; }

    public HPotion(string name) => Name = name;

    public void Use(Character player)
    {
        player.Health = player.MaxHealth;
    }
}

public class ArmorPiece : IStatModifier
{
    public string Name { get; }
    private int attackBonus;
    private int healthBonus;

    public ArmorPiece(string name, int attackBonus, int healthBonus)
    {
        Name = name;
        this.attackBonus = attackBonus;
        this.healthBonus = healthBonus;
    }

    public int ModifyAttack() => attackBonus;
    public int ModifyHealth() => healthBonus;
}

public class Decorator
{
    public readonly IStatModifier[] modifiers = new IStatModifier[4];

    private readonly List<IGameEventListener> listeners = new List<IGameEventListener>();

    public void AddListener(IGameEventListener listener)
    {
        listeners.Add(listener);
    }

    public void PutOn(IStatModifier item)
    {
        for (int i = 0; i < modifiers.Length; i++)
        {
            if (modifiers[i] == null)
            {
                modifiers[i] = item;

                foreach (var listener in listeners)
                    listener.OnEquipmentPutOn(item);

                return;
            }
        }
    }

    public int GetBonusAttack()
    {
        int sum = 0;
        foreach (var m in modifiers)
            if (m != null)
                sum += m.ModifyAttack();
        return sum;
    }

    public int GetBonusHealth()
    {
        int sum = 0;
        foreach (var m in modifiers)
            if (m != null)
                sum += m.ModifyHealth();
        return sum;
    }

    public void ShowEquipment()
    {
        foreach (var listener in listeners)
            listener.OnShowEquipment(modifiers);
    }
}

public class Character
{
    public string Name { get; set; }

    public int BaseHealth { get; set; }
    public int BaseAttack { get; set; }

    public int Health { get; set; }
    public int Level { get; set; }

    public Decorator Equipment { get; set; }

    public int MaxHealth => BaseHealth + (Equipment?.GetBonusHealth() ?? 0);
    public int AttackPower => BaseAttack + (Equipment?.GetBonusAttack() ?? 0);

    private IAttackInterface attackStrategy;
    private readonly List<IItem> items = new List<IItem>();

    public IReadOnlyList<IItem> Items => items.AsReadOnly();

    protected readonly List<IGameEventListener> listeners = new List<IGameEventListener>();

    public Character(string name, int health, int maxHealth,
        int attackPower, int level, IAttackInterface atack)
    {
        Name = name;
        BaseHealth = maxHealth;
        BaseAttack = attackPower;
        Health = health;
        Level = level;
        attackStrategy = atack;
    }

    public void AddListener(IGameEventListener listener)
    {
        listeners.Add(listener);
    }

    protected void NotifyAttack(Character target, int damage)
    {
        foreach (var listener in listeners)
            listener.OnAttack(this, target, damage);
    }

    public void ChooseAttack(IAttackInterface attack)
    {
        attackStrategy = attack;
    }

    public void PerformAttack(Character target)
    {
        int initialHP = target.Health;
        attackStrategy.Attack(this, target);
        int damageDealt = initialHP - target.Health;
        NotifyAttack(target, damageDealt);
    }

    public void AddItem(IItem item)
    {
        items.Add(item);
    }

    public void ListItems()
    {
        foreach (var listener in listeners)
            listener.OnShowInventory(items);
    }

    public void UseItem(int index)
    {
        if (index >= 0 && index < items.Count)
        {
            var item = items[index];
            item.Use(this);

            foreach (var listener in listeners)
                listener.OnItemUsed(this, item);

            items.RemoveAt(index);
        }
    }

    public bool IsAlive() => Health > 0;
}

public class Player : Character
{
    private int experience;
    private int experienceToNextLevel;

    public int Experience => experience;
    public int ExperienceToNextLevel => experienceToNextLevel;

    public Player(string name, int health, int maxHealth,
        int attackPower, int level, int exp,
        int expToNext, IAttackInterface atack)
        : base(name, health, maxHealth, attackPower, level, atack)
    {
        experience = exp;
        experienceToNextLevel = expToNext;
    }

    public void GetExp(int amount)
    {
        experience += amount;
        while (experience >= experienceToNextLevel)
            LevelUp();
    }

    private void LevelUp()
    {
        experience -= experienceToNextLevel;
        Level++;
        BaseHealth += 5;
        BaseAttack += 2;
        Health = MaxHealth;
        experienceToNextLevel = (int)(experienceToNextLevel * 1.4);

        foreach (var listener in listeners)
            listener.OnLevelUp(this);
    }
}

public class Enemy : Character
{
    public int ExperienceReward { get; set; }

    public Enemy(string name, int health, int maxHealth,
        int attackPower, int level, int expReward, IAttackInterface atack)
        : base(name, health, maxHealth, attackPower, level, atack)
    {
        ExperienceReward = expReward;
    }
}

class Program
{
    public void Start()
    {
        Decorator wear = new Decorator();
        Player player = new Player("player", 35, 35, 10, 1, 0, 20, new MeleeAttack());
        player.Equipment = wear;

        ConsoleLogger logger = new ConsoleLogger();
        player.AddListener(logger);
        wear.AddListener(logger);

        wear.PutOn(new ArmorPiece("Sword", 11, 3));
        wear.PutOn(new ArmorPiece("Chestplate", 0, 15));

        Factory factory = new Factory();

        while (true)
        {
            Console.WriteLine("\n1. Walcz");
            Console.WriteLine("2. Statystyki");
            Console.WriteLine("3. Ekwipunek");
            Console.WriteLine("4. Założone przedmioty");
            Console.WriteLine("5. Wyjście");

            int choice;
            if (!int.TryParse(Console.ReadLine(), out choice))
                continue;

            switch (choice)
            {
                case 1:
                    Fight(player, factory, logger);
                    break;

                case 2:
                    logger.OnShowStats(player);
                    break;

                case 3:
                    player.ListItems();
                    break;

                case 4:
                    wear.ShowEquipment();
                    break;

                case 5:
                    return;
            }
        }
    }

    static void Fight(Player player, Factory factory, ConsoleLogger logger)
    {
        Enemy enemy = factory.Spawn();
        enemy.AddListener(logger);

        logger.OnBattleStart(enemy);

        while (player.IsAlive() && enemy.IsAlive())
        {
            Console.WriteLine("\n1. Atak wręcz");
            Console.WriteLine("2. Atak magiczny");

            int action;
            if (!int.TryParse(Console.ReadLine(), out action))
                continue;

            if (action == 1)
                player.ChooseAttack(new MeleeAttack());
            else
                player.ChooseAttack(new MagicAttack());

            player.PerformAttack(enemy);

            if (!enemy.IsAlive())
            {
                logger.OnEnemyDefeated(enemy);
                player.GetExp(enemy.ExperienceReward);
                return;
            }

            enemy.PerformAttack(player);

            if (!player.IsAlive())
            {
                logger.OnPlayerDefeated(player);
                Environment.Exit(0);
            }
        }
    }
}
