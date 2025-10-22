using SistemaNotas.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== SISTEMA DE NOTAS INTERACTIVO ===\n");

        var estudiantes = new List<Estudiante>();
        var cursos = new List<Curso>();
        var inscripciones = new List<Inscripcion>();

        // Registrar estudiantes
        int numEstudiantes = LeerEntero("¿Cuántos estudiantes deseas registrar? ", 1, 100);

        for (int i = 0; i < numEstudiantes; i++)
        {
            Console.WriteLine($"\n--- Estudiante {i + 1} ---");
            int id = LeerEntero("ID: ", 1, 9999);
            string nombre = LeerTexto("Nombre: ");
            string apellido = LeerTexto("Apellido: ");
            estudiantes.Add(new Estudiante(id, nombre, apellido));
        }

        // Registrar cursos
        int numCursos = LeerEntero("\n¿Cuántos cursos deseas registrar? ", 1, 50);

        for (int i = 0; i < numCursos; i++)
        {
            Console.WriteLine($"\n--- Curso {i + 1} ---");
            string codigo = LeerTexto("Código: ");
            string titulo = LeerTexto("Título: ");
            int creditos = LeerEntero("Créditos: ", 1, 10);
            cursos.Add(new Curso(codigo, titulo, creditos));
        }

        // Inscripción de estudiantes
        Console.WriteLine("\n=== INSCRIPCIÓN DE ESTUDIANTES ===");
        foreach (var estudiante in estudiantes)
        {
            Console.WriteLine($"\nEstudiante: {estudiante.NombreCompleto()}");
            Console.WriteLine("Cursos disponibles:");
            for (int i = 0; i < cursos.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {cursos[i].Codigo} - {cursos[i].Titulo}");
            }

            int seleccion = LeerEntero("Selecciona el número del curso al que deseas inscribir: ", 1, cursos.Count);
            var cursoSeleccionado = cursos[seleccion - 1];

            var inscripcion = new Inscripcion(estudiante, cursoSeleccionado);
            inscripciones.Add(inscripcion);

            // Ingreso de notas
            int numNotas = LeerEntero("¿Cuántas notas desea ingresar para este estudiante? ", 1, 10);
            for (int j = 0; j < numNotas; j++)
            {
                double nota = LeerDouble($"Nota {j + 1} (0 - 100): ", 0, 100);
                inscripcion.AgregarNota(nota);
            }
        }

        // Reporte final
        Console.WriteLine("\n=== REPORTE FINAL ===");
        foreach (var estudiante in estudiantes.OrderByDescending(s => s.CalcularPromedio()))
        {
            Console.WriteLine(estudiante.ToString());
        }

        var reprobados = estudiantes.Where(s => s.CalcularPromedio() < 60);
        Console.WriteLine($"\nTotal de reprobados: {reprobados.Count()}");

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    // ------------------ MÉTODOS AUXILIARES ------------------

    static int LeerEntero(string mensaje, int min, int max)
    {
        int valor;
        while (true)
        {
            Console.Write(mensaje);
            if (int.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                return valor;
            Console.WriteLine($"❌ Valor inválido. Ingresa un número entre {min} y {max}.");
        }
    }

    static double LeerDouble(string mensaje, double min, double max)
    {
        double valor;
        while (true)
        {
            Console.Write(mensaje);
            if (double.TryParse(Console.ReadLine(), out valor) && valor >= min && valor <= max)
                return valor;
            Console.WriteLine($"❌ Valor inválido. Ingresa un número entre {min} y {max}.");
        }
    }

    static string LeerTexto(string mensaje)
    {
        string texto;
        do
        {
            Console.Write(mensaje);
            texto = Console.ReadLine()?.Trim() ?? "";
            if (string.IsNullOrWhiteSpace(texto))
                Console.WriteLine("❌ El campo no puede estar vacío.");
        } while (string.IsNullOrWhiteSpace(texto));
        return texto;
    }
}