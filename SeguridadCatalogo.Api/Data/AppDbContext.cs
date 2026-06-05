using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Entities.Catalog;
using SeguridadCatalogo.Api.Entities.Communication;
using SeguridadCatalogo.Api.Entities.Projects;
using SeguridadCatalogo.Api.Entities.Settings;
using SeguridadCatalogo.Api.Entities.Users;

namespace SeguridadCatalogo.Api.Data;

public sealed class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<CatalogCategory> CatalogCategories => Set<CatalogCategory>();

    public DbSet<CatalogBrand> CatalogBrands => Set<CatalogBrand>();

    public DbSet<CatalogProductType> CatalogProductTypes => Set<CatalogProductType>();

    public DbSet<CatalogProduct> CatalogProducts => Set<CatalogProduct>();

    public DbSet<CatalogProductImage> CatalogProductImages => Set<CatalogProductImage>();

    public DbSet<CatalogProductDocument> CatalogProductDocuments => Set<CatalogProductDocument>();

    public DbSet<CatalogProductSection> CatalogProductSections => Set<CatalogProductSection>();

    public DbSet<ProjectCategory> ProjectCategories => Set<ProjectCategory>();

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectResult> ProjectResults => Set<ProjectResult>();

    public DbSet<ProjectSpec> ProjectSpecs => Set<ProjectSpec>();

    public DbSet<ContactRequest> ContactRequests => Set<ContactRequest>();

    public DbSet<Testimonial> Testimonials => Set<Testimonial>();

    public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<CatalogCategory>(entity =>
        {
            entity.ToTable("catalog_categories");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Slug).IsUnique();

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Slug).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Icon).HasMaxLength(255);
            entity.Property(item => item.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<CatalogBrand>(entity =>
        {
            entity.ToTable("catalog_brands");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Slug).IsUnique();

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Slug).HasMaxLength(255).IsRequired();
            entity.Property(item => item.LogoUrl).HasMaxLength(500);
        });

        modelBuilder.Entity<CatalogProductType>(entity =>
        {
            entity.ToTable("catalog_product_types");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Slug).IsUnique();

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Slug).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Description).HasMaxLength(500);

            entity
                .HasOne(item => item.Category)
                .WithMany(item => item.ProductTypes)
                .HasForeignKey(item => item.CatalogCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<CatalogProduct>(entity =>
        {
            entity.ToTable("catalog_products");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Slug).IsUnique();
            entity.HasIndex(item => item.Sku);

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.ShortName).HasMaxLength(255);
            entity.Property(item => item.Slug).HasMaxLength(255).IsRequired();
            entity.Property(item => item.ExternalId).HasMaxLength(255);
            entity.Property(item => item.Sku).HasMaxLength(255);
            entity.Property(item => item.SatKey).HasMaxLength(255);
            entity.Property(item => item.Model).HasMaxLength(255);
            entity.Property(item => item.Badge).HasMaxLength(255);
            entity.Property(item => item.Status).HasMaxLength(255);
            entity.Property(item => item.MainImageUrl).HasMaxLength(500);
            entity.Property(item => item.Currency).HasMaxLength(8);
            entity.Property(item => item.StockStatus).HasMaxLength(255);
            entity.Property(item => item.SourceUrl).HasMaxLength(500);
            entity.Property(item => item.Price).HasPrecision(12, 2);

            entity
                .HasOne(item => item.Category)
                .WithMany(item => item.Products)
                .HasForeignKey(item => item.CatalogCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity
                .HasOne(item => item.Brand)
                .WithMany(item => item.Products)
                .HasForeignKey(item => item.CatalogBrandId)
                .OnDelete(DeleteBehavior.SetNull);

            entity
                .HasOne(item => item.ProductType)
                .WithMany(item => item.Products)
                .HasForeignKey(item => item.CatalogProductTypeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<CatalogProductImage>(entity =>
        {
            entity.ToTable("catalog_product_images");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.Url).HasMaxLength(500).IsRequired();
            entity.Property(item => item.Alt).HasMaxLength(255);
            entity.Property(item => item.Role).HasMaxLength(255);

            entity
                .HasOne(item => item.Product)
                .WithMany(item => item.Images)
                .HasForeignKey(item => item.CatalogProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogProductDocument>(entity =>
        {
            entity.ToTable("catalog_product_documents");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.Type).HasMaxLength(255);
            entity.Property(item => item.Title).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Url).HasMaxLength(500).IsRequired();

            entity
                .HasOne(item => item.Product)
                .WithMany(item => item.Documents)
                .HasForeignKey(item => item.CatalogProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<CatalogProductSection>(entity =>
        {
            entity.ToTable("catalog_product_sections");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.Key).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Title).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Type).HasMaxLength(255);

            entity
                .HasOne(item => item.Product)
                .WithMany(item => item.Sections)
                .HasForeignKey(item => item.CatalogProductId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProjectCategory>(entity =>
        {
            entity.ToTable("project_categories");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Slug).IsUnique();

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.DesktopLabel).HasMaxLength(255);
            entity.Property(item => item.Slug).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Icon).HasMaxLength(255);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("projects");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Slug).IsUnique();

            entity.Property(item => item.Title).HasMaxLength(255).IsRequired();
            entity.Property(item => item.DesktopTitle).HasMaxLength(255);
            entity.Property(item => item.Slug).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Badge).HasMaxLength(255);
            entity.Property(item => item.ImageUrl).HasMaxLength(500);
            entity.Property(item => item.ClientName).HasMaxLength(255);
            entity.Property(item => item.Location).HasMaxLength(255);
            entity.Property(item => item.ServiceType).HasMaxLength(255);

            entity
                .HasOne(item => item.Category)
                .WithMany(item => item.Projects)
                .HasForeignKey(item => item.ProjectCategoryId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProjectResult>(entity =>
        {
            entity.ToTable("project_results");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.Value).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Label).HasMaxLength(255).IsRequired();

            entity
                .HasOne(item => item.Project)
                .WithMany(item => item.Results)
                .HasForeignKey(item => item.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProjectSpec>(entity =>
        {
            entity.ToTable("project_specs");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.Icon).HasMaxLength(255);
            entity.Property(item => item.Label).HasMaxLength(255).IsRequired();

            entity
                .HasOne(item => item.Project)
                .WithMany(item => item.Specs)
                .HasForeignKey(item => item.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ContactRequest>(entity =>
        {
            entity.ToTable("contact_requests");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(255);
            entity.Property(item => item.Phone).HasMaxLength(255);
            entity.Property(item => item.Type).HasMaxLength(255);
            entity.Property(item => item.TypeLabel).HasMaxLength(255);
            entity.Property(item => item.Message).IsRequired();
            entity.Property(item => item.Status).HasMaxLength(255);
            entity.Property(item => item.Source).HasMaxLength(255);
            entity.Property(item => item.IpAddress).HasMaxLength(255);
        });

        modelBuilder.Entity<Testimonial>(entity =>
        {
            entity.ToTable("testimonials");
            entity.HasKey(item => item.Id);

            entity.Property(item => item.CustomerName).HasMaxLength(255).IsRequired();
            entity.Property(item => item.CustomerRole).HasMaxLength(255);
            entity.Property(item => item.Company).HasMaxLength(255);
            entity.Property(item => item.Location).HasMaxLength(255);
            entity.Property(item => item.Email).HasMaxLength(255);
            entity.Property(item => item.AvatarUrl).HasMaxLength(500);
            entity.Property(item => item.Comment).IsRequired();
            entity.Property(item => item.SourcePage).HasMaxLength(255);
            entity.Property(item => item.Status).HasMaxLength(255);
        });

        modelBuilder.Entity<SiteSetting>(entity =>
        {
            entity.ToTable("site_settings");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => new { item.Group, item.Key }).IsUnique();

            entity.Property(item => item.Group).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Key).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Type).HasMaxLength(255);
            entity.Property(item => item.Label).HasMaxLength(255);
            entity.Property(item => item.Description).HasMaxLength(500);
        });

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(item => item.Id);
            entity.HasIndex(item => item.Email).IsUnique();

            entity.Property(item => item.Name).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Email).HasMaxLength(255).IsRequired();
            entity.Property(item => item.Password).HasMaxLength(255).IsRequired();
            entity.Property(item => item.RememberToken).HasMaxLength(100);
        });
    }
}
