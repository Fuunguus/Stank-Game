using System;
using System.Collections.Generic;
using System.Data;

namespace StankGame
{
    internal class Program
    {
        private static readonly Random _random = new();

        private static Monster RandomMonsterEncounter(List<Monster> monsters)
        {
            if (monsters == null || monsters.Count == 0)
                throw new ArgumentException("monsters must contain at least one element", nameof(monsters));

            int index = _random.Next(monsters.Count);
            return monsters[index];
        }

        private static void CurrentInventory(List<Item> inventory)
        {
            Console.WriteLine("Your items:");
            Console.WriteLine(inventory);
        }

            static void Main(string[] args)
        {
            var player = new Player("Stankman", 100);

            // List of Monsters
            var monsters = new List<Monster>
            {
                new Monster("Orc", 4, 1),
                new Monster("Rasmus", 4, 1),
                new Monster("Goblin", 4, 1),
                new Monster("Troll", 4, 1)
            };

            var items = new List<Item>
            {
                new Item("Health Potion", "Restores 20 HP"),
                new Item("Banana peel", "Causes enemy to slip, letting you kill it instantly"),
                new Item("Sword", "A sharp blade that increases attack power")
            };

            var inventory = new List<Item>();

            Console.WriteLine("Welcome to Stank Game!");

            var monster = RandomMonsterEncounter(monsters);
            Console.WriteLine($"You are getting attacked by {monster.Name}! (HP: {monster.Health}, ATK: {monster.AttackPower})");
            Console.WriteLine(" ");

            while (player.Health > 0)
            {
                if (monster.Health <= 0)
                {
                    Console.WriteLine($"You have defeated the {monster.Name}! Nice!");
                    monster.Health = 4; // Reset monster health for simplicity
                    inventory.Add(items[_random.Next(items.Count)]);
                    Console.WriteLine("You found an item!");
                    monster = RandomMonsterEncounter(monsters);
                    Console.WriteLine($"You are now getting attacked by {monster.Name}");
                  
                }
                else
                {
                    Console.WriteLine($"You have {player.Health} HP left.\n");
                    Console.WriteLine($"{monster.Name} has {monster.Health} HP left.\n");

                    Console.WriteLine("What do you want to do? type number and press enter\n1: Attack\n2: Check items\n");
                    string input = Console.ReadLine();
                    Console.Clear();

                    if (input == "1")
                    {
                        Console.WriteLine("You chose to attack!");

                        monster.Health -= player.Damage;
                        Console.WriteLine($"You dealt {player.Damage} damage to {monster.Name}.");
                        Console.WriteLine($"The {monster.Name} retaliates and attacks you!");
                        player.Health -= monster.AttackPower;
                        Console.WriteLine($"The {monster.Name} dealt {monster.AttackPower} damage to you.");
                        
                        Console.ReadLine();
                        Console.Clear();
                    }
                    else if (input == "2")
                    {
                        Console.WriteLine("You chose to check items!");
                        if (inventory.Count > 0)
                        {
                            Console.WriteLine("Your inventory contains:");
                            foreach (var item in inventory)
                            {
                                Console.WriteLine($"- {item.Name}: {item.Description}");
                            }
                        }
                        else
                            Console.WriteLine("Your inventory is empty. Boohoo!");
                            Console.ReadLine();
                            Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please choose 1 or 2.");
                    }
                }
            }

            Console.WriteLine("Game Over!");
            Console.ReadLine();
        }
    }   
}

