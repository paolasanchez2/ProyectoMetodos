using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProyectoMetodos
{
    internal class Alumno
    {
        // Atributo privado para encapsular los datos
        private List<double> notas = new List<double>();

        // Método para agregar una nota
        public void AgregarNota(double nota)
        {
            notas.Add(nota);
        }

        // Método que procesa la información y retorna un resultado
        public double ObtenerPromedio()
        {
            if (notas.Count == 0) return 0;
            return notas.Average();
        }
    }
}
