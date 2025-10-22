namespace SistemaNotas.Domain
{
    /// <summary>
    /// Clase abstracta que representa a una persona.
    /// </summary>
    public abstract class Persona
    {
        public int Id { get; protected set; }
        public string Nombre { get; protected set; } = string.Empty;
        public string Apellido { get; protected set; } = string.Empty;

        protected Persona() { }

        protected Persona(int id, string nombre, string apellido)
        {
            if (string.IsNullOrWhiteSpace(nombre)) throw new ArgumentException("Nombre inválido");
            if (string.IsNullOrWhiteSpace(apellido)) throw new ArgumentException("Apellido inválido");

            Id = id;
            Nombre = nombre;
            Apellido = apellido;
        }

        /// <summary>
        /// Devuelve el nombre completo de la persona.
        /// </summary>
        public string NombreCompleto() => $"{Nombre} {Apellido}";
    }
}
