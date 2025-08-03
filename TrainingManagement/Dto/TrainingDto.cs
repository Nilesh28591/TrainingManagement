namespace TrainingManagement.Dto
{
    public class TrainingDto
    {
        public int TrainingId { get; set; }
        public DateTime? TrainingDate { get; set; }
        public string Place { get; set; }
        public string Purpose { get; set; }

        public List<int> SelectedOrganizationIds { get; set; }
        public List<int> SelectedEmployeeIds { get; set; }
    }
}
