using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Materia3C.Cafeteria
{
    public class BebidaFria : Bebida
    {
        private int cantidadHielo;

        public int CantidadHielo
        {
            get { return cantidadHielo; }
            set { cantidadHielo = value; }
        }

        public BebidaFria(string nom, string tam, int hielo, double prec)
            : base(nom, tam, prec)
        {
            cantidadHielo = hielo;
        }

        public override string Preparar()
        {
            return "Estamos preparando un : " + nombre + " Helado (Con " + cantidadHielo + " cubos de hielo) tamaño : " + tamaño;
        }
    }
}