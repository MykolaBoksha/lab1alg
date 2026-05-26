namespace lab1alg
{
    public class OnlineCasino : Game
    {
        public OnlineCasino(string title) : base(title, Platform.Browser) { }

        public override string Play()
        {
            return $"A player places a bet in an online casino {Title}.";
        }
    }
}