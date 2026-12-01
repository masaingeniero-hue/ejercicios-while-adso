int numero;
do
{
    Console.Write("Digite un número del 1 al 10: ");
    numero = Convert.ToInt32(Console.ReadLine());
    if (numero >=1 && numero <=10)
    {
        break;
    }
    Console.WriteLine("Numero invalido. Intente de nuevo");
} while (true);

Console.WriteLine($"Número válido ingresado: {numero}");