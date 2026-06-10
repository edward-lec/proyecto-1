using System;

namespace AgendaTelefonicaPOO
{
    class AgendaTelefonica
    {
        // Vector de contactos
        private Contacto?[] contactos;

        // Matriz de categorías
        private string[,] categorias =
        {
            {"1","Familia"},
            {"2","Amigos"},
            {"3","Trabajo"}
        };

        private int cantidad;

        public AgendaTelefonica(int capacidad)
        {
            contactos = new Contacto?[capacidad];
            cantidad = 0;
        }

        public void AgregarContacto(Contacto nuevo)
        {
            if (cantidad < contactos.Length)
            {
                contactos[cantidad] = nuevo;
                cantidad++;

                Console.WriteLine("\nContacto registrado correctamente.");
            }
            else
            {
                Console.WriteLine("\nLa agenda está llena.");
            }
        }

        public void MostrarContactos()
        {
            if (cantidad == 0)
            {
                Console.WriteLine("\nNo existen contactos registrados.");
                return;
            }

            Console.WriteLine("\n===== LISTA DE CONTACTOS =====");

            for (int i = 0; i < cantidad; i++)
            {
                contactos[i]?.MostrarContacto();
            }
        }

        public void BuscarContacto(string nombre)
        {
            bool encontrado = false;

            for (int i = 0; i < cantidad; i++)
            {
                if (contactos[i] != null &&
                    contactos[i]!.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("\nContacto encontrado:");
                    contactos[i]!.MostrarContacto();

                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\nNo existe un contacto con ese nombre.");
            }
        }

        public void EliminarContacto(string nombre)
        {
            bool encontrado = false;

            for (int i = 0; i < cantidad; i++)
            {
                if (contactos[i] != null &&
                    contactos[i]!.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < cantidad - 1; j++)
                    {
                        contactos[j] = contactos[j + 1];
                    }

                    contactos[cantidad - 1] = null;
                    cantidad--;

                    Console.WriteLine("\nContacto eliminado correctamente.");
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\nNo se encontró el contacto.");
            }
        }

        public EstadisticaAgenda ObtenerEstadisticas()
        {
            EstadisticaAgenda datos;

            datos.TotalContactos = cantidad;
            datos.EspaciosDisponibles = contactos.Length - cantidad;
            datos.CapacidadMaxima = contactos.Length;

            return datos;
        }

        public void MostrarEstadisticas()
        {
            EstadisticaAgenda datos = ObtenerEstadisticas();

            Console.WriteLine("\n===== REPORTE =====");
            Console.WriteLine("Contactos registrados : " + datos.TotalContactos);
            Console.WriteLine("Espacios disponibles  : " + datos.EspaciosDisponibles);
            Console.WriteLine("Capacidad máxima      : " + datos.CapacidadMaxima);
        }

        public void MostrarCategorias()
        {
            Console.WriteLine("\n===== CATEGORÍAS DISPONIBLES =====");

            for (int i = 0; i < categorias.GetLength(0); i++)
            {
                Console.WriteLine(categorias[i, 0] + ". " + categorias[i, 1]);
            }
        }

        public string ObtenerCategoria(int opcion)
        {
            for (int i = 0; i < categorias.GetLength(0); i++)
            {
                if (Convert.ToInt32(categorias[i, 0]) == opcion)
                {
                    return categorias[i, 1];
                }
            }

            return "Sin categoría";
        }
    }
}