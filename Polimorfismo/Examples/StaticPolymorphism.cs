namespace Polimorfismo.Examples;

public class StaticPolymorphism
{
    public static void Run()
    {
        Console.WriteLine("=== Polimorfismo Estático (Overloading) ===");

        Calculadora calc = new Calculadora();

        int resultado1 = calc.Sumar(5, 10);
        double resultado2 = calc.Sumar(5.5, 2.3);

        Console.WriteLine($"Suma de enteros: {resultado1}");
        Console.WriteLine($"Suma de decimales: {resultado2}");
    }
}

public class Calculadora
{
    public int Sumar(int a, int b)
    {
        return a + b;
    }

    public double Sumar(double a, double b)
    {
        return a + b;
    }
}
