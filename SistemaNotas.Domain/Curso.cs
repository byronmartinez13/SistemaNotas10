namespace SistemaNotas.Domain
{
    /// <summary>
    /// Representa un curso académico.
    /// </summary>
    public class Curso
    {
        public string Codigo { get; }
        public string Titulo { get; set; }
        public int Creditos { get; set; }

        public Curso(string codigo, string titulo, int creditos)
        {
            Codigo = codigo ?? throw new ArgumentNullException(nameof(codigo));
            Titulo = titulo;
            Creditos = creditos;
        }
    }
}
