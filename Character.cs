using System;


namespace GoblinCrawler
{
    //Character class to hold all the information about the character, such as name, health, strength, etc.
    public class Character
    {
        public string Name { get; set; }
        public int HP { get; set; }
        public int Armor { get; set; }
        public int DodgeChance { get; set; }
        public int BlockChance { get; set; }
        public int CounterAttack { get; set; }
        public int MinAtk { get; set; }
        public int MaxAtk { get; set; }
        public int ExtraPotions { get; internal set; }

        private Random random = new Random();


        //basic attack 
        public int BasicAttack(out bool isSpecial)
        {
            int damage = random.Next(MinAtk, MaxAtk + 1);

            // 20% chance for a special attack
            isSpecial = random.Next(0, 100) < 20;

            if (isSpecial)
            {
                damage *= 2;
                Console.WriteLine("Special Attack! Damage is doubled to " + damage);
            }
            else
            {
                Console.WriteLine(Name + " attacks normally for " + damage);
            }
            return damage;
        }

        //take damage
        public void TakeDamage(int incomingDmg, bool isSpecial, Character attacker)
        {
            //special attack
            if (isSpecial)
            {
                HP -= incomingDmg;
                Console.WriteLine(Name + " hit by a Special Attack! Defense is ignored. Remaining HP: " + HP);
                return;
            }

            //dodge
            if (random.Next(1, 101) <= DodgeChance)
            {
                Console.WriteLine(Name + " successfully dodged the attack!");
                return;
            }

            //counter attack
            if (attacker != null)
            {
                if (random.Next(1, 101) <= CounterAttack)
                {
                    Console.WriteLine(Name + " countered! " + attacker.Name + " takes " + incomingDmg + " damage!");
                    attacker.HP -= incomingDmg;
                    return;
                }
            }

            // damage reduction
            int finalDmg = incomingDmg;

            // Check for Block
            if (random.Next(1, 101) <= BlockChance)
            {
                finalDmg = finalDmg / 2;
                Console.WriteLine(Name + " blocked! Damage reduced to " + finalDmg);
            }

            //damage armor
            int damageAfterArmor = finalDmg - Armor;

            if (damageAfterArmor <= 0)
            {
                Console.WriteLine(Name + "'s armor absorbed the entire hit!");
            }
            else
            {
                HP -= damageAfterArmor;
                Console.WriteLine(Name + " takes " + damageAfterArmor + " damage after armor. Remaining HP: " + HP);
            }
        }


        //display
        public void DisplayCharacter(Character character)
        {
            Console.WriteLine("Name: " + Name);
            Console.WriteLine("HP: " + HP);
            Console.WriteLine("Armor: " + Armor);
        }

        //method to display the character's information
        public class Warrior : Character
        {
            public Warrior()
            {
                Name = "Warrior";
                HP = 100;
                Armor = 20;
                MinAtk = 20;
                MaxAtk = 50;
                DodgeChance = 15;
                BlockChance = 20;
                CounterAttack = 10;
            }
        }

        public class Mage : Character
        {
            public Mage()
            {
                Name = "Mage";
                HP = 75;
                Armor = 15;
                MinAtk = 10;
                MaxAtk = 60;
                DodgeChance = 20;
                BlockChance = 30;
                CounterAttack = 10;
            }
        }

        public class Ranger : Character
        {
            public Ranger()
            {
                Name = "Ranger";
                HP = 80;
                Armor = 15;
                MinAtk = 5;
                MaxAtk = 15;
                DodgeChance = 25;
                BlockChance = 10;
                CounterAttack = 20;
            }
        }

        public class Ninja : Character
        {
            public Ninja()
            {
                Name = "Ninja";
                HP = 60;
                Armor = 10;
                MinAtk = 5;
                MaxAtk = 15;
                DodgeChance = 35;
                BlockChance = 5;
                CounterAttack = 15;
            }
        }

        public class Thief : Character
        {
            public Thief()
            {
                Name = "Thief";
                HP = 60;
                Armor = 10;
                MinAtk = 5;
                MaxAtk = 15;
                DodgeChance = 40;
                BlockChance = 5;
                CounterAttack = 20;
            }
        }

        public class Druid : Character
        {
            public Druid()
            {
                Name = "Druid";
                HP = 75;
                Armor = 15;
                MinAtk = 5;
                MaxAtk = 15;
                DodgeChance = 20;
                BlockChance = 15;
                CounterAttack = 15;
            }
        }
    }
}