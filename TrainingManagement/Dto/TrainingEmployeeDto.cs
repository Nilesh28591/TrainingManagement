namespace TrainingManagement.Dto
{
    public class TrainingEmployeeDto
    {
        public int TrainingId { get; set; }  // 0 for add, >0 for edit
        public DateTime TrainingDate { get; set; }
        public string Place { get; set; }
        public string Purpose { get; set; }
        public List<int> SelectedEmployeeIds { get; set; }
        public string? EnployeeName { get; set; }
        public string? EmployeeEmail { get; set; }
        public string? OrganisationName { get; set; }
    }
}
