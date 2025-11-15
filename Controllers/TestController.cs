using API.Data.Repositories;
using API.Helpers;
using API.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SkuController : ControllerBase
    {
        private readonly ISkuRepository _repository;

        public SkuController(ISkuRepository repository)
        {
            _repository = repository;
        }

        [HttpGet("home")]
        public async Task<ActionResult<PagedList<SkuHomeViewOutput>>> GetSkuHomeData(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 30
        )
        {
            try
            {

                var skuHomedata = await _repository.GetSkuHomeDataAsync(pageNumber, pageSize);
                return Ok(skuHomedata);
            }
            catch (Exception ex)
            {
                // return StatusCode(500, "Error loading SKU data");
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("material/{materialId}")]
        public async Task<IActionResult> GetMaterialDetails(string materialId)
        {
            try
            {
                var details = await _repository.GetMaterialDetailAsync(materialId);
                return details != null ? Ok(details) : NotFound();
            }
            catch
            {
                return StatusCode(500, "Error loading material details");
            }
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchSku([FromQuery] SkuSearchDto searchParams)
        {
            var results = await _repository.SearchSkuAsync(searchParams);
            return Ok(results);
        }

        [HttpGet("inventory/{materialId}")]
        public async Task<IActionResult> GetInventoryDetails(string materialId)
        {
            Console.WriteLine("material Id", materialId);
            var inventory = await _repository.GetSkuInventoryAsync(materialId);
            return inventory != null ? Ok(inventory) : NotFound();
        }

        [HttpGet("people")]
        public async Task<IActionResult> GetPeopleInfo()
        {
            var peopleInfo = await _repository.GetSkuContactAsync();
            return Ok(peopleInfo);
        }


        [HttpGet("ownernames")]
        public async Task<List<SkuOwnerNameDto>> GetAllOwnerNames()
        {
            return await _repository.GetAllOwnerNamesAsync();
            
        }


        [HttpPut("updateSku/{material}")]
        public async Task<IActionResult> UpdateMaterial(string material, SkuEditMaterialDto skuEditMaterialDto)
        {
            if (skuEditMaterialDto == null || skuEditMaterialDto.Material != material)
            {
                return BadRequest("Invalid data or material mismatch");
            }

            // validate planner fields 
            if (!await ValidatePlanners(skuEditMaterialDto))
            {
                return BadRequest("Invalid planner");
            }

            var result = await _repository.UpdateSkuMaterialAsync(skuEditMaterialDto);

            if (result)
            {
                return Ok();
            }

            return NotFound("An error occured while updating the material");
        }

        private async Task<bool> ValidatePlanners(SkuEditMaterialDto dto)
        {
            var validOwners = await _repository.GetOwnersAsync();
            var validLogonIds = validOwners.Select(o => o.OwnerName).ToList();

            var planners = new[]
            {
                dto.ProductionPlanner,
                dto.DRPPlanner,
                dto.DemandPlanner,
                dto.Deployer,
                dto.OfaContactForCsas,
                dto.TechPackaging,
                dto.MaterialQA,
                dto.MasterDataLead
            }.Where(p => p != null);

            return planners.All(p => validLogonIds.Contains(p!));
        }



        // public async Task<IActionResult> SearchSku([FromQuery] string materialIds)
        // {
        //     try
        //     {
        //         var results = await _repository.SearchSkuAsync(materialIds);
        //         return Ok(results);
        //     }
        //     catch (Exception ex)
        //     {
        //         Console.WriteLine(ex.Message);

        //     }
        // }

        // public TestController(SkuDbContext context)
        // {
        //     _context = context;
        // }

        // [HttpGet("owners")]
        // public async Task<IActionResult> GetOwners()
        // {
        //     var owners = await _context.Owners.Take(10).ToListAsync();
        //     return Ok(owners);
        // }

        // [HttpGet("skus")]
        // public async Task<IActionResult> GetSkus()
        // {
        //     var skus = await _context.SkuOwnerShips.Take(10).ToListAsync();
        //     return Ok(skus);
        // }



        // [HttpGet("SkuDto")]
        // public async Task<IActionResult> GetSkusDto()
        // {
        //     List<SqlParameter> parms = new List<SqlParameter>
        //     {
        //         new SqlParameter { ParameterName = "@Inputparameter", Value =  "1"}
        //     };

        //     var Skudto = await _context.SkuSPTest.FromSqlRaw<SkuHomeDto>("EXEC [usp_TestSkuSp] @Inputparameter", parms.ToArray()).ToListAsync();
        //     return Ok(Skudto);
    }


}
