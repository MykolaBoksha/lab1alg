namespace lab1alg
{
    public class Simulator : Game
    {
        public SteeringWheel Wheel { get; set; }

        public Simulator(string title) : base(title, Platform.WindowsPC) { }

        public override string Play()
        {
            string baseAction = $"The player is immersed in the simulator {Title}.";
            return Wheel != null ? $"{baseAction} Additionally {Wheel.Use()}" : $"{baseAction} The game takes place on the keyboard.";
        }
    }
}