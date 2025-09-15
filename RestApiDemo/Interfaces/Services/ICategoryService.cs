using RestApiDemo.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RestApiDemo.Interfaces.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetCategoriesAsync();
        Task<Category?> GetCategoryByIdAsync(int id);
        Task CreateCategoryAsync(Category category);
        Task UpdateCategoryAsync(Category category);

        // This method now returns a boolean to indicate if the deletion was successful.
        Task<bool> DeleteCategoryAsync(int id);
    }
}
