using ConsoleApp1;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoblinCrawler
{
    public class Dungeons
    {
        // --- ROOM 1: ENTRANCE HALL ---
        public static void EntranceHall(Character activePlayer)
        {
            Console.WriteLine("\n---------------------------------------------------");
            Console.WriteLine("              >>> ENTRANCE HALL <<< ");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("You have entered the War Goblin's Lair. It is quiet here.");

            // Displaying current state
            Console.WriteLine($"Adventurer: {activePlayer.GetType().Name}");
            Console.WriteLine($"HP: {activePlayer.HP} | Armor: {activePlayer.Armor}");

            Console.WriteLine("\nPress Enter to move to the Trap Chamber...");
            Console.ReadLine();
        }

        // trap chamber method
        public static void TrapChamber(Character activePlayer)
        {
            Console.WriteLine("\n---------------------------------------------------");
            Console.WriteLine("             >>> TRAP CHAMBER <<< ");
            Console.WriteLine("---------------------------------------------------");
            Console.WriteLine("As you enter the room, you hear a faint clicking sound.");

            Random trap = new Random();

            //spike pit 30%
            if (trap.Next(1, 101) <= 30)
            {
                Console.WriteLine("CLICK! Sharp spikes shoot from the walls!");
                int spikeDamage = Math.Max(0, 20 - activePlayer.Armor);
                activePlayer.HP -= spikeDamage;
                Console.WriteLine($"Hit! You took {spikeDamage} damage. (HP: {activePlayer.HP})");
            }
            else
            {
                Console.WriteLine("You safely avoid the hidden spike pit.");
            }

            // poison darts 25%
            if (trap.Next(1, 101) <= 25)
            {
                Console.WriteLine("SWISH! A poison dart flies from the wall!");
                int dartDamage = Math.Max(0, 15 - activePlayer.Armor);
                activePlayer.HP -= dartDamage;
                Console.WriteLine($"Hit! You took {dartDamage} damage. (HP: {activePlayer.HP})");
            }
            else
            {
                Console.WriteLine("A dart whistles past your head but misses.");
            }

            Console.WriteLine("\nPress Enter to move to the Treasure Chamber...");
            Console.ReadLine();
        }

        //treasure chamber method
        public static void TreasureChamber(Character activePlayer)
        {
            Console.WriteLine("\n---------------------------------------------------");
            Console.WriteLine("             >>> TREASURE CHAMBER <<< ");
            Console.WriteLine("---------------------------------------------------");

            // Original HP to check if we should keep potions or use them
            int originalHP = activePlayer.HP;
            Enemy.Golem golem = new Enemy.Golem();
            Console.WriteLine("A " + golem.Name + " guards the gold!");
            Console.WriteLine("Golem Minion Health: " + golem.HP);


            while (activePlayer.HP > 0 && golem.HP > 0)
            {
                Console.WriteLine($"\n--- {activePlayer.Name}'s Turn (HP: {activePlayer.HP}) ---");
                Console.WriteLine("Press Enter to strike the Golem Minion...");
                Console.ReadLine();
                bool pSpecial;
                int pDmg = activePlayer.BasicAttack(out pSpecial);
                golem.TakeDamage(pDmg, pSpecial, activePlayer);

                if (golem.HP > 0)
                {
                    Console.WriteLine($"\n--- {golem.Name}'s Turn ---");
                    int gDmg = new Random().Next(golem.MinAtk, golem.MaxAtk + 1);
                    activePlayer.TakeDamage(gDmg, false, golem);
                }
            }

            // Loot Logic
            if (activePlayer.HP > 0)
            {
                Console.WriteLine("\nThe Golem is destroyed! You gather the loot:");
                Random lootGen = new Random();

                //gold loot (10-100)
                int items = lootGen.Next(3, 6);
                for (int i = 1; i <= items; i++)
                {
                    int gold = lootGen.Next(10, 101);
                    Console.WriteLine("- Found Treasure worth " + gold + " gold!");
                }

                //health potion (1-3)
                int foundPotions = lootGen.Next(1, 4);
                Console.WriteLine("\nYou also found " + foundPotions + " health potion(s)!");

                if (activePlayer.HP >= originalHP)
                {
                    //keep all pag full health
                    activePlayer.ExtraPotions += foundPotions;
                    Console.WriteLine("Your health is full! Potions stored for the boss. Total: " + activePlayer.ExtraPotions);
                }
                else
                {
                    //use one, restore the rest
                    int healValue = lootGen.Next(20, 61);
                    activePlayer.HP += healValue;
                    Console.WriteLine("You used 1 health potion: Healing... Restored " + healValue + " HP! Current HP: " + activePlayer.HP);

                    if (foundPotions > 1)
                    {
                        activePlayer.ExtraPotions += (foundPotions - 1);
                        Console.WriteLine("The extra potion was stored. Total: " + activePlayer.ExtraPotions);
                    }
                }
            }

            // Final result
            if (activePlayer.HP <= 0)
            {
                Console.WriteLine("\nYou were defeated by the Golem Minion... GAME OVER.");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("\nYou have cleared the chamber!");
                Console.WriteLine("Press Enter to move to the Goblin Barracks...");
                Console.ReadLine();
            }
        }
        public static void GoblinBarracks(Character activePlayer)
        {
            Console.WriteLine("\n---------------------------------------------------");
            Console.WriteLine("          >>> ROOM 3: GOBLIN BARRACKS <<<          ");
            Console.WriteLine("---------------------------------------------------");

            Random rand = new Random();
            int numGoblins = rand.Next(4, 7);
            Enemy.Goblin[] horde = new Enemy.Goblin[numGoblins];

            for (int i = 0; i < horde.Length; i++)
            {
                horde[i] = new Enemy.Goblin();
            }

            Console.WriteLine($"\nYou burst into the room and face {horde.Length} goblins!");

            int defeatedGoblins = 0;

            while (activePlayer.HP > 0 && defeatedGoblins < horde.Length)
            {
                // Check if HP is 15 or less and if the player has potions from the Treasure Chamber
                if (activePlayer.HP <= 15 && activePlayer.ExtraPotions > 0)
                {
                    int healValue = rand.Next(20, 61);
                    activePlayer.HP += healValue;
                    activePlayer.ExtraPotions -= 1;

                    Console.WriteLine("\nHealth is critical (15 or less)!");
                    Console.WriteLine($"You used an extra potion! Restored {healValue} HP.");
                    Console.WriteLine($"Current HP: {activePlayer.HP} | Potions left: {activePlayer.ExtraPotions}");
                    Console.WriteLine("---------------------------------------------------");
                }

                // --- Player's Turn ---
                Console.WriteLine($"\n--- {activePlayer.Name}'s Turn (HP: {activePlayer.HP}) ---");
                Console.WriteLine("Press Enter to strike the nearest goblin...");
                Console.ReadLine();

                Enemy.Goblin target = null;
                foreach (var g in horde)
                {
                    if (g.HP > 0)
                    {
                        target = g;
                        break;
                    }
                }

                if (target != null)
                {
                    bool pSpecial;
                    int pDmg = activePlayer.BasicAttack(out pSpecial);
                    target.TakeDamage(pDmg, pSpecial, activePlayer);

                    if (target.HP <= 0)
                    {
                        defeatedGoblins++;
                        Console.WriteLine("One goblin minion has been slain!");
                    }
                }

                // Goblins' Turn
                if (activePlayer.HP > 0 && defeatedGoblins < horde.Length)
                {
                    Console.WriteLine("\n--- Goblins Attack! ---");
                    foreach (var goblin in horde)
                    {
                        if (goblin.HP > 0)
                        {
                            // Calculate simple fixed range damage
                            int gDmg = rand.Next(goblin.MinAtk, goblin.MaxAtk + 1);
                            activePlayer.TakeDamage(gDmg, false, goblin);
                            if (activePlayer.HP <= 0) break;
                        }
                    }
                }
            }

            // Final result
            if (activePlayer.HP <= 0)
            {
                Console.WriteLine("\nYou were overwhelmed by the goblin horde... GAME OVER.");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("\nYou have cleared the barracks! The path to the Warchief is open.");
                Console.WriteLine("Press Enter to move to the last dungeon. THE WARCHIEF'S THRONE...");
                Console.ReadLine();
            }
        }

        //Goblin Warchief Throne method
        public static void GoblinWarchiefThrone(Character activePlayer)
        {
            Console.WriteLine("\n---------------------------------------------------");
            Console.WriteLine("              >>> THE WARCHIEF'S THRONE <<< ");
            Console.WriteLine("\n---------------------------------------------------");
            Console.WriteLine("The Goblin Warchief stands from his throne and roars!");

            Enemy.GoblinWarChief boss = new Enemy.GoblinWarChief();

            while (activePlayer.HP > 0 && boss.HP > 0)
            {
                //health potion
                if (activePlayer.HP <= 15 && activePlayer.ExtraPotions > 0)
                {
                    Random healRand = new Random();
                    int healValue = healRand.Next(20, 61); // 20-60 randomize
                    activePlayer.HP += healValue;
                    activePlayer.ExtraPotions -= 1;

                    Console.WriteLine("\n!!! EMERGENCY !!! Health is 15 or less!");
                    Console.WriteLine("You used an extra potion! Restored " + healValue + " HP.");
                    Console.WriteLine("Potions remaining: " + activePlayer.ExtraPotions);
                    Console.WriteLine("---------------------------------------------------");
                }

                //player attack
                Console.WriteLine($"\n--- {activePlayer.Name}'s Turn (HP: {activePlayer.HP}) ---");
                Console.WriteLine("Press Enter to strike the Warchief...");
                Console.ReadLine();
                bool playerIsSpecial;
                int playerDamage = activePlayer.BasicAttack(out playerIsSpecial);
                boss.TakeDamage(playerDamage, playerIsSpecial, activePlayer);

                //boss special attack
                if (boss.HP > 0)
                {
                    Console.WriteLine("\n--- " + boss.Name + " ---");
                    bool bossIsSpecial;
                    int bossDamage = boss.BasicAttack(out bossIsSpecial);

                    if (bossIsSpecial)
                    {
                        Console.WriteLine("WARCHIEF USES SMASHER!");
                    }

                    activePlayer.TakeDamage(bossDamage, bossIsSpecial, boss);
                }

                Console.WriteLine("---------------------------------------------------");
                Console.WriteLine(activePlayer.Name + " HP: " + activePlayer.HP + " | Boss HP: " + boss.HP);
            }

            //victory or defeat
            if (activePlayer.HP > 0)
            {
                Console.WriteLine("\n---------------------------------------------------");
                Console.WriteLine("           !!! VICTORY !!!                          ");
                Console.WriteLine("\n---------------------------------------------------");
                Console.WriteLine("The Goblin Warchief falls! YOU ARE HAILED AS HEROES!");
                Console.WriteLine("\n---------------------------------------------------");
            }
            else
            {
                Console.WriteLine("\nEverything goes dark... GAME OVER!!!");
            }

            Console.ReadLine();
        }
    }
}