using _2practica.Core;

namespace _2practica.Items
{
    public class HealthPotion : Item
    {
        public double HealAmount { get; private set; }

        public HealthPotion() : base("Зелье здоровья", 0.5, 25.0)
        {
            HealAmount = 50.0;
        }

        public override void Use(Player player)
        {
            player.Heal(HealAmount);
            Console.WriteLine($"{player.Name} использовал зелье здоровья и восстановил {HealAmount:F1} HP!");
        }
    }
}