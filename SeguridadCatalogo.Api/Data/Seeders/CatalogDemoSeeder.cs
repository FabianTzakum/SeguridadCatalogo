using Microsoft.EntityFrameworkCore;
using SeguridadCatalogo.Api.Entities.Catalog;

namespace SeguridadCatalogo.Api.Data.Seeders;

public static class CatalogDemoSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var dbContext = services.GetRequiredService<AppDbContext>();

        await dbContext.Database.MigrateAsync();

        if (await dbContext.CatalogProducts.AnyAsync())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var videovigilancia = new CatalogCategory
        {
            Name = "Videovigilancia",
            Slug = "videovigilancia",
            Icon = "camera",
            Description = "Cámaras, grabadores y monitoreo remoto.",
            SortOrder = 1,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var alarmas = new CatalogCategory
        {
            Name = "Alarmas",
            Slug = "alarmas",
            Icon = "siren",
            Description = "Sistemas de alerta, sensores y protección perimetral.",
            SortOrder = 2,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var redes = new CatalogCategory
        {
            Name = "Redes",
            Slug = "redes",
            Icon = "wifi",
            Description = "Conectividad para instalaciones de seguridad.",
            SortOrder = 3,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var hikvision = new CatalogBrand
        {
            Name = "Hikvision",
            Slug = "hikvision",
            SortOrder = 1,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var ajax = new CatalogBrand
        {
            Name = "Ajax",
            Slug = "ajax",
            SortOrder = 2,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var tplink = new CatalogBrand
        {
            Name = "TP-Link",
            Slug = "tp-link",
            SortOrder = 3,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var camaraType = new CatalogProductType
        {
            Category = videovigilancia,
            Name = "Cámaras",
            Slug = "camaras",
            Description = "Cámaras de seguridad para interior y exterior.",
            SortOrder = 1,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var alarmaType = new CatalogProductType
        {
            Category = alarmas,
            Name = "Kits de alarma",
            Slug = "kits-alarma",
            Description = "Sistemas de alarma para hogares y negocios.",
            SortOrder = 2,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var redType = new CatalogProductType
        {
            Category = redes,
            Name = "Routers",
            Slug = "routers",
            Description = "Equipos de conectividad para redes profesionales.",
            SortOrder = 3,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        var camera = new CatalogProduct
        {
            Category = videovigilancia,
            Brand = hikvision,
            ProductType = camaraType,
            Name = "Cámara IP 4MP exterior",
            ShortName = "Cámara IP 4MP",
            Slug = "camara-ip-4mp-exterior",
            Sku = "CAM-IP-4MP-EXT",
            Model = "SC-IP4MP-EXT",
            Badge = "Destacado",
            Status = "published",
            ShortDescription = "Cámara IP para vigilancia exterior con alta definición y monitoreo remoto.",
            Description = "Cámara IP para vigilancia exterior con visión clara, diseño resistente y administración remota. Ideal para accesos, patios, estacionamientos y puntos críticos.",
            MainImageUrl = "https://images.unsplash.com/photo-1557597774-9d273605dfa9?auto=format&fit=crop&w=900&q=80",
            WarrantyMonths = 12,
            Price = null,
            Currency = "MXN",
            StockQuantity = 8,
            StockStatus = "in_stock",
            FeaturesJson = """
            ["Alta definición", "Uso exterior", "Monitoreo móvil", "Instalación profesional"]
            """,
            ApplicationsJson = """
            ["Hogar", "Negocio", "Oficina", "Estacionamiento"]
            """,
            IncludesJson = """
            ["Cámara", "Base de instalación", "Guía rápida"]
            """,
            QuickSpecsJson = """
            [
              { "label": "Resolución", "value": "4MP", "group": "Imagen" },
              { "label": "Uso", "value": "Exterior", "group": "Instalación" },
              { "label": "Conectividad", "value": "IP", "group": "Red" }
            ]
            """,
            TechnicalSpecsJson = """
            [
              { "label": "Tipo", "value": "Cámara IP", "group": "General" },
              { "label": "Aplicación", "value": "Exterior", "group": "Instalación" },
              { "label": "Monitoreo", "value": "Remoto", "group": "Operación" }
            ]
            """,
            IsFeatured = true,
            IsActive = true,
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now
        };

        camera.Images.Add(new CatalogProductImage
        {
            Url = camera.MainImageUrl,
            Alt = camera.Name,
            Role = "main",
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now
        });

        var alarm = new CatalogProduct
        {
            Category = alarmas,
            Brand = ajax,
            ProductType = alarmaType,
            Name = "Kit de alarma inteligente",
            ShortName = "Kit de alarma",
            Slug = "kit-alarma-inteligente",
            Sku = "ALM-KIT-SMART",
            Model = "SC-ALARM-01",
            Badge = "Nuevo",
            Status = "published",
            ShortDescription = "Sistema de alarma para hogares y negocios con sensores y alertas móviles.",
            Description = "Kit de alarma inteligente para proteger accesos, interiores y zonas sensibles mediante sensores, sirena y control remoto.",
            MainImageUrl = "https://images.unsplash.com/photo-1558002038-1055907df827?auto=format&fit=crop&w=900&q=80",
            WarrantyMonths = 12,
            Price = null,
            Currency = "MXN",
            StockQuantity = 4,
            StockStatus = "in_stock",
            FeaturesJson = """
            ["Alertas móviles", "Sensores inalámbricos", "Sirena", "Control remoto"]
            """,
            ApplicationsJson = """
            ["Casa", "Negocio", "Oficina"]
            """,
            IncludesJson = """
            ["Panel principal", "Sensor de apertura", "Sensor de movimiento", "Sirena"]
            """,
            QuickSpecsJson = """
            [
              { "label": "Tipo", "value": "Kit de alarma", "group": "General" },
              { "label": "Control", "value": "App móvil", "group": "Operación" }
            ]
            """,
            IsFeatured = true,
            IsActive = true,
            SortOrder = 2,
            CreatedAt = now,
            UpdatedAt = now
        };

        alarm.Images.Add(new CatalogProductImage
        {
            Url = alarm.MainImageUrl,
            Alt = alarm.Name,
            Role = "main",
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now
        });

        var router = new CatalogProduct
        {
            Category = redes,
            Brand = tplink,
            ProductType = redType,
            Name = "Router empresarial WiFi",
            ShortName = "Router empresarial",
            Slug = "router-empresarial-wifi",
            Sku = "NET-ROUTER-WIFI",
            Model = "SC-NET-R1",
            Status = "published",
            ShortDescription = "Router para conectar equipos, cámaras y dispositivos de red en instalaciones profesionales.",
            Description = "Equipo de conectividad para redes estables en hogares, oficinas y negocios con cámaras IP y dispositivos conectados.",
            MainImageUrl = "https://images.unsplash.com/photo-1558494949-ef010cbdcc31?auto=format&fit=crop&w=900&q=80",
            WarrantyMonths = 12,
            Price = null,
            Currency = "MXN",
            StockQuantity = 10,
            StockStatus = "in_stock",
            FeaturesJson = """
            ["Red estable", "Conectividad WiFi", "Compatible con cámaras IP", "Instalación profesional"]
            """,
            ApplicationsJson = """
            ["Oficina", "Negocio", "Hogar"]
            """,
            QuickSpecsJson = """
            [
              { "label": "Tipo", "value": "Router", "group": "General" },
              { "label": "Uso", "value": "Empresarial", "group": "Red" }
            ]
            """,
            IsFeatured = false,
            IsActive = true,
            SortOrder = 3,
            CreatedAt = now,
            UpdatedAt = now
        };

        router.Images.Add(new CatalogProductImage
        {
            Url = router.MainImageUrl,
            Alt = router.Name,
            Role = "main",
            SortOrder = 1,
            CreatedAt = now,
            UpdatedAt = now
        });

        dbContext.CatalogCategories.AddRange(videovigilancia, alarmas, redes);
        dbContext.CatalogBrands.AddRange(hikvision, ajax, tplink);
        dbContext.CatalogProductTypes.AddRange(camaraType, alarmaType, redType);
        dbContext.CatalogProducts.AddRange(camera, alarm, router);

        await dbContext.SaveChangesAsync();
    }
}
