using System;

namespace lab1alg
{
    class Program
    {
        static void Main(string[] args)
        {
            GamingDevice pc = new GamingDevice(Platform.WindowsPC);
            GamingDevice browser = new GamingDevice(Platform.Browser);
            Player player = new Player();

            Strategy starcraft = new Strategy("StarCraft II");
            Strategy warcraft = new Strategy("Warcraft III");
            Simulator nfs = new Simulator("Need for Speed: Underground 2");
            Simulator euroTruck = new Simulator("Euro Truck Simulator 2");
            OnlineCasino casino = new OnlineCasino("Lucky Spins 777");

            nfs.Wheel = new SteeringWheel("Logitech G29");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("        GAME MENU          ");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Add game to player's inventory");
                Console.WriteLine("2. Run on PC (Windows)");
                Console.WriteLine("3. Launch the game in the Browser");
                Console.WriteLine("4. Stop the current game");
                Console.WriteLine("0. Exit simulation");
                Console.Write("Choose an action (enter a number): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.WriteLine("\n--- Avaliable Games ---");
                        Console.WriteLine("1. StarCraft II (Strategy))");
                        Console.WriteLine("2. Warcraft III (Strategy)");
                        Console.WriteLine("3. Need for Speed (driving simulator)");
                        Console.WriteLine("4. Euro Truck Simulator (driving simulator)");
                        Console.WriteLine("5. Lucky Spins 777 (Online-casion)");
                        Console.Write("Select game to add: ");
                        string gameChoice = Console.ReadLine();
                        
                        Game selectedGame = null;
                        if (gameChoice == "1") selectedGame = starcraft;
                        else if (gameChoice == "2") selectedGame = warcraft;
                        else if (gameChoice == "3") selectedGame = nfs;
                        else if (gameChoice == "4") selectedGame = euroTruck;
                        else if (gameChoice == "5") selectedGame = casino;

                        if (selectedGame != null)
                        {
                            bool added = player.AddGame(selectedGame);
                            if (added)
                                Console.WriteLine($"\n[Success] Game «{selectedGame.Title}» added.");
                            else
                                Console.WriteLine($"\n[Denied] Failed to add «{selectedGame.Title}».The player already has a game of this genre (and it's not a simulator).");
                        }
                        else
                        {
                            Console.WriteLine("\n[Error] Invalid game selection.");
                        }
                        break;

                    case "2":
                        Console.Write("\nEnter the exact name of the game to run on your PC (for example, StarCraft II):");
                        string pcGameTitle = Console.ReadLine();
                        Game gameToPlayOnPc = FindGameByTitle(pcGameTitle, starcraft, warcraft, nfs, euroTruck, casino);
                        
                        if (gameToPlayOnPc != null)
                        {
                            Console.WriteLine("\n" + player.PlayGame(gameToPlayOnPc, pc));
                        }
                        else
                        {
                            Console.WriteLine("\n[Error] A game with that name was not found in the database.");
                        }
                        break;

                    case "3":
                        Console.Write("\nEnter the exact name of the game to launch in the browser (for example, Lucky Spins 777): ");
                        string browserGameTitle = Console.ReadLine();
                        Game gameToPlayOnBrowser = FindGameByTitle(browserGameTitle, starcraft, warcraft, nfs, euroTruck, casino);
                        
                        if (gameToPlayOnBrowser != null)
                        {
                            Console.WriteLine("\n" + player.PlayGame(gameToPlayOnBrowser, browser));
                        }
                        else
                        {
                            Console.WriteLine("\n[Error] A game with that name was not found in the database.");
                        }
                        break;

                    case "4":
                        Console.WriteLine("\n--- Closing games ---");
                        Console.WriteLine("PC: " + player.StopPlaying(pc));
                        Console.WriteLine("Browser: " + player.StopPlaying(browser));
                        break;

                    case "0":
                        isRunning = false;
                        Console.WriteLine("\nEnding the simulation.");
                        break;

                    default:
                        Console.WriteLine("\n[Error] Unknown command. Please enter a number from 0 to 4.");
                        break;
                }
            }
        }

        static Game FindGameByTitle(string title, params Game[] games)
        {
            foreach (var game in games)
            {
                if (game.Title.Equals(title, StringComparison.OrdinalIgnoreCase))
                {
                    return game;
                }
            }
            return null;
        }
    }
}