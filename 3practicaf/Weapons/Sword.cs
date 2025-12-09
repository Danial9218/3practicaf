using _2practica.Interfaces;

namespace _2practica.Weapons
{
    public class Sword : IWeapon
    {
        public string Name => "Меч стали";
        public double BaseDamage => 15.0;
        public double EffectiveRange => 8.0;

        public double DoDamage(double distance, double levelMultiplier)
        {
            if (distance > EffectiveRange)
            {
                System.Console.WriteLine("Враг слишком далеко для атаки мечом!");
                return 0;
            }
            
            double distancePenalty = distance > 1.0 ? 0.7 : 1.0;
            return BaseDamage * levelMultiplier * distancePenalty;
        }
    }
}