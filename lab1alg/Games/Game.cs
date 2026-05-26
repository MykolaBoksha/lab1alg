namespace lab1alg
{
    public abstract class Game
    {
        public string Title { get; }
        public Platform RequiredPlatform { get; }

        protected Game(string title, Platform requiredPlatform)
        {
            Title = title;
            RequiredPlatform = requiredPlatform;
        }

        public abstract string Play();
    }
}