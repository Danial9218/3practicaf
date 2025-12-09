using System;

namespace _2practica.Core
{
    public static class EnemyFactory
    {
        public static Enemy Create(string name)
        {
            var enemy = new Enemy(name, maxHealth: new Random().Next(120, 225))
            {
                CD = new Random().Next(8, 15),
                EvadeChance = new Random().Next(5, 20)
            };
            
            for (int i = 0; i < new Random().Next(1, 4); i++)
            {
                enemy.GainExperience(50);
            }
            
            return enemy;
        }
    }
}