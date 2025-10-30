using Microsoft.EntityFrameworkCore;
using RealEstateApi.Models;

namespace RealEstateApi.Data
{
    public class ApiDbContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Property> Properties { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=(localdb)\ProjectModels;Database=RealEstateDb;");
            //optionsBuilder.UseSqlServer(@"Data Source=SQL1002.site4now.net;Initial Catalog=db_abfd0f_realestatedb;User Id=db_abfd0f_realestatedb_admin;Password=prasadatneosoft-001;");

        }
    }
}
