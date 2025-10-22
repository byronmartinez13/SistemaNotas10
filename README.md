📘 Sistema de Notas Interactivo
🧩 Descripción General

SistemaNotas es una aplicación de consola desarrollada en C# (.NET 8) que permite gestionar las calificaciones de estudiantes inscritos en cursos.
El sistema está diseñado con una arquitectura modular basada en Programación Orientada a Objetos (POO) y cuenta con pruebas automatizadas para garantizar su correcto funcionamiento.

Esta versión incluye una interfaz interactiva desde la terminal, donde el usuario puede ingresar manualmente los datos de los estudiantes, cursos y notas, con validaciones integradas para evitar errores de entrada.

🏗️ Estructura del Proyecto
SistemaNotas_Interactivo/
│
├── SistemaNotas.Aplication/
│   └── Program.cs                # Control principal del programa (versión interactiva)
│
├── SistemaNotas.Domain/
│   ├── Curso.cs                  # Clase que modela los cursos
│   ├── Estudiante.cs             # Clase que gestiona las notas de los estudiantes
│   ├── Inscripcion.cs            # Clase que vincula un estudiante con un curso
│   ├── Persona.cs                # Clase base abstracta para los datos personales
│   ├── IReportable.cs            # Interfaz para generar reportes (futura extensión)
│
├── SistemaNotas.Tests/
│   ├── EstudiantesTest.cs        # Pruebas unitarias para la clase Estudiante
│   └── InscripcionTest.cs        # Pruebas unitarias para la clase Inscripcion
│
└── README.md                     # Descripción y guía del proyecto

⚙️ Funcionalidades Principales

👤 Registro manual de estudiantes (ID, nombre y apellido).

📘 Registro de cursos (código, título y créditos).

📝 Inscripción de estudiantes en cursos con ingreso manual de notas.

🧮 Cálculo automático de promedios individuales.

🚦 Identificación de reprobados (promedio < 60).

🛡️ Validaciones interactivas para evitar errores (números fuera de rango o entradas vacías).

🧪 Pruebas unitarias con xUnit que validan el comportamiento de las clases principales.

🧠 Ejemplo de Uso

Al ejecutar el programa, la consola solicita información paso a paso:

=== SISTEMA DE NOTAS INTERACTIVO ===

¿Cuántos estudiantes deseas registrar? 2

--- Estudiante 1 ---
ID: 1
Nombre: Ana
Apellido: Pérez

--- Estudiante 2 ---
ID: 2
Nombre: Luis
Apellido: Gómez

¿Cuántos cursos deseas registrar? 1
--- Curso 1 ---
Código: MAT101
Título: Matemáticas
Créditos: 3

=== INSCRIPCIÓN DE ESTUDIANTES ===
Estudiante: Ana Pérez
Cursos disponibles:
1. MAT101 - Matemáticas
Selecciona el número del curso al que deseas inscribir: 1
¿Cuántas notas desea ingresar para este estudiante? 2
Nota 1 (0 - 100): 85
Nota 2 (0 - 100): 90

=== REPORTE FINAL ===
1 - Ana Pérez (Prom: 87.50)
2 - Luis Gómez (Prom: 0.00)

Total de reprobados: 1

🧩 Arquitectura del Sistema

El proyecto se divide en tres capas principales:

Aplicación (SistemaNotas.Aplication)
Contiene el punto de entrada (Program.cs) que gestiona toda la lógica interactiva de la consola.

Dominio (SistemaNotas.Domain)
Incluye las clases centrales que representan las entidades y sus relaciones:

Persona → Clase abstracta base.

Estudiante → Hereda de Persona y administra notas.

Curso → Define los atributos de un curso.

Inscripcion → Vincula un estudiante con un curso y calcula promedios.

IReportable → Interfaz para reportes futuros.

Pruebas (SistemaNotas.Tests)
Usa xUnit para validar el correcto funcionamiento de las clases Estudiante e Inscripcion.

🚀 Ejecución del Programa
🔧 Requisitos

.NET SDK 8.0 o superior

Visual Studio / Visual Studio Code

▶️ Pasos para ejecutar

Clona o descarga este repositorio.

Abre la carpeta del proyecto en Visual Studio o VS Code.

En la terminal, ejecuta:

dotnet run --project SistemaNotas.Aplication


Sigue las instrucciones en pantalla para registrar estudiantes, cursos y notas.

🧪 Ejecución de Pruebas

Para verificar que todo funcione correctamente:

dotnet test

💡 Mejoras futuras

Implementación del método GenerarReporte() de la interfaz IReportable.

Persistencia de datos (guardar estudiantes y notas en archivos JSON o base de datos).

Interfaz gráfica con MAUI o WinForms.

Exportar reportes en formato PDF o CSV.