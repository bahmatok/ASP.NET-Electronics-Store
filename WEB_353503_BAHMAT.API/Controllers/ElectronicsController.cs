using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        public ElectronicsController(IElectronicsService electroniscService)
        {
            _electroniscService = electroniscService;
        }

        [HttpGet("categories/{categoryName?}")]
        public async Task<ActionResult<ResponseData<List<Electronics>>>> GetElectronics(string? categoryName, int pageNo = 1, int pageSize = 3)
        {
            var result = await _electroniscService.GetProductListAsync(categoryName, pageNo, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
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
        public async Task<ActionResult<ResponseData<Electronics>>> PostElectronics(Electronics electronics)
        {
            var result = await _electroniscService.CreateProductAsync(electronics);
            return CreatedAtAction(nameof(GetElectronic), new { id = result.Data.Id }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteElectronics(int id)
        {
            await _electroniscService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}
