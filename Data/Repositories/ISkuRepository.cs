using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Helpers;
using API.Models;
using API.Models.DTOs;

namespace API.Data.Repositories
{
    public interface ISkuRepository
    {


        // Task<List<SkuHomeDto>> GetSkuHomeDataAsync();
        Task<PagedList<SkuHomeViewOutput>> GetSkuHomeDataAsync(int pageNumber, int pageSize);
        Task<List<SkuSearchDto>> SearchSkuAsync(SkuSearchDto searchParams);
        Task<List<SkuMaterialDto>> GetMaterialDetailAsync(string materialId);
        Task<List<SkuInventoryDto>> GetSkuInventoryAsync(string materialId);
        Task<List<SkuContactDto>> GetSkuContactAsync();
        Task<bool> UpdateSkuMaterialAsync(SkuEditMaterialDto skuEditMaterialDto);

        Task<List<SkuOwnerNameDto>> GetAllOwnerNamesAsync();
        Task<List<Owner>> GetOwnersAsync();
        
    }
}