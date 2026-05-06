using Microsoft.EntityFrameworkCore;
using ProiectBanca.Models;

namespace ProiectBanca.Data; 

public class UtilizatorContext : DbContext
{
    public UtilizatorContext(DbContextOptions<UtilizatorContext> options) : base(options)
    { 
    }
    public DbSet<ModelUtilizator> utilizator{get;set;}
}