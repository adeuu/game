using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string playerName;
            string playerClass;
            int playerHP = 100;
            int playerMaxHP = 100;
            int playerDamage = 10;
            int playerGold = 0;

            string[] enemies = { "Goblin", "Orc", "Dragon" };

            Console.WriteLine("Goblin Warrior");

            Console.WriteLine("Enter your name:");
            playerName = Console.ReadLine();

            Console.WriteLine("Choose class: 1) Warrior 2) Mage");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                playerClass = "Warrior";
                playerHP = 120;
                playerMaxHP = 120;
                playerDamage = 15;

           }
            else
            {
                playerClass = "Mage";
                playerHP = 80;
                playerMaxHP = 80;
                playerDamage = 20;
            }
            Console.WriteLine($"Welcome {playerName} the {playerClass}!");

            // Main game loop
            bool playing = true;
            while (playing && playerHP > 0)
            {
                Console.WriteLine("\nWhat do you want to do?");
                Console.WriteLine("1. Fight enemy");
                Console.WriteLine("2. Rest");
                Console.WriteLine("3. Check status");
                Console.WriteLine("4. Quit game");

                string action = Console.ReadLine();
                switch (action)
                {
                    case "1": //Fight enemy
                        FightEnemy();
                        break;
                    case "2":
                        playerHP = playerMaxHP;
                        Console.WriteLine("you have rest and recover all Hp");
                        break;
                    case "3":
                        Console.WriteLine($"HP: {playerHP}/{playerMaxHP}");
                        Console.WriteLine($"Gold: {playerGold}");
                        break;
                    case "4":
                        playing = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;


                }


            }

            if (playerHP <= 0)
            {
                Console.WriteLine("Game Over! you have been defeated.");

            }
            Console.WriteLine("Thanks for playing!");

            void FightEnemy()
            {
                Random random = new Random();
                string enemy = enemies[random.Next(enemies.Length)];
                int enemyHP = 30;
                int enemyDamage = 5;
                int reward = random.Next(5, 15);

                Console.WriteLine($"A wild {enemy} appears!");

                while (enemyHP > 0 && playerHP > 0)
                {
                    Console.WriteLine($"\n{enemy} HP: {enemy}");
                    Console.WriteLine("1. Attack");
                    Console.WriteLine("2. Run2");

                    string battleChoice = Console.ReadLine();

                    if (battleChoice == "1")
                    {
                        enemyHP -= playerDamage;
                        Console.WriteLine($"you hit the {enemy} for {playerDamage} damage!");

                    }
                    else if (battleChoice == "2")
                    {
                        Console.WriteLine("you ran away!");
                        return;

                    }

                    if (enemyHP > 0)
                    {
                        playerHP -= enemyDamage;
                        Console.WriteLine($"The {enemy} hits you for {enemyDamage} damage!");

                    }
                }
                
                if (enemyHP <= 0)
                {
                    playerGold += reward;
                    Console.WriteLine($"you defeated the {enemy} and found {reward} gold!");
                }

            }


        }
    }
}
