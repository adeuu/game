using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Media;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace game
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player("", "", 100, 100, 10, 0);
            
            
            
            string[] enemies = { "Goblin", "Orc", "Dragon" };

            Console.WriteLine("Goblin Warrior");

            Console.WriteLine("Enter your name:");
            player.Name = Console.ReadLine();

            Console.WriteLine("Choose class: 1) Warrior 2) Mage");
            string choice = Console.ReadLine();

            if (choice == "1")
            {
                player.ClassType = "Warrior";
                player.HP = 120;
                player.MaxHP = 120;
                player.Damage = 15;

           }
            else
            {
                player.ClassType = "Mage";
                player.HP = 80;
                player.MaxHP = 80;
                player.Damage = 20;
            }
            Console.WriteLine($"Welcome {player.Name} the {player.ClassType}!");

            // Main game loop
            bool playing = true;
            while (playing && player.HP > 0)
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
                        Rest();
                         break;
                    case "3":
                        ShowStatus();
                        break;
                    case "4":
                        playing = false;
                        break;
                    default:
                        Console.WriteLine("Invalid choice");
                        break;


                }


            }

            if (player.HP <= 0)
            {
                Console.WriteLine("Game Over! you have been defeated.");

            }
            Console.WriteLine("Thanks for playing!");

            void FightEnemy()
            {
                Enemy enemy = CreateEnemy(); 
               Console.WriteLine($"A wild {enemy.Name} appears!");

                while (enemy.HP > 0 && player.HP > 0)
                {
                    Console.WriteLine($"\n{enemy.Name} HP: {enemy.HP}");
                    Console.WriteLine("1. Attack");
                    Console.WriteLine("2. Run2");

                    string battleChoice = Console.ReadLine();

                    if (battleChoice == "1")
                    {
                        enemy.HP -= player.Damage;
                        Console.WriteLine($"you hit the {enemy.Name} for {player.Damage} damage!");

                    }
                    else if (battleChoice == "2")
                    {
                        Console.WriteLine("you ran away!");
                        return;

                    }

                    if (enemy.HP > 0)
                    {
                        player.HP -= enemy.Damage;
                        Console.WriteLine($"The {enemy.Name} hits you for {enemy.Damage} damage!");

                    }
                }
                
                if (enemy.HP <= 0)
                {
                    player.Gold += enemy.Reward;
                    Console.WriteLine($"you defeated the {enemy.Name} and found {enemy.Reward} gold!");
                }

            }
            //met 1
            Enemy CreateEnemy()
            {
                Random random = new Random();
                string enemyName = enemies[random.Next(enemies.Length)];
                int reward = random.Next(5, 15);
                return new Enemy(enemyName, 30, 5, reward);
            }
            // met 2
            void Rest()
            {
                player.HP = player.MaxHP;
                Console.WriteLine("you have rested and recovered all your HP!");
            }
            // met 3
            void ShowStatus()
            {
                Console.WriteLine($"HP: {player.HP}/{player.MaxHP}");
                Console.WriteLine($"Gold: {player.Gold}");
            
            }

        }
    }
    // PLAYER CLASS
    class  Player
    { 
        public string Name;
        public string ClassType;
        public int HP;
        public int MaxHP;
        public int Damage;
        public int Gold;

        public Player(string name , string classType, int hp, int maxHP, int damage, int gold)
        {
            Name = name;
            ClassType = classType;
            HP = hp;
            MaxHP = maxHP;
            Damage = damage;
            Gold = gold;
        }
    }
    // ENEMY CLASS
     class Enemy 
    {
        public string Name;
        public int HP;
        public int Damage;
        public int Reward;

        public Enemy(string name, int hp, int damage, int reward)
        {
            Name = name;
            HP = hp;
            Damage = damage;
            Reward = reward;
        }
    }
}
