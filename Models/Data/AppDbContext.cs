using Microsoft.EntityFrameworkCore;
using P2plataformadessistemas.Models;
using System.Collections.Generic;

namespace P2plataformadessistemas.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
    }
}
