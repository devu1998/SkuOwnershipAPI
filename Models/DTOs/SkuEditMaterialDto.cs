using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.DTOs
{
    public class SkuEditMaterialDto
    {
        public string? Material { get; set; } // required
        [Column("Production Planner")]
        public string? ProductionPlanner { get; set; }
        [Column("DRP Planner")]
        public string? DRPPlanner { get; set; }
        [Column("Demand Planner")]
        public string? DemandPlanner { get; set; }
        public string? Deployer { get; set; }
        [Column("OFA CONTACT FOR CSAs")]
        public string? OfaContactForCsas { get; set; }
        [Column("Tech Packaging")]
        public string? TechPackaging { get; set; }
        [Column("Material QA")]
        public string? MaterialQA { get; set; }
        [Column("MasterData Lead")]
        public string? MasterDataLead { get; set; }
        [Column("ABC Management Comments")]
        public string? ABCManagementComments { get; set; }

        public DateTime LastUpdated { get; set; }
        public string? UpdatedBy { get; set; }
        
    }
}