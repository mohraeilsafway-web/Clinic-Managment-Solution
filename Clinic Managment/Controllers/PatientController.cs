using Clinic_Managment.DTOs.Patients;
using Clinic_Managment.Services.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class PatientController : ControllerBase
    {
        private readonly IPatientSevice _patientService;

        public PatientController(IPatientSevice patientService)
        {
            _patientService = patientService;
        }
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PatientDto>>> GetAll(CancellationToken ct)
        {
            var patients = await _patientService.GetAllAsync(ct);
            return Ok(patients);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientDto>> GetById(int id, CancellationToken ct)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            return patient is null ? NotFound() : Ok(patient);
        }


        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDto>> Create(CreatePatientDto patientDto, CancellationToken ct)
        {
            var patient = await _patientService.CreateAsync(patientDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id, UpdatePatientDto patientDto, CancellationToken ct)
        {
            var result = await _patientService.UpdateAsync(id, patientDto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _patientService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
