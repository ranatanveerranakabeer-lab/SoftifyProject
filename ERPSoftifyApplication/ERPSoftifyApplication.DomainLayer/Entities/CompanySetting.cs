using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERPSoftifyApplication.DomainLayer.Entities
{
    public class CompanySetting
    {
        public int Id { get; set; }                  // PK
        public string CompanyName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;   // optional
        public int TenantId { get; set; }
        public string Phone { get; set; } = string.Empty;     // optional
        public DateTime UpdatedAt { get; set; }     // optional

        // Navigation property: Users belonging to this company
        public ICollection<User> Users { get; set; } = new List<User>();
    }
}
