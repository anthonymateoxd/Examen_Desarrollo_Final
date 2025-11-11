using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CrudAlumnos.Models;

namespace CrudAlumnos.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    // Agregar el DbSet para Alumno
    public DbSet<Alumno> Alumnos { get; set; } = default!;

    public DbSet<CrudAlumnos.Models.Alumno> Alumno { get; set; } = default!;
}
