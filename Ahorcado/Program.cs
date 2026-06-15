string[] palabras = { "casa", "perro", "gato", "computadora", "python", "universidad" };

Random random = new Random();
string palabra = palabras[random.Next(palabras.Length)];

char[] resultado = new char[palabra.Length];

for (int i = 0; i < resultado.Length; i++)
{
    resultado[i] = '*';
}

bool completa = false;

while (!completa)
{
    Console.Clear();

    Console.Write("Palabra: ");

    for (int i = 0; i < resultado.Length; i++)
    {
        Console.Write($" {resultado[i]} ");
    }

    Console.WriteLine();
    Console.Write("Adivine una letra: ");

    string letra = Console.ReadLine().ToLower();

    for (int i = 0; i < palabra.Length; i++)
    {
        if (palabra[i] == letra[0])
        {
            resultado[i] = letra[0];
        }
    }

    completa = true;

    for (int i = 0; i < resultado.Length; i++)
    {
        if (resultado[i] == '*')
        {
            completa = false;
        }
    }
}

Console.Clear();
Console.WriteLine($"¡Felicidades! La palabra era: {palabra}");