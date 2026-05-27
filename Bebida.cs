using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Materia3C.Cafeteria
{
    public class Bebida
    {
        protected string nombre;
        protected string tamaño;
        protected double precio;

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public string Tamaño
        {
            get { return tamaño; }
            set { tamaño = value; }
        }

        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }

        public Bebida() { }

        public Bebida(string nom, string tam, double prec)
        {
            nombre = nom;
            tamaño = tam;
            precio = prec;
        }

        public virtual string Preparar()
        {
            return "Preparando bebida genérica...";
        }
    }
}