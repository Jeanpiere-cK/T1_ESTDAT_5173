using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Nodo
    {
        public string espacio;
        public double peso;
        public int codigo;

       
        public Nodo sig;
        public Nodo (int cod, string esp, double pes)
        {
            codigo = cod;
            peso = pes;
            espacio = esp;
            sig = null;
            
        }
        public override string ToString()   
        {
            return $"=====================================\n" +
                $"Contenido de la Caja: {espacio}\n" +
                $"Peso: {peso} kg\n" +
                $"Codigo de Caja: {codigo} \n" +
                $"======================================\n";
        }

    }
}
