using AutoMapper;
using Clinic_Managment.DTOs.ClinicDTOs;
using Clinic_Managment.DTOs.Clinics;
using Clinic_Managment.Entities;
using Clinic_Managment.Exceptions;
using Clinic_Managment.Repository.Interfaces;
using Clinic_Managment.Services.interfaces;

namespace Clinic_Managment.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenaricRepository<Clinic> _clinicRepo;
        private readonly IMapper _mapper;

        public ClinicService (IGenaricRepository<Clinic>clinicRepo, IMapper mapper)
        {
            _clinicRepo = clinicRepo;
            _mapper = mapper;
        }

        public async Task<bool> ChangeStatusAsync(int id, UpdateClinicStatusDto updateClinicStatusDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;
            clinic.IsActive= updateClinicStatusDto.IsActive;


            var result = await _clinicRepo.UpdateAsync(clinic, ct);
            return result > 0;
        }

        public async Task<ClinicDto> CreateAsync(CreateClinicDto createClinicDto, CancellationToken ct = default)
        {
            if (await _clinicRepo.AnyAsync(c => c.Name == createClinicDto.Name))
                throw new ConflictException($"Clinic with name '{createClinicDto.Name}' already exists ");

            var clinic = _mapper.Map<Clinic>(createClinicDto);
             await _clinicRepo.AddAsync(clinic, ct);
            
            return _mapper.Map<ClinicDto>(clinic);


        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var clinic = await  _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            
            var result = await _clinicRepo.DeleteAsync(clinic, ct);
            return result > 0;
        }

        public async Task<IEnumerable<ClinicDto>> GetAllAsync(CancellationToken ct = default)
        {
            var clinics= await _clinicRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<ClinicDto>>(clinics);

        }

        public async Task<ClinicDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
          var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if(clinic is null)
                return null;
            return _mapper.Map<ClinicDto>(clinic);
        }

        public async Task<bool> UpdateAsync(int id, UpdateClinicDto updateClinicDto, CancellationToken ct = default)
        {
            var clinic = await _clinicRepo.GetByIdAsync(id, ct);
            if (clinic is null)
                return false;

            if (await _clinicRepo.AnyAsync(c => c.Name == updateClinicDto.Name && c.Id != id))
                throw new ConflictException($"Clinic with name '{updateClinicDto.Name}' already exists ");

            _mapper.Map(updateClinicDto, clinic);
            var result = await _clinicRepo.UpdateAsync(clinic, ct);
            return result > 0;
        }
    }
}
