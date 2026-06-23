namespace AbstractClassTutorial 
    internal class Program
{
    static void Main(string[] arg)
    {

    }
}

public abstract class Animal
{
    public string? Name { get; set; }
 
    public abstract void MakeSound();
}
}