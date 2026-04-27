using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejecución
{
    using System;

    public class Program
    {
        // Las variables deben ser estáticas para que los métodos las vean
        static Pila pl = new Pila();
        static ListaEnlazada pesadas = new ListaEnlazada();
        static ListaEnlazada livianas = new ListaEnlazada();

        static void Main(string[] args)
        {
            int op;
            do
            {
                Console.Clear();
                Console.WriteLine("=== GESTIÓN DE ALMACÉN DE CAJAS ===");
                Console.WriteLine("1. Apilar Caja ");
                Console.WriteLine("2. Desapilar y Clasificar ");
                Console.WriteLine("3. Mostrar Listas ");
                Console.WriteLine("4. Buscar Caja por Código");
                Console.WriteLine("5. Salir");
                Console.Write("\nIngrese una opción: ");

                if (!int.TryParse(Console.ReadLine(), out op)) continue;

                switch (op)
                {
                    case 1: MenuApilar(); break;
                    case 2: MenuDesapilar(); break;
                    case 3: MenuMostrar(); break;
                    case 4: MenuBuscar(); break;
                }

                if (op != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (op != 5);
        }

        static void MenuApilar()
        {
            Console.Write("Código: "); int c = int.Parse(Console.ReadLine());
            Console.Write("Contenido: "); string d = Console.ReadLine();
            Console.Write("Peso (kg): "); double p = double.Parse(Console.ReadLine());
            pl.ApilarCaja(new Nodo(c, d, p));
            Console.WriteLine("\n¡Caja guardada en la Pila!");
        }

        static void MenuDesapilar()
        {
            if (pl.EstaVacia())
            {
                Console.WriteLine("No hay cajas en la pila para procesar.");
                return;
            }

            while (!pl.EstaVacia())
            {
                Nodo caja = pl.DesapilarCaja();
                // Clasificación
                if (caja.peso > 50) pesadas.OrdenLista(caja);
                else livianas.OrdenLista(caja);

                Console.WriteLine($"Caja {caja.codigo} clasificada.");
            }
            Console.WriteLine("\nFin del proceso. Ahora las cajas están en las Listas.");
        }

        static void MenuMostrar()
        {
            Console.WriteLine("\n--- INVENTARIO: LIVIANAS (<= 50kg) ---");
            livianas.MostrarLista();
            Console.WriteLine("\n--- INVENTARIO: PESADAS (> 50kg) ---");
            pesadas.MostrarLista();
        }

        static void MenuBuscar()
        {
            Console.Write("Ingrese código a buscar: ");
            int cod = int.Parse(Console.ReadLine());
            Nodo result = livianas.BuscarCaja(cod) ?? pesadas.BuscarCaja(cod);
            if (result != null) Console.WriteLine("\nResultado:\n" + result.ToString());
            else Console.WriteLine("\nNo existe esa caja en el inventario.");
        }
    }

}
