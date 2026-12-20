
using System;

// CLASE 1: CONTACTO
public class Contacto
{
    private string nombre;
    private string telefono;
    private string correo;
    private string categoria;
    private int edad;
    private bool favorito;

    public Contacto(string nombre, string telefono, string correo,
                    string categoria, int edad, bool favorito)
    {
        this.nombre = nombre;
        this.telefono = telefono;
        this.correo = correo;
        this.categoria = categoria;
        this.edad = edad;
        this.favorito = favorito;
    }

    public string Nombre => nombre;
    public string Telefono => telefono;
    public string Correo => correo;
    public string Categoria => categoria;
    public int Edad => edad;
    public bool Favorito => favorito;
}

// ESTRUCTURA PARA EL REPORTE
public struct ResumenCategoria
{
    public string Categoria { get; set; }
    public char Inicial { get; set; }
    public int Total { get; set; }
    public int Favoritos { get; set; }
    public double PromedioEdad { get; set; }
}

// CLASE 2: AGENDA TELEFONICA
public class AgendaTelefonica
{
    // VECTOR PARA ALMACENAR CONTACTOS
    private Contacto[] contactos = new Contacto[100];
    private int cantidad = 0;

    // MATRIZ PARA EL REPORTE
    private int[,] matrizResumen = new int[3, 2];

    private string[] categorias = { "Familia", "Trabajo", "Otros" };

    // MENU PRINCIPAL
    public void MostrarMenu()
    {
        int opcion = 0;

        do
        {
            Console.WriteLine("\n===== AGENDA TELEFONICA =====");
            Console.WriteLine("1. Registrar contacto");
            Console.WriteLine("2. Visualizar contactos");
            Console.WriteLine("3. Buscar contacto");
            Console.WriteLine("4. Reporte de resumen");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opcion: ");

            if (!int.TryParse(Console.ReadLine(), out opcion))
            {
                Console.WriteLine("Error: ingrese un numero valido.");
                continue;
            }

            switch (opcion)
            {
                case 1:
                    RegistrarContacto();
                    break;

                case 2:
                    VisualizarContactos();
                    break;

                case 3:
                    BuscarContacto();
                    break;

                case 4:
                    MostrarReporte();
                    break;

                case 5:
                    Console.WriteLine("Gracias por utilizar la agenda.");
                    break;

                default:
                    Console.WriteLine("Opcion no valida.");
                    break;
            }

        } while (opcion != 5);
    }

    // REGISTRAR CONTACTO
    private void RegistrarContacto()
    {
        if (cantidad >= contactos.Length)
        {
            Console.WriteLine("La agenda esta llena.");
            return;
        }

        Console.WriteLine("\n--- REGISTRO DE CONTACTO ---");

        Console.Write("Ingrese nombres y apellidos: ");
        string nombre = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(nombre))
        {
            Console.WriteLine("El nombre no puede estar vacio.");
            return;
        }

