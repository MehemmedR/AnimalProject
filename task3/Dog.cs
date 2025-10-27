namespace task3
{
    class Dog : Animal
    {
        public string Breed;

        public Dog(string name, int age, string sound, string breed)
            : base(name, age, sound)
        {
            Breed = breed;
        }

        public override void GetInfo()
        {
            Console.WriteLine($"Ad: {Name}, Yaş: {Age}, Səs: {Sound}, Cins: {Breed}");
        }
    }
}
