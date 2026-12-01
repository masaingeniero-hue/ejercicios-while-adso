string respuesta;
do
{
    Console.Write("Ingrese la temperatura que desea convertir de °C a °F: ");
    double temperatura = Convert.ToDouble(Console.ReadLine());
    double convertir = (temperatura * 9 / 5) + 32;
    Console.WriteLine($"Los grados {temperatura}°C a {convertir}°F");
    Console.Write("¿Desea convertir otra temperatura? (S/N): ");
    respuesta = Console.ReadLine().ToUpper();
} while (respuesta == "S");
Console.WriteLine();
Console.WriteLine("Gracias por usar nuestro sistema...");