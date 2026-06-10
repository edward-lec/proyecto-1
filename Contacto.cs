using System;

namespace AgendaTelefonicaPOO
{
    class Contacto
    {
        private string nombre;
        private string telefono;
        private string correo;
        private string categoria;

        public Contacto(string nombre, string telefono, string correo, string categoria)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.correo = correo;
            this.categoria = categoria;
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Telefono
        {
            get { return telefono; }
            set { telefono = value; }
        }

        public string Correo
        {
            get { return correo; }
            set { correo = value; }
        }

        public string Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }

        public void MostrarContacto()
        {
            Console.WriteLine("-----------------------------------");
            Console.WriteLine("Nombre    : " + nombre);
            Console.WriteLine("Teléfono  : " + telefono);
            Console.WriteLine("Correo    : " + correo);
            Console.WriteLine("Categoría : " + categoria);
        }
    }
}