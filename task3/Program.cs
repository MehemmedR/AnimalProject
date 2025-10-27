namespace task3
{
    class Program
    {
        static void Main(string[] args)
        {
            Dog dog1 = new Dog("Rex", 3, "Hav-hav", "Labrador");
            Dog dog2 = new Dog("Max", 2, "Vuf-vuf", "Bulldog");

            Cat cat1 = new Cat("Murka", 1, "Miyav", "Ağ");
            Cat cat2 = new Cat("Luna", 4, "Mew", "Qara");

            Bird bird1 = new Bird("Kanar", 1, "Cik-cik", 12.5);
            Bird bird2 = new Bird("Qartal", 5, "Kraaa", 45.0);

            Animal[] animals = { dog1, dog2, cat1, cat2, bird1, bird2 };

            foreach (var animal in animals)
            {
                animal.GetInfo();
            }
        }
    }
}
