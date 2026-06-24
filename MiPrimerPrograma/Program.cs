Console.WriteLine("=== CALCULADORA ===");

Console.Write("Escribe el primer número: ");
int numero1 = int.Parse(Console.ReadLine());

Console.Write("Escribe el segundo número: ");
int numero2 = int.Parse(Console.ReadLine());

Console.WriteLine("Elige una operación:");
Console.WriteLine("1 = Sumar");
Console.WriteLine("2 = Restar");
Console.WriteLine("3 = Multiplicar");
Console.WriteLine("4 = Dividir");

Console.Write("Opción: ");
int opcion = int.Parse(Console.ReadLine());

if (opcion == 1)
{
    Console.WriteLine("El resultado de la suma es: " + (numero1 + numero2));
}
else if (opcion == 2)
{
    Console.WriteLine("El resultado de la resta es: " + (numero1 - numero2));
}
else if (opcion == 3)
{
    Console.WriteLine("El resultado de la multiplicacion es: " + (numero1 * numero2));
}
else if (opcion == 4)
{
    Console.WriteLine("Resultado: " + (numero1 / numero2));
}
else
{
    Console.WriteLine("Opción no válida");
}
