using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    /*
     * Represents a playing card with a suit, rank, and color
     * Includes methods for gameplay logic like mathcing, scoring and visual display 
     * 
     */
    public class Card
    {
        //Fields of the Card class
        private Suit _suit; //The suit of the card
        private Rank _rank; //The rank of the card
        private Color _color; //The color of the card (Red or Black)

        //Gets the property for Suit
        public Suit Suit
        {
            get { return _suit; }
        }

        //Gets the property for Rank
        public Rank Rank
        {
            get { return _rank; }
        }

        //Gets the property for Color
        public Color Color
        {
            get { return _color; }
        }
        /*
         * Constructor to create a card with a suit and rank
         * The color is set based on the suit
         */
        public Card(Suit suit, Rank rank)
        {
            _suit = suit;
            _rank = rank;
            _color = GetColorForSuit(suit);
        }

        /*
         * Returns the color basd on suit
         * Hearts and Diamonds are Red; Clubs and Spades are Black
         */
        public Color GetColorForSuit(Suit suit)
        {
            if (suit == Suit.Hearts ||suit== Suit.Diamonds)
            {
                return Color.Red;
            }
            else
            {
                return Color.Black;
            }
        }

        /*
         * Dtermines if the cars is playable based on top card and declared suit
         * A card is playable if:
         * 1. It is an Eight (wild card)
         * 2. It matches the current suit or the top card's rank
         */
        public bool IsPlayable(Card topCard, Suit currentSuit)
        {
            if(this.Rank == Rank.Eight)
            {
                return true;
            }

            if(this.Suit == currentSuit || this.Rank == topCard.Rank)
            {
                return true;
            }

            return false;
        }
        /*
         * Returns the appropriate rank symbol for display (A,K,Q,J, or number)
         * 
         */
        private string GetRankSymbol()
        {
            if(Rank == Rank.Ace)
            {
                return "A"; //For Ace
            }
            else if (Rank == Rank.King)
            {
                return "K"; //For King
            }
            else if (Rank == Rank.Queen)
            {
                return "Q"; //For Queen
            }
            else if(Rank == Rank.Jack)
            {
                return "J"; //For Jack
            }
            else
            {
                return ((int)Rank).ToString(); //For numbers 2-10
            }

        }
       /*
        * Method used to built a 5-line array representing the card 
        */
        public string[] CardArt()
        {
            string rankSymbol = GetRankSymbol();
            string suitSymbol = "?";

            if(Suit == Suit.Hearts)
            {
                suitSymbol = "\u2665";
            }
            else if(Suit == Suit.Diamonds)
            {
                suitSymbol = "\u2666";
            }
            else if(Suit == Suit.Clubs)
            {
                suitSymbol = "\u2663";
            }
            else
            {
                suitSymbol = "\u2660";
            }

            string topRank = rankSymbol.PadRight(7); //Align rank left
            string bootomRank = rankSymbol.PadLeft(7); //Align right

            //Build a card border and layout
            string[] lineBoxes = new string[5];

            lineBoxes[0] = "+-------+";
            lineBoxes[1] = "|" + topRank + "|";
            lineBoxes[2] = "|  " + suitSymbol + "    |";
            lineBoxes[3] = "|" + bootomRank + "|";
            lineBoxes[4] = "+-------+";

            return lineBoxes;
        }

        /*
         * Displays the card's visual representation in the console with the appropriate color.
         * Hearts and Diamonds are shown in red; Clubs and Spades (black suits) are shown in white for visibility
         */
        public void CardColor()
        {
            string[] colorArt = this.CardArt();

           
            //Sets the console text color based on the suit color
            //Red for Hearts/Diamonds; white for Clubs/Spades
            if (this.Color == Color.Red)
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.White;
            }

            //Prints each line of card
            foreach (string line in colorArt)
            {
                Console.WriteLine(line);
            }

            Console.ResetColor(); //Resets the color to default
        }

        /*
         * Returns the score value of the card based on the game rules
         */
        public int GetCardScore()
        {
            if (this.Rank == Rank.Eight)
            {
                return 50;
            }
            else if (this.Rank == Rank.Jack || this.Rank == Rank.Queen || this.Rank == Rank.King)
            {
                return 10;
            }
            else if(this.Rank == Rank.Ace)
            {
                return 1;
            }
            else
            {
                return (int)this.Rank;
            }
        }

        public override string ToString()
        {
            string symbol = " ";

            switch (Suit)
            {
                case Suit.Hearts:
                    symbol = "\u2665";
                    break;
                case Suit.Diamonds:
                    symbol = "\u2666";
                    break;
                case Suit.Clubs:
                    symbol = "\u2663";
                    break;
                case Suit.Spades:
                    symbol = "\u2660";
                    break;

            }

            return Rank + symbol;
            
        }
       
       /*
        * Checks if two cards are excatly the same in rank, suit and color
        */
        public override bool Equals(object otherCard)
        {
            //If card is not of same type, returns false
            if (otherCard == null ||GetType() != otherCard.GetType())
            {
                return false;
            }

            Card equalCard = (Card)otherCard;
            //if all card fields are the same as it's instance return true, otherwise return false
            if(this.Rank == equalCard.Rank && this.Suit == equalCard.Suit && this.Color == equalCard.Color)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        /*
         * Generates a hash code for the card based on rank, suit, and color
         */
        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 31 + (Rank.GetHashCode());
            hash = hash * 31 + (Suit.GetHashCode());
            hash = hash * 31 + (Color.GetHashCode());
            return hash;

        }
    }
    internal class CardClass
    {
    }
}
