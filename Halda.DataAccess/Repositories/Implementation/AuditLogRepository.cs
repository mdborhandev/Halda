using Halda.Core.Models.Audit;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class AuditLogRepository : AuditBaseRepository<AuditLog, string>, IAuditLogRepository
    {
        public AuditLogRepository(AuditLogDbContext dbContext) : base(dbContext)
        {
            
        }
    }
}
