using AutoMapper;
using Clinic_Managment.DTOs.Patients;
using Clinic_Managment.Entities;
using Clinic_Managment.Exceptions;
using Clinic_Managment.Repository.Interfaces;
using Clinic_Managment.Services.interfaces;

namespace Clinic_Managment.Services.Classes
{
    public class PatientSevice : IPatientSevice
    {
        private readonly IGenaricRepository<Patient> _patientRepo;
        private readonly IMapper _mapper;

        public PatientSevice(IGenaricRepository<Patient> patientRepo, IMapper mapper)
        {
            _patientRepo = patientRepo;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PatientDto>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepo.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<PatientDto>>(patients);
        }

        public async Task<PatientDto?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                return null;

            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<PatientDto> CreateAsync(CreatePatientDto patientDto, CancellationToken ct = default)
        {
            if (await _patientRepo.AnyAsync(p => p.Phone == patientDto.Phone, ct))
                throw new ConflictException($"A patient with phone number {patientDto.Phone} already exists.");

            var patient = _mapper.Map<Patient>(patientDto);
            await _patientRepo.AddAsync(patient, ct);
            return _mapper.Map<PatientDto>(patient);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                return false;

            return await _patientRepo.DeleteAsync(patient, ct) > 0;
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDto patientDto, CancellationToken ct = default)
        {
            var patient = await _patientRepo.GetByIdAsync(id, ct);
            if (patient is null)
                return false;

            if (await _patientRepo.AnyAsync(p => p.Phone == patientDto.Phone && p.Id != id, ct))
                throw new ConflictException($"A patient with phone number {patientDto.Phone} already exists.");

            _mapper.Map(patientDto, patient);
            return await _patientRepo.UpdateAsync(patient, ct) > 0;
        }
    }
}

