namespace BILET_04.ViewModels.Employee
{
    public class EmployeeUpdateVM
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public int DesignationId { get; set; }
    }
}
