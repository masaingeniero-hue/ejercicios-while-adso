int numero;
int contador = 0;
Console.WriteLine("Ingrese el numero a contar digitos: ");
numero = Convert.ToInt32(Console.ReadLine());

if (numero == 0)
{
    contador = 1;
}
else
{
    while (numero > 0) 
    {
        numero = numero / 10;
        contador++;
    
    }

}
Console.WriteLine($"El numero tiene {contador} digitos.");