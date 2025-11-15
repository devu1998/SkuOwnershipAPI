using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using API.Helpers;
using API.Models;
using API.Models.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repositories
{
    public class SkuRepository : ISkuRepository
    {
        private readonly SkuDbContext _context;
        public SkuRepository(SkuDbContext context)
        {
            _context = context;
        }

        public async Task<PagedList<SkuHomeViewOutput>> GetSkuHomeDataAsync(int pageNumber, int pageSize)
        {
            var totalRecords = new SqlParameter
            {
                ParameterName = "@TotalRecords",
                SqlDbType = SqlDbType.Int,
                Direction = ParameterDirection.Output
            };

            var parameters = new[]
            {
                new SqlParameter("@PageNumber", pageNumber),
                new SqlParameter("@PageSize", pageSize),
                totalRecords
            };

            var result = await _context.SkuViewOutput
                .FromSqlRaw<SkuHomeViewOutput>("EXEC [dbo].[spSkuHomeViewTest] @PageNumber, @PageSize, @TotalRecords OUTPUT", parameters)
                .ToListAsync();

            int totalRecordsValue = (int)(totalRecords.Value ?? 0);



            return new PagedList<SkuHomeViewOutput>
            {
                Items = [.. result],
                TotalRecords = totalRecordsValue,
                PageNumber = pageNumber,
                PageSize = pageSize,
            };

            // catch (Exception ex)
            // {
            //     Console.WriteLine(ex.Message);
            //     return new PagedList<SkuHomeViewOutput>
            //     {
            //         Items = new List<SkuHomeViewOutput>(),
            //         PageNumber = pageNumber,
            //         PageSize = pageSize,
            //         TotalRecords = 0
            //     };
            // }

            // Console.WriteLine($"--------------Before return");

            // var Skudto = await _context.SkuHomeView.FromSqlRaw<SkuHomeDto>("EXEC [WEB_vwSKUOwnership]").ToListAsync();
            //     return Skudto;
            // return await _context.Set<SkuHomeDto>().AsNoTracking().ToListAsync();
        }

        public async Task<List<SkuSearchDto>> SearchSkuAsync(SkuSearchDto searchParams)
        {
            var parms = new List<SqlParameter>
            {
                new SqlParameter { ParameterName = "@BusinessId", Value = (object)searchParams.BusinessId! ?? DBNull.Value},
                new SqlParameter { ParameterName = "@Business", Value = (object)searchParams.Business! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@SubCategoryID", Value = (object)searchParams.SubCategoryID! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@SubCategory", Value = (object)searchParams.SubCategory! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@SegmentID", Value = (object)searchParams.SegmentID! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@Segment", Value = (object)searchParams.Segment! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@SKU16", Value = (object)searchParams.SKU16! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@MaterialDescription", Value = (object)searchParams.MaterialDescription! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@DemandPlanner", Value = (object)searchParams.DemandPlanner! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@Material", Value = (object)searchParams.Material! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@ProductionPlanner", Value = (object)searchParams.ProductionPlanner! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@DRPPlanner", Value = (object)searchParams.DRPPlanner! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@DeployerContact", Value = (object)searchParams.OFAContactForCSAs! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@MaterialQA", Value = (object)searchParams.MaterialQA! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@MasterDataLead", Value = (object)searchParams.MasterDataLead! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@TechPackaging", Value = (object)searchParams.TechPackaging! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@TotManuForecast", Value = (object)searchParams.TotManuForecast! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@CurrentInventory", Value = (object)searchParams.CurrentInventory! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@ProductMaxStorageTime", Value = (object)searchParams.ProductMaxStorageTime! ?? DBNull.Value },
                new SqlParameter { ParameterName = "@ConsumerUnit", Value = (object)searchParams.ConsumerUnit! ?? DBNull.Value }
            };

            var Searchdto = await _context.SkuSearch
                .FromSqlRaw("EXEC [dbo].[sp_SearchSkuMaterial] @BusinessId, @Business, @SubCategoryID, @SubCategory, @SegmentID, @Segment, @SKU16, @MaterialDescription, @DemandPlanner, @Material, @ProductionPlanner, @DRPPlanner, @DeployerContact, @MaterialQA, @MasterDataLead, @TechPackaging, @TotManuForecast, @CurrentInventory, @ProductMaxStorageTime, @ConsumerUnit", parms.ToArray())
                .ToListAsync();

            return Searchdto;

        }

        public async Task<List<SkuMaterialDto>> GetMaterialDetailAsync(string materialId)
        {
            Console.WriteLine("Test connection", materialId);
            List<SqlParameter> parms =
            [
                new SqlParameter { ParameterName = "@Inputparameter", Value = materialId }
            ];
            var Skudto = await _context.SkuMaterial.FromSqlRaw<SkuMaterialDto>("EXEC [dbo].[usp_GetSkuMaterialDetails] @Inputparameter", parms.ToArray()).ToListAsync();
            return Skudto;
            // return await _context.Set<SkuMaterialDto>()
            //     .Where(x => x.Material == materialId).ToListAsync();

        }

        public async Task<List<SkuInventoryDto>> GetSkuInventoryAsync(string materialId)
        {
            List<SqlParameter> parms =
            [
                new SqlParameter { ParameterName = "@material", Value = materialId }
            ];
            var Inventorydto = await _context.SkuInventory.FromSqlRaw<SkuInventoryDto>("EXEC [dbo].[spGetSkuInventory] @material", parms.ToArray()).ToListAsync();
            return Inventorydto;
        }



        public async Task<List<SkuContactDto>> GetSkuContactAsync()
        {
            return await _context.SkuContact.FromSqlRaw("EXEC [dbo].[spGetPeopleInfo]").ToListAsync();
        }

        public async Task<bool> UpdateSkuMaterialAsync(SkuEditMaterialDto skuEditMaterialDto)
        {
            

            if (skuEditMaterialDto == null)
            {
                throw new ArgumentNullException(nameof(skuEditMaterialDto));
            }


            var sku = await _context.SkuOwnerShips
                 .FirstOrDefaultAsync(s => s.Material == skuEditMaterialDto.Material);

            if (sku == null)
            {
                return false;
            }
            // Map DTO fields to entity
            sku.SupplyLogonID = skuEditMaterialDto.ProductionPlanner;
            sku.DRPPlanner = skuEditMaterialDto.DRPPlanner;
            sku.DemandLogonID = skuEditMaterialDto.DemandPlanner;
            sku.DeployLogonID = skuEditMaterialDto.Deployer;
            sku.DeployContactLogonID = skuEditMaterialDto.DemandPlanner;
            sku.TechPackagingLogonID = skuEditMaterialDto.TechPackaging;
            sku.MaterialQALogonID = skuEditMaterialDto.MaterialQA;
            sku.MasterDataLeadLogonID = skuEditMaterialDto.MasterDataLead;
            sku.ABCComments = skuEditMaterialDto.ABCManagementComments;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Owner>> GetOwnersAsync()
        {
            return await _context.Owners.ToListAsync();
        }

        public async Task<List<SkuOwnerNameDto>> GetAllOwnerNamesAsync()
        {
            return await _context.Owners
                .Select(u => new SkuOwnerNameDto
                {
                    OwnerName = u.OwnerName
                })
                .ToListAsync();
        }
    }
}