using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TextManager.Functions;

namespace TextManager
{
    internal class FileManag
    {
        private int option;
        private string? fullPath; 


        public void Run()
        {

            // Asegura la carpeta de datos en Documentos\TextManager
            Storage.EnsureRoot();
            Console.WriteLine($"Carpeta de datos: {Storage.DataRoot}");
            Console.WriteLine("Bienvenido al gestor de archivos.");

            while (true)
            {
                MostrarMenu();

                while (!int.TryParse(Console.ReadLine(), out option) || option < 0 || option > 7)
                {
                    Console.WriteLine("Opción incorrecta. Inténtelo de nuevo: ");
                }

                if (option == 0)
                {
                    Console.WriteLine("Hasta la vista.");
                }

                bool mustExist = option is 1 or 3 or 4 or 5 or 6 or 7;
                fullPath = SelectFile(mustExist);

                if (fullPath == null) continue;

                switch (option)
                {
                    case 1:
                        FileReader.ReadFile(fullPath);
                        break;
                    case 2:
                        FileWriter.WriteFile(fullPath);
                        break;
                    case 3:
                        FileOverwriter.OverwriteFile(fullPath);
                        break;
                    case 4:
                        FileAppender.AppenderFile(fullPath);
                        break;
                    case 5:
                        FileEncoder.EncodeFile(fullPath);
                        break;
                    case 6:
                        FileDecoder.DecodeFile(fullPath);
                        break;
                    case 7:
                        FileDeleter.DeleteFile(fullPath);
                        break;
                }


                Console.WriteLine($"[DEBUG] Archivo seleccionado:´{fullPath}\n");
                Console.WriteLine("Pulse una tecla para continuar...");
                Console.ReadKey();
                Console.Clear();

            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine("Índique qué acción desea realizar:");
            Console.WriteLine("1 - Leer un archivo: ");
            Console.WriteLine("2 - Crear un nuevo archivo: ");
            Console.WriteLine("3 - Sobre escribir un archivo: ");
            Console.WriteLine("4 - Modificar un archivo: ");
            Console.WriteLine("5 - Codificar un archivo: ");
            Console.WriteLine("6 - Decodificar un archivo: ");
            Console.WriteLine("7 - Borrar un archivo: ");
            Console.WriteLine("0 - Salir de la aplicación.");
        }

        // Devuelve la ruta completa dentro de Documentos\TextManager.

        private static string SelectFile(bool mustExist)
        {
            while (true)
            {
                // Listado de archivos en la carpeta de datos.
                var files = Directory.Exists(Storage.DataRoot)
                    ? Directory.GetFiles(Storage.DataRoot)
                    : Array.Empty<string>();

                Console.WriteLine();
                Console.WriteLine("==== Archivos disponibles ====");

                if (files.Length == 0)
                {
                    Console.WriteLine("No hay archivos en la carpeta de datos.");

                    if (mustExist)
                    {
                        Console.WriteLine("Escriba 0 para volver al menú.");
                        string? back = Console.ReadLine();
                        return null; // No hay para elegir.
                    }
                }
                else
                {
                    for (int i = 0; i < files.Length; i++)
                    {
                        Console.WriteLine($"{i + 1}. {Path.GetFileName(files[i])}");
                    }
                }

                Console.WriteLine();
                Console.WriteLine(mustExist
                    ? "Indique el nombre o número del archivo (debe existir en la carpeta de datos):"
                    : "Indique el nombre del archivo (se creará si no existe). Escriba 0 para volver al menú principal.");

                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Entrada vacía. Inténtelo de nuevo:");
                    continue;
                }

                if (input == "0")
                {
                    return null;
                }

                // Si es número, se selecciona por índice.
                if(int.TryParse(input, out int idx))
                {
                    if (idx >= 1 && idx <= files.Length)
                        return files[idx - 1];

                    Console.WriteLine("Índice fuera de campo. Inténtelo de nuevo.");
                    continue;
                }

                // Si escribió un nombre, construir ruta completa.
                string candidate = Storage.PathFor(input);

                if (mustExist)
                {
                    if (File.Exists(candidate))
                        return candidate;

                    Console.WriteLine("El archivo no existe en la carpeta de datos. Inténtelo de nuevo:");
                    continue;
                }


                // mustExist == false => se permite nuevo nombre.
                return candidate;    
            }
        }
    }
}



