using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;

namespace WEB_353503_BAHMAT.UI.Services.CategoryService
{
    public interface ICategoryService
    {
        public Task<ResponseData<List<Category>>> GetCategoryListAsync();
    }
}
