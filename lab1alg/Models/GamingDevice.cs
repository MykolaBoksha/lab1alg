namespace lab1alg
{
    public class GamingDevice
    {
        private readonly Platform _devicePlatform;
        private Game _activeGame;

        public GamingDevice(Platform platform)
        {
            _devicePlatform = platform;
        }

        public string LaunchGame(Game game)
        {
            if (_activeGame != null) return $"Error: Game already running «{_activeGame.Title}». You can only play one game at a time..";
            if (game.RequiredPlatform != _devicePlatform) return $"Compatibility error: «{game.Title}» requires {game.RequiredPlatform}, and this device works on {_devicePlatform}.";
            
            _activeGame = game;
            return $"[System]: Game «{game.Title}» successfully launched.\n{_activeGame.Play()}";
        }

        public string CloseGame()
        {
            if (_activeGame == null) return "There are no running games to close.";
            string title = _activeGame.Title;
            _activeGame = null;
            return $"[System]: Game «{title}» closed.";
        }
    }
}