using System.Collections.Generic;
using System.Linq;

namespace lab1alg
{
    public class Player
    {
        private List<Game> _ownedGames = new List<Game>();
        private Game _currentlyPlaying = null;

        public bool AddGame(Game newGame)
        {
            if (!(newGame is Simulator))
            {
                if (_ownedGames.Any(g => g.GetType() == newGame.GetType())) return false; 
            }
            _ownedGames.Add(newGame);
            return true;
        }

        public string PlayGame(Game game, GamingDevice device)
        {
            if (!_ownedGames.Contains(game)) return "Error: The player does not have this game.";
            if (_currentlyPlaying != null) return $"Error: Player is already playing «{_currentlyPlaying.Title}». First you need to close the current game.";
            
            string launchResult = device.LaunchGame(game);
            if (!launchResult.Contains("Error")) _currentlyPlaying = game;
            return launchResult;
        }

        public string StopPlaying(GamingDevice device)
        {
            if (_currentlyPlaying == null) return "The player is not playing anything right now.";
            string closeResult = device.CloseGame();
            _currentlyPlaying = null;
            return closeResult;
        }
    }
}