using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    public class Deck
    {
        private List<Card> _cards; //List storing all cards in the deck
        private Random _random = new Random(); //Used for shuffling cards randomly

        //Property to allow access to the deck's cards if needed
        public List<Card> Cards
        {
            get { return _cards; }
        }

        /*
         * Constructor: Creates a new deck, initializes it with cards, and shuffles it
         */
        public Deck()
        {
            _cards = new List<Card>();
            InitializeDeck(); //Adds all standard cards to the deck
            Shuffle(); //Randomizes the order of the cards


        }
        /*
         * Adds one card of each combination of suit and rank to form a full 52-card deck
         */
        private void InitializeDeck()
        {
            foreach (Suit suit in Enum.GetValues(typeof(Suit))) //Loops through each suit
            {
                foreach(Rank rank in Enum.GetValues(typeof(Rank))) //Loops through each rank
                {
                    _cards.Add(new Card(suit, rank)); //Adds card to the deck 
                }
            }
        }
        /*
         * Randomly shuffles the cards in the deck.
         */
        public void Shuffle()
        {
            int n = _cards.Count;

            for (int i =0; i < n; i++)
            {
                int j = _random.Next(i, n); //Random index between i and n
                Card temp = _cards[i]; //Swap current card with a random one
                _cards[i] = _cards[j];
                _cards[j] = temp;
            }
        }

        /*
         * Removes and returns the top card from the deck.
         * Returns null if the deck is empty.
         */
        public Card DrawCard()
        {
            if (_cards.Count == 0)
            {
                return null;
            }

            Card topCard = _cards[0]; //Gets the top card
            _cards.RemoveAt(0); //Removes it from the deck
            return topCard; //Returns the drawn card
        }

        /*
         * Checks if the deck is empty
         * Returns true if there are no cards left
         */
        public bool IsEmpty()
        {
            return _cards.Count == 0;
        }

        /*
         * Adds a list of cards to the deck and shuffles them in
         * 
         * Parameter:
         * 1.cards: list of cards to be added to the deck
         */
        public void AddCards(List<Card> cards)
        {
            foreach (Card card in cards)

            {
                _cards.Add(card); //Adds each card to the deck
            }

            Shuffle(); //Shuffles after adding new cards
        }
    }
    internal class DeckClass
    {
    }
}
