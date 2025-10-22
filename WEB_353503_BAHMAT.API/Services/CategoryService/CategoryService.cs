using WEB_353503_BAHMAT.API.Data;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace WEB_353503_BAHMAT.API.Services.CategoryService
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ResponseData<List<Category>>> GetCategoryListAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return ResponseData<List<Category>>.Success(categories);
        }
    }
}
