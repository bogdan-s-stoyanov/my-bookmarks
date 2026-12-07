using Microsoft.AspNetCore.Identity;
using Moq;
using MyBookmarks.Common.Constants;
using MyBookmarks.Common.Constants.Validation;
using MyBookmarks.Common.Enums;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.DTOs.SupportTicket;
using MyBookmarks.Services.Results;
using NUnit.Framework;

namespace MyBookmarks.Services.Tests
{
    [TestFixture]
    public class SupportTicketServiceTests
    {
        private const string UserId = "user-1";
        private const int TicketId = 10;

        private Mock<ISupportTicketRepository> supportTicketRepository = null!;
        private SupportTicketService supportTicketService = null!;

        [SetUp]
        public void SetUp()
        {
            supportTicketRepository = new Mock<ISupportTicketRepository>();
            supportTicketService = new SupportTicketService(supportTicketRepository.Object);
        }

        [Test]
        public async Task CreateAsync_SavesTrimmedTicketForUserWithNewStatusAndUtcTimestamp()
        {
            // Arrange
            SupportTicketCreateDto dto = new() { Title = "  Broken link  ", Description = "  The website will not open.  " };
            SupportTicket? savedTicket = null;
            supportTicketRepository.Setup(repository => repository.AddAsync(It.IsAny<SupportTicket>()))
                .Callback<SupportTicket>(ticket => savedTicket = ticket)
                .Returns(Task.CompletedTask);
            DateTime beforeCreation = DateTime.UtcNow;

            // Act
            await supportTicketService.CreateAsync(UserId, dto);
            DateTime afterCreation = DateTime.UtcNow;

            // Assert
            Assert.That(savedTicket, Is.Not.Null);
            Assert.Multiple(() =>
            {
                Assert.That(savedTicket!.Title, Is.EqualTo("Broken link"));
                Assert.That(savedTicket.Description, Is.EqualTo("The website will not open."));
                Assert.That(savedTicket.UserId, Is.EqualTo(UserId));
                Assert.That(savedTicket.Status, Is.EqualTo(SupportTicketStatus.New));
                Assert.That(savedTicket.AdminResponse, Is.Null);
                Assert.That(savedTicket.CreatedOn.Kind, Is.EqualTo(DateTimeKind.Utc));
                Assert.That(savedTicket.CreatedOn, Is.InRange(beforeCreation, afterCreation));
            });
            supportTicketRepository.Verify(repository => repository.AddAsync(It.IsAny<SupportTicket>()), Times.Once);
        }

