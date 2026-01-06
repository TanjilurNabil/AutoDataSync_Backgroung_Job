using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoDataSync.Models
{
    public class Brand: BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } = String.Empty;

    }
}
