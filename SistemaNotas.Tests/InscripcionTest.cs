using SistemaNotas.Domain;
using Xunit;
using System;

namespace SistemaNotas.Tests
{
    public class InscripcionTests
    {
        [Fact]
        public void PromedioCalculadoCorrectamente()
        {
            var estudiante = new Estudiante(1, "Ana", "Perez");
            var curso = new Curso("MAT101", "Matemáticas", 3);
            var inscripcion = new Inscripcion(estudiante, curso);

            inscripcion.AgregarNotas(80, 100);

            Assert.Equal(90, inscripcion.Promedio());
        }

        [Fact]
        public void AgregarNota_ValorFueraDeRango_ThrowsException()
        {
            var estudiante = new Estudiante(1, "Luis", "Gomez");
            var curso = new Curso("MAT102", "Historia", 2);
            var inscripcion = new Inscripcion(estudiante, curso);

            Assert.Throws<ArgumentOutOfRangeException>(() => inscripcion.AgregarNota(150));
        }

        [Fact]
        public void AgregarNotas_MultiplesNotas_SeCalculaPromedioCorrecto()
        {
            var estudiante = new Estudiante(2, "Marta", "Suarez");
            var curso = new Curso("MAT103", "Ciencias", 4);
            var inscripcion = new Inscripcion(estudiante, curso);

            inscripcion.AgregarNotas(70, 80, 90);

            Assert.Equal(80, inscripcion.Promedio());
        }
    }
}
