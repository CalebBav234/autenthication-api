using Autenthication.Models;
using Autenthication.Models.Dtos;
using Autenthication.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace Autenthication.Controller
{
    [ApiController]
    [Route("/api/[controller]")]
    public class HospitalController : ControllerBase
    {
        private readonly IHospitalService _hospitalService;
        public HospitalController(IHospitalService hospitalService)
        {
            _hospitalService = hospitalService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllHospitals()
        {
            IEnumerable<Hospital> items = await _hospitalService.GetAll();
            return Ok(items);

        }
        [HttpGet("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> GetOne(Guid id)
        {
            var hospital = await _hospitalService.Get(id);
            return Ok(hospital);


        }
        [HttpPost]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> CreateHospital([FromBody] CreateHospitalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            var hospital = await _hospitalService.CreateHospital(dto);
            return CreatedAtAction(nameof(GetAllHospitals), new { id = hospital.Id }, hospital);
        }
        [HttpPut("{id:guid}")]
        [Authorize]
        public async Task<IActionResult> UpdateHospital(Guid id, [FromBody] UpdateHospitalDto dto)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }
            var hospital = await _hospitalService.UpdateHospital(id, dto);
            if (hospital == null)
            {
                return NotFound();
            }
            return Ok(hospital);
        }
        [HttpDelete("{id:guid}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> DeleteHospital(Guid id)
        {
            var hospital = await _hospitalService.Get(id);
            if (hospital == null)
            {
                return NotFound();
            }
            await _hospitalService.DeleteHospital(id);
            return NoContent();
        }
        [HttpGet("type1and3")]
        public async Task<IActionResult> GetHospitalsOfType1And3()
        {       
            var hospitals = await _hospitalService.GetAll();
            var filtered = hospitals.Where(h => h.Type == 1 || h.Type == 3);
            return Ok(filtered);
        }
    }
}