namespace lab1alg
{
    public class Strategy : Game
    {
        public Strategy(string title) : base(title, Platform.WindowsPC) { }

        public override string Play()
        {
            return $"The player develops complex tactics in strategy {Title}.";
        }
    }
}