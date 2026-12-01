using Lab12_Dyachenko.Models;

namespace Lab12_Dyachenko.Data
{
    public static class DbSeeder
    {
        public static void SeedData(ApplicationDbContext context)
        {
            if (!context.Products.Any())
            {
                context.Products.AddRange(
                    new Product { Name = "Laptop", Price = 1000m, CategoryId = 1 },
                    new Product { Name = "Smartphone", Price = 500m, CategoryId = 1 },
                    new Product { Name = "ASP.NET Core Book", Price = 30m, CategoryId = 2 }
                );
                context.SaveChanges();
            }
        }
    }
}