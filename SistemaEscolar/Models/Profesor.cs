namespace SistemaEscolar.Models
{
    public class Profesor
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Email { get; set; }
        public string Especialidad { get; set; }
        public ICollection<Materia> Materias { get; set; }
    }

}
