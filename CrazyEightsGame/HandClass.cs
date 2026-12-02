using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    public class Hand
    {
        private List<Card> _cards; //Stores the cards currently in the player's hand

        //Returns the number of cards in hand 
        public int Count
        {
            get { return _cards.Count;}
        }
        /*
         * Constructor: Initializes an empty hand
         */
        public Hand()
        {
            _cards = new List<Card>();
        }

        /*
         * Adds a card to the hand it it is not null
         * 
         * Parameter:
         * 1.card: The card to be added to the hand
         */
        public void AddCard(Card card)
        {
            if (card != null)
            {
                _cards.Add(card);
            }
        }
        /*
         * Removes the specified card from the hand.
         * 
         * Parameter:
         * 1.card:The card to be removed
         */
        public void RemoveCard(Card card)
        {
            _cards.Remove(card);
        }

        /*
         * Determines which cards in the hand that can be played as valid cards based on the top card
         * of the discard pile and the current declared suit.
         * 
         * Parameter:
         * 1.topCard: The top card on the discard pile
         * 2.currentSuit: The suit currently in effect
         * 
         * Returns:
         * - A list of playable cards from the hand
         */
        public List<Card> GetPlayableCards(Card topCard, Suit currentSuit)
        {
            List<Card> playableCards = new List<Card>();

            for (int i = 0; i < _cards.Count; i++)
            {
                Card currentCard = _cards[i];
                bool isMatchingSuit = false;

                //If the top card is an Eight, match against the declared suit
                if (topCard.Rank == Rank.Eight)
                {
                    isMatchingSuit = currentCard.Suit == currentSuit;
                }
                else
                {
                    isMatchingSuit = currentCard.Suit == topCard.Suit;
                }

                //Card is playable if it matches rank, suit, or is an Eight
                if (currentCard.Rank == Rank.Eight || isMatchingSuit || currentCard.Rank == topCard.Rank)
                {
                    playableCards.Add(currentCard);
                 }
            }
            return playableCards;
        }
        /*
         * Sorts the hand first by suit and then by rank using selection sort.
         * This helps the player organize their hand for better readibility 
         */
        public void SortHand()
        {
            for (int i = 0; i < _cards.Count - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < _cards.Count; j++)
                {
                    //compare suit first, and then by rank within suit
                    if (_cards[j].Suit < _cards[minIndex].Suit || _cards[j].Suit == _cards[minIndex].Suit && _cards[j].Rank < _cards[minIndex].Rank)
                    {
                        minIndex = j;
                    }
                }

                //Swap if a smaller card is found
                if (minIndex != i)
                {
                    Card temp = _cards[i];
                    _cards[i] = _cards[minIndex];
                    _cards[minIndex] = temp;
                }
            }
        }
        /*
         * Returns a list of cards currently in the hand
         */
        public List<Card> GetCards()
        {
            return _cards;
        }

        /*
         * Displays the entire hand in a formatted layout.
         * Includes numbered positions above each card for easier selection.
         */
        public void DisplayHand()
        {
            List<string[]> cardLines = new List<string[]>();

            foreach (Card card in _cards)
            {
                cardLines.Add(card.CardArt());
            }

            //Display card numbers above each card (e.g., 1 2 3...)
            for (int i=0; i < _cards.Count;i++)
            {
                string cardNumber = (i + 1).ToString().PadLeft(5).PadRight(9);
                Console.Write(cardNumber);
           }
            Console.WriteLine();

            //Print each horizontal line of all cards side by side
            for (int line =0; line < 5; line++)
            {
                //Prints color based on suit for each card line
             for (int i =0; i <cardLines.Count;i++)
                {
                    if (_cards[i].Color == Color.Red)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }
                    else
                    {
                        Console.ForegroundColor = ConsoleColor.White;
                    }

                    Console.Write(cardLines[i][line] + " ");
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
        }
    }
    internal class HandClass
    {
    }
}
