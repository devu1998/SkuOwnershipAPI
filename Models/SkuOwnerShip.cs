using System;
using System.Collections.Generic;
using System.Linq;
using System.ComponentModel.DataAnnotations.Schema;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;

namespace API.Models
{
    [Table("OWN_tblSKUOwnership", Schema = "dbo")]
    [Keyless]
    public class SkuOwnerShip
    {
        // public int Id { get; set; }
        public required string Material { get; set; }
        public string? SKU16 { get; set; }
        public string? SupplyLogonID { get; set; }
        public string? DemandLogonID { get; set; }
        public string? DeployLogonID { get; set; }
        public string? MasterDataLeadLogonID { get; set; }
        public string? TechPackagingLogonID { get; set; }
        public string? MaterialQALogonID { get; set; }
        public string? DeployContactLogonID { get; set; }
        public double ForecastQuantity { get; set; }
        public double InvQuantity { get; set; }
        public string? ABCComments { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string? DRPPlanner { get; set; }
        public string? DemandMgmt { get; set; }


    }
}