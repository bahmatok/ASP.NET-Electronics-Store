using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;

namespace WEB_353503_BAHMAT.UI.Services.ElectronicsService
{
    public interface IElectronicsService
    {
        public Task<ResponseData<ListModel<Electronics>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = int.MaxValue);
        public Task<ResponseData<Electronics>> GetProductByIdAsync(int id);
        public Task UpdateProductAsync(int id, Electronics product, IFormFile? formFile);
        public Task DeleteProductAsync(int id);
        public Task<ResponseData<Electronics>> CreateProductAsync(Electronics product, IFormFile? formFile);
    }
}


