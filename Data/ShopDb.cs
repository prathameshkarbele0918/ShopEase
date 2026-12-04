using Microsoft.EntityFrameworkCore;
using ShopEase.Models;
namespace ShopEase.Data;
public class ShopDb(DbContextOptions<ShopDb> options) : DbContext(options) {
 public DbSet<Customer> Customers => Set<Customer>();
 protected override void OnModelCreating(ModelBuilder b) { b.Entity<Customer>().HasIndex(x => x.Email).IsUnique(); }
}
