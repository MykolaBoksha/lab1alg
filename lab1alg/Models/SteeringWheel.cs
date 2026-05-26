namespace lab1alg
{
    public class SteeringWheel
    {
        public string Model { get; }

        public SteeringWheel(string model)
        {
            Model = model;
        }

        public string Use()
        {
            return $"steering wheel is used {Model}. The steering has become much more precise!";
        }
    }
}