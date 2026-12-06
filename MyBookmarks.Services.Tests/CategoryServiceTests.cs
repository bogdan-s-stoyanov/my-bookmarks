using Moq;
using MyBookmarks.Common.Constants;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Category;
using MyBookmarks.Services.DTOs.Pagination;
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

        [Test]
        public async Task GetUserCategoriesAsync_WhenPageIsValid_ReturnsRequestedPageAndCategoryData()
        {
            // Arrange
            const string userId = "user-1";
            const int pageNumber = 2;
            int pageSize = PageConstants.CategoriesPageSize;
            int totalCount = pageSize + 2;
            List<Category> categories = new()
            {
                new Category { Id = 21, UserId = userId, Name = "Development" },
                new Category { Id = 22, UserId = userId, Name = "Learning" }
            };

            categoryRepository
                .Setup(repository => repository.CountCategoriesForUserAsync(userId))
                .ReturnsAsync(totalCount);

            categoryRepository
                .Setup(repository => repository.GetCategoriesByUserIdAsync(userId, pageSize, pageSize))
                .ReturnsAsync(categories);

            // Act
            PagedResultDto<CategoryListItemDto> result =
                await categoryService.GetUserCategoriesAsync(userId, pageNumber);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(pageNumber));
                Assert.That(result.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.TotalCount, Is.EqualTo(totalCount));
                Assert.That(result.Items.Select(category => (category.Id, category.Name)),
                    Is.EqualTo(new[] { (21, "Development"), (22, "Learning") }));
            });
        }

        [TestCase(0, 1)]
        [TestCase(-1, 1)]
        [TestCase(int.MaxValue, 3)]
        public async Task GetUserCategoriesAsync_WhenPageIsOutOfRange_UsesNearestValidPage(
            int requestedPage, int expectedPage)
        {
            // Arrange
            const string userId = "user-1";
            int pageSize = PageConstants.CategoriesPageSize;
            int totalCount = pageSize * 2 + 1;
            int expectedSkip = (expectedPage - 1) * pageSize;

            categoryRepository
                .Setup(repository => repository.CountCategoriesForUserAsync(userId))
                .ReturnsAsync(totalCount);

            categoryRepository
                .Setup(repository => repository.GetCategoriesByUserIdAsync(userId, pageSize, expectedSkip))
                .ReturnsAsync(new List<Category>());

            // Act
            PagedResultDto<CategoryListItemDto> result =
                await categoryService.GetUserCategoriesAsync(userId, requestedPage);

            // Assert
            Assert.That(result.PageNumber, Is.EqualTo(expectedPage));
            categoryRepository.Verify(repository => repository.GetCategoriesByUserIdAsync(
                userId, pageSize, expectedSkip), Times.Once);
        }

        [Test]
        public async Task GetUserCategoriesAsync_WhenUserHasNoCategories_ReturnsEmptyFirstPage()
        {
            // Arrange
            const string userId = "user-1";
            int pageSize = PageConstants.CategoriesPageSize;

            categoryRepository
                .Setup(repository => repository.CountCategoriesForUserAsync(userId))
                .ReturnsAsync(0);

            categoryRepository
                .Setup(repository => repository.GetCategoriesByUserIdAsync(userId, pageSize, 0))
                .ReturnsAsync(new List<Category>());

            // Act
            PagedResultDto<CategoryListItemDto> result =
                await categoryService.GetUserCategoriesAsync(userId, pageNumber: 5);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(1));
                Assert.That(result.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.TotalCount, Is.Zero);
                Assert.That(result.Items, Is.Empty);
            });
        }
        [Test]
        public async Task GetForEditAsync_WhenCategoryIsFound_ReturnsCategoryData()
        {
            // Arrange
            const string userId = "user-1";
            Category category = new() { Id = 10, UserId = userId, Name = "Development" };

            categoryRepository
                .Setup(repository => repository.GetById(userId, category.Id))
                .ReturnsAsync(category);

            // Act
            CategoryEditDto? result = await categoryService.GetForEditAsync(userId, category.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.Id, Is.EqualTo(category.Id));
                Assert.That(result.Name, Is.EqualTo(category.Name));
            });
        }

        [Test]
        public async Task GetForEditAsync_WhenCategoryIsNotFound_ReturnsNull()
        {
            // Arrange
            const string userId = "user-1";
            const int categoryId = 10;

            categoryRepository
                .Setup(repository => repository.GetById(userId, categoryId))
                .ReturnsAsync((Category?)null);

            // Act
            CategoryEditDto? result = await categoryService.GetForEditAsync(userId, categoryId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetForDeleteAsync_WhenCategoryIsFound_ReturnsCategoryData()
        {
            // Arrange
            const string userId = "user-1";
            Category category = new() { Id = 10, UserId = userId, Name = "Development" };

            categoryRepository
                .Setup(repository => repository.GetById(userId, category.Id))
                .ReturnsAsync(category);

            // Act
            CategoryDeleteDto? result = await categoryService.GetForDeleteAsync(userId, category.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.Id, Is.EqualTo(category.Id));
                Assert.That(result.Name, Is.EqualTo(category.Name));
            });
        }

        [Test]
        public async Task GetForDeleteAsync_WhenCategoryIsNotFound_ReturnsNull()
        {
            // Arrange
            const string userId = "user-1";
            const int categoryId = 10;

            categoryRepository
                .Setup(repository => repository.GetById(userId, categoryId))
                .ReturnsAsync((Category?)null);

            // Act
            CategoryDeleteDto? result = await categoryService.GetForDeleteAsync(userId, categoryId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetOptionsAsync_WhenUserHasCategories_ReturnsAllCategoryOptions()
        {
            // Arrange
            const string userId = "user-1";
            int categoryCount = PageConstants.CategoriesPageSize + 1;
            List<Category> categories = Enumerable.Range(1, categoryCount)
                .Select(id => new Category
                {
                    Id = id,
                    UserId = userId,
                    Name = $"Category {id}"
                })
                .ToList();

            categoryRepository
                .Setup(repository => repository.CountCategoriesForUserAsync(userId))
                .ReturnsAsync(categoryCount);

            categoryRepository
                .Setup(repository => repository.GetCategoriesByUserIdAsync(userId, categoryCount, 0))
                .ReturnsAsync(categories);

            // Act
            List<CategoryListItemDto> result = await categoryService.GetOptionsAsync(userId);

            // Assert
            Assert.That(result.Select(category => (category.Id, category.Name)),
                Is.EqualTo(categories.Select(category => (category.Id, category.Name))));
            categoryRepository.Verify(repository => repository.GetCategoriesByUserIdAsync(
                userId, categoryCount, 0), Times.Once);
        }

        [Test]
        public async Task GetOptionsAsync_WhenUserHasNoCategories_ReturnsEmptyListWithoutFetchingCategories()
        {
            // Arrange
            const string userId = "user-1";

            categoryRepository
                .Setup(repository => repository.CountCategoriesForUserAsync(userId))
                .ReturnsAsync(0);

            // Act
            List<CategoryListItemDto> result = await categoryService.GetOptionsAsync(userId);

            // Assert
            Assert.That(result, Is.Empty);
            categoryRepository.Verify(repository => repository.GetCategoriesByUserIdAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }
    }
}
