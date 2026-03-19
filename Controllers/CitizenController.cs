using CitizenRegistryApi.DTOs;
using CitizenRegistryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace CitizenRegistryApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CitizenController : ControllerBase
    {
        private readonly CitizenService _citizenService;
        private readonly ILogger<CitizenController> _logger;

        public CitizenController(CitizenService citizenService, ILogger<CitizenController> logger)
        {
            _citizenService = citizenService;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_citizenService.GetAll());
        }

        [HttpGet("{ci}")]
        public IActionResult GetByCi(string ci)
        {
            var citizen = _citizenService.GetByCi(ci);

            if (citizen == null)
                return NotFound("Citizen not found");

            return Ok(citizen);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCitizenDto dto)
        {
            try
            {
                var citizen = await _citizenService.CreateAsync(dto);
                return CreatedAtAction(nameof(GetByCi), new { ci = citizen.CI }, citizen);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating citizen");
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{ci}")]
        public IActionResult Update(string ci, [FromBody] UpdateCitizenDto dto)
        {
            try
            {
                var citizen = _citizenService.Update(ci, dto);
                return Ok(citizen);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating citizen");
                return NotFound(ex.Message);
            }
        }

        [HttpDelete("{ci}")]
        public IActionResult Delete(string ci)
        {
            try
            {
                _citizenService.Delete(ci);
                return Ok("Citizen deleted");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting citizen");
                return NotFound(ex.Message);
            }
        }
    }
}