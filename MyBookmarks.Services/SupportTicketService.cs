using MyBookmarks.Common.Constants;
using MyBookmarks.Common.Constants.Validation;
using MyBookmarks.Common.Enums;
using MyBookmarks.Data.Models;
using MyBookmarks.Data.Repositories.Contracts;
using MyBookmarks.Services.Contracts;
using MyBookmarks.Services.DTOs.Pagination;
using MyBookmarks.Services.DTOs.SupportTicket;
using MyBookmarks.Services.Results;

namespace MyBookmarks.Services
{
    public class SupportTicketService : ISupportTicketService
    {
        private readonly ISupportTicketRepository supportTicketRepository;

        public SupportTicketService(ISupportTicketRepository supportTicketRepository)
        {
            this.supportTicketRepository = supportTicketRepository;
        }

        /// <inheritdoc />
        public async Task CreateAsync(string userId, SupportTicketCreateDto dto)
        {
            SupportTicket ticket = new()
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                UserId = userId,
                CreatedOn = DateTime.UtcNow,
                Status = SupportTicketStatus.New
            };

            await supportTicketRepository.AddAsync(ticket);
        }

        /// <inheritdoc />
        public async Task<PagedResultDto<SupportTicketListItemDto>> GetUserTicketsAsync(string userId, int pageNumber)
        {
            int pageSize = PageConstants.SupportTicketsPageSize;

            int totalCount = await supportTicketRepository.CountByUserIdAsync(userId);

            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
            pageNumber = Math.Clamp(pageNumber, 1, totalPages);

            int skip = (pageNumber - 1) * pageSize;

            List<SupportTicket> tickets = await supportTicketRepository
                .GetByUserIdAsync(userId, pageSize, skip);

            return new PagedResultDto<SupportTicketListItemDto>
            {
                Items = tickets
                    .Select(t => new SupportTicketListItemDto
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Status = t.Status,
                        CreatedOn = t.CreatedOn
                    })
                    .ToList(),

                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <inheritdoc />
        public async Task<SupportTicketDetailsDto?> GetDetailsAsync(string userId, int id)
        {
            SupportTicket? ticket = await supportTicketRepository.GetByIdAsync(userId, id);

            if (ticket == null)
            {
                return null;
            }

            return new SupportTicketDetailsDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                Status = ticket.Status,
                CreatedOn = ticket.CreatedOn,
                AdminResponse = ticket.AdminResponse
            };
        }

        /// <inheritdoc />
        public async Task<PagedResultDto<AdminSupportTicketListItemDto>> GetAllTicketsAsync(int pageNumber, SupportTicketStatus? status = null)
        {
            int pageSize = PageConstants.SupportTicketsPageSize;

            int totalCount = await supportTicketRepository.CountAllAsync(status);

            int totalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / pageSize));
            pageNumber = Math.Clamp(pageNumber, 1, totalPages);

            int skip = (pageNumber - 1) * pageSize;

            List<SupportTicket> tickets = await supportTicketRepository
                .GetAllAsync(pageSize, skip, status);

            return new PagedResultDto<AdminSupportTicketListItemDto>
            {
                Items = tickets
                    .Select(t => new AdminSupportTicketListItemDto
                    {
                        Id = t.Id,
                        Title = t.Title,
                        UserEmail = t.User.Email,
                        Status = t.Status,
                        CreatedOn = t.CreatedOn
                    })
                    .ToList(),

                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        /// <inheritdoc />
        public async Task<AdminSupportTicketDetailsDto?> GetDetailsForAdminAsync(int id)
        {
            SupportTicket? ticket = await supportTicketRepository.GetByIdForAdminAsync(id);

            if (ticket == null)
            {
                return null;
            }

            return new AdminSupportTicketDetailsDto
            {
                Id = ticket.Id,
                Title = ticket.Title,
                Description = ticket.Description,
                UserEmail = ticket.User.Email,
                Status = ticket.Status,
                CreatedOn = ticket.CreatedOn,
                AdminResponse = ticket.AdminResponse
            };
        }

        /// <inheritdoc />
        public async Task<SupportTicketEditResult> EditAsync(AdminSupportTicketEditDto dto)
        {
            if (dto.Id <= 0)
            {
                return SupportTicketEditResult.NotFound;
            }

            if (!Enum.IsDefined(dto.Status))
            {
                return SupportTicketEditResult.InvalidStatus;
            }

            if (dto.AdminResponse?.Length > SupportTicketValidationConstants.AdminResponseMaxLength)
            {
                return SupportTicketEditResult.ResponseTooLong;
            }

            string? adminResponse = null;

            if (!string.IsNullOrWhiteSpace(dto.AdminResponse))
            {
                adminResponse = dto.AdminResponse.Trim();
            }

            bool updated = await supportTicketRepository.UpdateAsync(
                dto.Id, dto.Status, adminResponse);

            if (!updated)
            {
                return SupportTicketEditResult.NotFound;
            }

            return SupportTicketEditResult.Success;
        }
    }
}
