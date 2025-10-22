using SistemaNotas.Domain;
using Xunit;
using System;

namespace SistemaNotas.Tests
{
    public class EstudianteTests
    {
        [Fact]
        public void CalcularPromedio_DosNotas_ReturnsCorrecto()
        {
            var estudiante = new Estudiante(1, "Ana", "Perez");
            estudiante.AgregarNota("MAT101", 80);
            estudiante.AgregarNota("MAT101", 100);

            Assert.Equal(90, estudiante.CalcularPromedio());
        }

        [Fact]
        public void AgregarNota_ValorFueraDeRango_ThrowsException()
        {
            var estudiante = new Estudiante(1, "Ana", "Perez");

            Assert.Throws<ArgumentOutOfRangeException>(() => estudiante.AgregarNota("MAT101", 120));
        }

        [Fact]
        public void CalcularPromedio_SinNotas_ReturnsCero()
        {
            var estudiante = new Estudiante(1, "Luis", "Gomez");
            Assert.Equal(0, estudiante.CalcularPromedio());
        }
    }
}
