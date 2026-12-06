using Moq;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Category;
using MyBookmarks.Services.Results;
using NUnit.Framework;

namespace MyBookmarks.Services.Tests
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private Mock<ICategoryRepository> categoryRepository = null!;
        private CategoryService categoryService = null!;

        [SetUp]
        public void SetUp()
        {
            categoryRepository = new Mock<ICategoryRepository>();
            categoryService = new CategoryService(categoryRepository.Object);
        }

        [Test]
        public async Task TryCreateAsync_WhenNameIsAvailable_SavesTrimmedNameForUser()
        {
            // Arrange
            const string userId = "user-1";
            CategoryCreateDto dto = new() { Name = "  Development  " };

            categoryRepository
                .Setup(repository => repository.ExistsByNameAsync(userId, "Development"))
                .ReturnsAsync(false);

            categoryRepository
                .Setup(repository => repository.AddAsync(It.IsAny<Category>()))
                .ReturnsAsync(true);

            // Act
            bool result = await categoryService.TryCreateAsync(userId, dto);

            // Assert
            Assert.That(result, Is.True);
            categoryRepository.Verify(repository => repository.AddAsync(
                It.Is<Category>(category =>
                    category.UserId == userId && category.Name == "Development")), Times.Once);
        }

        [Test]
        public async Task TryCreateAsync_WhenTrimmedNameAlreadyExists_ReturnsFalseWithoutSaving()
        {
            // Arrange
            const string userId = "user-1";
            CategoryCreateDto dto = new() { Name = "  Development  " };

            categoryRepository
                .Setup(repository => repository.ExistsByNameAsync(userId, "Development"))
                .ReturnsAsync(true);

            // Act
            bool result = await categoryService.TryCreateAsync(userId, dto);

            // Assert
            Assert.That(result, Is.False);
            categoryRepository.Verify(repository => repository.AddAsync(It.IsAny<Category>()), Times.Never);
        }

        [Test]
        public async Task TryCreateAsync_WhenRepositoryRejectsDuplicate_ReturnsFalse()
        {
            // Arrange
            const string userId = "user-1";
            CategoryCreateDto dto = new() { Name = "Development" };

            categoryRepository
                .Setup(repository => repository.ExistsByNameAsync(userId, dto.Name))
                .ReturnsAsync(false);

            categoryRepository
                .Setup(repository => repository.AddAsync(It.IsAny<Category>()))
                .ReturnsAsync(false);

            // Act
            bool result = await categoryService.TryCreateAsync(userId, dto);

            // Assert
            Assert.That(result, Is.False);
            categoryRepository.Verify(repository => repository.AddAsync(It.IsAny<Category>()), Times.Once);
        }

        [Test]
        public async Task CategoryEditAsync_WhenCategoryIsNotFound_ReturnsNotFoundWithoutSaving()
        {
            // Arrange
            const string userId = "user-1";
            CategoryEditDto dto = new() { Id = 10, Name = "Development" };

            categoryRepository
                .Setup(repository => repository.GetById(userId, dto.Id))
                .ReturnsAsync((Category?)null);

            // Act
            CategoryEditResult result = await categoryService.CategoryEditAsync(userId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(CategoryEditResult.NotFound));
            categoryRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Category>()), Times.Never);
        }

        [Test]
        public async Task CategoryEditAsync_WhenTrimmedNameAlreadyExists_ReturnsDuplicateNameWithoutChangingCategory()
        {
            // Arrange
            const string userId = "user-1";
            Category category = new() { Id = 10, UserId = userId, Name = "Learning" };
            CategoryEditDto dto = new() { Id = category.Id, Name = "  Development  " };

            categoryRepository
                .Setup(repository => repository.GetById(userId, dto.Id))
                .ReturnsAsync(category);

            categoryRepository
                .Setup(repository => repository.ExistsByNameExceptId(userId, "Development", dto.Id))
                .ReturnsAsync(true);

            // Act
            CategoryEditResult result = await categoryService.CategoryEditAsync(userId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(CategoryEditResult.DuplicateName));
            Assert.That(category.Name, Is.EqualTo("Learning"));
            categoryRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Category>()), Times.Never);
        }

        [TestCase(true, CategoryEditResult.Success)]
        [TestCase(false, CategoryEditResult.DuplicateName)]
        public async Task CategoryEditAsync_WhenNameIsAvailable_ReturnsExpectedResult(
            bool updated, CategoryEditResult expectedResult)
        {
            // Arrange
            const string userId = "user-1";
            Category category = new() { Id = 10, UserId = userId, Name = "Learning" };
            CategoryEditDto dto = new() { Id = category.Id, Name = "  Development  " };

            categoryRepository
                .Setup(repository => repository.GetById(userId, dto.Id))
                .ReturnsAsync(category);

            categoryRepository
                .Setup(repository => repository.ExistsByNameExceptId(userId, "Development", dto.Id))
                .ReturnsAsync(false);

            categoryRepository
                .Setup(repository => repository.UpdateAsync(It.IsAny<Category>()))
                .ReturnsAsync(updated);

            // Act
            CategoryEditResult result = await categoryService.CategoryEditAsync(userId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            categoryRepository.Verify(repository => repository.ExistsByNameExceptId(
                userId, "Development", dto.Id), Times.Once);
            categoryRepository.Verify(repository => repository.UpdateAsync(
                It.Is<Category>(savedCategory =>
                    savedCategory.Id == dto.Id &&
                    savedCategory.UserId == userId &&
                    savedCategory.Name == "Development")), Times.Once);
        }
        [Test]
        public async Task TryDeleteAsync_WhenCategoryIsFound_DeletesCategoryAndReturnsTrue()
        {
            // Arrange
            const string userId = "user-1";
            Category category = new() { Id = 10, UserId = userId, Name = "Development" };

            categoryRepository
                .Setup(repository => repository.GetById(userId, category.Id))
                .ReturnsAsync(category);

            categoryRepository
                .Setup(repository => repository.DeleteAsync(category))
                .Returns(Task.CompletedTask);

            // Act
            bool result = await categoryService.TryDeleteAsync(userId, category.Id);

            // Assert
            Assert.That(result, Is.True);
            categoryRepository.Verify(repository => repository.DeleteAsync(category), Times.Once);
        }

        [Test]
        public async Task TryDeleteAsync_WhenCategoryIsNotFound_ReturnsFalseWithoutDeleting()
        {
            // Arrange
            const string userId = "user-1";
            const int categoryId = 10;

            categoryRepository
                .Setup(repository => repository.GetById(userId, categoryId))
                .ReturnsAsync((Category?)null);

            // Act
            bool result = await categoryService.TryDeleteAsync(userId, categoryId);

            // Assert
            Assert.That(result, Is.False);
            categoryRepository.Verify(repository => repository.DeleteAsync(It.IsAny<Category>()), Times.Never);
        }
    }
}
