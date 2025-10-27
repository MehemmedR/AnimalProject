namespace task3
{
    class Animal
    {
        public string Name;
        public int Age;
        public string Sound;

        public Animal(string name, int age, string sound)
        {
            Name = name;
            Age = age;
            Sound = sound;
        }

        public virtual void GetInfo()
        {
            Console.WriteLine($"Ad: {Name}, Yaş: {Age}, Səs: {Sound}");
        }
    }
}
