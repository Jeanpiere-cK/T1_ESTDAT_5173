using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaEnlazada
    {
        public Nodo primero = null;

        public void OrdenLista(Nodo nuevo)
        {
            nuevo.sig = null;
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo temp = primero;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                temp.sig = nuevo;
            }
        }
        public void MostrarLista()
        {
            Nodo temp = primero;
            if (temp == null) Console.WriteLine("Lista vacía.");
            while (temp != null)
            {
                Console.WriteLine(temp.ToString());
                temp = temp.sig;
            }
        }
        public Nodo BuscarCaja(int cod)
        {
            Nodo temp = primero;
            while (temp != null)
            {
                if (temp.codigo == cod) return temp;
                temp = temp.sig;
            }
            return null;
        }

    }
}
