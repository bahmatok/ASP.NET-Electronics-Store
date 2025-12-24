using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;
using WEB_353503_BAHMAT.UI.Controllers;
using WEB_353503_BAHMAT.UI.Extensions;
using WEB_353503_BAHMAT.UI.Services.CategoryService;
using WEB_353503_BAHMAT.UI.Services.ElectronicsService;
using Xunit;

namespace WEB_353503_BAHMAT.Tests
{
    public class ProductControllerTests
    {
        [Fact]
        public async Task Index_ReturnsNotFound_WhenCategoryServiceFails()
        {
            // Arrange
            var categoryService = Substitute.For<ICategoryService>();
            var electronicsService = Substitute.For<IElectronicsService>();
            var configuration = Substitute.For<IConfiguration>();

            categoryService.GetCategoryListAsync()
                .Returns(ResponseData<List<Category>>.Error("Categories could not be loaded"));

            var controller = new ProductController(electronicsService, categoryService, configuration);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index(null, 1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Categories could not be loaded.", notFoundResult.Value);
        }

        [Fact]
        public async Task Index_ReturnsNotFound_WhenElectronicsServiceFails()
        {
            // Arrange
            var categoryService = Substitute.For<ICategoryService>();
            var electronicsService = Substitute.For<IElectronicsService>();
            var configuration = Substitute.For<IConfiguration>();

            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" }
            };

            categoryService.GetCategoryListAsync()
                .Returns(ResponseData<List<Category>>.Success(categories));

            electronicsService.GetProductListAsync(null, 1, 3)
                .Returns(ResponseData<ListModel<Electronics>>.Error("Products could not be loaded"));

            var controller = new ProductController(electronicsService, categoryService, configuration);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index(null, 1);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.Equal("Products could not be loaded", notFoundResult.Value);
        }

        [Fact]
        public async Task Index_SetsViewDataCategories_WhenSuccessful()
        {
            // Arrange
            var categoryService = Substitute.For<ICategoryService>();
            var electronicsService = Substitute.For<IElectronicsService>();
            var configuration = Substitute.For<IConfiguration>();

            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" },
                new Category { Id = 2, Name = "Ноутбуки", NormalizedName = "noutbuki" }
            };

            var products = new ListModel<Electronics>
            {
                Items = new List<Electronics>(),
                CurrentPage = 1,
                TotalPages = 1
            };

            categoryService.GetCategoryListAsync()
                .Returns(ResponseData<List<Category>>.Success(categories));

            electronicsService.GetProductListAsync(null, 1, 3)
                .Returns(ResponseData<ListModel<Electronics>>.Success(products));

            var controller = new ProductController(electronicsService, categoryService, configuration);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index(null, 1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.NotNull(controller.ViewBag.Categories);
            Assert.Equal(categories, controller.ViewBag.Categories);
        }

        [Fact]
        public async Task Index_SetsViewDataCurrentCategory_ToAll_WhenCategoryIsNull()
        {
            // Arrange
            var categoryService = Substitute.For<ICategoryService>();
            var electronicsService = Substitute.For<IElectronicsService>();
            var configuration = Substitute.For<IConfiguration>();

            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" }
            };

            var products = new ListModel<Electronics>
            {
                Items = new List<Electronics>(),
                CurrentPage = 1,
                TotalPages = 1
            };

            categoryService.GetCategoryListAsync()
                .Returns(ResponseData<List<Category>>.Success(categories));

            electronicsService.GetProductListAsync(null, 1, 3)
                .Returns(ResponseData<ListModel<Electronics>>.Success(products));

            var controller = new ProductController(electronicsService, categoryService, configuration);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index(null, 1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Вся Электроника", controller.ViewBag.CurrentCategory);
        }

        [Fact]
        public async Task Index_SetsViewDataCurrentCategory_ToCategoryName_WhenCategoryIsProvided()
        {
            // Arrange
            var categoryService = Substitute.For<ICategoryService>();
            var electronicsService = Substitute.For<IElectronicsService>();
            var configuration = Substitute.For<IConfiguration>();

            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" },
                new Category { Id = 2, Name = "Ноутбуки", NormalizedName = "noutbuki" }
            };

            var products = new ListModel<Electronics>
            {
                Items = new List<Electronics>(),
                CurrentPage = 1,
                TotalPages = 1
            };

            categoryService.GetCategoryListAsync()
                .Returns(ResponseData<List<Category>>.Success(categories));

            electronicsService.GetProductListAsync("telefony", 1, 3)
                .Returns(ResponseData<ListModel<Electronics>>.Success(products));

            var controller = new ProductController(electronicsService, categoryService, configuration);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index("telefony", 1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.Equal("Телефоны", controller.ViewBag.CurrentCategory);
        }

        [Fact]
        public async Task Index_PassesModelToView_WhenSuccessful()
        {
            // Arrange
            var categoryService = Substitute.For<ICategoryService>();
            var electronicsService = Substitute.For<IElectronicsService>();
            var configuration = Substitute.For<IConfiguration>();

            var categories = new List<Category>
            {
                new Category { Id = 1, Name = "Телефоны", NormalizedName = "telefony" }
            };

            var products = new ListModel<Electronics>
            {
                Items = new List<Electronics>
                {
                    new Electronics { Id = 1, Name = "iPhone", CategoryId = 1 }
                },
                CurrentPage = 1,
                TotalPages = 1
            };

            categoryService.GetCategoryListAsync()
                .Returns(ResponseData<List<Category>>.Success(categories));

            electronicsService.GetProductListAsync(null, 1, 3)
                .Returns(ResponseData<ListModel<Electronics>>.Success(products));

            var controller = new ProductController(electronicsService, categoryService, configuration);
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            // Act
            var result = await controller.Index(null, 1);

            // Assert
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.NotNull(viewResult.Model);
            var model = Assert.IsType<ListModel<Electronics>>(viewResult.Model);
            Assert.Equal(products.Items.Count, model.Items.Count);
            Assert.Equal(products.CurrentPage, model.CurrentPage);
            Assert.Equal(products.TotalPages, model.TotalPages);
        }
    }
}

