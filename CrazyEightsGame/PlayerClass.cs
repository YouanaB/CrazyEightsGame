using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    public class Player
    {
        private string _name; //Player's name
        private Hand _hand; // Player's current hand

        //Public property to access the player's name
        public string Name
        {
            get { return _name;}
        }
        //Public property to get/set the player's hand
        public Hand Hand
        {
            get { return _hand; }
            set { _hand = value; }
        }

        /*
         * Constructor: Initializes a player with a name and hand
         * 
         * Parameters:
         * 1.name: The name of the player
         * 2.hand: the player's hand 
         */
        public Player (string name, Hand hand )
        {
            _name = name;
            _hand = hand;
        }

        /*
         * Chooses the first available playable card from the hand and removes it.
         * This method is used for simplified play.
         * 
         * Parameters:
         * 1.topCard: The card currently on top of the discard pile.
         * 2.currentSuit: The declared suit 
         * 
         * Returns:
         * The card played, or null if no playable cards exist 
         */
        public Card PlayCard(Card topCard, Suit currentSuit)
        {
            List<Card> playableCards = Hand.GetPlayableCards(topCard, currentSuit);

            if (playableCards.Count > 0)
            {
                Card chosenCard = playableCards[0]; //Choose the first playable card
                Hand.RemoveCard(chosenCard); //Remove it from the hand
                return chosenCard;
            }
            return null; //No playable card 
        }
        /*
         * Removes a specific chosen card from the hand (used when a player selects a card to play)
         * 
         * Parameter:
         * 1.chosenCard: The card to remove from the hand
         */
        public void PlayChosenCard(Card chosenCard)
        {
            Hand.RemoveCard(chosenCard);
        }
        /*
         * Draws one card from the deck and adds it to the player's hand.
         * 
         * Parameter:
         * 1.deck: The current deck to draw from
         * 
         * Returns:
         * - The card drawn, or null if the deck is empty
         */
        public Card DrawCard(Deck deck)
        {
            Card drawnCard = deck.DrawCard();

            if(drawnCard != null)
            {
                Hand.AddCard(drawnCard); //Adds the drawn card to the hand
            }

            return drawnCard;
        }
        /*
         * Checks if the player has any cards in hand that can be valid to play with.
         * 
         * Parameters:
         * 1.topCard: The current top card of the discard pile
         * 2.currentSuit: The currently declared suit
         * 
         * Returns:
         * -True if at least one playable card is available, false otherwise
         */
        public bool HasPlayableCards(Card topCard, Suit currentSuit)
        {
            List<Card> playableCards = Hand.GetPlayableCards(topCard, currentSuit);
            return playableCards.Count > 0;
        }

        /*
         * Sorts the cards in the player's hand first by suit, then by rank.
         * This helps players view and manage their hand easily.
         */
        public void SortHand()
        {
            Hand.SortHand();
        }
    }
    internal class PlayerClass
    {
    }
}
