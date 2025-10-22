using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;

namespace WEB_353503_BAHMAT.API.Services.ElectronicsService
{
    public interface IElectronicsService
    {
        Task<ResponseData<ListModel<Electronics>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1, int pageSize = 3);
        Task<ResponseData<Electronics>> GetProductByIdAsync(int id);
        Task UpdateProductAsync(int id, Electronics product);
        Task DeleteProductAsync(int id);
        Task<ResponseData<Electronics>> CreateProductAsync(Electronics product);
        Task<ResponseData<string>> SaveImageAsync(int id, IFormFile formFile);
    }
}
