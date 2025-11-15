using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace API.Models.DTOs
{
    public class SkuMaterialDto
    {
        public int Id { get; set;  }
        public string? Material { get; set; }
        public string? SKU16 { get; set; }
        [Column("Product Description")]
        public string? ProductDescription { get; set; }
        public string? Business { get; set; }
        public string? Category { get; set; }
        public string? SubCategory { get; set; }
        public string? Segment { get; set; }
        [Column("Product Storage Condition")]
        public string? ProductStorageCondition { get; set; }
        [Column("Pack Type")]
        public string? PackType { get; set; }
        [Column("SAP Last Changed")]
        public string? SAPLastChanged { get; set; }
        [Column("SAP Last Changed By")]
        public string? SAPLastChangedBy { get; set; }
        [Column("SAP Created On")]
        public string? SAPCreatedOn { get; set; }
        [Column("Product Hierarchy")]
        public string? ProductHierarchy { get; set; }
        [Column("Product Delete Flag")]
        public string? ProductDeleteFlag { get; set; }
        [Column("Product BUOM")]
        public string? ProductBUOM { get; set; }
        public double? ProductBaseUnitsPerEach { get; set; }
        public double? ProductBaseUnitsPerCase { get; set; }
        public double? ProductBaseUnitsPerLayer { get; set; }
        public double? ProductBaseUnitsPerPallet { get; set; }
        public string? ProductSalesUOM { get; set; }
        public double? ProductBaseUnitsPerSalesUnit { get; set; }
        public double? ProductCasesPerLayer { get; set; }
        public double? ProductCasesPerPallet { get; set; }
        public double? ProductLayersPerPallet { get; set; }
        public double? ProductSalesLength { get; set; }
        public double? ProductSalesWidth { get; set; }
        public double? ProductSalesHeight { get; set; }
        public string? ProductDimensionUOM { get; set; }
        public double? ProductSalesVolume { get; set; }
        public string? ProductVolumeUOM { get; set; }
        public double? ProductSalesGrossWeight { get; set; }
        public double? ProductSalesNetWeight { get; set; }
        public string? ProductWeightUoM { get; set; }
        public double? ProductMaxStorageTime { get; set; }
        public string? ProductStorageTimeUoM { get; set; }
        public double? ProductTotalShelfLife { get; set; }
        public double? ProductMinRemShelfLife { get; set; }
        public double? IncubationPeriod { get; set; }
        public string? CorporateBrand { get; set; }
        public string? BrandDenomination { get; set; }
        public double? ProductSalvageDaysBeforeExpiration { get; set; }
        public string? StackabilityFactor { get; set; }
        
        

    }
}