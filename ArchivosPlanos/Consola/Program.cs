
using ArchivosPlanos;

Console.Write("Escribe el nombre del archivo: ");
string _rutaArchivo = Console.ReadLine();

var archivo = new ArchivoPlano(_rutaArchivo);
string entrada = string.Empty; 
string linea = string.Empty;   

do
{
    Console.WriteLine("-------------------------------------------------");
    Console.WriteLine(@"  
    ---  Menu  ---
    Seleccione una opción:
    1. Agregar línea
    2. Mostrar contenido
    3. Eliminar archivo
    Escriba 'salir' para terminar.
    ");
    Console.WriteLine($"Tu opción es:");

    entrada = Console.ReadLine(); // ← se inicializa antes del switch

    switch (entrada)
    {
        case "1":
            Console.WriteLine("-------------------------------------------------");
            Console.Write("Ingrese la línea a agregar: ");
            linea = Console.ReadLine();
            archivo.AgregarLinea(linea); 
            break;

        case "2":
            Console.WriteLine("-------------------------------------------------");
            archivo.MostrarContenido();
            break;

        case "3":
            Console.WriteLine("-------------------------------------------------");
            archivo.EliminarArchivo();
            break;

        case "salir":
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("Saliendo del programa...");
            break;

        default:
            Console.WriteLine("-------------------------------------------------");
            Console.WriteLine("Opción no válida.");
            break;
    }
   
} while (entrada != "salir");