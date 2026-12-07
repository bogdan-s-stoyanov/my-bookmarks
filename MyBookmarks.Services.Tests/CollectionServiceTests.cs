using Moq;
using MyBookmarks.Common.Constants;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Collection;
using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.Results;
using NUnit.Framework;

namespace MyBookmarks.Services.Tests
{
    [TestFixture]
    public class CollectionServiceTests
    {
        private const string UserId = "user-1";
        private const int CollectionId = 10;
        private const int BookmarkId = 20;

        private Mock<ICollectionRepository> collectionRepository = null!;
        private Mock<IBookmarkRepository> bookmarkRepository = null!;
        private CollectionService collectionService = null!;

        [SetUp]
        public void SetUp()
        {
            collectionRepository = new Mock<ICollectionRepository>();
            bookmarkRepository = new Mock<IBookmarkRepository>();
            collectionService = new CollectionService(collectionRepository.Object, bookmarkRepository.Object);
        }

        [TestCase("  Useful resources  ", "Useful resources")]
        [TestCase(null, null)]
        public async Task TryCreateAsync_WhenNameIsAvailable_SavesTrimmedDataForUser(
            string? description, string? expectedDescription)
        {
            // Arrange
            CollectionCreateDto dto = new() { Name = "  Learning  ", Description = description };
            collectionRepository.Setup(repository => repository.ExistsByNameAsync(UserId, "Learning"))
                .ReturnsAsync(false);
            collectionRepository.Setup(repository => repository.AddAsync(It.IsAny<Collection>()))
                .ReturnsAsync(true);

            // Act
            bool result = await collectionService.TryCreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.True);
            collectionRepository.Verify(repository => repository.AddAsync(It.Is<Collection>(collection =>
                collection.UserId == UserId && collection.Name == "Learning" &&
                collection.Description == expectedDescription)), Times.Once);
        }

