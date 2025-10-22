using Microsoft.EntityFrameworkCore;
using WEB_353503_BAHMAT.API.Data;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;

namespace WEB_353503_BAHMAT.API.Services.ElectronicsService
{
    public class ElectronicsService : IElectronicsService
    {
        private readonly AppDbContext _context;
        private readonly int _maxPageSize = 20;

        public ElectronicsService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseData<ListModel<Electronics>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3)
        {
            if (pageSize > _maxPageSize)
                pageSize = _maxPageSize;

            var query = _context.Electronics.Include(m => m.Category).AsQueryable();
            var dataList = new ListModel<Electronics>();

            if (!string.IsNullOrEmpty(categoryNormalizedName))
            {
                query = query.Where(d => d.Category.NormalizedName.Equals(categoryNormalizedName));
            }

            var count = await query.CountAsync();
            if (count == 0)
            {
                return ResponseData<ListModel<Electronics>>.Success(dataList);
            }

            int totalPages = (int)Math.Ceiling(count / (double)pageSize);
            if (pageNo > totalPages)
                return ResponseData<ListModel<Electronics>>.Error("No such page");

            dataList.Items = await query
                .OrderBy(d => d.Id)
                .Skip((pageNo - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            dataList.CurrentPage = pageNo;
            dataList.TotalPages = totalPages;
            return ResponseData<ListModel<Electronics>>.Success(dataList);
        }

        public async Task<ResponseData<Electronics>> GetProductByIdAsync(int id)
        {
            var product = await _context.Electronics.FindAsync(id);
            if (product == null)
            {
                return ResponseData<Electronics>.Error("Product not found");
            }

            return ResponseData<Electronics>.Success(product);
        }

        public async Task UpdateProductAsync(int id, Electronics product)
        {
            if (id != product.Id)
            {
                throw new ArgumentException("Product ID mismatch");
            }

            _context.Entry(product).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(int id)
        {
            var product = await _context.Electronics.FindAsync(id);
            if (product == null)
            {
                throw new KeyNotFoundException("Product not found");
            }

            _context.Electronics.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<ResponseData<Electronics>> CreateProductAsync(Electronics product)
        {
            _context.Electronics.Add(product);
            await _context.SaveChangesAsync();
            return ResponseData<Electronics>.Success(product);
        }

        public async Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile)
        {
            if (formFile == null || formFile.Length == 0)
            {
                return ResponseData<string>.Error("No file uploaded.");
            }

            var imagePath = Path.Combine("wwwroot", "Images");
            if (!Directory.Exists(imagePath))
            {
                Directory.CreateDirectory(imagePath);
            }

            var fileName = $"{id}_{Path.GetFileName(formFile.FileName)}";
            var filePath = Path.Combine(imagePath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await formFile.CopyToAsync(stream);
            }

            var url = $"{Path.Combine("Images", fileName)}";
            return ResponseData<string>.Success(url);
        }
    }
}
