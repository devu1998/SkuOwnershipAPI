using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.DTOs
{
    public class SkuContactDto
    {
        public required string OwnerName { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? ManagerName { get; set; }
        public string? ManagerTitle { get; set; }
        public string? ManagerPhone { get; set; }
        public required string LogonID { get; set; }
    }
}