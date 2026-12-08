using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AnimalShelter.Data.Models;
namespace AnimalShelter.Data;
public class AnimalShelterContext : IdentityDbContext {
    public AnimalShelterContext(DbContextOptions<AnimalShelterContext> options) : base(options) { }
    public DbSet<Animal> Animals { get; set; }
    public DbSet<Owner> Owners { get; set; }
    public DbSet<AdoptionRequest> AdoptionRequests { get; set; }
}
