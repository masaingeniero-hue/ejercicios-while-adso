Random aleatorio = new Random();
int dado;
int contador = 0;
do
{
dado = aleatorio.Next(1, 7);
	contador++;

	Console.WriteLine($"Tiro #{contador}: salio {dado}");
} while (dado != 6);
Console.WriteLine($"Total de tiros necesarios para sacar 6: {contador}");
