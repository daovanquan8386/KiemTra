using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ProductManagementSystem.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

            // 🔹 Dán thẳng chuỗi kết nối của bạn vào đây:
            optionsBuilder.UseSqlServer("Server=DESKTOP-6B4U9OS\\SQLEXPRESS;Database=ProductDB;Trusted_Connection=True;Encrypt=False;TrustServerCertificate=True");

            return new AppDbContext(optionsBuilder.Options);
        }
    }
}
