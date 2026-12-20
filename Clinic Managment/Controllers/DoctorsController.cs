using Clinic_Managment.DTOs.Doctors;
using Clinic_Managment.Services.interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Clinic_Managment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet] // GET BaseUrl/api/doctors
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<DoctorDto>>> GetAll(CancellationToken ct)
        {
            var doctors = await _doctorService.GetAllAsync(ct);
            return Ok(doctors);
        }

        [HttpGet("{id:int}")] // GET BaseUrl/api/doctors/1
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<DoctorDto>> GetById(int id, CancellationToken ct)
        {
            var doctor = await _doctorService.GetByIdAsync(id, ct);
            if (doctor is null)
                return NotFound();

            return Ok(doctor);
        }


        [HttpPost] // POST BaseUrl/api/doctors
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<DoctorDto>> Create(CreateDoctorDto doctorDto, CancellationToken ct)
        {
            var doctor = await _doctorService.CreateAsync(doctorDto, ct);
            return CreatedAtAction(nameof(GetById), new { id = doctor.Id }, doctor);
        }

        [HttpPut("{id:int}")] // PUT BaseUrl/api/doctors/1
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Update(int id, UpdateDoctorDto doctorDto, CancellationToken ct)
        {
            var result = await _doctorService.UpdateAsync(id, doctorDto, ct);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")] // DELETE BaseUrl/api/doctors/1
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> Delete(int id, CancellationToken ct)
        {
            var result = await _doctorService.DeleteAsync(id, ct);
            return result ? NoContent() : NotFound();
        }
    }
}