        [TestCase(2, 2)]
        [TestCase(0, 1)]
        [TestCase(int.MaxValue, 3)]
        public async Task GetUserTicketsAsync_ReturnsValidPageWithUserTicketData(int requestedPage, int expectedPage)
        {
            // Arrange
            int pageSize = PageConstants.SupportTicketsPageSize;
            int totalCount = pageSize * 2 + 1;
            int skip = (expectedPage - 1) * pageSize;
            SupportTicket ticket = CreateTicket();
            supportTicketRepository.Setup(repository => repository.CountByUserIdAsync(UserId)).ReturnsAsync(totalCount);
            supportTicketRepository.Setup(repository => repository.GetByUserIdAsync(UserId, pageSize, skip))
                .ReturnsAsync(new List<SupportTicket> { ticket });

            // Act
            PagedResultDto<SupportTicketListItemDto> result = await supportTicketService.GetUserTicketsAsync(UserId, requestedPage);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(expectedPage));
                Assert.That(result.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.TotalCount, Is.EqualTo(totalCount));
                Assert.That(result.Items.Select(item => (item.Id, item.Title, item.Status, item.CreatedOn)),
                    Is.EqualTo(new[] { (ticket.Id, ticket.Title, ticket.Status, ticket.CreatedOn) }));
            });
        }

        [Test]
        public async Task GetUserTicketsAsync_WhenUserHasNoTickets_ReturnsEmptyFirstPage()
        {
            // Arrange
            supportTicketRepository.Setup(repository => repository.CountByUserIdAsync(UserId)).ReturnsAsync(0);
            supportTicketRepository.Setup(repository => repository.GetByUserIdAsync(UserId, PageConstants.SupportTicketsPageSize, 0))
                .ReturnsAsync(new List<SupportTicket>());

            // Act
            PagedResultDto<SupportTicketListItemDto> result = await supportTicketService.GetUserTicketsAsync(UserId, 5);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(1));
                Assert.That(result.TotalCount, Is.Zero);
                Assert.That(result.Items, Is.Empty);
            });
        }

        [Test]
        public async Task GetDetailsAsync_WhenTicketIsFoundForUser_ReturnsTicketAndAdminResponse()
        {
            // Arrange
            SupportTicket ticket = CreateTicket();
            supportTicketRepository.Setup(repository => repository.GetByIdAsync(UserId, TicketId)).ReturnsAsync(ticket);

            // Act
            SupportTicketDetailsDto? result = await supportTicketService.GetDetailsAsync(UserId, TicketId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Title, result.Description, result.Status, result.CreatedOn, result.AdminResponse),
                Is.EqualTo((ticket.Id, ticket.Title, ticket.Description, ticket.Status, ticket.CreatedOn, ticket.AdminResponse)));
        }

        [Test]
        public async Task GetDetailsAsync_WhenTicketIsNotFoundForUser_ReturnsNull()
        {
            // Arrange
            supportTicketRepository.Setup(repository => repository.GetByIdAsync(UserId, TicketId)).ReturnsAsync((SupportTicket?)null);

            // Act
            SupportTicketDetailsDto? result = await supportTicketService.GetDetailsAsync(UserId, TicketId);

            // Assert
            Assert.That(result, Is.Null);
            supportTicketRepository.Verify(repository => repository.GetByIdAsync(UserId, TicketId), Times.Once);
        }

        [TestCase(2, 2, SupportTicketStatus.InProgress)]
        [TestCase(0, 1, SupportTicketStatus.InProgress)]
        [TestCase(int.MaxValue, 3, SupportTicketStatus.InProgress)]
        [TestCase(1, 1, null)]
        public async Task GetAllTicketsAsync_PassesStatusFilterAndReturnsValidPageWithOwnerEmail(
            int requestedPage, int expectedPage, SupportTicketStatus? status)
        {
            // Arrange
            int pageSize = PageConstants.SupportTicketsPageSize;
            int totalCount = pageSize * 2 + 1;
            int skip = (expectedPage - 1) * pageSize;
            SupportTicket ticket = CreateTicket();
            supportTicketRepository.Setup(repository => repository.CountAllAsync(status)).ReturnsAsync(totalCount);
            supportTicketRepository.Setup(repository => repository.GetAllAsync(pageSize, skip, status))
                .ReturnsAsync(new List<SupportTicket> { ticket });

            // Act
            PagedResultDto<AdminSupportTicketListItemDto> result = await supportTicketService.GetAllTicketsAsync(requestedPage, status);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(expectedPage));
                Assert.That(result.PageSize, Is.EqualTo(pageSize));
                Assert.That(result.TotalCount, Is.EqualTo(totalCount));
                Assert.That(result.Items.Select(item => (item.Id, item.Title, item.UserEmail, item.Status, item.CreatedOn)),
                    Is.EqualTo(new[] { (ticket.Id, ticket.Title, ticket.User.Email, ticket.Status, ticket.CreatedOn) }));
            });
            supportTicketRepository.Verify(repository => repository.CountAllAsync(status), Times.Once);
        }

        [Test]
        public async Task GetAllTicketsAsync_WhenNoTicketsMatch_ReturnsEmptyFirstPage()
        {
            // Arrange
            supportTicketRepository.Setup(repository => repository.CountAllAsync(SupportTicketStatus.Resolved)).ReturnsAsync(0);
            supportTicketRepository.Setup(repository => repository.GetAllAsync(PageConstants.SupportTicketsPageSize, 0, SupportTicketStatus.Resolved))
                .ReturnsAsync(new List<SupportTicket>());

            // Act
            PagedResultDto<AdminSupportTicketListItemDto> result =
                await supportTicketService.GetAllTicketsAsync(5, SupportTicketStatus.Resolved);

            // Assert
            Assert.Multiple(() =>
            {
                Assert.That(result.PageNumber, Is.EqualTo(1));
                Assert.That(result.TotalCount, Is.Zero);
                Assert.That(result.Items, Is.Empty);
            });
        }

        [TestCase("user@example.com", "Please try again.")]
        [TestCase(null, null)]
        public async Task GetDetailsForAdminAsync_WhenTicketIsFound_ReturnsTicketAndOwnerData(
            string? userEmail, string? adminResponse)
        {
            // Arrange
            SupportTicket ticket = CreateTicket();
            ticket.User.Email = userEmail;
            ticket.AdminResponse = adminResponse;
            supportTicketRepository.Setup(repository => repository.GetByIdForAdminAsync(TicketId)).ReturnsAsync(ticket);

            // Act
            AdminSupportTicketDetailsDto? result = await supportTicketService.GetDetailsForAdminAsync(TicketId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That((result!.Id, result.Title, result.Description, result.UserEmail, result.Status, result.CreatedOn, result.AdminResponse),
                Is.EqualTo((ticket.Id, ticket.Title, ticket.Description, userEmail, ticket.Status, ticket.CreatedOn, adminResponse)));
        }

        [Test]
        public async Task GetDetailsForAdminAsync_WhenTicketIsNotFound_ReturnsNull()
        {
            // Arrange
            supportTicketRepository.Setup(repository => repository.GetByIdForAdminAsync(TicketId)).ReturnsAsync((SupportTicket?)null);

            // Act
            AdminSupportTicketDetailsDto? result = await supportTicketService.GetDetailsForAdminAsync(TicketId);

            // Assert
            Assert.That(result, Is.Null);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public async Task EditAsync_WhenIdIsInvalid_ReturnsNotFoundWithoutSaving(int id)
        {
            // Arrange
            AdminSupportTicketEditDto dto = new() { Id = id, Status = SupportTicketStatus.Resolved };

            // Act
            SupportTicketEditResult result = await supportTicketService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(SupportTicketEditResult.NotFound));
            supportTicketRepository.Verify(repository => repository.UpdateAsync(
                It.IsAny<int>(), It.IsAny<SupportTicketStatus>(), It.IsAny<string?>()), Times.Never);
        }

        [TestCase(-1)]
        [TestCase(int.MaxValue)]
        public async Task EditAsync_WhenStatusIsUndefined_ReturnsInvalidStatusWithoutSaving(int status)
        {
            // Arrange
            AdminSupportTicketEditDto dto = new() { Id = TicketId, Status = (SupportTicketStatus)status };

            // Act
            SupportTicketEditResult result = await supportTicketService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(SupportTicketEditResult.InvalidStatus));
            supportTicketRepository.Verify(repository => repository.UpdateAsync(
                It.IsAny<int>(), It.IsAny<SupportTicketStatus>(), It.IsAny<string?>()), Times.Never);
        }

        [Test]
        public async Task EditAsync_WhenResponseExceedsLengthLimit_ReturnsResponseTooLongWithoutSaving()
        {
            // Arrange
            AdminSupportTicketEditDto dto = new()
            {
                Id = TicketId, Status = SupportTicketStatus.Resolved,
                AdminResponse = new string('a', SupportTicketValidationConstants.AdminResponseMaxLength + 1)
            };

            // Act
            SupportTicketEditResult result = await supportTicketService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(SupportTicketEditResult.ResponseTooLong));
            supportTicketRepository.Verify(repository => repository.UpdateAsync(
                It.IsAny<int>(), It.IsAny<SupportTicketStatus>(), It.IsAny<string?>()), Times.Never);
        }

        [TestCase(SupportTicketStatus.New, null, null)]
        [TestCase(SupportTicketStatus.InProgress, "", null)]
        [TestCase(SupportTicketStatus.Resolved, "   ", null)]
        [TestCase(SupportTicketStatus.Resolved, "  Please try again.  ", "Please try again.")]
        public async Task EditAsync_WhenInputIsValid_SavesStatusAndNormalizedResponse(
            SupportTicketStatus status, string? response, string? expectedResponse)
        {
            // Arrange
            AdminSupportTicketEditDto dto = new() { Id = TicketId, Status = status, AdminResponse = response };
            supportTicketRepository.Setup(repository => repository.UpdateAsync(TicketId, status, expectedResponse)).ReturnsAsync(true);

            // Act
            SupportTicketEditResult result = await supportTicketService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(SupportTicketEditResult.Success));
            supportTicketRepository.Verify(repository => repository.UpdateAsync(TicketId, status, expectedResponse), Times.Once);
        }

        [Test]
        public async Task EditAsync_WhenResponseIsAtLengthLimit_SavesSuccessfully()
        {
            // Arrange
            string response = new('a', SupportTicketValidationConstants.AdminResponseMaxLength);
            AdminSupportTicketEditDto dto = new() { Id = TicketId, Status = SupportTicketStatus.Resolved, AdminResponse = response };
            supportTicketRepository.Setup(repository => repository.UpdateAsync(TicketId, SupportTicketStatus.Resolved, response)).ReturnsAsync(true);

            // Act
            SupportTicketEditResult result = await supportTicketService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(SupportTicketEditResult.Success));
            supportTicketRepository.Verify(repository => repository.UpdateAsync(TicketId, SupportTicketStatus.Resolved, response), Times.Once);
        }

        [Test]
        public async Task EditAsync_WhenRepositoryCannotFindTicket_ReturnsNotFound()
        {
            // Arrange
            AdminSupportTicketEditDto dto = new()
            {
                Id = TicketId, Status = SupportTicketStatus.Resolved, AdminResponse = "  Please try again.  "
            };
            supportTicketRepository.Setup(repository => repository.UpdateAsync(TicketId, SupportTicketStatus.Resolved, "Please try again."))
                .ReturnsAsync(false);

            // Act
            SupportTicketEditResult result = await supportTicketService.EditAsync(dto);

            // Assert
            Assert.That(result, Is.EqualTo(SupportTicketEditResult.NotFound));
            supportTicketRepository.Verify(repository => repository.UpdateAsync(TicketId, SupportTicketStatus.Resolved, "Please try again."), Times.Once);
        }

        private static SupportTicket CreateTicket()
        {
            return new SupportTicket
            {
                Id = TicketId, UserId = UserId, User = new IdentityUser { Id = UserId, Email = "user@example.com" },
                Title = "Broken link", Description = "The website will not open.",
                Status = SupportTicketStatus.InProgress, AdminResponse = "Please try again.",
                CreatedOn = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc)
            };
        }
    }
}
