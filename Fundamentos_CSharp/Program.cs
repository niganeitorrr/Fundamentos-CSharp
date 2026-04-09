Console.WriteLine("¿como te llamas?");
string nombre = Console.ReadLine();

Console.WriteLine("¿que edad tienes?");
int edad = int.Parse(Console.ReadLine());

if (edad >= 18)
{
    Console.WriteLine($"hola {nombre}, eres mayor de edad");
}
else
{
    Console.WriteLine($"hola {nombre}, eres menor de edad");
}

Console.WriteLine("branch test");
