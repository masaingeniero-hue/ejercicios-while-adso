Console.Write("Digite un numero: ");
int numero = Convert.ToInt32(Console.ReadLine());
while (numero < 0)
{
    Console.WriteLine("Numero invalido. Solo valores positivos");
    Console.Write("Digite nuevamente el numero: ");
    numero = Convert.ToInt32(Console.ReadLine());
}
do
{
    int suma = 0;

    while (numero > 0)
    {
        suma += numero % 10;
        numero = numero / 10;
    }
    numero = suma; 

} while (numero >= 10);
Console.WriteLine($"El resultado de un solo digito es: {numero}");