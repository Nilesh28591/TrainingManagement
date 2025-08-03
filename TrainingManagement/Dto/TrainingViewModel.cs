using TrainingManagement.Models;

namespace TrainingManagement.Dto
{
    public class TrainingViewModel
    {
        public int TrainingId { get; set; }
        public DateOnly? TrainingDate { get; set; }
        public string? Place { get; set; }
        public string? Purpose { get; set; }
        public List<TrainingEmployee> TrainingEmployees { get; set; }
        public string OrganizationNames { get; set; }
    }
}
