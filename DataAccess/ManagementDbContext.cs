using Microsoft.EntityFrameworkCore;

namespace SampleAPI.DataAccess;

public class ManagementDbContext(DbContextOptions<ManagementDbContext> options ) : DbContext(options)
{
    public DbSet<Pet> Pets { get; set; }
    public DbSet<Breed> Breeds { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Breed>().HasData(
            [
            new Breed(1,"A"),
            new Breed(2,"B"),
            new Breed(3,"C")

            ]
            );

        modelBuilder.Entity<Pet>().HasData(
            [
            new Pet(){id= 1, name= "K1", age =20, BreedId=1 },
            new Pet(){id= 2, name= "K2", age =20, BreedId=2 },
            new Pet(){id= 3, name= "K3", age =20, BreedId=2 },
            new Pet(){id= 4, name= "K4", age =20, BreedId=3 }
            ]
            );
    }
}


public static class ManagementDBContextExtension
{
    public static void EnsureDbIsCreated(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var context = scope.ServiceProvider.GetService<ManagementDbContext>();
        context!.Database.EnsureCreated();
    }
}
public class Pet
{
    public int id { get; set; }
    public string name { get; set; }
    public int age { get; set; }
    public int BreedId { get; set; }
    public Breed breed { get; set; }
}

public record Breed(int Id, string Name);