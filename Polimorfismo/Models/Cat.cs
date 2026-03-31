namespace Polimorfismo.Models;

public class Cat: Animal
{
    public override void HacerSonido()
    {
        Console.WriteLine("Miau");
    }
}