using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaNotas.Domain
{
    /// <summary>
    /// Representa a un estudiante.
    /// </summary>
    public class Estudiante : Persona
    {
        private readonly Dictionary<string, List<double>> _notasPorCurso = new();

        public Estudiante() : base() { }

        public Estudiante(int id, string nombre, string apellido) : base(id, nombre, apellido) { }

        public IReadOnlyDictionary<string, List<double>> NotasPorCurso => _notasPorCurso;

        /// <summary>
        /// Agrega una nota a un curso.
        /// </summary>
        public void AgregarNota(string codigoCurso, double nota)
        {
            if (nota < 0 || nota > 100) throw new ArgumentOutOfRangeException(nameof(nota));
            if (!_notasPorCurso.ContainsKey(codigoCurso))
                _notasPorCurso[codigoCurso] = new List<double>();
            _notasPorCurso[codigoCurso].Add(nota);
        }

        /// <summary>
        /// Sobrecarga de AgregarNota para múltiples notas a la vez.
        /// </summary>
        public void AgregarNota(string codigoCurso, params double[] notas)
        {
            foreach(var n in notas)
                AgregarNota(codigoCurso, n);
        }

        /// <summary>
        /// Calcula el promedio de todas las notas del estudiante.
        /// </summary>
        public virtual double CalcularPromedio()
        {
            var todas = _notasPorCurso.Values.SelectMany(v => v).ToList();
            if (!todas.Any()) return 0.0;
            return todas.Average();
        }

        public override string ToString() => $"{Id} - {NombreCompleto()} (Prom: {CalcularPromedio():F2})";
    }
}
