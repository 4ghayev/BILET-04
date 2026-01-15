namespace BILET_04.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public int DesignationId { get; set; }
        public Designation? Designation { get; set; }
    }
}
