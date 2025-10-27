namespace task3
{
    class Cat : Animal
    {
        public string Color;

        public Cat(string name, int age, string sound, string color)
            : base(name, age, sound)
        {
            Color = color;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Ad: {Name}, Yaş: {Age}, Səs: {Sound}, Rəng: {Color}");
        }
    }
}
