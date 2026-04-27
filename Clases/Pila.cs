using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Pila
    {
        Nodo cima =null;
        public void ApilarCaja(Nodo nuevo)
        {
            if (cima == null)//Lista vacia
            {
                cima = nuevo; //utlimo en agregarse
            }
            else//si la lista no es vacia
            {
                nuevo.sig = cima;
                cima = nuevo;
            }

        }
        public Nodo DesapilarCaja()
        {
            if (cima == null) return null;
            Nodo temp = cima;
            cima = cima.sig;
            temp.sig = null;
            return temp;
        }
        public bool EstaVacia()
        {
            return cima == null;
        }
    }
}
