using System;
using System.Collections.Generic;

namespace TrainingManagement.Models;

public partial class Training
{
    public int TrainingId { get; set; }

    public DateOnly? TrainingDate { get; set; }

    public string? Place { get; set; }

    public string? Purpose { get; set; }

    public virtual ICollection<TrainingEmployee> TrainingEmployees { get; set; } = new List<TrainingEmployee>();
}