        [Test]
        public async Task TryCreateAsync_WhenTrimmedNameAlreadyExists_ReturnsFalseWithoutSaving()
        {
            // Arrange
            CollectionCreateDto dto = new() { Name = "  Learning  " };
            collectionRepository.Setup(repository => repository.ExistsByNameAsync(UserId, "Learning"))
                .ReturnsAsync(true);

            // Act
            bool result = await collectionService.TryCreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.False);
            collectionRepository.Verify(repository => repository.AddAsync(It.IsAny<Collection>()), Times.Never);
        }

        [Test]
        public async Task TryCreateAsync_WhenRepositoryRejectsDuplicate_ReturnsFalse()
        {
            // Arrange
            CollectionCreateDto dto = new() { Name = "Learning" };
            collectionRepository.Setup(repository => repository.ExistsByNameAsync(UserId, dto.Name))
                .ReturnsAsync(false);
            collectionRepository.Setup(repository => repository.AddAsync(It.IsAny<Collection>()))
                .ReturnsAsync(false);

            // Act
            bool result = await collectionService.TryCreateAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.False);
            collectionRepository.Verify(repository => repository.AddAsync(It.IsAny<Collection>()), Times.Once);
        }

        [Test]
        public async Task EditAsync_WhenCollectionIsNotFound_ReturnsNotFoundWithoutSaving()
        {
            // Arrange
            CollectionEditDto dto = new() { Id = CollectionId, Name = "Learning" };
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync((Collection?)null);

            // Act
            CollectionEditResult result = await collectionService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(CollectionEditResult.NotFound));
            collectionRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Collection>()), Times.Never);
        }

        [Test]
        public async Task EditAsync_WhenTrimmedNameAlreadyExists_ReturnsDuplicateWithoutChangingCollection()
        {
            // Arrange
            Collection collection = SetUpCollection();
            CollectionEditDto dto = new() { Id = CollectionId, Name = "  Other  ", Description = "Changed" };
            collectionRepository.Setup(repository => repository.ExistsByNameExceptIdAsync(UserId, "Other", CollectionId))
                .ReturnsAsync(true);

            // Act
            CollectionEditResult result = await collectionService.EditAsync(UserId, dto);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result, Is.EqualTo(CollectionEditResult.DuplicateName));
                Assert.That(collection.Name, Is.EqualTo("Learning"));
                Assert.That(collection.Description, Is.EqualTo("Useful resources"));
            });
            collectionRepository.Verify(repository => repository.UpdateAsync(It.IsAny<Collection>()), Times.Never);
        }

        [TestCase(true, "  Updated description  ", "Updated description", CollectionEditResult.Success)]
        [TestCase(true, null, null, CollectionEditResult.Success)]
        [TestCase(false, "  Updated description  ", "Updated description", CollectionEditResult.DuplicateName)]
        public async Task EditAsync_WhenNameIsAvailable_SavesTrimmedDataAndReturnsExpectedResult(
            bool updated, string? description, string? expectedDescription, CollectionEditResult expectedResult)
        {
            // Arrange
            SetUpCollection();
            CollectionEditDto dto = new() { Id = CollectionId, Name = "  Updated  ", Description = description };
            collectionRepository.Setup(repository => repository.ExistsByNameExceptIdAsync(UserId, "Updated", CollectionId))
                .ReturnsAsync(false);
            collectionRepository.Setup(repository => repository.UpdateAsync(It.IsAny<Collection>()))
                .ReturnsAsync(updated);

            // Act
            CollectionEditResult result = await collectionService.EditAsync(UserId, dto);

            // Assert
            Assert.That(result, Is.EqualTo(expectedResult));
            collectionRepository.Verify(repository => repository.ExistsByNameExceptIdAsync(
                UserId, "Updated", CollectionId), Times.Once);
            collectionRepository.Verify(repository => repository.UpdateAsync(It.Is<Collection>(collection =>
                collection.Id == CollectionId && collection.UserId == UserId &&
                collection.Name == "Updated" && collection.Description == expectedDescription)), Times.Once);
        }

        [Test]
        public async Task GetForEditAsync_WhenCollectionIsFound_ReturnsCollectionData()
        {
            // Arrange
            Collection collection = SetUpCollection();

            // Act
            CollectionEditDto? result = await collectionService.GetForEditAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Name, result.Description),
                Is.EqualTo((collection.Id, collection.Name, collection.Description)));
        }

        [Test]
        public async Task GetForDeleteAsync_WhenCollectionIsFound_ReturnsConfirmationData()
        {
            // Arrange
            Collection collection = SetUpCollection();

            // Act
            CollectionDeleteDto? result = await collectionService.GetForDeleteAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Name), Is.EqualTo((collection.Id, collection.Name)));
        }

        [Test]
        public async Task GetByIdAsync_WhenCollectionIsFound_ReturnsCollectionData()
        {
            // Arrange
            Collection collection = SetUpCollection();

            // Act
            CollectionListItemDto? result = await collectionService.GetByIdAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Name, result.Description),
                Is.EqualTo((collection.Id, collection.Name, collection.Description)));
        }

        [Test]
        public async Task GetForEditAsync_WhenCollectionIsNotFound_ReturnsNull()
        {
            // Arrange
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync((Collection?)null);

            // Act
            CollectionEditDto? result = await collectionService.GetForEditAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetForDeleteAsync_WhenCollectionIsNotFound_ReturnsNull()
        {
            // Arrange
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync((Collection?)null);

            // Act
            CollectionDeleteDto? result = await collectionService.GetForDeleteAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task GetByIdAsync_WhenCollectionIsNotFound_ReturnsNull()
        {
            // Arrange
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync((Collection?)null);

            // Act
            CollectionListItemDto? result = await collectionService.GetByIdAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [Test]
        public async Task TryDeleteAsync_WhenCollectionIsFound_DeletesCollectionAndReturnsTrue()
        {
            // Arrange
            Collection collection = SetUpCollection();
            collectionRepository.Setup(repository => repository.DeleteAsync(collection)).Returns(Task.CompletedTask);

            // Act
            bool result = await collectionService.TryDeleteAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.True);
            collectionRepository.Verify(repository => repository.DeleteAsync(collection), Times.Once);
        }

        [Test]
        public async Task TryDeleteAsync_WhenCollectionIsNotFound_ReturnsFalseWithoutDeleting()
        {
            // Arrange
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync((Collection?)null);

            // Act
            bool result = await collectionService.TryDeleteAsync(UserId, CollectionId);

            // Assert
            Assert.That(result, Is.False);
            collectionRepository.Verify(repository => repository.DeleteAsync(It.IsAny<Collection>()), Times.Never);
        }

        [TestCase(2, 2)]
        [TestCase(0, 1)]
        [TestCase(int.MaxValue, 3)]
        public async Task GetUserCollectionsAsync_ReturnsValidPageWithCollectionData(int requestedPage, int expectedPage)
        {
            // Arrange
            int pageSize = PageConstants.CollectionsPageSize;
            int totalCount = pageSize * 2 + 1;
            int skip = (expectedPage - 1) * pageSize;
            Collection collection = new() { Id = CollectionId, UserId = UserId, Name = "Learning", Description = "Resources" };
            collectionRepository.Setup(repository => repository.CountCollectionsForUserAsync(UserId)).ReturnsAsync(totalCount);
            collectionRepository.Setup(repository => repository.GetCollectionsByUserIdAsync(UserId, pageSize, skip))
                .ReturnsAsync(new List<Collection> { collection });

            // Act
            PagedResultDto<CollectionListItemDto> result = await collectionService.GetUserCollectionsAsync(UserId, requestedPage);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(expectedPage));
                Assert.That(result.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.TotalCount, Is.EqualTo(totalCount));
                Assert.That(result.Items.Select(item => (item.Id, item.Name, item.Description)),
                    Is.EqualTo(new[] { (collection.Id, collection.Name, collection.Description) }));
            });
        }

        [Test]
        public async Task GetUserCollectionsAsync_WhenUserHasNoCollections_ReturnsEmptyFirstPage()
        {
            // Arrange
            int pageSize = PageConstants.CollectionsPageSize;
            collectionRepository.Setup(repository => repository.CountCollectionsForUserAsync(UserId)).ReturnsAsync(0);
            collectionRepository.Setup(repository => repository.GetCollectionsByUserIdAsync(UserId, pageSize, 0))
                .ReturnsAsync(new List<Collection>());

            // Act
            PagedResultDto<CollectionListItemDto> result = await collectionService.GetUserCollectionsAsync(UserId, 5);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(1));
                Assert.That(result.TotalCount, Is.Zero);
                Assert.That(result.Items, Is.Empty);
            });
        }

        [Test]
        public async Task GetDetailsAsync_WhenCollectionIsNotFound_ReturnsNullWithoutFetchingBookmarks()
        {
            // Arrange
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync((Collection?)null);

            // Act
            CollectionDetailsDto? result = await collectionService.GetDetailsAsync(UserId, CollectionId, 1);

            // Assert
            Assert.That(result, Is.Null);
            bookmarkRepository.Verify(repository => repository.CountByCollectionAsync(It.IsAny<string>(), It.IsAny<int>()), Times.Never);
            bookmarkRepository.Verify(repository => repository.GetByCollectionAsync(
                It.IsAny<string>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<int>()), Times.Never);
        }

        [TestCase(2, 2)]
        [TestCase(0, 1)]
        [TestCase(int.MaxValue, 3)]
        public async Task GetDetailsAsync_WhenCollectionIsFound_ReturnsValidBookmarkPage(int requestedPage, int expectedPage)
        {
            // Arrange
            Collection collection = SetUpCollection();
            int pageSize = PageConstants.BookmarksPageSize;
            int totalCount = pageSize * 2 + 1;
            int skip = (expectedPage - 1) * pageSize;
            List<Bookmark> bookmarks = new()
            {
                new Bookmark
                {
                    Id = BookmarkId, UserId = UserId, Title = "Docs", Url = "https://example.com/docs",
                    Description = "Documentation", IsFavorite = true, Category = new Category { Name = "Development" }
                },
                new Bookmark { Id = BookmarkId + 1, UserId = UserId, Title = "Learn", Url = "https://example.com/learn" }
            };
            bookmarkRepository.Setup(repository => repository.CountByCollectionAsync(UserId, CollectionId)).ReturnsAsync(totalCount);
            bookmarkRepository.Setup(repository => repository.GetByCollectionAsync(UserId, CollectionId, pageSize, skip))
                .ReturnsAsync(bookmarks);

            // Act
            CollectionDetailsDto? result = await collectionService.GetDetailsAsync(UserId, CollectionId, requestedPage);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That((result!.Id, result.Name, result.Description),
                    Is.EqualTo((collection.Id, collection.Name, collection.Description)));
                Assert.That(result.BookmarksPage.PageNumber, Is.EqualTo(expectedPage));
                Assert.That(result.BookmarksPage.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.BookmarksPage.TotalCount, Is.EqualTo(totalCount));
                Assert.That(result.BookmarksPage.Items.Select(item =>
                    (item.Id, item.Title, item.Url, item.Description, item.CategoryName, item.IsFavorite)),
                    Is.EqualTo(bookmarks.Select(bookmark =>
                        (bookmark.Id, bookmark.Title, bookmark.Url, bookmark.Description, bookmark.Category?.Name, bookmark.IsFavorite))));
            });
        }

        [Test]
        public async Task GetDetailsAsync_WhenCollectionIsEmpty_ReturnsEmptyFirstBookmarkPage()
        {
            // Arrange
            SetUpCollection();
            bookmarkRepository.Setup(repository => repository.CountByCollectionAsync(UserId, CollectionId)).ReturnsAsync(0);
            bookmarkRepository.Setup(repository => repository.GetByCollectionAsync(UserId, CollectionId, PageConstants.BookmarksPageSize, 0))
                .ReturnsAsync(new List<Bookmark>());

            // Act
            CollectionDetailsDto? result = await collectionService.GetDetailsAsync(UserId, CollectionId, 5);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(result!.BookmarksPage.PageNumber, Is.EqualTo(1));
                Assert.That(result.BookmarksPage.TotalCount, Is.Zero);
                Assert.That(result.BookmarksPage.Items, Is.Empty);
            });
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        public async Task TryAddBookmarkAsync_WhenResourceIsNotFound_ReturnsFalseWithoutAdding(
            bool collectionFound, bool bookmarkFound)
        {
            // Arrange
            SetUpMembershipResources(collectionFound, bookmarkFound);

            // Act
            bool result = await collectionService.TryAddBookmarkAsync(UserId, CollectionId, BookmarkId);

            // Assert
            Assert.That(result, Is.False);
            collectionRepository.Verify(repository => repository.AddBookmarkAsync(It.IsAny<BookmarkCollection>()), Times.Never);
        }

        [TestCase(false)]
        [TestCase(true)]
        public async Task TryAddBookmarkAsync_WhenResourcesAreFound_AddsOnlyIfNotAlreadyIncluded(bool alreadyIncluded)
        {
            // Arrange
            SetUpMembershipResources(true, true);
            collectionRepository.Setup(repository => repository.ContainsBookmarkAsync(CollectionId, BookmarkId))
                .ReturnsAsync(alreadyIncluded);
            collectionRepository.Setup(repository => repository.AddBookmarkAsync(It.IsAny<BookmarkCollection>()))
                .Returns(Task.CompletedTask);

            // Act
            bool result = await collectionService.TryAddBookmarkAsync(UserId, CollectionId, BookmarkId);

            // Assert
            Assert.That(result, Is.True);
            if (alreadyIncluded)
            {
                collectionRepository.Verify(repository => repository.AddBookmarkAsync(It.IsAny<BookmarkCollection>()), Times.Never);
            }
            else
            {
                collectionRepository.Verify(repository => repository.AddBookmarkAsync(It.Is<BookmarkCollection>(membership =>
                    membership.CollectionId == CollectionId && membership.BookmarkId == BookmarkId)), Times.Once);
            }
        }

        [TestCase(false, false)]
        [TestCase(true, false)]
        public async Task TryRemoveBookmarkAsync_WhenResourceIsNotFound_ReturnsFalseWithoutRemoving(
            bool collectionFound, bool bookmarkFound)
        {
            // Arrange
            SetUpMembershipResources(collectionFound, bookmarkFound);

            // Act
            bool result = await collectionService.TryRemoveBookmarkAsync(UserId, CollectionId, BookmarkId);

            // Assert
            Assert.That(result, Is.False);
            collectionRepository.Verify(repository => repository.RemoveBookmarkFromCollection(It.IsAny<BookmarkCollection>()), Times.Never);
        }

        [Test]
        public async Task TryRemoveBookmarkAsync_WhenMembershipExists_RemovesOnlyTheMembership()
        {
            // Arrange
            SetUpMembershipResources(true, true);
            BookmarkCollection membership = new() { CollectionId = CollectionId, BookmarkId = BookmarkId };
            collectionRepository.Setup(repository => repository.GetBookmarkCollectionAsync(CollectionId, BookmarkId)).ReturnsAsync(membership);
            collectionRepository.Setup(repository => repository.RemoveBookmarkFromCollection(membership)).Returns(Task.CompletedTask);

            // Act
            bool result = await collectionService.TryRemoveBookmarkAsync(UserId, CollectionId, BookmarkId);

            // Assert
            Assert.That(result, Is.True);
            collectionRepository.Verify(repository => repository.RemoveBookmarkFromCollection(membership), Times.Once);
            collectionRepository.Verify(repository => repository.DeleteAsync(It.IsAny<Collection>()), Times.Never);
            bookmarkRepository.Verify(repository => repository.DeleteAsync(It.IsAny<Bookmark>()), Times.Never);
        }

        [Test]
        public async Task TryRemoveBookmarkAsync_WhenMembershipDoesNotExist_ReturnsTrueWithoutRemoving()
        {
            // Arrange
            SetUpMembershipResources(true, true);
            collectionRepository.Setup(repository => repository.GetBookmarkCollectionAsync(CollectionId, BookmarkId))
                .ReturnsAsync((BookmarkCollection?)null);

            // Act
            bool result = await collectionService.TryRemoveBookmarkAsync(UserId, CollectionId, BookmarkId);

            // Assert
            Assert.That(result, Is.True);
            collectionRepository.Verify(repository => repository.RemoveBookmarkFromCollection(It.IsAny<BookmarkCollection>()), Times.Never);
        }

        [Test]
        public async Task GetIncludedBookmarkIdsAsync_ReturnsMembershipIdsForRequestedUserCollectionAndBookmarks()
        {
            // Arrange
            List<int> bookmarkIds = new() { 20, 21, 22 };
            collectionRepository.Setup(repository => repository.GetIncludedBookmarkIdsAsync(UserId, CollectionId, bookmarkIds))
                .ReturnsAsync(new List<int> { 20, 22 });

            // Act
            List<int> result = await collectionService.GetIncludedBookmarkIdsAsync(UserId, CollectionId, bookmarkIds);

            // Assert
            Assert.That(result, Is.EqualTo(new[] { 20, 22 }));
        }

        private Collection SetUpCollection()
        {
            Collection collection = new()
            {
                Id = CollectionId, UserId = UserId, Name = "Learning", Description = "Useful resources"
            };
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId)).ReturnsAsync(collection);
            return collection;
        }

        private void SetUpMembershipResources(bool collectionFound, bool bookmarkFound)
        {
            collectionRepository.Setup(repository => repository.GetByIdAsync(UserId, CollectionId))
                .ReturnsAsync(collectionFound ? new Collection { Id = CollectionId, UserId = UserId, Name = "Learning" } : null);
            bookmarkRepository.Setup(repository => repository.GetByIdAsync(UserId, BookmarkId))
                .ReturnsAsync(bookmarkFound ? new Bookmark { Id = BookmarkId, UserId = UserId, Title = "Docs", Url = "https://example.com" } : null);
        }
    }
}
