using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace API.Models.DTOs
{
    public class SkuInventoryDto
    {
        public int Id { get; set; }
        public required DateTime SnapshotDate { get; set; }
        public required string Material { get; set; }
        public required string PlantID { get; set; }
        [Column("Unrestricted Stock")]
        public double? UnrestrictedStock { get; set; }
        [Column("Stock In Transit")]
        public double? StockInTransit { get; set; }
        [Column("Restricted Use Stock")]
        public double? RestrictedUseStock { get; set; }
        [Column("Blocked Stock")]
        public double? BlockedStock { get; set; }
        [Column("Stock In Inspection")]
        public double? StockInInspection { get; set; }
        [Column("Total Stock")]
        public required double TotalStock { get; set; }
    }
}