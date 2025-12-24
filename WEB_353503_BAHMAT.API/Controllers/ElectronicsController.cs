using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using WEB_353503_BAHMAT.API.Data;
using WEB_353503_BAHMAT.API.Services.ElectronicsService;
using WEB_353503_BAHMAT.Domain.Entities;
using WEB_353503_BAHMAT.Domain.Models;

namespace WEB_353503_BAHMAT.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ElectronicsController : ControllerBase
    {
        private readonly IElectronicsService _electroniscService;
        private readonly HybridCache _cache;

        public ElectronicsController(IElectronicsService electroniscService, HybridCache cache)
        {
            _electroniscService = electroniscService;
            _cache = cache;
        }

        [HttpGet("categories/{categoryName?}")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseData<ListModel<Electronics>>>> GetElectronics(string? categoryName, int pageNo = 1, int pageSize = 3)
        {
            var cacheKey = $"electronics_{categoryName ?? "all"}_{pageNo}_{pageSize}";
            
            var result = await _cache.GetOrCreateAsync(
                cacheKey,
                async cancellationToken => await _electroniscService.GetProductListAsync(categoryName, pageNo, pageSize),
                options: new HybridCacheEntryOptions
                {
                    Expiration = TimeSpan.FromMinutes(1),
                    LocalCacheExpiration = TimeSpan.FromSeconds(30)
                });
            
            return Ok(result);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<ResponseData<Electronics>>> GetElectronic(int id)
        {
            var result = await _electroniscService.GetProductByIdAsync(id);
            if (!result.Successfull || result.Data == null)
            {
                return NotFound(result.ErrorMessage);
            }
            return Ok(result);
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> PutElectronics(int id, Electronics electronics)
        {
            if (id != electronics.Id)
            {
                return BadRequest("Electronics ID mismatch.");
            }

            await _electroniscService.UpdateProductAsync(id, electronics);
            return NoContent();
        }

        [HttpPost]
        [Authorize(Policy = "admin")]
        public async Task<ActionResult<ResponseData<Electronics>>> PostElectronics(Electronics electronics)
        {
            var result = await _electroniscService.CreateProductAsync(electronics);
            return CreatedAtAction(nameof(GetElectronic), new { id = result.Data.Id }, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "admin")]
        public async Task<IActionResult> DeleteElectronics(int id)
        {
            await _electroniscService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}
