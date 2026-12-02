/*
 * Programming 2 - Project - Winter 2025
 * Date: May 10th 2025
 * 
 * Description: The goal of this program is to create the Crazy Eights Game following the game rules.
 * The goal of the game is to be the first to get rid of all the cards in hand.
 * A player must play a card matching the suit or rank of the top card in the discard pile.
 * Score is calculated based on the remaining cards of each player.
 * All Eights are wild which means that when a player plays the wild card he/she must choose a suit.
 * If the player has no playable cards he/she must draw one card. If the drawn card is playable, then it can be played with and put on top of the discard pile.
 * When a player has one card left, he/she must say "Last Card". If the player did not say so, he/she must draw two penalty cards from the deck.
 * The game ends when one of the players finishes their hand first or when a maximum of 100 score is reached.
 */



using System.Text;
namespace CrazyEightsGame
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            GameRules game = null; //Current game state

            int menuChoice = 0;

            do
            {
                Console.WriteLine("Welcome to 'Programming 2 - Project - Winter 2025");
                Console.WriteLine("***************************************************************************************************************");
                Console.WriteLine("Game instructions:");
                Console.WriteLine("1. The game is played with a standard 52-card deck.");
                Console.WriteLine("2. All Eights are wild. If you play an Eight, you must choose a suit");
                Console.WriteLine("3. Players take turns playing a card that matches the top card of the discard pile.");
                Console.WriteLine("4. If you have no playable cards, draw one from the deck.");
                Console.WriteLine("5. The round ends when a player has no cards left. Points are calculated based on remaining cards of each player.");
                Console.WriteLine("6.If you have one card left in hand, you must say 'Last Card'. If you do not 2 penalty cards will be drawn from the deck.");
                Console.WriteLine("7.The game ends when a player reaches the target score or when a player finishes all the cards in hand.");
                Console.WriteLine("*****************************************************************************************************************");
                Console.WriteLine("Please choose an option:");
                Console.WriteLine("1.Start a new game");
                Console.WriteLine("2.Save current game to file");
                Console.WriteLine("3.Load game from file");
                Console.WriteLine("4.Quit");

                //Input validation for main menu choice
                bool isValid = false;
                while (!isValid)
                {
                    string userInput = Console.ReadLine();

                    if (int.TryParse(userInput, out menuChoice))
                    {
                        if (menuChoice >= 1 && menuChoice <= 4)
                        {
                            isValid = true;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter a number from 1 to 4.");
                        }
                    }
                }

                //Menu selection
                switch (menuChoice)
                {
                    case 1:
                        StartNewGame(ref game);
                        break;
                    case 2:
                        SaveCurrentGame(game);
                        break;
                    case 3:
                        LoadGameFromFile(ref game);
                        break;
                    case 4:
                        Quit();
                        break;
                }


            } while (menuChoice != 4);
        }

        /*
         * Prompts the user for number of players and wheter to include a bot.
         * Initializes the GameRules and starts the game.
         */

        static void StartNewGame(ref GameRules game)
        {
            Console.Clear();
            Console.WriteLine("Starting game...");
            int numberOfPlayers = GetNumberOfPlayers();

            bool isValidBotInput = false;
            bool isBotMode = false;

            //Prompts for bot mode
            while (!isValidBotInput)
            {
                Console.WriteLine("Would you like to play against a bot? (Y/N)");
                string playWithBot = Console.ReadLine().ToUpper();

                if(playWithBot == "Y")
                {
                    isBotMode = true;
                    isValidBotInput = true;
                }
                else if(playWithBot =="N")
                {
                    isBotMode = false;
                    isValidBotInput = true;
                }
                else
                {
                    Console.WriteLine("Invalid input! Please enter 'Y' for Yes or 'N' for No");
                }
            }
            game = new GameRules(numberOfPlayers,isBotMode);
            Console.Clear();
            PlayGame(game);
        }

        /*
         * Prompts the user to input a valid number of players (2 to 4)
         * 
         * Returns:
         * - An integer between 2 and 4
         * 
         */
        static int GetNumberOfPlayers()
        {
            int numberOfPlayers = 0;
            bool isValidInput = false;

            while (!isValidInput)
            {
                Console.WriteLine("How many players will be playing? Please choose a number between 2 and 4");
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out numberOfPlayers) && numberOfPlayers >= 2 && numberOfPlayers <= 4)
                {
                    isValidInput = true;
                }
                else
                {
                    Console.WriteLine("Invalid input.Plaese enter a number between 2 and 4");
                }
            }

            return numberOfPlayers;
        }

        /*
         * Main game loop that manages player turns, checks for round end,
         * and handles switching turns or returning to the main menu.
         */
        static void PlayGame(GameRules game)
        {
            bool isGameOver = false;
            int i = game.CurrentPlayerIndex;
            int playerCount = game.Players.Count;

            while (!isGameOver && !game.exitToMainMenu)
            {
                bool isRoundOver = false;

                while (!isRoundOver && !game.exitToMainMenu)
                {
                    Player player = game.Players[i];
                    Console.WriteLine($"\n{player.Name}'s turn");
                    
                    //Decides whether to play as bot or human
                    if(player.Name == "Bot")
                    {
                        game.PlayWithBot(player);
                    }
                    else
                    {
                        game.PlayTurn(player);
                    }

                    if (game.exitToMainMenu)
                    {
                        return; //When user inputs option 2, the exitToMainMenu boolean flag turns to true 
                    }

                    //Checks  if round is over
                    if (player.Hand.Count == 0)
                    {
                        game.EndRound(player);
                        isRoundOver = true;

                        //Checks for game over condition
                        for (int j = 0; j < game.PlayerScores.Count; j++)
                        {
                            PlayerScore score = game.PlayerScores[j];
                            if (score.points >= game.TargetScore)
                            {
                                Console.WriteLine($"\n {score.playerName} has won the game with {score.points}");
                                isGameOver = true;
                            }
                        }
                    }
                    else
                    {
                        //Moves to the next player's turn
                        i = (i + 1) % playerCount;
                        game.CurrentPlayerIndex = i;
                    }
                }

                //Asks if user wants to play another round
                if (!isGameOver && isRoundOver && !game.exitToMainMenu)
                {
                    bool isValidInput = false;

                    while (!isValidInput)
                    {
                        Console.WriteLine("\nWould you like to play another round? (Y/N)");
                        string userInput = Console.ReadLine().ToUpper();

                        if (userInput == "Y")
                        {
                            game.StartNewRound();
                            isValidInput = true;
                        }
                        else if (userInput == "N")
                        {
                            Console.WriteLine("Thank you for playing Crazy Eights!");
                            isGameOver = true;
                            isValidInput = true;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input. Please enter 'Y' or 'N'");
                        }
                    }
                }

            }

            
        }

        /*
         * Prompts for a file path and saves the current game state.
         */
        static void SaveCurrentGame(GameRules game)
        {
            if (game != null)
            {
                Console.WriteLine("Enter the file path to save the game:");
                string savePath = Console.ReadLine();
                game.SaveGame(savePath);
            }
            else
            {
                Console.WriteLine("No active game to save");
            }
        }

        /*
         * Prompts for a file path and loads a saved game, then resumes play.
         */
        static void LoadGameFromFile(ref GameRules game)
        {
            Console.WriteLine("Enter the file path to load the game:");
            string loadPath = Console.ReadLine();

            game = new GameRules(0, false, true); //Creates a placeholder game with no players, and skip dealing
            game.LoadGame(loadPath);

            bool isValidInput = false;

            //Prompting the user to choose between resuming the old game round or returning to main menu with input validation
            while (!isValidInput)
            {
                Console.WriteLine("\nWhat would like to do now?");
                Console.WriteLine("1.Resume the loaded game");
                Console.WriteLine("2.Return to main menu");

                string userInput = Console.ReadLine();

                //If option 1, then the game resumes 
                if(userInput =="1")
                {
                    isValidInput = true;
                    PlayGame(game);
                }
                //If option 2, it returns to main menu
                else if( userInput =="2")
                {
                    isValidInput = true;
                    Console.WriteLine("Returning to main menu...");
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please choose between 1 or 2");
                }
            }
        }

        /*
         * Displays exit message and ends the program.
         */
        static void Quit()
        {
            Console.WriteLine("Thank you for playing Crazy Eights! Exiting program...");
        }
    }
}
