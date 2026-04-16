using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace P4_TallerS4.Models
{
    public class EscuelaDbContext : DbContext
    {
        public EscuelaDbContext() : base("name=EscuelaDbContext") { }
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Universidad> Universidades { get; set; }

    }
}