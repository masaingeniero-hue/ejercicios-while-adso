double nota;
double acumulador = 0;
double promedio=0;
int contador = 0;
while (true)
{
    Console.WriteLine("Ingrese la nota: ");
    nota = Convert.ToDouble(Console.ReadLine());
    if (nota < 0)
    {
        break;
    }
    contador++;
    acumulador+= nota;
    promedio = acumulador / contador;
}
if (contador == 0)
{
    Console.WriteLine("Alerta: no se digito ninguna nota...");
}
Console.WriteLine($"El promedio de las notas digitas fue: {promedio}");