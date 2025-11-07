using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Optica.Models
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<OpticaContext>
    {
        public OpticaContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<OpticaContext>();

            // Usa tu cadena de conexión de desarrollo
            optionsBuilder.UseMySql(
               "server=localhost;port=3306;database=proyectooptica;user=root;password=1234",
                 ServerVersion.Parse("10.4.32-mariadb"// Ajusta la versión de tu MySQL
            ));

            return new OpticaContext(optionsBuilder.Options);
        }
    }
}
