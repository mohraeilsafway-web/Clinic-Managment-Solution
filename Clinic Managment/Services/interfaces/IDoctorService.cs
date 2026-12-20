using Clinic_Managment.DTOs.ClinicDTOs;
using Clinic_Managment.DTOs.Doctors;

namespace Clinic_Managment.Services.interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDto>> GetAllAsync(CancellationToken ct = default);
        Task<DoctorDto?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<DoctorDto> CreateAsync(CreateDoctorDto createDoctorDto, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id, UpdateDoctorDto updateDoctorDto, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
