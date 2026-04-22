using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese su nombre: ");
        string nombre = Console.ReadLine() ?? "";
        Console.WriteLine($"Bienvenido(a), {nombre}");

        // Ejercicio 1
        ValidarContraseña();

        // Ejercicio 2
        InvertirTexto();

        // Ejercicio 3
        SumaYPromedio();

        // Ejercicio 4
        BuscarNumero();

        // Ejercicio 5
        NombresEnArreglo();

        Console.WriteLine("\nPrograma finalizado.");
    }

    static void ValidarContraseña()
    {
        Console.WriteLine("\n===== EJERCICIO 1: VALIDACIÓN DE CONTRASEÑA =====");
        Console.Write("Ingrese una contraseña: ");

        if (!TryReadString(out string contraseña) || string.IsNullOrEmpty(contraseña))
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }

        var resultado = ValidarRequisitos(contraseña);

        if (resultado.EsValida)
        {
            Console.WriteLine("Contraseña válida");
        }
        else
        {
            Console.Write(" Inválida: ");
            if (!resultado.LongitudValida) Console.Write("falta longitud mínima (8) ");
            if (!resultado.TieneMayuscula) Console.Write("falta mayúscula ");
            if (!resultado.TieneNumero) Console.Write("falta número ");
            if (!resultado.TieneEspecial) Console.Write("falta carácter especial");
            Console.WriteLine();
        }
    }

    static (bool EsValida, bool LongitudValida, bool TieneMayuscula, bool TieneNumero, bool TieneEspecial)
        ValidarRequisitos(string contraseña)
    {
        bool longitudValida = contraseña.Length >= 8;
        bool tieneMayuscula = contraseña.Any(c => char.IsUpper(c));
        bool tieneNumero = contraseña.Any(c => char.IsDigit(c));
        bool tieneEspecial = contraseña.Any(c => "@#$%".Contains(c));

        return (
            longitudValida && tieneMayuscula && tieneNumero && tieneEspecial,
            longitudValida,
            tieneMayuscula,
            tieneNumero,
            tieneEspecial
        );
    }

    static void InvertirTexto()
    {
        Console.WriteLine("\n===== EJERCICIO 2: INVERTIR TEXTO =====");
        Console.Write("Ingrese una cadena: ");

        if (!TryReadString(out string texto))
        {
            Console.WriteLine("Entrada inválida.");
            return;
        }

        string invertido = new string(texto.Reverse().ToArray());
        Console.WriteLine($"Texto invertido: {invertido}");
    }

    static void SumaYPromedio()
    {
        Console.WriteLine("\n===== EJERCICIO 3: SUMA Y PROMEDIO =====");
        Console.Write("¿Cuántos números desea ingresar? ");

        if (!TryReadInt32(out int n) || n <= 0)
        {
            Console.WriteLine("Número inválido.");
            return;
        }

        var numeros = new int[n];
        int suma = 0;

        for (int i = 0; i < n; i++)
        {
            Console.Write($"Ingrese número {i + 1}: ");
            if (!TryReadInt32(out int num))
            {
                Console.WriteLine("Número inválido. Se usará 0.");
                num = 0;
            }
            numeros[i] = num;
            suma += num;
        }

        var estadisticas = CalcularEstadisticas(numeros);
        Console.WriteLine($"Suma = {estadisticas.Suma}");
        Console.WriteLine($"Promedio = {estadisticas.Promedio:F2}");
        Console.WriteLine($"Mayor = {estadisticas.Mayor}");
        Console.WriteLine($"Menor = {estadisticas.Menor}");
    }

    static (int Suma, double Promedio, int Mayor, int Menor) CalcularEstadisticas(int[] numeros)
    {
        int suma = numeros.Sum();
        int mayor = numeros.Max();
        int menor = numeros.Min();
        double promedio = (double)suma / numeros.Length;

        return (suma, promedio, mayor, menor);
    }

    static void BuscarNumero()
    {
        Console.WriteLine("\n===== EJERCICIO 4: BUSCAR NÚMERO =====");

        var arreglo = new int[8];
        for (int i = 0; i < 8; i++)
        {
            Console.Write($"Ingrese número {i + 1}: ");
            if (!TryReadInt32(out int num))
            {
                Console.WriteLine("Número inválido. Se usará 0.");
                num = 0;
            }
            arreglo[i] = num;
        }

        Console.Write("Ingrese número a buscar: ");
        if (!TryReadInt32(out int buscar))
        {
            Console.WriteLine("Número inválido.");
            return;
        }

        var resultado = BuscarEnArreglo(arreglo, buscar);
        if (resultado.Encontrado)
        {
            Console.WriteLine($" El número existe en la posición {resultado.Posicion}");
        }
        else
        {
            Console.WriteLine(" El número no existe en el arreglo");
        }
    }

    static (bool Encontrado, int Posicion) BuscarEnArreglo(int[] arreglo, int numero)
    {
        for (int i = 0; i < arreglo.Length; i++)
        {
            if (arreglo[i] == numero)
                return (true, i);
        }
        return (false, -1);
    }

    static void NombresEnArreglo()
    {
        Console.WriteLine("\n===== EJERCICIO 5: NOMBRES EN ARREGLO =====");

        var nombres = new string[5];
        for (int i = 0; i < 5; i++)
        {
            Console.Write($"Ingrese nombre {i + 1}: ");
            nombres[i] = TryReadString(out string? nombre) ? nombre ?? "" : "";
        }

        Console.WriteLine("Nombres ingresados: " + string.Join(", ", nombres));

        int contadorMas5 = nombres.Count(n => !string.IsNullOrEmpty(n) && n.Length > 5);
        string nombreMasLargo = nombres.Where(n => !string.IsNullOrEmpty(n))
                                     .OrderByDescending(n => n.Length)
                                     .FirstOrDefault() ?? "";

        Console.WriteLine($"Nombres > 5 letras: {contadorMas5}");
        Console.WriteLine($"Nombre más largo: '{nombreMasLargo}' ({nombreMasLargo.Length} letras)");
    }

    // Métodos auxiliares para manejo robusto de entrada
    static bool TryReadInt32(out int resultado)
    {
        string? input = Console.ReadLine();
        return int.TryParse(input, out resultado);
    }

    static bool TryReadString(out string? resultado)
    {
        resultado = Console.ReadLine();
        return true; // Siempre válido para strings
    }
}
