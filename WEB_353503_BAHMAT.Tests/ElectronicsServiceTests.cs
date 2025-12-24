//dotnet test --logger "console;verbosity=detailed"
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using WEB_353503_BAHMAT.API.Data;
using WEB_353503_BAHMAT.API.Services.ElectronicsService;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;
using Xunit;

namespace WEB_353503_BAHMAT.Tests
{
    public class ElectronicsServiceTests
    {
        private AppDbContext CreateContext()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(connection)
                .Options;

            var context = new AppDbContext(options);
            context.Database.EnsureCreated();
            return context;
        }

        private void SeedData(AppDbContext context)
        {
            var category1 = new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" };
            var category2 = new Category { Id = 2, Name = "Ноутбуки", NormalizedName = "noutbuki" };

            context.Categories.AddRange(category1, category2);

            var electronics = new List<Electronics>
            {
                new Electronics { Id = 1, Name = "iPhone 15", Description = "Смартфон", CategoryId = 1, Category = category1, Price = 99999 },
                new Electronics { Id = 2, Name = "Samsung S23", Description = "Смартфон", CategoryId = 1, Category = category1, Price = 89999 },
                new Electronics { Id = 3, Name = "Xiaomi 13", Description = "Смартфон", CategoryId = 1, Category = category1, Price = 49999 },
                new Electronics { Id = 4, Name = "MacBook Pro", Description = "Ноутбук", CategoryId = 2, Category = category2, Price = 199999 },
                new Electronics { Id = 5, Name = "Dell XPS", Description = "Ноутбук", CategoryId = 2, Category = category2, Price = 149999 },
                new Electronics { Id = 6, Name = "HP EliteBook", Description = "Ноутбук", CategoryId = 2, Category = category2, Price = 129999 }
            };

            context.Electronics.AddRange(electronics);
            context.SaveChanges();
        }

        [Fact]
        public async Task ServiceReturnsFirstPageOfThreeItems()
        {
            // Arrange
            using var context = CreateContext();
            SeedData(context);
            var service = new ElectronicsService(context);

            // Act
            var result = await service.GetProductListAsync(null);

            // Assert
            Assert.IsType<ResponseData<ListModel<Electronics>>>(result);
            Assert.True(result.Successfull);
            Assert.NotNull(result.Data);
            Assert.Equal(1, result.Data.CurrentPage);
            Assert.Equal(3, result.Data.Items.Count);
            Assert.Equal(2, result.Data.TotalPages);
            Assert.Equal(1, result.Data.Items[0].Id);
        }

        [Fact]
        public async Task ServiceReturnsCorrectPage_WhenPageNumberIsSpecified()
        {
            // Arrange
            using var context = CreateContext();
            SeedData(context);
            var service = new ElectronicsService(context);

            // Act
            var result = await service.GetProductListAsync(null, pageNo: 2);

            // Assert
            Assert.True(result.Successfull);
            Assert.NotNull(result.Data);
            Assert.Equal(2, result.Data.CurrentPage);
            Assert.Equal(3, result.Data.Items.Count);
            Assert.Equal(2, result.Data.TotalPages);
        }

        [Fact]
        public async Task ServiceFiltersByCategory_WhenCategoryIsProvided()
        {
            // Arrange
            using var context = CreateContext();
            SeedData(context);
            var service = new ElectronicsService(context);

            // Act
            var result = await service.GetProductListAsync("telefony");

            // Assert
            Assert.True(result.Successfull);
            Assert.NotNull(result.Data);
            Assert.Equal(3, result.Data.Items.Count);
            Assert.All(result.Data.Items, item => 
            {
                Assert.NotNull(item.Category);
                Assert.Equal("telefony", item.Category.NormalizedName);
            });
        }

        [Fact]
        public async Task ServiceLimitsPageSize_WhenPageSizeExceedsMaximum()
        {
            // Arrange
            using var context = CreateContext();
            SeedData(context);
            var service = new ElectronicsService(context);

            // Act
            var result = await service.GetProductListAsync(null, pageNo: 1, pageSize: 100);

            // Assert
            Assert.True(result.Successfull);
            Assert.NotNull(result.Data);
            Assert.True(result.Data.Items.Count <= 20); // Максимальный размер страницы
        }

        [Fact]
        public async Task ServiceReturnsError_WhenPageNumberExceedsTotalPages()
        {
            // Arrange
            using var context = CreateContext();
            SeedData(context);
            var service = new ElectronicsService(context);

            // Act
            var result = await service.GetProductListAsync(null, pageNo: 10);

            // Assert
            Assert.False(result.Successfull);
            Assert.Equal("No such page", result.ErrorMessage);
        }

        [Fact]
        public async Task ServiceReturnsEmptyList_WhenNoItemsMatch()
        {
            // Arrange
            using var context = CreateContext();
            var category = new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" };
            context.Categories.Add(category);
            context.SaveChanges();

            var service = new ElectronicsService(context);

            // Act
            var result = await service.GetProductListAsync(null);

            // Assert
            Assert.True(result.Successfull);
            Assert.NotNull(result.Data);
            Assert.Empty(result.Data.Items);
            Assert.Equal(1, result.Data.CurrentPage);
            Assert.Equal(1, result.Data.TotalPages);
        }

        [Fact]
        public async Task ServiceReturnsCorrectTotalPages_ForDifferentPageSizes()
        {
            // Arrange
            using var context = CreateContext();
            SeedData(context);
            var service = new ElectronicsService(context);

            // Act
            var result1 = await service.GetProductListAsync(null, pageNo: 1, pageSize: 3);
            var result2 = await service.GetProductListAsync(null, pageNo: 1, pageSize: 2);

            // Assert
            Assert.True(result1.Successfull);
            Assert.True(result2.Successfull);
            Assert.NotNull(result1.Data);
            Assert.NotNull(result2.Data);
            Assert.Equal(2, result1.Data.TotalPages); // 6 items / 3 per page = 2 pages
            Assert.Equal(3, result2.Data.TotalPages); // 6 items / 2 per page = 3 pages
        }
    }
}

