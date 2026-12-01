int acumulador_empanada = 0;
int acumulador_cafe = 0;
int acumulador_arepa = 0;
int acumulador_total = 0;
int opcion = 0;
do
{

    Console.WriteLine("==========MENU CAFETERIA========");
    Console.WriteLine("1.Empanada: $2500");
    Console.WriteLine("2.Cafe: $1800");
    Console.WriteLine("3.Arepa: $3000");
    Console.WriteLine("4.Pagar y salir");
    Console.Write("Seleccione la opcion: ");
    opcion = Convert.ToInt32(Console.ReadLine());
    switch (opcion)
    {
        case 1:
            int empanada = 2500;
            acumulador_empanada += empanada;
            break;
        case 2:
            int cafe = 1800;
            acumulador_arepa += cafe;
            break;
        case 3:
            int arepa = 3000;
            acumulador_arepa += arepa;
            break;
        case 4:
            acumulador_total = acumulador_empanada + acumulador_arepa + acumulador_cafe;
            Console.WriteLine($"El total de la venta es: {acumulador_total}");
            break;
        default:
            Console.WriteLine("Opcion no valida");
            break;
    }
} while (opcion != 4);