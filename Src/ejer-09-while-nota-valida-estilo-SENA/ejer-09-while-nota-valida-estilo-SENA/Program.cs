double nota;

do
{
    Console.WriteLine("Ingrese la nota definitiva del aprendiz entre (1.0 a 5.0)");
    nota = Convert.ToDouble(Console.ReadLine());

    if (nota >= 1 && nota <= 5 )
    {
        break;
    }
    Console.WriteLine("Nota invalida... Ingrese nuevamente la nota");

} while (true);
Console.WriteLine($"Nota definitiva del estudiante {nota}");