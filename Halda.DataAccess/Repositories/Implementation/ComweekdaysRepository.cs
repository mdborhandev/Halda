using Halda.Core.Models.Attendance;
using Halda.DataAccess.Persistence;
using Halda.DataAccess.Repositories.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.DataAccess.Repositories.Implementation
{
    public class ComweekdaysRepository : BaseRepository<Comweekdays, string>, IComweekdaysRepository
    {
        public ComweekdaysRepository(HaldaDbContext dbContext) : base(dbContext)
        {

        }
    }
}
