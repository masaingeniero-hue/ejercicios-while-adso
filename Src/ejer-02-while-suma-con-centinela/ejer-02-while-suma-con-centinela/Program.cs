int numero = 1;
int acumulador = 0;
while (numero != 0)
{
    Console.Write("Digite un numero: ");
    numero = Convert.ToInt32(Console.ReadLine());
    acumulador += numero;
}
Console.WriteLine($"La suma de los numeros es: {acumulador}");