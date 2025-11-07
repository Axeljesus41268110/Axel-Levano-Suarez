using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace libreria
{
    internal class Libreria
    {
        // Arreglos paralelos dinámicos
        private string[] nombres = new string[0];
        private decimal[] precios = new decimal[0];

        // Método: Registrar
        public void Registrar()
        {
            Console.WriteLine("\n--- REGISTRAR LIBRO ---");
            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine()?.Trim();

            // Validaciones
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine(" El nombre no puede estar vacío.");
                return;
            }

            if (Array.Exists(nombres, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine(" Ya existe un libro con ese nombre.");
                return;
            }

            Console.Write("Ingrese el precio del libro: ");
            string inputPrecio = Console.ReadLine()?.Trim();

            if (!decimal.TryParse(inputPrecio, out decimal precio))
            {
                Console.WriteLine(" El precio debe ser numérico.");
                return;
            }

            if (precio < 0 || precio > 1000)
            {
                Console.WriteLine(" El precio debe ser positivo y no mayor a 1000.");
                return;
            }

            // Aumentar tamaño de los arreglos
            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            // Guardar datos (última posición)
            int pos = nombres.Length - 1;
            nombres[pos] = nombre;
            precios[pos] = precio;

            Console.WriteLine(" Libro registrado correctamente.");
        }

        // Método: Mostrar
        public void Mostrar()
        {
            Console.WriteLine("\n--- LISTA DE LIBROS ---");
            if (nombres.Length == 0)
            {
                Console.WriteLine(" No hay libros registrados.");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {nombres[i]} — S/. {precios[i]:0.00}");
            }
        }

        // Método: Modificar
        public void Modificar()
        {
            Console.WriteLine("\n--- MODIFICAR LIBRO ---");
            Console.Write("Ingrese el nombre del libro que desea modificar: ");
            string nombre = Console.ReadLine()?.Trim();

            int index = Array.FindIndex(nombres, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Console.WriteLine(" El libro no existe.");
                return;
            }

            Console.Write("Ingrese el nuevo nombre: ");
            string nuevoNombre = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(nuevoNombre))
            {
                Console.WriteLine(" El nombre no puede estar vacío.");
                return;
            }

            if (Array.Exists(nombres, n => n.Equals(nuevoNombre, StringComparison.OrdinalIgnoreCase)) &&
                !nuevoNombre.Equals(nombre, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(" Ya existe otro libro con ese nombre.");
                return;
            }

            Console.Write("Ingrese el nuevo precio: ");
            string inputPrecio = Console.ReadLine()?.Trim();

            if (!decimal.TryParse(inputPrecio, out decimal nuevoPrecio))
            {
                Console.WriteLine(" El precio debe ser numérico.");
                return;
            }

            if (nuevoPrecio < 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine(" El precio debe ser positivo y no mayor a 1000.");
                return;
            }

            // Guardar cambios
            nombres[index] = nuevoNombre;
            precios[index] = nuevoPrecio;

            Console.WriteLine(" Libro modificado correctamente.");
        }

        // Método: Eliminar
        public void Eliminar()
        {
            Console.WriteLine("\n--- ELIMINAR LIBRO ---");
            Console.Write("Ingrese el nombre del libro que desea eliminar: ");
            string nombre = Console.ReadLine()?.Trim();

            int index = Array.FindIndex(nombres, n => n.Equals(nombre, StringComparison.OrdinalIgnoreCase));

            if (index == -1)
            {
                Console.WriteLine(" El libro no existe.");
                return;
            }

            for (int i = index; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);

            Console.WriteLine("Libro eliminado correctamente.");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Libreria libreria = new Libreria();
            int opcion;

            do
            {
                Console.WriteLine("\n======= MENÚ PRINCIPAL =======");
                Console.WriteLine("1. Registrar libro");
                Console.WriteLine("2. Mostrar libros");
                Console.WriteLine("3. Modificar libro");
                Console.WriteLine("4. Eliminar libro");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("❌ Opción inválida.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        libreria.Registrar();
                        break;
                    case 2:
                        libreria.Mostrar();
                        break;
                    case 3:
                        libreria.Modificar();
                        break;
                    case 4:
                        libreria.Eliminar();
                        break;
                    case 5:
                        Console.WriteLine(" Saliendo del programa...");
                        break;
                    default:
                        Console.WriteLine(" Opción no válida.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}