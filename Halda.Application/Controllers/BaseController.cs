using Halda.Core.DTO;
using Halda.Core.Enums;
using Halda.Core.Models.Audit;
using Halda.DataAccess.Persistence;

// Added Usings for Audit Log
using Halda.DataAccess.Repositories;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http; // Explicitly adding for clarity
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json; // For JsonSerializer
using System.Text.Json.Serialization;
using System.Threading.Tasks; // For Task

namespace Halda.Application.Controllers
{
    [ApiExplorerSettings(IgnoreApi = true)]
    public class BaseController : Controller
    {       
        protected readonly IUnitOfWork _uow;
        protected readonly AuditLogDbContext _auditContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public BaseController(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor)
        {
            _uow = unitOfWork;
            _httpContextAccessor = httpContextAccessor;
        }

        public BaseController(IUnitOfWork unitOfWork, AuditLogDbContext auditContext, IHttpContextAccessor httpContextAccessor)
        {
            _uow = unitOfWork;
            _auditContext = auditContext;
            _httpContextAccessor = httpContextAccessor;
        }


        public async Task InsertIntoAuditLog(string tableName, string action, object? oldValues, object? newValues, string? changedColumns = null)
        {
            var userId = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var username = _httpContextAccessor.HttpContext?.User.Identity?.Name;
            var companyId = _httpContextAccessor.HttpContext?.User.FindFirst("CompanyId")?.Value;

            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                WriteIndented = true
            };

            var log = new AuditLog
            {
                TableName = tableName,
                Action = action,
                ChangedAt = DateTime.UtcNow,
                UserId = userId,
                Username = username,
                OldValues = oldValues != null ? JsonSerializer.Serialize(oldValues, options) : null,
                NewValues = newValues != null ? JsonSerializer.Serialize(newValues, options) : null,
                ChangedColumns = changedColumns,
                // CompanyId = companyId // Temporarily commented out. The AuditLog table in the database is missing the CompanyId column. Add the column via a migration and uncomment this line.
            };

            await _auditContext.AddAsync(log); // Add the entity to the audit context
            await _auditContext.SaveChangesAsync();   // Save changes to the AuditLogDbContext
        }


    }
}
