namespace Inheritance___11._04._25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Animal animal1 = new Animal("Max", "blue", 2, 3);
            Dog dog1 = new Dog("Ciri", "black", 4, 5, 9);

            dog1.MakeSound();
            animal1.ShowLocation();
            dog1.ShowLocation();
        }
    }
}
