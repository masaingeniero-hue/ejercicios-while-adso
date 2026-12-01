int numero;
Console.Write("Ingrese el numero que desea hacer el descenso: ");
numero = Convert.ToInt32(Console.ReadLine());


while (numero > 0)
{
    numero-=3;
    
    if (numero > 0)
    {
        Console.WriteLine(numero);
    }  
}
Console.WriteLine("Fin del descenso");