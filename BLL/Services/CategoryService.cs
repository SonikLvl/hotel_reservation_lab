using AutoMapper;
using BLL.DTO;
using BLL.Interfaces;
using DAL.Entities;
using DAL.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BLL.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public CategoryService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null)
                throw new KeyNotFoundException($"Категорію з ID {id} не знайдено.");

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task CreateCategoryAsync(CategoryDto categoryDto)
        {
            // Можна додати перевірку на унікальність назви
            var existing = await _unitOfWork.Categories.GetByNameAsync(categoryDto.Name);
            if (existing != null)
                throw new ArgumentException($"Категорія з назвою '{categoryDto.Name}' вже існує.");

            var category = _mapper.Map<Category>(categoryDto);

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task UpdatePriceAsync(int categoryId, decimal newPrice)
        {
            if (newPrice < 0)
                throw new ArgumentException("Ціна не може бути від'ємною.");

            var category = await _unitOfWork.Categories.GetByIdAsync(categoryId);
            if (category == null)
                throw new KeyNotFoundException($"Категорію з ID {categoryId} не знайдено.");

            // Оновлюємо ціну
            category.PricePerNight = newPrice;

            _unitOfWork.Categories.Update(category);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}