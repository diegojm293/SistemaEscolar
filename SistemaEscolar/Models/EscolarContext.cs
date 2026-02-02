using Microsoft.EntityFrameworkCore;
using SistemaEscolar.Models;

public class EscolarContext : DbContext
{
    public DbSet<Estudiante> Estudiantes { get; set; }
    public DbSet<Profesor> Profesores { get; set; }
    public DbSet<Curso> Cursos { get; set; }
    public DbSet<Materia> Materias { get; set; }
    public DbSet<Matricula> Matriculas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=localhost;Database=AlquilerVehiculos;Trusted_Connection=true;TrustServerCertificate=true;Encrypt=false;");
    }
}

