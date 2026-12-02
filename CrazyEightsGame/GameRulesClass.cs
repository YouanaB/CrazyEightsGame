using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    public class GameRules
    {
        //Fields used to manage the game state
        private List<Card> _discardPile; // The pile of cards that have been played
        private Deck _deck; //The main deck to draw cards from
        private List<Player> _players; //List of players in the game
        private List<PlayerScore> _playerScores; //Tracks each player's score
        private int _currentPlayerIndex; //Index of the current player taking turn
        private int _targetScore; //The score needed to win the game
        private const int SCORE_TARGET = 100; //Target score to end the game (constant)
        private Suit _currentDeclaredSuit; //Suit declared after playing an Eight
        public bool exitToMainMenu = false; //Indication to exit to the main menu from a turn
        private bool _isBotMode = false;

        /*
         * Constructor: Initializes the game rules and player setup.
         * Parameters:
         * 1. numberOfPlayers: Number of players in the game
         * 2. skipDeal: If true, it skips the dealing cards initially
         */
        public GameRules(int numberOfPlayers, bool isBotMode, bool skipDeal = false)
        {
            _isBotMode = isBotMode;

            _deck = new Deck(); //Creates a new deck
            _players = new List<Player>(); //Initializes empty player deck
            _discardPile = new List<Card>(); //Initializes empty discard pile
            _currentPlayerIndex = 0; //Starts with player at index 0
            _targetScore = SCORE_TARGET; //Sets default target score
            _playerScores = new List<PlayerScore>(); //Initializes score tracker



            if(!skipDeal)
            {
                InitializePlayers(numberOfPlayers); //Creates players and assigns names
                DealCards(); //Deal cards to players
            }
        }

        /*
         * Property to access the list of players
         */
        public List<Player> Players
        {
            get { return _players; }
        }

        /*
         * Property to access the player score list
         */
        public List<PlayerScore> PlayerScores
        {
            get { return _playerScores; }
        }
        /*
         * Property to access the target score
         */
        public int TargetScore
        {
            get { return _targetScore; }
        }
        
        /*
         * Property to get/set the current player index
         */
        public int CurrentPlayerIndex
        {
            get { return _currentPlayerIndex; }
            set { _currentPlayerIndex = value; }
        }
        /*
         * Initializes all players with names and empty hands
         * Parameter:
         * 1. numberOfPlayers: The number of players to create
         * 
         */
        private void InitializePlayers(int numberOfPlayers)
        {
            //Looping through the number of players to create each one
            for (int i =0; i < numberOfPlayers; i++)
            {
                //If bot mode is enabled and this is player 2 (index 1), it creates a bot
                if (_isBotMode && i == 1)
                {
                    _players.Add(new Player("Bot", new Hand())); //Adds a bot with the name "Bot"
                    _playerScores.Add(new PlayerScore("Bot's score:", 0));
                }
                else
                {
                    string playerName = " ";
                    bool isValidName = false;

                    //Input validation for a valid name. Name can be made out of letters and numbers and even symbols but not only numbers
                    while (!isValidName)
                    {
                        Console.WriteLine($"Please enter name for Player {i + 1}:"); //Prompts the user to enter a player name
                        playerName = Console.ReadLine();

                        //Checks if name is not null or empty
                        if (playerName != null && playerName != " ")
                        {
                            bool isDigits = true;

                            //Looping through each character of the name 
                            for (int j = 0; j < playerName.Length; j++)
                            {
                                //If non-digit character is found, the name is valid
                                if (playerName[j] < '0' || playerName[j] > '9')
                                {
                                    isDigits = false;
                                }
                            }

                            //If the name contains letters or symbol, it is valid 
                            if (!isDigits)
                            {
                                isValidName = true;
                            }
                            else
                            {
                                Console.WriteLine("Invalid name! Name cannot be made only of numbers.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid name! Name cannot be empty.");
                        }
                    }

                    Player newPlayer = new Player(playerName, new Hand()); //Create a new player with an empty hand
                    _players.Add(newPlayer); //Add player to the player list
                    _playerScores.Add(new PlayerScore($"Player {i + 1}'s score:", 0)); //Add a new score entry for th player
                }
            }
        }

        /*
         * Deal cards to each player and sets the first card on the discard pile.
         * Sets the declared suit if the first card is an Eight
         */
        public  void DealCards()
        {
            int cardsPerPlayer;

            //Determine how many cards to deal based on the player count
            if(_players.Count == 2)
            {
                cardsPerPlayer = 7;
            }
            else
            {
                cardsPerPlayer = 5;
            }

            //Deal the cards if it was a round played on table
            for (int i =0; i < cardsPerPlayer; i++)
            {
                foreach(Player player in _players)
                {
                   // RefillDrawPile();
                    Card drawnCard = _deck.DrawCard(); //Draw a card from the deck
                    player.Hand.AddCard(drawnCard); //Add the card to the player's hand
                }
            }


            //Draw the first card to start the discard pile
            Card firstCard = _deck.DrawCard();
            _discardPile.Add(firstCard); //Place it on the discard pile

        DisplayTopCard(); //Display the top card for the players
           

            //If the first card is an Eight, the user gets propmted for a declred suit
            if (firstCard.Rank == Rank.Eight)
            { 
                bool isValidSuit = false;

                while (!isValidSuit)
                {
                    Console.WriteLine("The first card is an Eight! Please choose a suit(Hearts, Diamonds, Clubs, Spades):");
                   string suitChoice = Console.ReadLine();

                    try
                    {
                        
                        //Converts the string input into a Suit enum
                        _currentDeclaredSuit = (Suit)Enum.Parse(typeof(Suit), suitChoice, true);
                        Console.WriteLine($"The choosen suit is {_currentDeclaredSuit}");
                        isValidSuit = true;
                    }
                    catch (ArgumentException)
                    {
                        Console.WriteLine("Invalid suit! Please choose a valid suit(Hearts,Diamonds,Clubs,Spades):"); //If input was invalid, it prompts the user again to enter the valid suit (input validation)
                    }
                }
            }
            else
            {
                _currentDeclaredSuit = firstCard.Suit; //If it is not an Eight, the declared suit is the suit of the first card
            }
        }

        /*
         * Handles the full logic for a single player's turn: including sorting, choosing to play or draw card, and 
         * deciding next actions (continue, view leaderboard, or quit).
         * Parameters:
         * 1. player: The player whose turn is being played
         */
        public void PlayTurn(Player player)
        {
             DisplayTopCard(); //Shows the current top card of the discard pile

            Card topCard = _discardPile[_discardPile.Count - 1]; //Gets the current top card

            player.Hand.DisplayHand(); //Shows the player's current hand

            //Prompts player if they want to sort their hand
            bool isValidSortingInput = false;
            while (!isValidSortingInput)
            {
                Console.WriteLine("Do you want to sort your hand? (Y/N)");
                string userInput = Console.ReadLine().ToUpper();

                //If Y, the SortHand() function sorts the card first by suit and then by rank
                //Input validation
                if (userInput == "Y")
                {
                    player.SortHand();
                    Console.WriteLine($"{player.Name}'s hand has been sorted");
                    isValidSortingInput = true;
                }
                else if (userInput == "N")
                {
                    Console.WriteLine($"{player.Name} chose not to sort their hand.");
                    isValidSortingInput = true;
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please enter 'Y' or 'N");
                }
            }

            player.Hand.DisplayHand(); //Shows the hand again after sorting

            List<Card> playableCards = player.Hand.GetPlayableCards(topCard, _currentDeclaredSuit); //Gets the list of playable cards based in current top card and declared suit

            if (playableCards.Count >0)
            {
                bool isValidInput = false;

                //Prompting user to play or draw 
                //Input validation
                while (!isValidInput)
                {
                    Console.WriteLine("Would like to play a card or draw one? P= Play / D = Draw (P/D)");
                    string input = Console.ReadLine().ToUpper();

                    if (input == "P")
                    {
                        PlayCard(player, playableCards, topCard, ref _currentDeclaredSuit); //Plays a card
                        isValidInput = true;
                    }
                    else if (input == "D")
                    {
                        DrawCard(player, topCard,ref _currentDeclaredSuit); //Draws a card instead
                        isValidInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input! You must choose 'P' to play or 'D' to draw");
                    }
                }
            }
            else
            {
                //No playable cards, player must draw
                Console.WriteLine("You have no playable cards. You must draw a card.");

                DrawCard(player, topCard, ref _currentDeclaredSuit);
            }

            CheckLastCard(player);//If there is 1 card left, check if player would like to say "Last Card"

            //After turn ends, offering the user some follow-up options
            bool showMenu = false;
            while (!showMenu)
            {
                Console.WriteLine("Please choose your next action:");
                Console.WriteLine("1.Continue playing");
                Console.WriteLine("2.Quit to main menu");

                string userInput = Console.ReadLine();

                switch (userInput)
                {
                    case "1":
                        showMenu = true; //continue playing
                        break;
                    case "2":
                        Console.WriteLine("Exiting to main menu...");
                        exitToMainMenu = true;
                        showMenu = true;
                        break;
                    default:
                        Console.WriteLine("Invalid entry! Please choose 1,2, or 3");
                        break;


                }
            }

           /* if(player.Hand.Count ==0)
            {
                EndRound(player);
            }
            else
            {
                _currentPlayerIndex = (_currentPlayerIndex + 1) % _players.Count;
            }
           */
        }

        /*
         * Lets the player choose and play a card from the list of playable cards
         * If the played card is an Eight, prompts the player to choose a new suit
         * Parameters:
         * 1.player: The current player
         * 2.playableCards: List of cards they can play
         * 3.topCard: Top card on the discard pile
         * 4.currentSuit: Reference tot the current declared suit 
         */
        private void PlayCard(Player player, List<Card> playableCards, Card topCard, ref Suit currentSuit)
        {
            bool isValidInput = false;
            int cardIndex = -1;

            //Ask the player to pick a card by number
            while (!isValidInput)
            { Console.WriteLine("Please select the card you want to play by number:");

                for (int i = 0; i < playableCards.Count; i++)
                {
                    Console.WriteLine($"{i + 1}:");
                    playableCards[i].CardColor();
                    Console.WriteLine();
                }

                string userInput = Console.ReadLine();

                //Input validation
                if (int.TryParse(userInput, out cardIndex))
                {
                    cardIndex -= 1; //Subtract 1 from the value of cardIndex to match the actual index used in the list
                    if (cardIndex >= 0 && cardIndex < playableCards.Count)
                    {
                        isValidInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Input! Please choose a number from the list");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid Input! Please enter a number.");
                }
            }


            Card chosenCard = playableCards[cardIndex];
            player.PlayChosenCard(chosenCard); //Remove card from hand
            _discardPile.Add(chosenCard); //Add to discard pile

         // DisplayTopCard();
            Console.WriteLine($"{player.Name} plays:");
       chosenCard.CardColor();

            //If card is an Eight, prompts the player to choose a new suit
            if (chosenCard.Rank == Rank.Eight)
            {
                bool isValidSuit = false;

                //Input validation
                while (!isValidSuit)
                {
                    Console.WriteLine("Please choose a suit for the Eight (Hearts ♥,Diamonds ♦,Clubs ♣,Spades ♠):");
                    string chosenSuit = Console.ReadLine();

                    if (Enum.TryParse<Suit>(chosenSuit, true, out Suit rightSuit))
                    {
                        currentSuit = rightSuit; //Updates the declared suit
                        Console.WriteLine($"\n{player.Name} chooses {currentSuit} as the suit.");
                        isValidSuit = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid suit! Please enter one of:Hearts ♥,Diamonds ♦,Clubs ♣,Spades ♠");
                    }
                }
            }
        }

        /*
         * Draws a card for the player and plays it immediately if it is valid.
         * If it is an Eight, lets the player choose a new suit.
         * Parameters:
         * 1.player: The player drawing the card
         * 2.topCard:The current top
         * 3. currentSuit: Reference to the current declared suit
         */
        private void DrawCard(Player player, Card topCard,ref Suit currentSuit)
        {
            RefillDrawPile();
            Card drawnCard = player.DrawCard(_deck); //player draws a card from the deck
            Console.WriteLine($"{player.Name} draws a card:");
            drawnCard.CardColor();

            if(drawnCard.IsPlayable(topCard, currentSuit)) // Check if the drawn card can be played
            {
                player.PlayChosenCard(drawnCard);
                _discardPile.Add(drawnCard);
                Console.WriteLine($"{player.Name} plays {drawnCard}:");
                drawnCard.CardColor();

                //If the drawn card is an Eight, the player chooses a new suit
                if(drawnCard.Rank == Rank.Eight)
                {
                    bool isValidSuit = false;
                    //Input Validation
                    while (!isValidSuit)
                    {
                        Console.WriteLine("Please choose a suit for the Eight (Hearts ♥,Diamonds ♦,Clubs ♣,Spades ♠):");
                        string chosenSuit = Console.ReadLine();

                        try
                        {
                            Suit selectedSuit = (Suit)Enum.Parse(typeof(Suit), chosenSuit, true);
                            currentSuit  = selectedSuit; //Updates the declared suit
                            Console.WriteLine($"{player.Name} chooses {currentSuit} as the suit.");
                            isValidSuit = true;
                        }
                        catch
                        {

                            Console.WriteLine("Invalid suit! Please enter one of:Hearts ♥,Diamonds ♦,Clubs ♣,Spades ♠");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine($"{player.Name} cannot play the drawn card");
            }
        }

        /*
         * Displays the leaderboard in descending order based on player's score
         */

       

        /*
         * Displays the top card from the discard pile along with the declared suit if it is an Eight
         */
        private void DisplayTopCard()
        {
            if (_discardPile.Count > 0)
            {
                Card topCard = _discardPile[_discardPile.Count - 1];
                Console.WriteLine("Top card in discard pile:");
                topCard.CardColor();

                if (topCard.Rank == Rank.Eight)
                {
                    Console.WriteLine($"Current declared suit: {_currentDeclaredSuit}");
                }
            }
        }

        /*
         * Checks if the player is down to one card and prompts them to say "Last Card"
         * This method enforces a penalty if they do not say it 
         * Penalty: draws to extra card
         * Parameter:
         * 1.player: The player being checked
         */
        private void CheckLastCard(Player player)
        {
            if(player.Hand.Count ==1)
            {
                bool saidLastCard = false;

                while (!saidLastCard)
                {
                    Console.WriteLine($"{player.Name},would you like to say 'Last Card'? Please type 'Last Card' or 'No'");
                    string userInput = Console.ReadLine().ToLower();

                    if (userInput == "last card") 
                    {
                        Console.WriteLine("You said 'Last Card'. Good luck!");
                        saidLastCard = true;
                    }
                    else if(userInput == "no")
                    {
                        //Penalty for not saying "Last Card"
                        Console.WriteLine("You chose not to say 'Last Card'. You must draw two penality cards");
                        player.DrawCard(_deck);
                        player.DrawCard(_deck);
                        saidLastCard = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input. Please excatly type 'Last Card' or 'No'");
                    }
                }

            }
        }
        /*
         * Ends the round, calculates points based on remaining cards,
         * it also updates the winner's score, and checks if the game is over
         * Parameter:
         * 1.player: Player who ended the round 
         */
        public void EndRound(Player winner)
        {
            Console.WriteLine($"\n {winner.Name} wins the round! \n");
            Console.WriteLine("Calculating round points based on the other's player(s) cards in hand: \n");

            int roundPoints = 0;

            foreach (Player player in _players)
            {
                if (player != winner)
                {
                    Console.WriteLine($" - {player.Name} had the following card(s) left:");
                    int penaltyPoints = 0;

                    foreach (Card card in player.Hand.GetCards())
                    {
                        int cardScore = card.GetCardScore(); //Gets the point value of the card
                        card.CardColor();
                        Console.WriteLine($"{cardScore} points");
                        penaltyPoints += cardScore;
                    }

                    roundPoints += penaltyPoints;
                    Console.WriteLine($"\n{player.Name}'s card's total:{penaltyPoints} points\n");
                }
            }

            Console.WriteLine($"Total points for this round: {roundPoints}");

            //Add round points to the winner's score
            for (int i =0; i < _playerScores.Count;i++)
            {
                if (_playerScores[i].playerName == winner.Name)
                {
                    PlayerScore updatedScore = _playerScores[i];
                    updatedScore.points += roundPoints;
                    _playerScores[i] = updatedScore;
                }
            }
            //Checking if the game is over
            bool isGameOver = false;
            foreach (PlayerScore playerScore in _playerScores)
            {
               if(playerScore.points >= _targetScore)
                {
                    Console.WriteLine($"{playerScore.playerName} has reached the target score and wins the game ");
                    isGameOver = true;
                }
            }

            if(isGameOver)
            {
                Console.WriteLine("Thank you for playing! Exiting game");
            }
        }

       /* private int CalculatePointsForRemainingCards(Player player)
        {
            int totalPoints = 0;

            foreach (Card card in player.Hand.GetCards())
            {
                totalPoints += card.GetCardScore();
            }

            return totalPoints;
        }
       */

        /*
         * Starts a new round by resetting the deck and hands, then dealind cards again
         */
        public void StartNewRound()
        {
            _deck = new Deck(); //Create a new deck
            _discardPile.Clear(); //Empty discard pile

            foreach(Player player in _players)
            {
                if(player != null)
                {
                    player.Hand = new Hand(); //Reset the player's hand
                }
            }

            DealCards(); //Deal cards for the new round
        }

        /*
         * Checks if the draw pile (deck) is empty and, id so refills it using the cards from the discard pile
         * (except for the top card). 
         * It ensures that players can continue drawing cards even after the original deck runs out.
         */
        private void RefillDrawPile()
        {
            if(_deck.IsEmpty()) //Checks if the the deck is empty before attempting to refill
            {
                List<Card> discardPileWithoutTop = new List<Card>(); //Creates a list to hold all cards except the top card from the discard pile

                for (int i =0; i < _discardPile.Count-1; i++) //Creates a copy of all cards from discard pile except the top one
                {
                    discardPileWithoutTop.Add(_discardPile[i]);
                }

                _deck.AddCards(discardPileWithoutTop); //Adds the cards back into the deck

                _deck.Shuffle(); //Shuffles the deck randomly 

                Card topCard = _discardPile[_discardPile.Count - 1]; //Keeps the top card of the discard pile

                _discardPile.Clear(); //Clears the pile
                _discardPile.Add(topCard); //Top card is re-added 

                Console.WriteLine("The draw pile has been refilled from the dicard pile");
            }
        }
       

        /*
         * Saves the current game state (players, cards, discard pile, scores) to a file
         * Paramter:
         * 1.filePathe: The path to the file where the game will be saved
         */
        public void SaveGame(string filePath)
        {
            StreamWriter writer = null;

            try
            {
                writer = new StreamWriter(filePath);

                writer.WriteLine(_currentPlayerIndex); //Saves the index of the current player
                writer.WriteLine(_targetScore); //Saves the target score to win the game
                writer.WriteLine(_players.Count); // Saves the number of players 

                //Saves each player's name, hand size, and hand cards
                foreach (Player player in _players)
                {
                    writer.WriteLine(player.Name); //Saves the player's name
                    writer.WriteLine(player.Hand.Count); //Saves the number of cards in hand

                    foreach (Card card in player.Hand.GetCards())
                    {
                        //Saves the suit and rank of each card as integers
                        writer.WriteLine((int)card.Suit);
                        writer.WriteLine((int)card.Rank);
                    }
                }

                writer.WriteLine(_discardPile.Count); //Saves the number of cards that are in the discard pile
                //Saves each card in the discard pile (suit and rank)
                foreach(Card card in _discardPile)
                {
                    writer.WriteLine((int)card.Suit);
                    writer.WriteLine((int)card.Rank);
                }

                writer.WriteLine((int)_currentDeclaredSuit); //Saves the current declared suit (after an Eight is played)

                //Saves each player's score
                foreach (PlayerScore playerScore in _playerScores )
                {
                    writer.WriteLine(playerScore.points);
                }

                Console.WriteLine("Game have been saved successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occurred while saving the game:{ex.Message}");
            }
            finally
            {
                if(writer != null)
                {
                    writer.Close();
                }
            }

        }

        /*
         * Loads a previously saved game state from a file
         * Parameter:
         * 1.filePath: The path to the saved game file
         */
        public void LoadGame(string filePath)
        {
            StreamReader reader = null;

            try
            {
                reader = new StreamReader(filePath);

                _currentPlayerIndex = int.Parse(reader.ReadLine()); //Loads the current player index
                _targetScore = int.Parse(reader.ReadLine()); //Loads the target score to win

                int numOfPlayers = int.Parse(reader.ReadLine()); //Reads the number of players

                _players.Clear();//Clears the current list of players
                _playerScores.Clear();

                //Loads each player's data
                for (int i =0; i < numOfPlayers; i++)
                {
                    string playerName = reader.ReadLine(); //Loads the player name

                    Hand playerHand = new Hand(); //Creates the new empty hand

                    int handSize = int.Parse(reader.ReadLine()); //Reads the number of cards in hand

                    for (int j =0; j < handSize; j++)
                    {
                        //Reads each card's suit and rank
                        Suit suit = (Suit)int.Parse(reader.ReadLine());
                        Rank rank = (Rank)int.Parse(reader.ReadLine());

                        //Add card to the player's hand
                        playerHand.AddCard(new Card(suit, rank));

                    }

                    //Adds the new player with their hand to the player list
                    _players.Add(new Player(playerName, playerHand));
                    _playerScores.Add(new PlayerScore($"{playerName}'s score:", 0)); //Adds score to 0
                 
                }

                //Loads the discard pile size
                int discardPileSize = int.Parse(reader.ReadLine());
                _discardPile.Clear(); //Clears the current discard pile

                //Loads the cards into the discard pile
                for (int i =0; i < discardPileSize; i++)
                {
                    Suit suit = (Suit)int.Parse(reader.ReadLine());
                    Rank rank = (Rank)int.Parse(reader.ReadLine());
                    _discardPile.Add(new Card(suit, rank));
                }

                //Loads the declared suit (if last card was an Eight)
                _currentDeclaredSuit = (Suit)int.Parse(reader.ReadLine());

                //Loads each player's score
                for(int i =0; i < _playerScores.Count; i++)
                {
                    int points = int.Parse(reader.ReadLine());
                    PlayerScore playerScore = _playerScores[i];
                    playerScore.points  = points;
                    _playerScores[i] = playerScore; //Saves the updated score
                }
                Console.WriteLine("Game loaded successfully");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error has occured while loading the game: {ex.Message}");
            }
            finally
            {
                if(reader !=null)
                {
                    reader.Close();
                }
            }
        }
       /*
        * Bonus: Explanation of Bot mode
        * The bot functions as an automated player. It follows the excat same rules of the game as if it is played by a human.
        * It is programmed to strategically increase its chances of winning. To make the game round fair for both human and bot,
        * I have implemented a randomizer that has 25% chance of remembering to say "Last Card". If it does remember then no penalty added, if not it automatically draws two penlaty cards from deck.
        * It has the ability to check for playable cards in hand by looking at the top card in the discard pile. If it has no playable cards in hanf it automatically draws one card and it is playable the Bot plays otherwise the turn ends.
        * It always prefers to play non-Eight cards first in order to save the wild cards (Eight(s)) in case no other cards are playable. 
        * It it ever plays an Eight, it chooses its own suit. It carefully picks the suit based on its most cards on hand and then declares it.
        * This feature increases its chance to play on its next turn instead of it being skipped.
        */

        /*
         * Simulates/Activates the bot's turn in the game.
         * It handles all bot logic, including displaying the hand, drawing a card when needed, selecting/playing a valid card, declaring 
         * suit when an Eight is played, and also enforcing the "Last Card" rule with a 25% chance of remembering to say it.
         * 
         * Parameter:
         * 1. bot: The bot player whose turn is being simulated
         */
        public void PlayWithBot(Player bot)
        {
            Console.WriteLine($"\n{bot.Name}'s turn (Bot)");

            DisplayTopCard(); //Displays top card from the discard pile

            Card topCard = _discardPile[_discardPile.Count - 1]; //gets the top card to compare against the bot's hand

            Console.WriteLine($"{bot.Name}'s current hand:");
            bot.Hand.DisplayHand(); //displays the bot's current hand

            //Get all cards from the bot's hand and so it plays with the valid ones
            List<Card> playableCards = bot.Hand.GetPlayableCards(topCard, _currentDeclaredSuit);
            bool canPlay = true;

            //If there are no playable cards, the bot must draw a card
            if(playableCards.Count == 0)
            {
                RefillDrawPile(); //Refills the draw pile if it is empty

                Card drawnCard = _deck.DrawCard(); //draws one card from the deck

                if(drawnCard != null)
                {
                    System.Threading.Thread.Sleep(1000);
                    Console.WriteLine($"{bot.Name} draws a card:");

                    drawnCard.CardColor();
                    bot.Hand.AddCard(drawnCard); //Adds the drawn card to the bot's hand

                    //If the drawn card is playable, it adds it to the list
                    if(drawnCard.IsPlayable(topCard, _currentDeclaredSuit))
                    {
                        playableCards.Add(drawnCard);
                    }
                }
                else
                {
                    Console.WriteLine("The deck is empty! Bot cannot draw a card");
                }
                //If there is still no playable cards after drawing, it skips the bot's turn 
                if(playableCards.Count ==0)
                {
                    Console.WriteLine($"{bot.Name} has no playable cards. Turn skipped");
                    canPlay = false;
                }
            }

            //If it has a playable card to play
            if (canPlay)
            {
                Card chosenCard = null;

                int index = 0;
                bool isEight = false;

                //This loop tries to find a card that is not an Eight to play first 
                while (index < playableCards.Count && !isEight)
                {
                    if (playableCards[index].Rank != Rank.Eight)
                    {
                        chosenCard = playableCards[index];
                        isEight = true;
                    }

                    index++;
                }

                //If all cards Eights or a non-Eights found, it plays the first available card
                if (chosenCard == null)
                {
                    chosenCard = playableCards[0];
                }

                //Plays the selected card and add it to the discard pile
                bot.PlayChosenCard(chosenCard);
                _discardPile.Add(chosenCard);

                System.Threading.Thread.Sleep(1000);
                Console.WriteLine($"{bot.Name} plays");
                chosenCard.CardColor();

                //Logic for checking if the bot is down to one card ("Last Card" rule)
                if(bot.Hand.Count ==1)
                {
                    Random isPenalty = new Random();
                    bool saidLastCard = isPenalty.Next(4) == 0; //25% chance the bot remembers to say it

                    if(saidLastCard)
                    {
                        Console.WriteLine($"{bot.Name} says: 'Last Card'");
                    }
                    else
                    {
                        Console.WriteLine($"{bot.Name} has one card left but forgot to say 'Last Card'");
                        Console.WriteLine($"{bot.Name} is penalized and must draw 2 cards.");

                        //Applies penalty by drawing 2 cards
                        for (int i =0; i < 2; i++)
                        {
                            Card penaltyCard = _deck.DrawCard();
                            if(penaltyCard != null)
                            {
                                bot.Hand.AddCard(penaltyCard);
                            }
                            else
                            {
                                Console.WriteLine("The deck is empty. No more penalty cards to draw");
                            }
                        }
                    }
                }

                //If the bot played an Eight, it declares the most common suit in its hand
                if (chosenCard.Rank == Rank.Eight)
                {
                    Suit mostCommonSuit = GetMostFrequentSuit(bot.Hand.GetCards());
                    _currentDeclaredSuit = mostCommonSuit;
                    System.Threading.Thread.Sleep(1000);
                    Console.WriteLine($"{bot.Name} declares the new suit:{_currentDeclaredSuit}");
                }
                else
                {
                    _currentDeclaredSuit = chosenCard.Suit; //Updates the declared suit to match the card that was played
                }
            }

            
           

        }
        /*
         * This helper method analyzes a list of cards in order to determine which suit appears the most.
         * It is used by the bot when playing an Eight to decide which suit to declare.
         * 
         * Parameter: 
         * 1.cards: A list of cards to evaluate
         * 
         * Returns:
         * 1.The suit (Hearts,Diamonds,Clubs,or Spades) that appears the most in the given list.
         */

        private Suit GetMostFrequentSuit(List<Card> cards)
        {
            int[] suitCount = new int[4]; //An array to count the number of cards for each suit 

            //Counts each suit in hand
            foreach (Card card in cards)
            {
                suitCount[(int)card.Suit]++;
            }

            int maxIndex = 0;

            //Finds the index of the suit with the highest count
            for (int i =1; i < suitCount.Length;i++)
            {
                if (suitCount[i] > suitCount[maxIndex])
                {
                    maxIndex = i;
                }
            }
            return (Suit)maxIndex; //Returns the suit that has the highest count
        }
    }
    internal class GameRulesClass
    {
    }
}
