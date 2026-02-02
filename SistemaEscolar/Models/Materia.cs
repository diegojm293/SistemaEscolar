namespace SistemaEscolar.Models
{
    public class Materia
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Codigo { get; set; }
        public int HorasSemanales { get; set; }
        public int ProfesorId { get; set; }
        public Profesor Profesor { get; set; }
    }

}
