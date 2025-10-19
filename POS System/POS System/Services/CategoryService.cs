using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using POS_System.Data.Entities;
using POS_System.Data.Repositories;

namespace POS_System.Services;

public class CategoryService : ICategoryService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(IUnitOfWork unitOfWork, ILogger<CategoryService> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        try
        {
            var categories = await _unitOfWork.Categories.GetAllAsync();
            return categories.Where(c => c.IsActive);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get all categories");
            throw;
        }
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        try
        {
            return await _unitOfWork.Categories.GetByIdAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get category by ID {CategoryId}", id);
            throw;
        }
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        try
        {
            category.CreatedAt = DateTime.UtcNow;
            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Category created: {CategoryName} (ID: {CategoryId})", category.Name, category.Id);
            return category;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create category {CategoryName}", category.Name);
            throw;
        }
    }

    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        try
        {
            category.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Categories.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Category updated: {CategoryName} (ID: {CategoryId})", category.Name, category.Id);
            return category;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update category {CategoryId}", category.Id);
            throw;
        }
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        try
        {
            var category = await _unitOfWork.Categories.GetByIdAsync(id);
            if (category == null) return false;

            category.IsActive = false;
            category.UpdatedAt = DateTime.UtcNow;
            await _unitOfWork.Categories.UpdateAsync(category);
            await _unitOfWork.SaveChangesAsync();
            
            _logger.LogInformation("Category soft deleted: {CategoryName} (ID: {CategoryId})", category.Name, id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete category {CategoryId}", id);
            throw;
        }
    }
}