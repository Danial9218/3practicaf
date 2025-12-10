using System;
using _2practica.Interfaces;
using _2practica.Items;
using _2practica.Weapons;

namespace _2practica.Core
{
    public class Enemy : Entity, ILevelable
    {
        public Enemy(string name, double maxHealth) : base(name, maxHealth)
        {
            Level = 1;
            Experience = 0;
            Inventory = new Inventory(5);
        }
        public void IncreaseBaseDamage(double multiplier)
        {
            _baseDamage *= multiplier;
        }

        public int Level { get; private set; }
        public double Experience { get; private set; }
        public int CD { get; set; } = 10;
        public int EvadeChance { get; set; } = 10;
        
        public Inventory Inventory { get; private set; }
        public IWeapon EquippedWeapon { get; set; }

        public override double DoSomeDmg(double modifier)
        {
            double baseDamage = _baseDamage;
            
            if (EquippedWeapon != null)
            {
                double distanceToPlayer = new Random().NextDouble() * 25.0;
                baseDamage = EquippedWeapon.DoDamage(distanceToPlayer, 1 + (Level - 1) * 0.1);
            }
            
            return baseDamage * modifier * (1 + (Level - 1) * 0.1);
        }

        public void GainExperience(double exp)
        {
            Experience += exp;
            if (Experience >= Level * 50)
            {
                LevelUp();
            }
        }

        public void LevelUp()
        {
            Level++;
            Experience = 0;
            _baseDamage *= 1.1;
            Console.WriteLine($"{Name} повысил уровень до {Level}! Урон увеличен.");
        }
    }
}