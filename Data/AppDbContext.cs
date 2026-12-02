using Microsoft.EntityFrameworkCore;
using Hospital_Management_System_Lab10_API.Models;
namespace Hospital_Management_System_Lab10_API.Data
{
 public class AppDbContext : DbContext
 {
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
  public DbSet<Patient> Patients { get; set; }
 }
}
