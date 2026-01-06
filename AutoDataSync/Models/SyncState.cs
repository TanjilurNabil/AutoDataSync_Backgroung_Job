using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDataSync.Models
{
    public class SyncState
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public DateTime LastSyncedAt { get; set; }
    }
}
