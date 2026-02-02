namespace SistemaEscolar.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public int Creditos { get; set; }
        public int Ano { get; set; }
        public ICollection<Matricula> Matriculas { get; set; }
    }

}
