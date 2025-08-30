using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace LeccionSaul.Context
{
    public class GatoDbContext : DbContext
    {

        public DbSet<Models.Gatos> Gatos => Set<Models.Gatos>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Puedes ajustar esta cadena de conexión según tu entorno
            optionsBuilder.UseSqlServer("Server=PC19_LAB1\\SQLSERVER;Database=Freddy;trusted_connection=true;TrustServerCertificate=true;");
        }


    }
}