        Console.Write("Ingrese telefono: ");
        string telefono = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(telefono))
        {
            Console.WriteLine("El telefono no puede estar vacio.");
            return;
        }

        Console.Write("Ingrese correo electronico: ");
        string correo = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(correo))
        {
            Console.WriteLine("El correo no puede estar vacio.");
            return;
        }

        int edad;

        Console.Write("Ingrese edad: ");

        if (!int.TryParse(Console.ReadLine(), out edad) ||
            edad <= 0 || edad > 120)
        {
            Console.WriteLine("Edad no valida.");
            return;
        }

        Console.WriteLine("Categorias: 1. Familia  2. Trabajo  3. Otros");
        Console.Write("Seleccione categoria: ");

        if (!int.TryParse(Console.ReadLine(), out int opcionCategoria) ||
            opcionCategoria < 1 || opcionCategoria > 3)
        {
            Console.WriteLine("Categoria no valida.");
            return;
        }

        string categoria = categorias[opcionCategoria - 1];

        Console.Write("¿Es contacto favorito? (s/n): ");
        string respuesta = (Console.ReadLine() ?? "").ToLower();

        if (respuesta != "s" && respuesta != "n")
        {
            Console.WriteLine("Respuesta no valida.");
            return;
        }

        bool favorito = respuesta == "s";

        contactos[cantidad] = new Contacto(
            nombre, telefono, correo, categoria, edad, favorito
        );

        cantidad++;

        Console.WriteLine("Contacto registrado correctamente.");
    }

    // VISUALIZAR CONTACTOS
    private void VisualizarContactos()
    {
        Console.WriteLine("\n--- LISTA DE CONTACTOS ---");

        if (cantidad == 0)
        {
            Console.WriteLine("No hay contactos registrados.");
            return;
        }

        for (int i = 0; i < cantidad; i++)
        {
            MostrarDatos(contactos[i]);
        }
    }

    // MOSTRAR DATOS
    private void MostrarDatos(Contacto c)
    {
        Console.WriteLine("\nNombre: " + c.Nombre);
        Console.WriteLine("Telefono: " + c.Telefono);
        Console.WriteLine("Correo: " + c.Correo);
        Console.WriteLine("Edad: " + c.Edad);
        Console.WriteLine("Categoria: " + c.Categoria);
        Console.WriteLine("Favorito: " + (c.Favorito ? "Si" : "No"));
    }

    // BUSCAR CONTACTO POR NOMBRE
    private void BuscarContacto()
    {
        Console.Write("\nIngrese el nombre que desea buscar: ");
        string nombreBuscar = Console.ReadLine() ?? "";

        bool encontrado = false;

        for (int i = 0; i < cantidad; i++)
        {
            if (contactos[i].Nombre.Contains(
                nombreBuscar, StringComparison.OrdinalIgnoreCase))
            {
                MostrarDatos(contactos[i]);
                encontrado = true;
            }
        }

        if (!encontrado)
        {
            Console.WriteLine("No se encontro el contacto.");
        }
    }

    // GENERAR REPORTE
    private void MostrarReporte()
    {
        Array.Clear(matrizResumen, 0, matrizResumen.Length);

        int[] sumaEdades = new int[3];

        Console.WriteLine("\n--- REPORTE DE CONTACTOS ---");

        for (int i = 0; i < cantidad; i++)
        {
            int indiceCategoria = Array.IndexOf(
                categorias, contactos[i].Categoria);

            int indiceFavorito = contactos[i].Favorito ? 1 : 0;

            matrizResumen[indiceCategoria, indiceFavorito]++;

            sumaEdades[indiceCategoria] += contactos[i].Edad;
        }

        ResumenCategoria[] resumen = new ResumenCategoria[3];

        for (int i = 0; i < 3; i++)
        {
            int total = matrizResumen[i, 0] + matrizResumen[i, 1];

            double promedio = total > 0
                ? (double)sumaEdades[i] / total
                : 0;

            resumen[i] = new ResumenCategoria
            {
                Categoria = categorias[i],
                Inicial = categorias[i][0],
                Total = total,
                Favoritos = matrizResumen[i, 1],
                PromedioEdad = promedio
            };

            Console.WriteLine("\nCategoria: " + resumen[i].Categoria);
            Console.WriteLine("Inicial: " + resumen[i].Inicial);
            Console.WriteLine("Contactos: " + resumen[i].Total);
            Console.WriteLine("Favoritos: " + matrizResumen[i, 1]);
            Console.WriteLine("No favoritos: " + matrizResumen[i, 0]);
            Console.WriteLine("Promedio de edad: " +
                              resumen[i].PromedioEdad.ToString("F2"));
        }

        Console.WriteLine("\nTotal general de contactos: " + cantidad);
    }
}

// PROGRAMA PRINCIPAL
public class Program
{
    public static void Main(string[] args)
    {
        AgendaTelefonica agenda = new AgendaTelefonica();
        agenda.MostrarMenu();
    }
}
