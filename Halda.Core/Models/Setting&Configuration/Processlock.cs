using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Halda.Core.Models.Variable
{
    public class Processlock : BaseModel
    {
        public string? LockType { get; set; }
        public DateOnly? LockDate { get; set; }
        public bool? IsLock { get; set; }

    }
}
