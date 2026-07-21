using CrudContactMVC.Models;
using Microsoft.EntityFrameworkCore;
namespace CrudContactMVC.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }
    // Agregar aquí los DbSets
    public DbSet<Contact> Contacts { get; set; } = null!;

}
