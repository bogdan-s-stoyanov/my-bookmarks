using Moq;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Faq;
using NUnit.Framework;

namespace MyBookmarks.Services.Tests
{
    [TestFixture]
    public class FaqServiceTests
    {
        private Mock<IFaqRepository> faqRepository = null!;
        private FaqService faqService = null!;

        [SetUp]
        public void SetUp()
        {
            faqRepository = new Mock<IFaqRepository>();
            faqService = new FaqService(faqRepository.Object);
        }

        [Test]
        public async Task GetAllAsync_WhenEntriesExist_ReturnsTheirDataInRepositoryOrder()
        {
            // Arrange
            List<FaqEntry> entries = new()
            {
                new FaqEntry { Id = 1, Question = "How do I save a link?", Answer = "Select Add bookmark." },
                new FaqEntry { Id = 2, Question = "How do I contact support?", Answer = "Open Help & Support." }
            };
            faqRepository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(entries);

            // Act
            List<FaqListItemDto> result = await faqService.GetAllAsync();

            // Assert
            Assert.That(result.Select(entry => (entry.Id, entry.Question, entry.Answer)),
                Is.EqualTo(entries.Select(entry => (entry.Id, entry.Question, entry.Answer))));
        }

        [Test]
        public async Task GetAllAsync_WhenNoEntriesExist_ReturnsEmptyList()
        {
            // Arrange
            faqRepository.Setup(repository => repository.GetAllAsync()).ReturnsAsync(new List<FaqEntry>());

            // Act
            List<FaqListItemDto> result = await faqService.GetAllAsync();

            // Assert
            Assert.That(result, Is.Empty);
        }

        [Test]
        public async Task CreateAsync_SavesTrimmedQuestionAndAnswer()
        {
            // Arrange
            FaqCreateDto dto = new() { Question = "  How do I save a link?  ", Answer = "  Select Add bookmark.  " };
            faqRepository.Setup(repository => repository.AddAsync(It.IsAny<FaqEntry>())).Returns(Task.CompletedTask);

            // Act
            await faqService.CreateAsync(dto);

            // Assert
            faqRepository.Verify(repository => repository.AddAsync(It.Is<FaqEntry>(entry =>
                entry.Question == "How do I save a link?" && entry.Answer == "Select Add bookmark.")), Times.Once);
        }

        [Test]
        public async Task GetForEditAsync_WhenEntryIsFound_ReturnsEditableData()
        {
            // Arrange
            FaqEntry entry = new() { Id = 10, Question = "How do I save a link?", Answer = "Select Add bookmark." };
            faqRepository.Setup(repository => repository.GetByIdAsync(entry.Id)).ReturnsAsync(entry);

            // Act
            FaqEditDto? result = await faqService.GetForEditAsync(entry.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Question, result.Answer), Is.EqualTo((entry.Id, entry.Question, entry.Answer)));
        }

        [Test]
        public async Task GetForEditAsync_WhenEntryIsNotFound_ReturnsNull()
        {
            // Arrange
            const int id = 10;
            faqRepository.Setup(repository => repository.GetByIdAsync(id)).ReturnsAsync((FaqEntry?)null);

            // Act
            FaqEditDto? result = await faqService.GetForEditAsync(id);

            // Assert
            Assert.That(result, Is.Null);
            faqRepository.Verify(repository => repository.GetByIdAsync(id), Times.Once);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task EditAsync_WhenIdIsInvalid_ReturnsFalseWithoutSaving(int id)
        {
            // Arrange
            FaqEditDto dto = new() { Id = id, Question = "Question", Answer = "Answer" };

            // Act
            bool result = await faqService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.False);
            faqRepository.Verify(repository => repository.UpdateAsync(
                It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task EditAsync_WhenIdIsValid_PassesTrimmedDataAndReturnsRepositoryResult(bool updated)
        {
            // Arrange
            FaqEditDto dto = new() { Id = 10, Question = "  Updated question  ", Answer = "  Updated answer  " };
            faqRepository.Setup(repository => repository.UpdateAsync(dto.Id, "Updated question", "Updated answer"))
                .ReturnsAsync(updated);

            // Act
            bool result = await faqService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(updated));
            faqRepository.Verify(repository => repository.UpdateAsync(dto.Id, "Updated question", "Updated answer"), Times.Once);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task TryDeleteAsync_WhenIdIsInvalid_ReturnsFalseWithoutDeleting(int id)
        {
            // Arrange is supplied by the test case.

            // Act
            bool result = await faqService.TryDeleteAsync(id);

            // Assert
            Assert.That(result, Is.False);
            faqRepository.Verify(repository => repository.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        [TestCase(true)]
        [TestCase(false)]
        public async Task TryDeleteAsync_WhenIdIsValid_ReturnsRepositoryResult(bool deleted)
        {
            // Arrange
            const int id = 10;
            faqRepository.Setup(repository => repository.DeleteAsync(id)).ReturnsAsync(deleted);

            // Act
            bool result = await faqService.TryDeleteAsync(id);

            // Assert
            Assert.That(result, Is.EqualTo(deleted));
            faqRepository.Verify(repository => repository.DeleteAsync(id), Times.Once);
        }

        [Test]
        public async Task GetForDeleteAsync_WhenEntryIsFound_ReturnsConfirmationData()
        {
            // Arrange
            FaqEntry entry = new() { Id = 10, Question = "How do I save a link?", Answer = "Select Add bookmark." };
            faqRepository.Setup(repository => repository.GetByIdAsync(entry.Id)).ReturnsAsync(entry);

            // Act
            FaqDeleteDto? result = await faqService.GetForDeleteAsync(entry.Id);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Question), Is.EqualTo((entry.Id, entry.Question)));
        }

        [Test]
        public async Task GetForDeleteAsync_WhenEntryIsNotFound_ReturnsNull()
        {
            // Arrange
            const int id = 10;
            faqRepository.Setup(repository => repository.GetByIdAsync(id)).ReturnsAsync((FaqEntry?)null);

            // Act
            FaqDeleteDto? result = await faqService.GetForDeleteAsync(id);

            // Assert
            Assert.That(result, Is.Null);
            faqRepository.Verify(repository => repository.GetByIdAsync(id), Times.Once);
        }
    }
}
