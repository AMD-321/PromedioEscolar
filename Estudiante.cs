using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PromedioEscolar
{
    public class Estudiante
    {
        private string _nombre;
        private double[] _notas;

        public Estudiante(string nombre, double[] notas)
        {
            Nombre = nombre;
            Notas = notas;
        }
        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }
        }

        public double[] Notas
        {
            get { return _notas; }
            set { _notas = value; }
        }
        public double calcularPromedio()
        {
            double suma = Notas[0] + Notas[1] + Notas[2];
            double promedio = suma / 3;
            return promedio;
        }

        public string estadoFinal()
        {
            if (calcularPromedio() >= 6)
            {
                return "Aprobado";
            }
            else
            {
                return "Desaprobado";
            }
        }
    }
}