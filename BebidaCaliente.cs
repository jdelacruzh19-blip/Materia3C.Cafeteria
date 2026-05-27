using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Materia3C.Cafeteria
{
    public class BebidaCaliente : Bebida
    {
        private float temperatura;

        public float Temperatura
        {
            get { return temperatura; }
            set { temperatura = value; }
        }

        public BebidaCaliente(string nom, string tam, float temp, double prec)
            : base(nom, tam, prec)
        {
            temperatura = temp;
        }

        public override string Preparar()
        {
            return "Estamos preparando un : " + nombre + " Caliente (A " + temperatura + "°C) tamaño : " + tamaño;
        }
    }
}