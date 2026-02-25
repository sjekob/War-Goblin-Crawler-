// LOUIS NEO LOK
// MARC JACOB CARINO

using GoblinCrawler;
using System;

namespace GoblinCrawler
{
    class WarGoblinCrawler
    {
        static void Main()
        {
            Console.WriteLine("Welcome to Goblin Crawler!");
            Console.WriteLine("**************************");
            Console.WriteLine("Choose your character:");
            Console.WriteLine("1. Warrior");
            Console.WriteLine("2. Mage");
            Console.WriteLine("3. Ranger");
            Console.WriteLine("4. Ninja");
            Console.WriteLine("5. Thief");
            Console.WriteLine("6. Druid");
            Console.Write("Enter the number of your choice: ");

            // We initialize this to null so we can assign the specific class to it
            Character activePlayer = null;
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("You have chosen: ");
                    Character.Warrior warrior = new Character.Warrior();
                    activePlayer = warrior;
                    warrior.DisplayCharacter(warrior);
                    Dungeons.EntranceHall(activePlayer);
                    Dungeons.TrapChamber(activePlayer);
                    Dungeons.TreasureChamber(activePlayer);
                    Dungeons.GoblinBarracks(activePlayer);
                    Dungeons.GoblinWarchiefThrone(activePlayer);
                    break;
                case 2:
                    Console.WriteLine("You have chosen: ");
                    Character.Mage mage = new Character.Mage();
                    activePlayer = mage;
                    mage.DisplayCharacter(mage);
                    Dungeons.EntranceHall(activePlayer);
                    Dungeons.TrapChamber(activePlayer);
                    Dungeons.TreasureChamber(activePlayer);
                    Dungeons.GoblinBarracks(activePlayer);
                    Dungeons.GoblinWarchiefThrone(activePlayer);
                    break;
                case 3:
                    Console.WriteLine("You have chosen: ");
                    Character.Ranger ranger = new Character.Ranger();
                    activePlayer = ranger;
                    ranger.DisplayCharacter(ranger);
                    Dungeons.EntranceHall(activePlayer);
                    Dungeons.TrapChamber(activePlayer);
                    Dungeons.TreasureChamber(activePlayer);
                    Dungeons.GoblinBarracks(activePlayer);
                    Dungeons.GoblinWarchiefThrone(activePlayer);
                    break;
                case 4:
                    Console.WriteLine("You have chosen: ");
                    Character.Ninja ninja = new Character.Ninja();
                    activePlayer = ninja;
                    ninja.DisplayCharacter(ninja);
                    Dungeons.EntranceHall(activePlayer);
                    Dungeons.TrapChamber(activePlayer);
                    Dungeons.TreasureChamber(activePlayer);
                    Dungeons.GoblinBarracks(activePlayer);
                    Dungeons.GoblinWarchiefThrone(activePlayer);
                    break;
                case 5:
                    Console.WriteLine("You have chosen: ");
                    Character.Thief thief = new Character.Thief();
                    activePlayer = thief;
                    thief.DisplayCharacter(thief);
                    Dungeons.EntranceHall(activePlayer);
                    Dungeons.TrapChamber(activePlayer);
                    Dungeons.TreasureChamber(activePlayer);
                    Dungeons.GoblinBarracks(activePlayer);
                    Dungeons.GoblinWarchiefThrone(activePlayer);
                    break;
                case 6:
                    Console.WriteLine("You have chosen: ");
                    Character.Druid druid = new Character.Druid();
                    activePlayer = druid;
                    druid.DisplayCharacter(druid);
                    Dungeons.EntranceHall(activePlayer);
                    Dungeons.TrapChamber(activePlayer);
                    Dungeons.TreasureChamber(activePlayer);
                    Dungeons.GoblinBarracks(activePlayer);
                    Dungeons.GoblinWarchiefThrone(activePlayer);
                    break;
            }
            Console.ReadLine();
        }
    }
}