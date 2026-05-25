using Microsoft.EntityFrameworkCore;
using PJATK_APBD_CW4_s30650.Models;

namespace PJATK_APBD_CW4_s30650.Infrastructure;

public class DatabaseContext(DbContextOptions opt) : DbContext(opt)
{
    public DbSet<PC> PCs { get; set; }
    public DbSet<PCComponent> PCComponents { get; set; }
    public DbSet<Component> Components { get; set; }
    public DbSet<ComponentType> ComponentTypes { get; set; }
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PC>().HasData(
            new PC
            {
                Id = 1,
                Name = "Gaming PC",
                Weight = 8.5f,
                Warranty = 24,
                CreatedAt = new DateTime(2024, 1, 15),
                Stock = 10
            },
            new PC
            {
                Id = 2,
                Name = "Office PC",
                Weight = 5.2f,
                Warranty = 12,
                CreatedAt = new DateTime(2024, 3, 10),
                Stock = 7
            },
            new PC
            {
                Id = 3,
                Name = "Workstation PC",
                Weight = 11.3f,
                Warranty = 36,
                CreatedAt = new DateTime(2024, 5, 20),
                Stock = 4
            }
        );

        modelBuilder.Entity<ComponentType>().HasData(
            new ComponentType
            {
                Id = 1,
                Abbreviation = "CPU",
                Name = "Processor"
            },
            new ComponentType
            {
                Id = 2,
                Abbreviation = "GPU",
                Name = "Graphics Card"
            },
            new ComponentType
            {
                Id = 3,
                Abbreviation = "RAM",
                Name = "Memory"
            }
        );

        modelBuilder.Entity<ComponentManufacturer>().HasData(
            new ComponentManufacturer
            {
                Id = 1,
                Abbreviation = "INTEL",
                FullName = "Intel Corporation",
                FoundationDate = new DateTime(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 2,
                Abbreviation = "AMD",
                FullName = "Advanced Micro Devices",
                FoundationDate = new DateTime(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 3,
                Abbreviation = "NVIDIA",
                FullName = "NVIDIA Corporation",
                FoundationDate = new DateTime(1993, 4, 5)
            }
        );

        modelBuilder.Entity<Component>().HasData(
            new Component
            {
                Code = "CPU001",
                Name = "Intel Core i7-14700K",
                Description = "High-performance gaming processor",
                ComponentManufacturersId = 1,
                ComponentTypesId = 1
            },
            new Component
            {
                Code = "GPU001",
                Name = "NVIDIA RTX 4070",
                Description = "Modern graphics card for gaming and rendering",
                ComponentManufacturersId = 3,
                ComponentTypesId = 2
            },
            new Component
            {
                Code = "RAM001",
                Name = "Corsair Vengeance 32GB",
                Description = "DDR5 RAM memory kit",
                ComponentManufacturersId = 2,
                ComponentTypesId = 3
            }
        );

        modelBuilder.Entity<PCComponent>().HasData(
            new PCComponent
            {
                PCId = 1,
                ComponentCode = "CPU001",
                Amount = 1
            },
            new PCComponent
            {
                PCId = 1,
                ComponentCode = "GPU001",
                Amount = 1
            },
            new PCComponent
            {
                PCId = 2,
                ComponentCode = "RAM001",
                Amount = 2
            }
        );
    }
}