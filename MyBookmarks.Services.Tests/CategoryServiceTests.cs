using Moq;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Category;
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
    }
}
