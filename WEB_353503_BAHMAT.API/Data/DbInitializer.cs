using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Threading.Tasks;
using System.Linq;
using WEB_353503_BAHMAT.Domain.Entities;

namespace WEB_353503_BAHMAT.API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            await context.Database.MigrateAsync();


            if (context.Categories.Any() || context.Electronics.Any())
            {
                return;
            }

            var baseUrl = app.Configuration.GetValue<string>("AppSettings:BaseUrl");

            var categories = new Category[]
            {
                new Category {Name="Ноутбуки", NormalizedName="laptops"},
                new Category {Name="Компьютеры", NormalizedName="computers"},
                new Category {Name="Планшеты", NormalizedName="tablets"},
                new Category {Name="Телефоны", NormalizedName="phones"},
                new Category {Name="Электронные книги", NormalizedName="ebooks"}
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();

            var electronics = new Electronics[]
            {
                new Electronics
                {
                    Name = "ASUS ROG Strix G15",
                    Description = "Игровой ноутбук с процессором Intel Core i7, видеокартой NVIDIA RTX 3060, 16GB RAM и SSD 512GB. Идеален для игр и работы с графикой.",
                    Price = 1299.99,
                    ImagePath = $"{baseUrl}/Images/asus.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("laptops"))
                },
                new Electronics
                {
                    Name = "Apple MacBook Air M2",
                    Description = "Ультрабук с чипом Apple M2, 13.6-дюймовым дисплеем Retina, 8GB RAM и SSD 256GB. Отличная автономность и производительность.",
                    Price = 2299.99,
                    ImagePath = $"{baseUrl}/Images/macbook.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("laptops"))
                },
                new Electronics
                {
                    Name = "HP Pavilion Gaming Desktop",
                    Description = "Игровой компьютер с процессором AMD Ryzen 5, видеокартой NVIDIA GTX 1660, 16GB RAM и HDD 1TB + SSD 256GB.",
                    Price = 999.99,
                    ImagePath = $"{baseUrl}/Images/hp.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("computers"))
                },
                new Electronics
                {
                    Name = "Dell OptiPlex 3090",
                    Description = "Офисный компьютер с процессором Intel Core i5, интегрированной графикой, 8GB RAM и SSD 512GB. Надежный и энергоэффективный.",
                    Price = 1499.99,
                    ImagePath = $"{baseUrl}/Images/dell.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("computers"))
                },
                new Electronics
                {
                    Name = "Apple iPad Pro 12.9",
                    Description = "Флагманский планшет с дисплеем Liquid Retina XDR, чипом M1, поддержкой Apple Pencil и Magic Keyboard.",
                    Price = 1099.99,
                    ImagePath = $"{baseUrl}/Images/ipad.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("tablets"))
                },
                new Electronics
                {
                    Name = "Samsung Galaxy Tab S8",
                    Description = "Android-планшет с 11-дюймовым дисплеем, процессором Snapdragon 8 Gen 1, S Pen в комплекте.",
                    Price = 699.99,
                    ImagePath = $"{baseUrl}/Images/tab.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("tablets"))
                },
                new Electronics
                {
                    Name = "iPhone 14 Pro",
                    Description = "Смартфон Apple с дисплеем Super Retina XDR, процессором A16 Bionic, тройной камерой 48MP и функцией Dynamic Island.",
                    Price = 999.99,
                    ImagePath = $"{baseUrl}/Images/iphone.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("phones"))
                },
                new Electronics
                {
                    Name = "Samsung Galaxy S23 Ultra",
                    Description = "Android-смартфон с экраном 6.8, процессором Snapdragon 8 Gen 2, S Pen и камерой 200MP.",
                    Price = 1199.99,
                    ImagePath = $"{baseUrl}/Images/s23.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("phones"))
                },
                new Electronics
                {
                    Name = "Amazon Kindle Paperwhite",
                    Description = "Электронная книга с подсветкой, экраном E Ink 6.8, защитой от воды и автономностью до 10 недель.",
                    Price = 139.99,
                    ImagePath = $"{baseUrl}/Images/kindle.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("ebooks"))
                },
                new Electronics
                {
                    Name = "PocketBook 740",
                    Description = "7.8-дюймовая электронная книга с цветным экраном E Ink, сенсорным управлением и поддержкой множества форматов.",
                    Price = 299.99,
                    ImagePath = $"{baseUrl}/Images/pocketbook.jpg",
                    ImageMimeType = "image/jpeg",
                    Category = categories.First(c => c.NormalizedName.Equals("ebooks"))
                }
            };

            await context.Electronics.AddRangeAsync(electronics);
            await context.SaveChangesAsync();
        }
    }
}