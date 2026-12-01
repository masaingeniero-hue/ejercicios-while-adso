int intentos;
int contador = 0;
while (true)
{
	Console.Write("Ingrese el PIN: ");
	int pin = Convert.ToInt32(Console.ReadLine());
	contador++;
	if (pin == 1234)
	{
		Console.WriteLine("Acceso concedido...");
		break;
	}
	else
	{
		Console.WriteLine("PIN incorrecto");
		intentos = 3;
        intentos -= contador;
        Console.WriteLine($"Te quedan {intentos}");
	
		if (intentos == 0)
		{
            Console.WriteLine("Cuenta BLOQUEADA...");
			break;
        }
	}
}