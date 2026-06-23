namespace AbstractClassTutorial
{
    internal class Program
    {
        private static void Main(string[] arg)
        {
            Animal dog = new Dog();
            Animal cat = new Cat();

            dog.MakeSound(); // Output: Woof!
            cat.MakeSound(); // Output: Meow!
        }
    }

    public interface IAnimal
    {
        string? Name { get; set; }

        void MakeSound();
    }

    public abstract class Animal : IAnimal
    {
        public string? Name { get; set; }

        public virtual void MakeSound()
        {
            Console.WriteLine("Some generic animal sound");
        }
    }

    public class Dog : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Woof!");
        }
    }

    public class Cat : Animal
    {
        public override void MakeSound()
        {
            Console.WriteLine("Meow!");
        }
    }
}