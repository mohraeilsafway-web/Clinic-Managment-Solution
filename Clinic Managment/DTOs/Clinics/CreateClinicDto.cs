namespace Clinic_Managment.DTOs.ClinicDTOs
{
    public class CreateClinicDto
    {
        public string Name { get; set; } = default!;
        public string Specialty { get; set; } = default!;
        public string Location { get; set; } = default!;
        public string Phone { get; set; } = default!;
        
    }
}
