using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models;

public partial class Training
{
    public int TrainingId { get; set; }
    [Required(ErrorMessage = "Training Date is required")]
    public DateOnly? TrainingDate { get; set; }
    [Required(ErrorMessage = "Place is required")]
    public string? Place { get; set; }
    [Required(ErrorMessage = "Purpose is required")]
    public string? Purpose { get; set; }

    public virtual ICollection<TrainingEmployee> TrainingEmployees { get; set; } = new List<TrainingEmployee>();
}
