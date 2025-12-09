// using System;
// using System.Threading;
// using _2practica.Core;
// using _2practica.Items;
// using _2practica.Weapons;
//
// namespace _2practica
// {
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             Console.WriteLine("=== RPG с системой инвентаря и оружия ===\n");
//             
//             var player = new Player(name: "Рома", maxHealth: 200);
//             
//             // Добавляем предметы
//             Console.WriteLine("Добавляем предметы в инвентарь игрока...");
//             player.ReceiveItem(new HealthPotion());
//             player.ReceiveItem(new DamageAmulet());
//             player.ReceiveItem(new HealthPotion());
//             
//             player.Inventory.ListItems();
//             Console.WriteLine();
//             
//             // Выбираем оружие
//             Console.WriteLine("Выберите оружие для экипировки:");
//             Console.WriteLine("1. Меч (ближний бой)");
//             Console.WriteLine("2. Лук (дальний бой)");
//             Console.WriteLine("3. Посох (магия)");
//             
//             Console.Write("Ваш выбор: ");
//             if (int.TryParse(Console.ReadLine(), out int weaponChoice))
//             {
//                 switch (weaponChoice)
//                 {
//                     case 1:
//                         player.EquippedWeapon = new Sword();
//                         break;
//                     case 2:
//                         player.EquippedWeapon = new Bow();
//                         break;
//                     case 3:
//                         player.EquippedWeapon = new Staff();
//                         break;
//                 }
//             }
//             
//             if (player.EquippedWeapon != null)
//             {
//                 Console.WriteLine($"{player.Name} экипировал {player.EquippedWeapon.Name}");
//             }
//             
//             Console.WriteLine("\n=== Начинаем бой ===\n");
//             
//             // Создаем врага
//             var enemy = new Enemy("Волк", maxHealth: 150);
//             enemy.EquippedWeapon = new Sword();
//             
//             // Симуляция боя
//             for (int round = 1; round <= 3; round++)
//             {
//                 Console.WriteLine($"\n--- Раунд {round} ---");
//                 
//                 // Ход игрока
//                 Console.WriteLine($"{player.Name} атакует:");
//                 double playerDamage = player.DoSomeDmg(1.5);
//                 enemy.TakeDamage(playerDamage);
//                 Console.WriteLine($"{enemy.Name} получил {playerDamage:F2} урона. Осталось HP: {enemy.Health:F2}");
//                 
//                 if (enemy.isDead)
//                 {
//                     Console.WriteLine($"{enemy.Name} побежден!");
//                     break;
//                 }
//                 
//                 // Ход врага
//                 Console.WriteLine($"\n{enemy.Name} атакует:");
//                 double enemyDamage = enemy.DoSomeDmg(1.2);
//                 player.TakeDamage(enemyDamage);
//                 Console.WriteLine($"{player.Name} получил {enemyDamage:F2} урона. Осталось HP: {player.Health:F2}");
//                 
//                 // Использование предмета
//                 if (player.Health < 100 && player.Inventory.Count > 0)
//                 {
//                     Console.WriteLine($"\n{player.Name} использует предмет из инвентаря...");
//                     player.UseItem(0);
//                     player.Inventory.ListItems();
//                 }
//                 
//                 Thread.Sleep(1000);
//             }
//             
//             Console.WriteLine("\n=== Игра завершена ===");
//             Console.WriteLine($"{player.Name}: {player.Health:F2} HP, Уровень: {player.Level}");
//             Console.WriteLine($"Предметов в инвентаре: {player.Inventory.Count}");
//         }
//     }
// }



using System;
using System.Threading;
using _2practica.Core;
using _2practica.Items;
using _2practica.Weapons;

