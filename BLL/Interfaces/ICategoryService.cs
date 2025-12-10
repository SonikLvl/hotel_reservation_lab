using System.Collections.Generic;
using System.Threading.Tasks;
using BLL.DTO;

namespace BLL.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetCategoryByIdAsync(int id);
        Task CreateCategoryAsync(CategoryDto categoryDto);

        // Оновлення тільки ціни (бізнес-операція)
        Task UpdatePriceAsync(int categoryId, decimal newPrice);
    }
}