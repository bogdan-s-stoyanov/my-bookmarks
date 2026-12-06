using Microsoft.EntityFrameworkCore;
using MyBookmarks.Data.Helpers;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using System;
using System.Collections.Generic;
using System.Text;

namespace MyBookmarks.Data.Repositories
{
    /// <summary>
    /// Reads and persists category data using Entity Framework Core.
    /// </summary>
    public class CategoryRepository : ICategoryRepository
    {
        private readonly MyBookmarksDbContext dbContext;

        public CategoryRepository(MyBookmarksDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <inheritdoc />
        public async Task<List<Category>> GetCategoriesByUserIdAsync(string userId, int take, int skip)
        {
            return await dbContext.Categories
                .AsNoTracking()
                .Where(c => c.UserId == userId)
                .OrderBy(c => c.Name)
                .ThenBy(c => c.Id)
                .Skip(skip)
                .Take(take)
                .ToListAsync();
        }

        /// <inheritdoc />
        public async Task<bool> ExistsByNameAsync(string userId, string name)
        {
            return await dbContext.Categories
                .AnyAsync(c => c.UserId == userId && c.Name == name);
        }

        /// <inheritdoc />
        public async Task<bool> AddAsync(Category category)
        {
            dbContext.Categories.Add(category);

            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (SqlServerExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                // Confirm a duplicate category name instead of treating every unique-key failure as one.
                if (!await ExistsByNameAsync(category.UserId, category.Name))
                {
                    throw;
                }

                dbContext.Entry(category).State = EntityState.Detached;
                return false;
            }
        }

        /// <inheritdoc />
        public async Task<Category?> GetById(string userId, int id)
        {
            return await dbContext.Categories
                .FirstOrDefaultAsync(c => c.UserId == userId && id == c.Id);
        }

        /// <inheritdoc />
        public async Task<bool> ExistsByNameExceptId(string userId, string name, int excludeId)
        {
            return await dbContext.Categories
                .AnyAsync(c => c.UserId == userId && c.Name == name && c.Id != excludeId);
        }

        /// <inheritdoc />
        public async Task<bool> UpdateAsync(Category category)
        {
            dbContext.Categories.Update(category);

            try
            {
                await dbContext.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateException ex) when (SqlServerExceptionHelper.IsUniqueConstraintViolation(ex))
            {
                if (!await ExistsByNameExceptId(category.UserId, category.Name, category.Id))
                {
                    throw;
                }

                dbContext.Entry(category).State = EntityState.Detached;
                return false;
            }
        }

        /// <inheritdoc />
        public async Task DeleteAsync(Category category)
        {
            dbContext.Categories.Remove(category);
            await dbContext.SaveChangesAsync();    
        }

        /// <inheritdoc />
        public async Task<int> CountCategoriesForUserAsync(string userId)
        {
            return await dbContext.Categories
                .CountAsync(c => c.UserId == userId);
        }

    }
}
