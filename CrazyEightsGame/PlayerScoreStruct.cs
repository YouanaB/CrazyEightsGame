using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CrazyEightsGame
{
    /*
     * Represents a player's name and their total points
     * Struct is used to store score data in a simple way.
     */
  public  struct PlayerScore
    {
        public string playerName; //Stores the name of the player
        public int points; //Stores the total score of the player

        /*
         * Initializes a new PlayerScore with the given name and points
         * Parameters:
         * 1.playerName: The player's name
         * 2.numberOfPoints: The player's score
         */
        public PlayerScore( string playerName,int numberOfPoints)
        {
            this.playerName = playerName;
            this.points = numberOfPoints;
        }
    }
    internal class PlayerScoreStruct
    {
    }
}
