using System;
using _2practica.Weapons;

namespace _2practica.Core
{
    public static class EnemyFactory
    {
        private static Random _random = new Random();
        
        public static Enemy CreateGoblin()
        {
            var enemy = new Enemy("Гоблин", maxHealth: _random.Next(100, 180))
            {
                CD = _random.Next(10, 16),
                EvadeChance = _random.Next(5, 15),
                EquippedWeapon = new Sword()
            };
            
            // Случайный уровень 1-3
            for (int i = 0; i < _random.Next(1, 4); i++)
            {
                enemy.GainExperience(50);
            }
            
            return enemy;
        }
        
        public static Enemy CreateWolf()
        {
            var enemy = new Enemy("Волк", maxHealth: _random.Next(80, 140))
            {
                CD = _random.Next(12, 18),
                EvadeChance = _random.Next(10, 25),
                EquippedWeapon = null 
            };
            
            // Волки обычно 1-2 уровня
            for (int i = 0; i < _random.Next(1, 3); i++)
            {
                enemy.GainExperience(50);
            }
            
            return enemy;
        }
        
        public static Enemy CreateOrc()
        {
            var enemy = new Enemy("Орк", maxHealth: _random.Next(250, 400))
            {
                CD = _random.Next(6, 12),
                EvadeChance = _random.Next(0, 5),
                EquippedWeapon = new Sword() 
            };
            
            
            for (int i = 0; i < _random.Next(3, 6); i++)
            {
                enemy.GainExperience(50);
            }
            
            // Увеличим базовый урон орка
            enemy.IncreaseBaseDamage(1.5);
    
            return enemy;
        }
    }
}