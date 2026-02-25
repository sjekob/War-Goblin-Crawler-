using GoblinCrawler;
using System;


namespace ConsoleApp1
{
    public class Enemy
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int Armor { get; set; }
        public int DodgeChance { get; set; }
        public int BlockChance { get; set; }
        public int CounterAttack { get; set; }
        private Random random = new Random();

        public void DisplayEnemy(Enemy enemy)
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("HP: " + HP);
            Console.WriteLine("Armor: " + Armor);
        }

        //display
        public class GoblinWarChief : Character
        {
            public GoblinWarChief()
            {
                Name = "Goblin War Chief";
                HP = 100;
                Armor = 20;
                MinAtk = 15;
                MaxAtk = 30;
                DodgeChance = 10;
                BlockChance = 15;
                CounterAttack = 10;

            }
        }

        public class Goblin : Character
        {
            public Goblin()
            {
                Name = "Goblin Minions";
                HP = 100;
                MinAtk = 15;
                MaxAtk = 25;
                Armor = 10;
            }
        }

        public class Golem : Character
        {
            public Golem()
            {
                Name = "Golem Minion";
                HP = 150;
                MinAtk = 15;
                MaxAtk = 50;
                Armor = 10;
            }
        }
    }

}
