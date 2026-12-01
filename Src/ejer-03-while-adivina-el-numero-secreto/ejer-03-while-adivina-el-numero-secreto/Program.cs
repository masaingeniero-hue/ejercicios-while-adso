int numero = 0;
int contador = 0;
while (numero != 37)
{
    Console.Write("Ingrese el numero: ");
    numero = Convert.ToInt32(Console.ReadLine());

    if (numero < 37)
    {
        Console.WriteLine("Mas alto");
    }
    else if (numero > 37)
    {
        Console.WriteLine("Mas bajo");
    }
    else
    {
        Console.WriteLine("Numero encontrado");
    }
    contador++;
}
Console.WriteLine($"Cantidad de intentos {contador}");