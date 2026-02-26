using Halda.Core.Models.Audit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Interface
{
    public interface IAuditLogRepository : IAuditRepository<AuditLog, string>
    {
        
    }
}
