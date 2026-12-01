double base_rectangulo, altura;
Console.WriteLine("=====CALCULADORA AREA RECTANGULO=====");
do
{
    
    Console.Write("Ingrese el valor de la base: ");
    base_rectangulo= Convert.ToDouble(Console.ReadLine());
    Console.Write("Ingrese el valor de la altura: ");
    altura = Convert.ToDouble(Console.ReadLine());

        if (!(base_rectangulo > 0 && altura > 0))
        {
            Console.WriteLine("Error Ambos valores deber ser positivos");
        }
} while (!(base_rectangulo > 0 && altura > 0));
double area = base_rectangulo * altura;
Console.WriteLine($"El area del rectangulo es: {area}");
 