namespace _2practica
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== RPG с интерактивным инвентарем ===\n");
            
            // Создаем игрока с разными предметами
            var player = new Player(name: "Рома", maxHealth: 200);
            
            // Добавляем разнообразные предметы в инвентарь
            Console.WriteLine("Начальный инвентарь:");
            player.ReceiveItem(new HealthPotion());
            player.ReceiveItem(new DamageAmulet());
            player.ReceiveItem(new HealthPotion());
            player.ReceiveItem(new HealthPotion());
            player.ReceiveItem(new DamageAmulet());
            
            player.Inventory.ListItems();
            Console.WriteLine();
            
            // Выбираем оружие
            EquipWeapon(player);
            
            Console.WriteLine("\n=== Начинаем бой ===\n");
            
            // Создаем врага
            var enemy = new Enemy("Гоблин", maxHealth: 120);
            enemy.EquippedWeapon = new Sword();
            
            // Основной игровой цикл
            GameLoop(player, enemy);
            
            Console.WriteLine("\n=== Игра завершена ===");
            Console.WriteLine($"{player.Name}: {player.Health:F2} HP, Уровень: {player.Level}");
            Console.WriteLine($"Предметов в инвентаре: {player.Inventory.Count}");
        }
        
        static void EquipWeapon(Player player)
        {
            Console.WriteLine("Выберите оружие для экипировки:");
            Console.WriteLine("1. Меч стали (ближний бой, урон: 15)");
            Console.WriteLine("2. Дубовый лук (дальний бой, урон: 12)");
            Console.WriteLine("3. Посох мага (магия, урон: 18)");
            Console.WriteLine("4. Без оружия (базовый урон: 10)");
            
            Console.Write("Ваш выбор: ");
            if (int.TryParse(Console.ReadLine(), out int weaponChoice))
            {
                switch (weaponChoice)
                {
                    case 1:
                        player.EquippedWeapon = new Sword();
                        break;
                    case 2:
                        player.EquippedWeapon = new Bow();
                        break;
                    case 3:
                        player.EquippedWeapon = new Staff();
                        break;
                    default:
                        Console.WriteLine("Будет использовано оружие по умолчанию");
                        break;
                }
            }
            
            if (player.EquippedWeapon != null)
            {
                Console.WriteLine($"{player.Name} экипировал {player.EquippedWeapon.Name}");
            }
        }
        
        static void GameLoop(Player player, Enemy enemy)
        {
            int round = 1;
            
            while (!player.isDead && !enemy.isDead)
            {
                Console.WriteLine($"\n=== Раунд {round} ===");
                Console.WriteLine($"{player.Name}: {player.Health:F2} HP | {enemy.Name}: {enemy.Health:F2} HP");
                
                // Меню действий игрока
                PlayerTurn(player, enemy);
                
                if (enemy.isDead)
                {
                    Console.WriteLine($"\n {enemy.Name} побежден!");
                    player.GainExperience(enemy.Level * 25);
                    break;
                }
                
                // Ход врага
                EnemyTurn(player, enemy);
                
                if (player.isDead)
                {
                    Console.WriteLine($"\n {player.Name} погиб!");
                    break;
                }
                
                round++;
                Thread.Sleep(1000);
            }
        }
        
        static void PlayerTurn(Player player, Enemy enemy)
        {
            Console.WriteLine("\n--- Ваш ход ---");
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Атаковать");
            Console.WriteLine("2. Открыть инвентарь");
            Console.WriteLine("3. Защищаться (увеличивает уклонение)");
            
            Console.Write("Ваш выбор: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        AttackEnemy(player, enemy);
                        break;
                    case 2:
                        OpenInventory(player);
                        break;
                    case 3:
                        Defend(player);
                        break;
                    default:
                        Console.WriteLine("Неверный выбор, пропускаем ход");
                        break;
                }
            }
        }
        
        static void AttackEnemy(Player player, Enemy enemy)
        {
            Console.WriteLine($"{player.Name} атакует {enemy.Name}!");
            double playerDamage = player.DoSomeDmg(1.5);
            enemy.TakeDamage(playerDamage);
            Console.WriteLine($" {enemy.Name} получил {playerDamage:F2} урона!");
        }
        
        static void OpenInventory(Player player)
        {
            if (player.Inventory.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст!");
                return;
            }
            
            Console.WriteLine("\n--- ИНВЕНТАРЬ ---");
            player.Inventory.ListItems();
            
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1. Использовать предмет");
            Console.WriteLine("2. Выбросить предмет");
            Console.WriteLine("3. Закрыть инвентарь");
            
            Console.Write("Ваш выбор: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        UseItemFromInventory(player);
                        break;
                    case 2:
                        DropItemFromInventory(player);
                        break;
                    case 3:
                        Console.WriteLine("Закрываем инвентарь...");
                        break;
                }
            }
        }
        
        static void UseItemFromInventory(Player player)
        {
            Console.Write($"Введите номер предмета (1-{player.Inventory.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int itemNum) && 
                itemNum >= 1 && itemNum <= player.Inventory.Count)
            {
                // Используем предмет (индекс -1, так как для пользователя нумерация с 1)
                player.UseItem(itemNum - 1);
                
                // Если это зелье, покажем обновленное здоровье
                if (player.Inventory.Count >= itemNum - 1) // проверяем, что предмет был использован
                {
                    Console.WriteLine($"Текущее здоровье: {player.Health:F2} HP");
                }
            }
            else
            {
                Console.WriteLine("Неверный номер предмета!");
            }
        }
        
        static void DropItemFromInventory(Player player)
        {
            Console.Write($"Введите номер предмета для удаления (1-{player.Inventory.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int itemNum) && 
                itemNum >= 1 && itemNum <= player.Inventory.Count)
            {
                string itemName = player.Inventory[itemNum - 1].Name;
                if (player.Inventory.RemoveItemFromPos(itemNum - 1))
                {
                    Console.WriteLine($" Предмет '{itemName}' выброшен из инвентаря!");
                }
            }
            else
            {
                Console.WriteLine("Неверный номер предмета!");
            }
        }
        
        static void Defend(Player player)
        {
            Console.WriteLine($"{player.Name} принимает защитную стойку!");
            // В реальной реализации здесь можно было бы добавить временный бонус к уклонению
            // player.EvadeChance += 20; // например
        }
        
        static void EnemyTurn(Player player, Enemy enemy)
        {
            Console.WriteLine($"\n--- Ход {enemy.Name} ---");
            double enemyDamage = enemy.DoSomeDmg(1.2);
            player.TakeDamage(enemyDamage);
            Console.WriteLine($" {player.Name} получил {enemyDamage:F2} урона от {enemy.Name}!");
        }
    }
}