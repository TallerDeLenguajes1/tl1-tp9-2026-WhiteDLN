int bandera = 0;

do
{
    Console.WriteLine("Ingrese la ruta del directorio:");   
    string rutaDirectorio = Console.ReadLine();
if (Directory.Exists(rutaDirectorio))
{
    string[] archivos = Directory.GetFiles(rutaDirectorio);
    string[] subdirectorios = Directory.GetDirectories(rutaDirectorio);
    Console.WriteLine($"Archivos en el directorio '{rutaDirectorio}':");

    foreach (string archivo in archivos)
    {
        Console.WriteLine(Path.GetFileName(archivo));
        Console.WriteLine($"Tamaño del archivo '{Path.GetFileName(archivo)}': {new FileInfo(archivo).Length} bytes");
    }
    Console.WriteLine($"Subdirectorios en el directorio '{rutaDirectorio}':");
    foreach (string subdirectorio in subdirectorios)
    {
        Console.WriteLine(Path.GetFileName(subdirectorio));
    }
    bandera = 1;
    
    string Reportes = rutaDirectorio + @"\Reporte_Archivos.csv";

    List<ArchivoInfo> listaArchivos = new List<ArchivoInfo>();
    foreach(var archivo in archivos)
    {
        string nombreArchivo = Path.GetFileName(archivo);
        long tamañoArchivo = new FileInfo(archivo).Length;
        string Linea = $"{nombreArchivo},{tamañoArchivo}";
        var archivoInfo = new ArchivoInfo
        {
            NombreArchivo = nombreArchivo,
            TamañoArchivo = tamañoArchivo,
            FechaCreacion = File.GetCreationTime(archivo)
        };

        listaArchivos.Add(archivoInfo);
        System.Console.WriteLine(archivoInfo.ToCSV());

        
    }

    

    if (!File.Exists(Reportes))
            {
                File.Create(Reportes).Close();// crea el archivo en la ruta especificada
                
            }

    FileStream MiArchivo = new FileStream(Reportes, FileMode.Open);
    StreamReader Streamr = new StreamReader(MiArchivo);

    

    Streamr.Close();
    MiArchivo.Close();

}
else
{
    Console.WriteLine("La ruta del directorio no existe.");
}
}
while(bandera == 0);

public class ArchivoInfo
{
    public string NombreArchivo { get; set; }
    public long TamañoArchivo { get; set; }

    public DateTime FechaCreacion { get; set; }


    public string ToCSV()
    {
        return $"{NombreArchivo},{TamañoArchivo},{FechaCreacion:yyyy-MM-dd HH:mm:ss}";
    }
}