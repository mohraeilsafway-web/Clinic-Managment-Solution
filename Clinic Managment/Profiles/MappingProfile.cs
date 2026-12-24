using AutoMapper;
using Clinic_Managment.DTOs.ClinicDTOs;
using Clinic_Managment.DTOs.Doctors;
using Clinic_Managment.DTOs.Patients;
using Clinic_Managment.Entities;

namespace Clinic_Managment.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapClinic();
            MapDoctor();
            MapPatient();
        }
        private void MapClinic()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();

        }
        private void MapDoctor()
        {
            CreateMap<Doctor, DoctorDto>()
                .ForMember(dest => dest.ClinicName, opt => opt.MapFrom(src => src.Clinic.Name))
                .ForMember(dest => dest.Title, opt => opt.MapFrom(src => src.Title.ToString()));

            CreateMap<CreateDoctorDto, Doctor>();

            CreateMap<UpdateDoctorDto, Doctor>();
        }
        private void MapPatient()
        {
            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto, Patient>();
            CreateMap<UpdatePatientDto, Patient>();
        }
    }
}
