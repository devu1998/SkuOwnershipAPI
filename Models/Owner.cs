using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models
{
    [Table("OWN_tblOwner", Schema = "dbo")]
    public class Owner
    {
        [Key]
        public required string LogonId { get; set; }
        public required string OwnerName { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
}