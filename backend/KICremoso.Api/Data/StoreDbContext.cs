using KICremoso.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KICremoso.Api.Data;

public sealed class StoreDbContext(DbContextOptions<StoreDbContext> options) : DbContext(options)
{
    public DbSet<ProductCategory> Categories => Set<ProductCategory>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Flavor> Flavors => Set<Flavor>();
    public DbSet<StoreUnit> StoreUnits => Set<StoreUnit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("ProductCategories");
            entity.HasKey(category => category.Id);
            entity.Property(category => category.Name).HasMaxLength(100).IsRequired();
            entity.Property(category => category.Slug).HasMaxLength(100).IsRequired();
            entity.HasIndex(category => category.Slug).IsUnique();
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Name).HasMaxLength(150).IsRequired();
            entity.Property(product => product.Description).HasMaxLength(500);
            entity.Property(product => product.Price).HasPrecision(10, 2);
            entity.Property(product => product.WholesalePrice).HasPrecision(10, 2);
            entity.Property(product => product.ImageUrl).HasMaxLength(500);
            entity.HasOne(product => product.Category)
                .WithMany(category => category.Products)
                .HasForeignKey(product => product.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Flavor>(entity =>
        {
            entity.ToTable("Flavors");
            entity.HasKey(flavor => flavor.Id);
            entity.Property(flavor => flavor.Name).HasMaxLength(100).IsRequired();
            entity.Property(flavor => flavor.PriceOverride).HasPrecision(10, 2);
            entity.HasOne(flavor => flavor.Category)
                .WithMany(category => category.Flavors)
                .HasForeignKey(flavor => flavor.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<StoreUnit>(entity =>
        {
            entity.ToTable("StoreUnits");
            entity.HasKey(unit => unit.Id);
            entity.Property(unit => unit.Name).HasMaxLength(80).IsRequired();
            entity.Property(unit => unit.Address).HasMaxLength(300).IsRequired();
            entity.Property(unit => unit.Phone).HasMaxLength(30);
            entity.Property(unit => unit.BusinessHours).HasMaxLength(300);
            entity.Property(unit => unit.IfoodUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<ProductCategory>().HasData(
            new ProductCategory { Id = 1, Name = "Picolé", Slug = "picole", SortOrder = 1 },
            new ProductCategory { Id = 2, Name = "Skimo", Slug = "skimo", SortOrder = 2 },
            new ProductCategory { Id = 3, Name = "Copão", Slug = "copao", SortOrder = 3 },
            new ProductCategory { Id = 4, Name = "Pote 1,5L", Slug = "pote-1-5l", SortOrder = 4 },
            new ProductCategory { Id = 5, Name = "Caixa de sorvete 5L", Slug = "caixa-5l", SortOrder = 5 },
            new ProductCategory { Id = 6, Name = "Caixa de sorvete 10L", Slug = "caixa-10l", SortOrder = 6 });

        modelBuilder.Entity<Product>().HasData(
            new Product { Id = 1, Name = "Picolé", Price = 2.50m, WholesalePrice = 1.80m, WholesaleMinimumQuantity = 10, IsAvailable = true, IsPublished = true, CategoryId = 1 },
            new Product { Id = 2, Name = "Skimo", Price = 3.00m, IsAvailable = true, IsPublished = true, CategoryId = 2 },
            new Product { Id = 3, Name = "Copão", Price = 8.00m, WholesalePrice = 4.00m, WholesaleMinimumQuantity = 10, IsAvailable = true, IsPublished = true, CategoryId = 3 },
            new Product { Id = 4, Name = "Pote 1,5L", Price = 23.00m, WholesalePrice = 18.00m, WholesaleMinimumQuantity = 5, IsAvailable = true, IsPublished = true, CategoryId = 4 },
            new Product { Id = 5, Name = "Caixa de sorvete 5L", Price = 50.00m, IsAvailable = true, IsPublished = true, CategoryId = 5 },
            new Product { Id = 6, Name = "Caixa de sorvete 10L", Price = 100.00m, IsAvailable = true, IsPublished = true, CategoryId = 6 });

        modelBuilder.Entity<Flavor>().HasData(
            CreateFlavorSeeds(1, 1,
                ("Chocolate", false), ("Morango", false), ("Nata", false), ("Leite condensado", false),
                ("Coco branco", false), ("Coco queimado", false), ("Limão suíço", true), ("Abacaxi ao vinho", true),
                ("Chiclete", true), ("Iogurte com amora", true), ("Mamão com cassis", true), ("Mousse de maracujá", true),
                ("Ninho trufado", true), ("Açaí com leite condensado", true), ("Blue ice", false), ("Chocolate branco", false),
                ("Milho verde", false), ("Groselha", false), ("Maracujá", false), ("Abacaxi", false), ("Limão", false),
                ("Uva", false), ("Tangerina", false), ("Amendoim", false), ("Doce de leite", false))
            .Concat(CreateFlavorSeeds(2, 26, ("Skimo tradicional", false), ("Skimo branco", false), ("Skimo tentação", false)))
            .Concat(CreateFlavorSeeds(3, 29, ("Chocolate", false), ("Morango", false), ("Flocos", false), ("Napolitano", false), ("Milho", false), ("Leite condensado", false), ("Limão", false), ("Laka", false)))
            .Concat(CreateFlavorSeeds(4, 37, ("Chocolate", false), ("Morango", false), ("Ninho trufado", false), ("Napolitado", false), ("Bosque Nevada", false), ("Flocos", false), ("Coco", false), ("Laka", false), ("Torta de limão", false), ("Iogurte com amora", false), ("Abacaxi ao vinho", false), ("Milho verde", false))));

        modelBuilder.Entity<StoreUnit>().HasData(
            new StoreUnit { Id = 1, Name = "Matriz", Address = "Rua Professora Maria Yone Junqueira, 181 - Parque da Represa, Jundiaí - SP", Phone = "(11) 99722-9046", BusinessHours = "Das 8h às 17h, segunda a sábado", SortOrder = 1 },
            new StoreUnit { Id = 2, Name = "Filial", Address = "Vila Rita, Itatiba - SP, 13253-140 - Sorveteria KI Cremoso", Phone = "(11) 99722-9046", BusinessHours = "Das 8h às 17h, segunda a domingo", SortOrder = 2 });
    }

    private static IEnumerable<Flavor> CreateFlavorSeeds(int categoryId, int firstId, params (string Name, bool IsFilled)[] flavors) =>
        flavors.Select((flavor, index) => new Flavor
        {
            Id = firstId + index,
            Name = flavor.Name,
            IsAvailable = true,
            IsFilled = flavor.IsFilled,
            CategoryId = categoryId,
        });
}
