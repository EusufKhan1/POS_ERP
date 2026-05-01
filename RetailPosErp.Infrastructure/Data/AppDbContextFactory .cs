using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RetailPosErp.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();            
            optionsBuilder.UseSqlServer(
                "Data Source=DESKTOP-29M6M36\\SQLEXPRESS; Initial Catalog=RetailPos; Integrated Security=true; TrustServerCertificate=true;");
            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
