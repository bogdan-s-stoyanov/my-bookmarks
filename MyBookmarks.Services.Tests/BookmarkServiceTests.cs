using Moq;
using MyBookmarks.Common.Constants;
using MyBookmarks.Common.Constants.Validation;
using MyBookmarks.Common.Enums;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Bookmark;
using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.Results;
using NUnit.Framework;

namespace MyBookmarks.Services.Tests
{
    [TestFixture]
    public class BookmarkServiceTests
    {
        private const string UserId = "user-1";
        private const int BookmarkId = 10;
        private const int CategoryId = 20;

        private Mock<IBookmarkRepository> bookmarkRepository = null!;
        private Mock<ICategoryRepository> categoryRepository = null!;
        private BookmarkService bookmarkService = null!;

        [SetUp]
        public void SetUp()
        {
            bookmarkRepository = new Mock<IBookmarkRepository>();
            categoryRepository = new Mock<ICategoryRepository>();
            bookmarkService = new BookmarkService(bookmarkRepository.Object, categoryRepository.Object);
        }

        [TestCase("  HTTPS://EXAMPLE.COM  ", "https://example.com/", CategoryId, "  Documentation  ", "Documentation")]
        [TestCase("http://example.com", "http://example.com/", null, null, null)]
        public async Task CreateAsync_WhenInputIsValid_SavesNormalizedBookmarkForUser(
            string url, string expectedUrl, int? categoryId, string? description, string? expectedDescription)
        {
            // Arrange
            BookmarkCreateDto dto = new()
            {
                Title = "  Docs  ", Url = url, CategoryId = categoryId, Description = description
            };
            categoryRepository.Setup(repository => repository.GetById(UserId, CategoryId))
                .ReturnsAsync(new Category { Id = CategoryId, UserId = UserId, Name = "Development" });
            Bookmark? savedBookmark = null;
            bookmarkRepository.Setup(repository => repository.AddAsync(It.IsAny<Bookmark>()))
                .Callback<Bookmark>(bookmark => savedBookmark = bookmark)
                .ReturnsAsync(true);
            DateTime beforeCreation = DateTime.UtcNow;

            // Act
            BookmarkCreateResult result = await bookmarkService.CreateAsync(UserId, dto);
            DateTime afterCreation = DateTime.UtcNow;

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkCreateResult.Success));
            Assert.That(savedBookmark, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(savedBookmark!.UserId, Is.EqualTo(UserId));
                Assert.That(savedBookmark.Title, Is.EqualTo("Docs"));
                Assert.That(savedBookmark.Url, Is.EqualTo(expectedUrl));
                Assert.That(savedBookmark.Description, Is.EqualTo(expectedDescription));
                Assert.That(savedBookmark.CategoryId, Is.EqualTo(categoryId));
                Assert.That(savedBookmark.IsFavorite, Is.False);
                Assert.That(savedBookmark.DateAdded.Kind, Is.EqualTo(DateTimeKind.Utc));
                Assert.That(savedBookmark.DateAdded, Is.InRange(beforeCreation, afterCreation));
            });
            bookmarkRepository.Verify(repository => repository.ExistsByTitleAsync(UserId, "Docs"), Times.Once);
            bookmarkRepository.Verify(repository => repository.ExistsByUrlAsync(UserId, expectedUrl), Times.Once);
            bookmarkRepository.Verify(repository => repository.AddAsync(It.IsAny<Bookmark>()), Times.Once);
        }

        [TestCase("")]
        [TestCase("   ")]
        [TestCase("example.com/docs")]
        [TestCase("javascript:alert(1)")]
        [TestCase("ftp://example.com/docs")]
        public async Task CreateAsync_WhenUrlIsInvalid_ReturnsInvalidUrlWithoutSaving(string url)
        {
            // Arrange
            BookmarkCreateDto dto = new() { Title = "Docs", Url = url };

            // Act
            BookmarkCreateResult result = await bookmarkService.CreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkCreateResult.InvalidUrl));
            bookmarkRepository.Verify(repository => repository.AddAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [TestCase(BookmarkCreateResult.DuplicateTitle)]
        [TestCase(BookmarkCreateResult.DuplicateUrl)]
        public async Task CreateAsync_WhenDuplicateExists_ReturnsMatchingErrorWithoutSaving(BookmarkCreateResult expectedResult)
        {
            // Arrange
            BookmarkCreateDto dto = new() { Title = "  Docs  ", Url = "https://EXAMPLE.COM" };
            bookmarkRepository.Setup(repository => repository.ExistsByTitleAsync(UserId, "Docs"))
                .ReturnsAsync(expectedResult == BookmarkCreateResult.DuplicateTitle);
            bookmarkRepository.Setup(repository => repository.ExistsByUrlAsync(UserId, "https://example.com/"))
                .ReturnsAsync(expectedResult == BookmarkCreateResult.DuplicateUrl);

            // Act
            BookmarkCreateResult result = await bookmarkService.CreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            bookmarkRepository.Verify(repository => repository.AddAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [Test]
        public async Task CreateAsync_WhenCategoryIsNotFoundForUser_ReturnsInvalidCategoryWithoutSaving()
        {
            // Arrange
            BookmarkCreateDto dto = new() { Title = "Docs", Url = "https://example.com", CategoryId = CategoryId };
            categoryRepository.Setup(repository => repository.GetById(UserId, CategoryId)).ReturnsAsync((Category?)null);

            // Act
            BookmarkCreateResult result = await bookmarkService.CreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkCreateResult.InvalidCategory));
            categoryRepository.Verify(repository => repository.GetById(UserId, CategoryId), Times.Once);
            bookmarkRepository.Verify(repository => repository.AddAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [Test]
        public async Task CreateAsync_WhenRepositoryRejectsDuplicate_ReturnsDuplicateTitle()
        {
            // Arrange
            BookmarkCreateDto dto = new() { Title = "Docs", Url = "https://example.com" };
            bookmarkRepository.Setup(repository => repository.AddAsync(It.IsAny<Bookmark>())).ReturnsAsync(false);

            // Act
            BookmarkCreateResult result = await bookmarkService.CreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkCreateResult.DuplicateTitle));
            bookmarkRepository.Verify(repository => repository.AddAsync(It.IsAny<Bookmark>()), Times.Once);
        }

        [TestCase(0, BookmarkCreateResult.Success)]
        [TestCase(1, BookmarkCreateResult.InvalidUrl)]
        public async Task CreateAsync_WhenNormalizedUrlIsAtLengthBoundary_ReturnsExpectedResult(
            int extraCharacters, BookmarkCreateResult expectedResult)
        {
            // Arrange
            string url = CreateUrlAtLengthLimit(extraCharacters);
            BookmarkCreateDto dto = new() { Title = "Docs", Url = url };
            bookmarkRepository.Setup(repository => repository.AddAsync(It.IsAny<Bookmark>())).ReturnsAsync(true);

            // Act
            BookmarkCreateResult result = await bookmarkService.CreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            int expectedSaves = expectedResult == BookmarkCreateResult.Success ? 1 : 0;
            bookmarkRepository.Verify(repository => repository.AddAsync(It.IsAny<Bookmark>()), Times.Exactly(expectedSaves));
        }

        [TestCase(CategoryId, "  Updated description  ", "Updated description")]
        [TestCase(null, null, null)]
        public async Task EditAsync_WhenInputIsValid_UpdatesEditableFieldsAndPreservesOtherData(
            int? categoryId, string? description, string? expectedDescription)
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            DateTime originalDate = bookmark.DateAdded;
            BookmarkEditDto dto = new()
            {
                Id = BookmarkId, Title = "  Updated  ", Url = "  HTTPS://EXAMPLE.COM  ",
                CategoryId = categoryId, Description = description
            };
            categoryRepository.Setup(repository => repository.GetById(UserId, CategoryId))
                .ReturnsAsync(new Category { Id = CategoryId, UserId = UserId, Name = "Development" });
            bookmarkRepository.Setup(repository => repository.UpdateAsync(bookmark)).ReturnsAsync(true);

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(BookmarkEditResult.Success));
                Assert.That(bookmark.Title, Is.EqualTo("Updated"));
                Assert.That(bookmark.Url, Is.EqualTo("https://example.com/"));
                Assert.That(bookmark.Description, Is.EqualTo(expectedDescription));
                Assert.That(bookmark.CategoryId, Is.EqualTo(categoryId));
                Assert.That(bookmark.Id, Is.EqualTo(BookmarkId));
                Assert.That(bookmark.UserId, Is.EqualTo(UserId));
                Assert.That(bookmark.DateAdded, Is.EqualTo(originalDate));
                Assert.That(bookmark.IsFavorite, Is.True);
            });
            bookmarkRepository.Verify(repository => repository.ExistsByTitleExceptIdAsync(UserId, "Updated", BookmarkId), Times.Once);
            bookmarkRepository.Verify(repository => repository.ExistsByUrlExceptIdAsync(UserId, "https://example.com/", BookmarkId), Times.Once);
            bookmarkRepository.Verify(repository => repository.UpdateAsync(bookmark), Times.Once);
        }

        [Test]
        public async Task EditAsync_WhenBookmarkIsNotFound_ReturnsNotFoundWithoutSaving()
        {
            // Arrange
            BookmarkEditDto dto = new() { Id = BookmarkId, Title = "Updated", Url = "https://example.com" };
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId)).ReturnsAsync((Bookmark?)null);

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkEditResult.NotFound));
            bookmarkRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [TestCase("relative/path")]
        [TestCase("javascript:alert(1)")]
        public async Task EditAsync_WhenUrlIsInvalid_ReturnsInvalidUrlWithoutChangingBookmark(string url)
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            BookmarkEditDto dto = new() { Id = BookmarkId, Title = "Updated", Url = url };

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkEditResult.InvalidUrl));
            Assert.That(bookmark.Title, Is.EqualTo("Docs"));
            bookmarkRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [TestCase(0, BookmarkEditResult.Success)]
        [TestCase(1, BookmarkEditResult.InvalidUrl)]
        public async Task EditAsync_WhenNormalizedUrlIsAtLengthBoundary_ReturnsExpectedResult(
            int extraCharacters, BookmarkEditResult expectedResult)
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            BookmarkEditDto dto = new() { Id = BookmarkId, Title = "Updated", Url = CreateUrlAtLengthLimit(extraCharacters) };
            bookmarkRepository.Setup(repository => repository.UpdateAsync(bookmark)).ReturnsAsync(true);

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            int expectedSaves = expectedResult == BookmarkEditResult.Success ? 1 : 0;
            bookmarkRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Bookmark>()), Times.Exactly(expectedSaves));
        }

        [TestCase(BookmarkEditResult.DuplicateTitle)]
        [TestCase(BookmarkEditResult.DuplicateUrl)]
        public async Task EditAsync_WhenDuplicateExists_ReturnsMatchingErrorWithoutChangingBookmark(BookmarkEditResult expectedResult)
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            BookmarkEditDto dto = new() { Id = BookmarkId, Title = "  Updated  ", Url = "https://EXAMPLE.COM" };
            bookmarkRepository.Setup(repository => repository.ExistsByTitleExceptIdAsync(UserId, "Updated", BookmarkId))
                .ReturnsAsync(expectedResult == BookmarkEditResult.DuplicateTitle);
            bookmarkRepository.Setup(repository => repository.ExistsByUrlExceptIdAsync(UserId, "https://example.com/", BookmarkId))
                .ReturnsAsync(expectedResult == BookmarkEditResult.DuplicateUrl);

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            Assert.That(bookmark.Title, Is.EqualTo("Docs"));
            bookmarkRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [Test]
        public async Task EditAsync_WhenCategoryIsNotFoundForUser_ReturnsInvalidCategoryWithoutChangingBookmark()
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            BookmarkEditDto dto = new()
            {
                Id = BookmarkId, Title = "Updated", Url = "https://example.com", CategoryId = CategoryId
            };
            categoryRepository.Setup(repository => repository.GetById(UserId, CategoryId)).ReturnsAsync((Category?)null);

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkEditResult.InvalidCategory));
            Assert.That(bookmark.Title, Is.EqualTo("Docs"));
            categoryRepository.Verify(repository => repository.GetById(UserId, CategoryId), Times.Once);
            bookmarkRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [Test]
        public async Task EditAsync_WhenRepositoryRejectsDuplicate_ReturnsDuplicateTitle()
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            BookmarkEditDto dto = new() { Id = BookmarkId, Title = "Updated", Url = "https://example.com" };
            bookmarkRepository.Setup(repository => repository.UpdateAsync(bookmark)).ReturnsAsync(false);

            // Act
            BookmarkEditResult result = await bookmarkService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(BookmarkEditResult.DuplicateTitle));
            bookmarkRepository.Verify(repository => repository.UpdateAsync(bookmark), Times.Once);
        }

        [TestCase(2, 2)]
        [TestCase(0, 1)]
        [TestCase(int.MaxValue, 3)]
        public async Task GetUserBookmarksAsync_PassesFiltersAndSortOrderAndReturnsValidPage(int requestedPage, int expectedPage)
        {
            // Arrange
            int pageSize = PageConstants.BookmarksPageSize;
            int totalCount = pageSize * 2 + 1;
            int skip = (expectedPage - 1) * pageSize;
            List<Bookmark> bookmarks = new()
            {
                new Bookmark
                {
                    Id = BookmarkId, Title = "Docs", Url = "https://example.com/docs", Description = "Documentation",
                    IsFavorite = true, Category = new Category { Name = "Development" }
                },
                new Bookmark { Id = BookmarkId + 1, Title = "More docs", Url = "https://example.com/more" }
            };
            bookmarkRepository.Setup(repository => repository.CountBookmarksForUserAsync(UserId, "docs", CategoryId, true))
                .ReturnsAsync(totalCount);
            bookmarkRepository.Setup(repository => repository.GetBookmarksByUserIdAsync(
                UserId, pageSize, skip, "docs", CategoryId, true, BookmarkSortOrder.Newest)).ReturnsAsync(bookmarks);

            // Act
            PagedResultDto<BookmarkListItemDto> result = await bookmarkService.GetUserBookmarksAsync(
                UserId, requestedPage, "  docs  ", CategoryId, true, BookmarkSortOrder.Newest);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(expectedPage));
                Assert.That(result.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.TotalCount, Is.EqualTo(totalCount));
                Assert.That(result.Items.Select(item =>
                    (item.Id, item.Title, item.Url, item.Description, item.CategoryName, item.IsFavorite)),
                    Is.EqualTo(bookmarks.Select(bookmark =>
                        (bookmark.Id, bookmark.Title, bookmark.Url, bookmark.Description, bookmark.Category?.Name, bookmark.IsFavorite))));
            });
        }

        [Test]
        public async Task GetUserBookmarksAsync_WhenNoBookmarksMatch_ReturnsEmptyFirstPageWithDefaultFilters()
        {
            // Arrange
            int pageSize = PageConstants.BookmarksPageSize;
            bookmarkRepository.Setup(repository => repository.CountBookmarksForUserAsync(UserId, null, null, false))
                .ReturnsAsync(0);
            bookmarkRepository.Setup(repository => repository.GetBookmarksByUserIdAsync(
                UserId, pageSize, 0, null, null, false, BookmarkSortOrder.TitleAscending)).ReturnsAsync(new List<Bookmark>());

            // Act
            PagedResultDto<BookmarkListItemDto> result = await bookmarkService.GetUserBookmarksAsync(UserId, 5);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(1));
                Assert.That(result.TotalCount, Is.Zero);
                Assert.That(result.Items, Is.Empty);
            });
            bookmarkRepository.Verify(repository => repository.CountBookmarksForUserAsync(UserId, null, null, false), Times.Once);
        }

        [Test]
        public async Task GetForEditAsync_WhenBookmarkIsFound_ReturnsEditableData()
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();

            // Act
            BookmarkEditDto? result = await bookmarkService.GetForEditAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Title, result.Url, result.Description, result.CategoryId),
                Is.EqualTo((bookmark.Id, bookmark.Title, bookmark.Url, bookmark.Description, bookmark.CategoryId)));
        }

        [Test]
        public async Task GetForEditAsync_WhenBookmarkIsNotFound_ReturnsNull()
        {
            // Arrange
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId)).ReturnsAsync((Bookmark?)null);

            // Act
            BookmarkEditDto? result = await bookmarkService.GetForEditAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetForDeleteAsync_WhenBookmarkIsFound_ReturnsConfirmationData()
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();

            // Act
            BookmarkDeleteDto? result = await bookmarkService.GetForDeleteAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Title), Is.EqualTo((bookmark.Id, bookmark.Title)));
        }

        [Test]
        public async Task GetForDeleteAsync_WhenBookmarkIsNotFound_ReturnsNull()
        {
            // Arrange
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId)).ReturnsAsync((Bookmark?)null);

            // Act
            BookmarkDeleteDto? result = await bookmarkService.GetForDeleteAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task TryDeleteAsync_WhenBookmarkIsFound_DeletesBookmarkAndReturnsTrue()
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            bookmarkRepository.Setup(repository => repository.DeleteAsync(bookmark)).Returns(Task.CompletedTask);

            // Act
            bool result = await bookmarkService.TryDeleteAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.True);
            bookmarkRepository.Verify(repository => repository.DeleteAsync(bookmark), Times.Once);
        }

        [Test]
        public async Task TryDeleteAsync_WhenBookmarkIsNotFound_ReturnsFalseWithoutDeleting()
        {
            // Arrange
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId)).ReturnsAsync((Bookmark?)null);

            // Act
            bool result = await bookmarkService.TryDeleteAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.False);
            bookmarkRepository.Verify(repository => repository.DeleteAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [TestCase(false, true)]
        [TestCase(true, true)]
        [TestCase(false, false)]
        public async Task ToggleFavoriteAsync_WhenBookmarkIsFound_TogglesFlagAndReturnsSaveResult(
            bool wasFavorite, bool updated)
        {
            // Arrange
            Bookmark bookmark = SetUpBookmark();
            bookmark.IsFavorite = wasFavorite;
            bookmarkRepository.Setup(repository => repository.UpdateAsync(bookmark)).ReturnsAsync(updated);

            // Act
            bool result = await bookmarkService.ToggleFavoriteAsync(UserId, BookmarkId);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(updated));
                Assert.That(bookmark.IsFavorite, Is.EqualTo(!wasFavorite));
                Assert.That(bookmark.Title, Is.EqualTo("Docs"));
                Assert.That(bookmark.Url, Is.EqualTo("https://example.com/original"));
            });
            bookmarkRepository.Verify(repository => repository.UpdateAsync(bookmark), Times.Once);
        }

        [Test]
        public async Task ToggleFavoriteAsync_WhenBookmarkIsNotFound_ReturnsFalseWithoutSaving()
        {
            // Arrange
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId)).ReturnsAsync((Bookmark?)null);

            // Act
            bool result = await bookmarkService.ToggleFavoriteAsync(UserId, BookmarkId);

            // Assert
            Assert.That(result, Is.False);
            bookmarkRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        private Bookmark SetUpBookmark()
        {
            Bookmark bookmark = new()
            {
                Id = BookmarkId, UserId = UserId, Title = "Docs", Url = "https://example.com/original",
                Description = "Original description", CategoryId = CategoryId, IsFavorite = true,
                DateAdded = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId)).ReturnsAsync(bookmark);
            return bookmark;
        }

        private static string CreateUrlAtLengthLimit(int extraCharacters)
        {
            const string prefix = "https://example.com/";
            // A space becomes %20, so normalization adds two characters to the input length.
            int paddingLength = BookmarkValidationConstants.UrlMaxLength - prefix.Length - 4 + extraCharacters;
            return prefix + new string('a', paddingLength) + " x";
        }
    }
}
