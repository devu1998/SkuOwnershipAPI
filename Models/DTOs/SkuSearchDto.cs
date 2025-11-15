using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.DTOs
{
    public class SkuSearchDto
    {
        public int? Id { get; set;  }
        public string? BusinessId { get; set; }
        public string? Business { get; set; }
        public string? SubCategoryID { get; set; }
        public string? SubCategory { get; set; }
        public string? SegmentID { get; set; }
        public string? Segment { get; set; }
        public string? SKU16 { get; set; }
        public string? MaterialDescription { get; set; }
        [Column("Demand Planner")]
        public string? DemandPlanner { get; set; }
        public string? Material { get; set; }
        [Column("Production Planner")]
        public string? ProductionPlanner { get; set; }
        [Column("DRP Planner")]
        public string? DRPPlanner { get; set; }
        [Column("Deployer Contact")]
        public string? OFAContactForCSAs { get; set; }
        [Column("Material QA")]
        public string? MaterialQA { get; set; }
        [Column("MasterData Lead")]
        public string? MasterDataLead { get; set; }
        [Column("Tech Packaging")]
        public string? TechPackaging { get; set; }
        [Column("Tot Manu Forecast")]
        public double? TotManuForecast { get; set; }
        [Column("Current Inventory")]
        public double? CurrentInventory { get; set; }
        public double? ProductMaxStorageTime { get; set; }
        [Column("Consumer Unit")]
        public string? ConsumerUnit { get; set; }
    }
}