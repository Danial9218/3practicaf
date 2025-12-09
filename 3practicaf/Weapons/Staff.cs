using _2practica.Interfaces;

namespace _2practica.Weapons
{
    public class Staff : IWeapon
    {
        public string Name => "Посох мага";
        public double BaseDamage => 18.0;
        public double EffectiveRange => 20.0;

        public double DoDamage(double distance, double levelMultiplier)
        {
            if (distance > EffectiveRange)
            {
                System.Console.WriteLine("Враг вне зоны действия магии!");
                return 0;
            }
            
            double magicPenetration = 1.1;
            return BaseDamage * levelMultiplier * magicPenetration;
        }
    }
}