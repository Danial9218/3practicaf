using System;
using _2practica.Interfaces;
using _2practica.Items;
using _2practica.Weapons;

namespace _2practica.Core
{
    public class Player : Entity, ILevelable
    {
        public Player(string name, double maxHealth) : base(name, maxHealth)
        {
            Level = 1;
            Experience = 0;
            Inventory = new Inventory(10);
        }

        public int Level { get; private set; }
        public double Experience { get; private set; }
        public int CD { get; set; } = 16;
        public int EvadeChance { get; } = 30;
        
        // Композиция: инвентарь создается внутри
        public Inventory Inventory { get; private set; }
        
        // Агрегация: оружие может существовать отдельно
        public IWeapon EquippedWeapon { get; set; }

        public override double DoSomeDmg(double modifier)
        {
            double baseDamage = _baseDamage;
            
            if (EquippedWeapon != null)
            {
                double distanceToEnemy = new Random().NextDouble() * 25.0;
                baseDamage = EquippedWeapon.DoDamage(distanceToEnemy, 1 + (Level - 1) * 0.15);
            }
            
            return baseDamage * modifier;
        }

        public bool UseItem(int itemIndex)
        {
            if (itemIndex >= 0 && itemIndex < Inventory.Count)
            {
                Item item = Inventory[itemIndex];
                item.Use(this);
                Inventory.RemoveItemFromPos(itemIndex);
                return true;
            }
            return false;
        }

        public override void TakeDamage(double damage)
        {
            Health = Math.Max(0, Math.Min(MaxHealth, Health - damage));
        }

        public void Heal(double amount)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }

        public void GainExperience(double exp)
        {
            Experience += exp;
            Console.WriteLine($"{Name} получил {exp:F2} опыта. Текущий опыт: {Experience:F2}/{Level * 100:F2}");
            if (Experience >= Level * 100)
            {
                LevelUp();
            }
        }

        public void LevelUp()
        {
            Level++;
            Experience = 0;
            _baseDamage *= 1.2;
            _maxHealth *= 1.1;
            Health = MaxHealth;
            Console.WriteLine($" {Name} повысил уровень до {Level}! Урон +20%, Здоровье +10%");
            Console.WriteLine($"{Name} теперь имеет {MaxHealth:F2} HP и урон {_baseDamage:F2}");
            
            System.Threading.Thread.Sleep(2000);
        }
        
        public void ReceiveItem(Item item)
        {
            if (Inventory.AddNewItem(item))
            {
                Console.WriteLine($"{Name} получил предмет: {item.Name}");
            }
            else
            {
                Console.WriteLine($"Инвентарь {Name} полон! Не удалось добавить {item.Name}");
            }
        }
    }
}