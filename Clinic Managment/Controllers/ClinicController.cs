using Clinic_Managment.DTOs.ClinicDTOs;
using Clinic_Managment.DTOs.Clinics;
using Clinic_Managment.Services.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Managment.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class ClinicController : ControllerBase
    {
        private readonly IClinicService _clinicService;

        public ClinicController(IClinicService clinicService)
        {
            _clinicService = clinicService;
        }

        [HttpGet] // GET BaseUrl/api/clinics
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDto>>> GetAll(CancellationToken ct)
        {
            var clinics = await _clinicService.GetAllAsync(ct);
            return Ok(clinics);
        }

        [HttpGet("{id:int}")] // GET BaseUrl/api/clinics/1
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDto>> GetById(int id, CancellationToken ct)
        {
            var clinic = await _clinicService.GetByIdAsync(id, ct);
            if (clinic is null)
                return NotFound();

            return Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDto>> Create(CreateClinicDto clinicDto, CancellationToken ct)
        {
            var clinic = await _clinicService.CreateAsync(clinicDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, UpdateClinicDto clinicDto, CancellationToken ct)
        {
            var result = await _clinicService.UpdateAsync(id, clinicDto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> ChangeStatus(int id, UpdateClinicStatusDto clinicStatusDto, CancellationToken ct)
        {
            var result = await _clinicService.ChangeStatusAsync(id, clinicStatusDto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _clinicService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
