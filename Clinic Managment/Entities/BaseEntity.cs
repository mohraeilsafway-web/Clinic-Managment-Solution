namespace Clinic_Managment.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime CtreatedAt { get; set; } = DateTime.Now;
    }
}
