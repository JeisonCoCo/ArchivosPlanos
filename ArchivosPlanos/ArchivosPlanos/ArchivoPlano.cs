namespace ArchivosPlanos;

public class ArchivoPlano
{
    private readonly string _rutaArchivo;           //readonly: para proteger datos que no deben cambiar, como rutas, claves y configuraciones.
    public ArchivoPlano(string rutaArchivo)
    {
        _rutaArchivo = rutaArchivo;
    }

    public void AgregarLinea(string linea)
    {
        using (StreamWriter sw = File.AppendText(_rutaArchivo))
        {
            sw.WriteLine(linea);
        }
                                                    //File.WriteAllLines: escribe todas las líneas en un archivo, reemplazando el contenido existente.
    }                                               //File: clase estática en System.IO para trabajar con archivos y directorios.
                                                    //WriteAllLines: Crea el archivo si no existe, y si existe, sobrescribe su contenido.
    public void MostrarContenido()
    {
        if (!File.Exists(_rutaArchivo))
        {
            Console.WriteLine("El archivo no existe.");
            return;
        }

        Console.WriteLine("Contenido del archivo:");
        foreach (var linea in File.ReadAllLines(_rutaArchivo))
        {
            Console.WriteLine(linea);
        }
    }

    public void EliminarArchivo()
    {
        if (File.Exists(_rutaArchivo))
        {
            File.Delete(_rutaArchivo);
            Console.WriteLine("Archivo eliminado.");
        }
        else
        {
            Console.WriteLine("El archivo no existe.");
        }
    }
}
