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
            
            // Создаем игрока
            var player = CreatePlayer();
            
            // Выбираем оружие
            EquipWeapon(player);
            
            bool continuePlaying = true;
            int enemiesDefeated = 0;
            
            while (continuePlaying && !player.isDead)
            {
                Console.WriteLine($"\n=== БОЙ #{enemiesDefeated + 1} ===");
                
                // Создаем врага через фабрику
                var enemy = SelectEnemy();
                Console.WriteLine($"\nПоявился {enemy.Name} (Уровень {enemy.Level})!");
                
                // Основной игровой цикл для этого боя
                bool enemyDefeated = GameLoop(player, enemy);
                
                if (enemyDefeated)
                {
                    enemiesDefeated++;
                    Console.WriteLine($"\nВы победили {enemiesDefeated} враг(ов)!");
                    
                    // Награда за победу
                    RewardPlayer(player, enemy);
                    
                    // Автолечение между боями
                    Console.WriteLine($"\n{player.Name} отдыхает между боями...");
                    player.Heal(30);
                    Console.WriteLine($"Восстановлено 30 HP. Теперь {player.Health:F2} HP");
                    
                    // Предложение продолжить
                    if (!player.isDead)
                    {
                        Console.Write("\nХотите продолжить сражаться? (да/нет): ");
                        string response = Console.ReadLine()?.ToLower() ?? "";
                        continuePlaying = response == "да" || response == "д" || response == "yes" || response == "y";
                    }
                }
                else
                {
                    // Игрок проиграл
                    continuePlaying = false;
                }
                
                Thread.Sleep(1000);
            }
            
            // Завершение игры
            ShowGameResult(player, enemiesDefeated);
        }
        
        static Player CreatePlayer()
        {
            Console.Write("Введите имя вашего персонажа: ");
            string playerName = Console.ReadLine() ?? "Игрок";
            
            var player = new Player(name: playerName, maxHealth: 200);
            
            // Начальные предметы
            Console.WriteLine($"\n{player.Name} получает стартовый инвентарь:");
            player.ReceiveItem(new HealthPotion());
            player.ReceiveItem(new HealthPotion());
            player.ReceiveItem(new DamageAmulet());
            
            player.Inventory.ListItems();
            Console.WriteLine();
            
            return player;
        }
        
        static Enemy SelectEnemy()
        {
            Console.WriteLine("\nВыберите противника:");
            Console.WriteLine("1. Гоблин (средний боец, вооружен мечом)");
            Console.WriteLine("2. Волк (быстрый, атакует когтями)");
            Console.WriteLine("3. Орк (сильный, бьет дубиной)");
            
            Console.Write("Ваш выбор: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        return EnemyFactory.CreateGoblin();
                    case 2:
                        return EnemyFactory.CreateWolf();
                    case 3:
                        return EnemyFactory.CreateOrc();
                    default:
                        Console.WriteLine("Неверный выбор, будет создан гоблин");
                        return EnemyFactory.CreateGoblin();
                }
            }
            
            return EnemyFactory.CreateGoblin();
        }
        
        static void EquipWeapon(Player player)
        {
            Console.WriteLine("\nВыберите оружие для экипировки:");
            Console.WriteLine("1. Меч  (ближний бой, урон: 15)");
            Console.WriteLine("2. Лук (дальний бой, урон: 12)");
            Console.WriteLine("3. Посох (магия, урон: 18)");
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
        
        static bool GameLoop(Player player, Enemy enemy)
        {
            Console.WriteLine($"\n=== НАЧАЛО БОЯ ===");
            Console.WriteLine($"{player.Name} (Ур.{player.Level}) vs {enemy.Name} (Ур.{enemy.Level})");
            Console.WriteLine($"Начальное здоровье: {player.Health:F2} HP vs {enemy.Health:F2} HP");
            
            if (player.EquippedWeapon != null)
            {
                Console.WriteLine($"Оружие игрока: {player.EquippedWeapon.Name}");
            }
            if (enemy.EquippedWeapon != null)
            {
                Console.WriteLine($"Оружие врага: {enemy.EquippedWeapon.Name}");
            }
            
            Console.WriteLine("\nНажмите Enter, чтобы начать бой...");
            Console.ReadLine();
            
            Console.WriteLine("\n" + new string('=', 50));
            
            int round = 1;
            
            while (!player.isDead && !enemy.isDead)
            {
                Console.WriteLine($"\n--- РАУНД {round} ---");
                Console.WriteLine($"{player.Name}: {player.Health:F2} HP | {enemy.Name}: {enemy.Health:F2} HP");
                
                // Ход игрока
                PlayerTurn(player, enemy);
                
                if (enemy.isDead)
                {
                    Console.WriteLine($"\n{enemy.Name} побежден!");
                    return true; // Враг побежден
                }
                
                // Ход врага
                EnemyTurn(player, enemy);
                
                if (player.isDead)
                {
                    Console.WriteLine($"\n{player.Name} пал в бою!");
                    return false; // Игрок проиграл
                }
                
                round++;
                Console.WriteLine(new string('-', 30));
                Thread.Sleep(1000);
            }
            
            return enemy.isDead;
        }
        
        static void PlayerTurn(Player player, Enemy enemy)
        {
            Console.WriteLine("\n[Ваш ход]");
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Атаковать");
            Console.WriteLine("2. Открыть инвентарь");
            Console.WriteLine("3. Защищаться");
            Console.WriteLine("4. Пропустить ход");
            
            Console.Write("Ваш выбор: ");
            if (int.TryParse(Console.ReadLine(), out int choice))
            {
                switch (choice)
                {
                    case 1:
                        AttackEnemy(player, enemy);
                        break;
                    case 2:
                        if (!OpenInventory(player))
                        {
                            Console.WriteLine("Вы потратили ход на просмотр инвентаря!");
                        }
                        break;
                    case 3:
                        Defend(player);
                        break;
                    case 4:
                        Console.WriteLine($"{player.Name} пропускает ход...");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор, пропускаем ход");
                        break;
                }
            }
        }
        
        static void AttackEnemy(Player player, Enemy enemy)
        {
            Console.WriteLine($"\n{player.Name} атакует {enemy.Name}!");
            double playerDamage = player.DoSomeDmg(1.5);
            enemy.TakeDamage(playerDamage);
            Console.WriteLine($"{enemy.Name} получил {playerDamage:F2} урона!");
        }
        
        static bool OpenInventory(Player player)
        {
            if (player.Inventory.Count == 0)
            {
                Console.WriteLine("Инвентарь пуст!");
                return false;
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
                        return UseItemFromInventory(player);
                    case 2:
                        DropItemFromInventory(player);
                        return false;
                    case 3:
                        Console.WriteLine("Закрываем инвентарь...");
                        return false;
                }
            }
            
            return false;
        }
        
        static bool UseItemFromInventory(Player player)
        {
            Console.Write($"Введите номер предмета (1-{player.Inventory.Count}): ");
            if (int.TryParse(Console.ReadLine(), out int itemNum) && 
                itemNum >= 1 && itemNum <= player.Inventory.Count)
            {
                player.UseItem(itemNum - 1);
                Console.WriteLine($"Текущее здоровье: {player.Health:F2} HP");
                return true;
            }
            else
            {
                Console.WriteLine("Неверный номер предмета!");
                return false;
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
                    Console.WriteLine($"Предмет '{itemName}' выброшен из инвентаря!");
                }
            }
            else
            {
                Console.WriteLine("Неверный номер предмета!");
            }
        }
        
        static void Defend(Player player)
        {
            Console.WriteLine($"\n{player.Name} принимает защитную стойку!");
            Console.WriteLine($"Защита временно увеличена!");
        }
        
        static void EnemyTurn(Player player, Enemy enemy)
        {
            Console.WriteLine($"\n[Ход {enemy.Name}]");
            double enemyDamage = enemy.DoSomeDmg(1.2);
            player.TakeDamage(enemyDamage);
            Console.WriteLine($"{player.Name} получил {enemyDamage:F2} урона от {enemy.Name}!");
        }
        
        static void RewardPlayer(Player player, Enemy enemy)
        {
            // Опыт за победу
            double expGained = enemy.Level * 25;
            Console.WriteLine($"\nОпыт за победу: {expGained:F2}");
            player.GainExperience(expGained);
            
            // Случайный предмет в награду
            Item? reward = GetRandomReward();
            if (reward != null && player.Inventory.AddNewItem(reward))
            {
                Console.WriteLine($"Награда: {reward.Name}");
            }
        }
        
        static void ShowGameResult(Player player, int enemiesDefeated)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("=== ИГРА ЗАВЕРШЕНА ===");
            
            if (player.isDead)
            {
                Console.WriteLine($"{player.Name} пал в бою!");
            }
            else
            {
                Console.WriteLine($"{player.Name} решил закончить приключения.");
            }
            
            Console.WriteLine($"\nИтоги:");
            Console.WriteLine($"Побеждено врагов: {enemiesDefeated}");
            Console.WriteLine($"Достигнутый уровень: {player.Level}");
            Console.WriteLine($"Здоровье: {player.Health:F2} HP");
            Console.WriteLine($"\nПредметов в инвентаре: {player.Inventory.Count}");
            player.Inventory.ListItems();
            
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
        
        static Item? GetRandomReward()
        {
            var random = new Random();
            int rewardType = random.Next(1, 6);
            
            return rewardType switch
            {
                1 => new HealthPotion(),
                2 => new DamageAmulet(),
                 _ => null
            };
        }
    }
}