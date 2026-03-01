using System;
using System.Collections.Generic;

class Traductor
{
    static void Main()
    {
        Dictionary<string, string> diccionario = new Dictionary<string, string>()
        {
            {"time", "tiempo"},
            {"person", "persona"},
            {"year", "año"},
            {"way", "camino"},
            {"day", "día"},
            {"thing", "cosa"},
            {"man", "hombre"},
            {"world", "mundo"},
            {"life", "vida"},
            {"hand", "mano"},
            {"work", "trabajo"},
            {"week", "semana"}
        };

        int opcion = 0;

        while (opcion != 3)
        {
            Console.WriteLine("\n===== MENU =====");
            Console.WriteLine("1. Traducir una frase");
            Console.WriteLine("2. Agregar palabra al diccionario");
            Console.WriteLine("3. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    Console.Write("Ingrese la frase en inglés: ");
                    string frase = Console.ReadLine().ToLower();
                    string[] palabras = frase.Split(' ');
                    string traduccion = "";

                    foreach (string palabra in palabras)
                    {
                        if (diccionario.ContainsKey(palabra))
                        {
                            traduccion += diccionario[palabra] + " ";
                        }
                        else
                        {
                            traduccion += palabra + " ";
                        }
                    }

                    Console.WriteLine("Traducción: " + traduccion);
                    break;

                case 2:
                    Console.Write("Ingrese la palabra en inglés: ");
                    string ingles = Console.ReadLine().ToLower();

                    Console.Write("Ingrese la traducción en español: ");
                    string espanol = Console.ReadLine().ToLower();

                    diccionario[ingles] = espanol;
                    Console.WriteLine("Palabra agregada correctamente.");
                    break;

                case 3:
                    Console.WriteLine("Saliendo del programa...");
                    break;

                default:
                    Console.WriteLine("Opción no válida.");
                    break;
            }
        }
    }
}