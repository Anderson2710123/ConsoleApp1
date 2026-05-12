using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Nodo_arbol
    {
        public int info {  get; set; }
        public Nodo_arbol izquierdo { get; set; }
        public Nodo_arbol derecho { get; set; }


        public Nodo_arbol(int info, Nodo_arbol izquierdo, Nodo_arbol derecho)
        {
            this.info = info;
            izquierdo = null;
            derecho = null;
        }
    }
}
