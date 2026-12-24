using Clinic_Managment.Entities.Enums;

namespace Clinic_Managment.DTOs.Patients
{
    public class PatientDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;

        public string Phone { get; set; } = default!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = default!;
    }
}
