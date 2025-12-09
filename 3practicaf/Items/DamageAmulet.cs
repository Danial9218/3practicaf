using _2practica.Core;

namespace _2practica.Items
{
    public class DamageAmulet : Item
    {
        public double DamageBonus { get; private set; }

        public DamageAmulet() : base("Амулет ярости", 0.3, 40.0)
        {
            DamageBonus = 5.0;
        }

        public override void Use(Player player)
        {
            Console.WriteLine($"{player.Name} активировал амулет ярости! +{DamageBonus:F1} к урону на 3 хода!");
        }
    }
}