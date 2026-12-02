using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    /*
     * Represents the rank (value) of a playing card.
     * Used in the Card class to determine scoring and matching
     */
    public enum Rank
    {
        Two =2, //Numeric value 2
        Three =3, //Numeric value 3
        Four = 4,
        Five =5,
        Six =6,
        Seven =7,
        Eight =8, //Special card in Crazy Eights (wild card)
        Nine =9,
        Ten =10,
        Jack =11, //Face card
        Queen=12, //Face card
        King=13, //Face card
        Ace=14 
    }
    internal class RankEnum
    {
    }
}
