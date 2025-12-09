using System;

namespace _2practica.Interfaces
{
    // Интерфейс для оружия
    public interface IWeapon
    {
        string Name { get; }
        double BaseDamage { get; }
        double EffectiveRange { get; }
        
        double DoDamage(double distance, double levelMultiplier);
    }
}