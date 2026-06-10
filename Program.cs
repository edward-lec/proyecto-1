using System;

namespace AgendaTelefonicaPOO
{
    class Program
    {
        static void Main(string[] args)
        {
            AgendaTelefonica agenda = new AgendaTelefonica(100);

            int opcion;

            do
            {
                Console.WriteLine("\n=================================");
                Console.WriteLine("       AGENDA TELEFÓNICA");
                Console.WriteLine("=================================");
                Console.WriteLine("1. Agregar contacto");
                Console.WriteLine("2. Mostrar contactos");
                Console.WriteLine("3. Buscar contacto");
                Console.WriteLine("4. Eliminar contacto");
                Console.WriteLine("5. Reporte");
                Console.WriteLine("6. Ver categorías");
                Console.WriteLine("7. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nDebe ingresar un número.");
                    opcion = 0;
                    continue;
                }

                switch (opcion)
                {
                    case 1:

                        Console.Write("\nNombre: ");
                        string nombre = Console.ReadLine() ?? "";

                        Console.Write("Teléfono: ");
                        string telefono = Console.ReadLine() ?? "";

                        Console.Write("Correo: ");
                        string correo = Console.ReadLine() ?? "";

                        Console.WriteLine("\nSeleccione una categoría:");

                        agenda.MostrarCategorias();

                        Console.Write("Opción: ");

                        int opcionCategoria;

                        if (!int.TryParse(Console.ReadLine(), out opcionCategoria))
                        {
                            opcionCategoria = 0;
                        }

                        string categoria =
                            agenda.ObtenerCategoria(opcionCategoria);

                        if (!string.IsNullOrWhiteSpace(nombre) &&
                            !string.IsNullOrWhiteSpace(telefono) &&
                            !string.IsNullOrWhiteSpace(correo))
                        {
                            Contacto nuevo = new Contacto(
                                nombre,
                                telefono,
                                correo,
                                categoria);

                            agenda.AgregarContacto(nuevo);
                        }
                        else
                        {
                            Console.WriteLine("\nTodos los campos son obligatorios.");
                        }

                        break;

                    case 2:

                        agenda.MostrarContactos();

                        break;

                    case 3:

                        Console.Write("\nIngrese el nombre a buscar: ");
                        string nombreBuscar = Console.ReadLine() ?? "";

                        agenda.BuscarContacto(nombreBuscar);

                        break;

                    case 4:

                        Console.Write("\nIngrese el nombre a eliminar: ");
                        string nombreEliminar = Console.ReadLine() ?? "";

                        agenda.EliminarContacto(nombreEliminar);

                        break;

                    case 5:

                        agenda.MostrarEstadisticas();

                        break;

                    case 6:

                        agenda.MostrarCategorias();

                        break;

                    case 7:

                        Console.WriteLine("\nPrograma finalizado.");
                        break;

                    default:

                        Console.WriteLine("\nOpción inválida.");
                        break;
                }

            } while (opcion != 7);
        }
    }
}