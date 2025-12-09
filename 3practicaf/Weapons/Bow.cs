using System;
using _2practica.Interfaces;

namespace _2practica.Weapons
{
    public class Bow : IWeapon
    {
        public string Name => "Дубовый лук";
        public double BaseDamage => 12.0;
        public double EffectiveRange => 30.0;

        public double DoDamage(double distance, double levelMultiplier)
        {
            if (distance < 5.0)
            {
                System.Console.WriteLine("Враг слишком близко для эффективной стрельбы из лука!");
                return BaseDamage * levelMultiplier * 0.5;
            }
            
            if (distance > EffectiveRange)
            {
                System.Console.WriteLine("Враг вне досягаемости лука!");
                return 0;
            }
            
            double optimalRange = 15.0;
            double rangeMultiplier = 1.0 - Math.Abs(distance - optimalRange) / optimalRange * 0.3;
            
            return BaseDamage * levelMultiplier * Math.Max(0.5, rangeMultiplier);
        }
    }
}