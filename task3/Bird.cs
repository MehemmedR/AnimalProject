using task3;

namespace task3
{
    class Bird : Animal
    {
        public double WingLength;

        public Bird(string name, int age, string sound, double wingLength)
            : base(name, age, sound)
        {
            WingLength = wingLength;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Ad: {Name}, Yaş: {Age}, Səs: {Sound}, Qanad uzunluğu: {WingLength} sm");
        }
    }
}
