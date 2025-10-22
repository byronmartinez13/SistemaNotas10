using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaNotas.Domain
{
    /// <summary>
    /// Representa la inscripción de un estudiante a un curso.
    /// </summary>
    public class Inscripcion
    {
        public Estudiante Estudiante { get; }
        public Curso Curso { get; }
        private readonly List<double> _notas = new();

        public Inscripcion(Estudiante estudiante, Curso curso)
        {
            Estudiante = estudiante ?? throw new ArgumentNullException(nameof(estudiante));
            Curso = curso ?? throw new ArgumentNullException(nameof(curso));
        }

        public IReadOnlyList<double> Notas => _notas;

        /// <summary>
        /// Agrega una sola nota y la registra también en el estudiante.
        /// </summary>
        public void AgregarNota(double nota)
        {
            if (nota < 0 || nota > 100) throw new ArgumentOutOfRangeException(nameof(nota));
            _notas.Add(nota);
            Estudiante.AgregarNota(Curso.Codigo, nota);
        }

        /// <summary>
        /// Sobrecarga que permite agregar varias notas a la vez.
        /// </summary>
        public void AgregarNotas(params double[] notas)
        {
            foreach (var n in notas)
                AgregarNota(n); // Llama al método de una nota, evitando recursión infinita
        }

        /// <summary>
        /// Calcula el promedio de las notas de la inscripción.
        /// </summary>
        public double Promedio() => _notas.Any() ? _notas.Average() : 0.0;
    }
}
