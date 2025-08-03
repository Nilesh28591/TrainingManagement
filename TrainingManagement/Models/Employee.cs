using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }
    [Required(ErrorMessage = "Employee name is required")]
    public string? EnployeeName { get; set; }
    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Invalid email format")]
    public string? EmployeeEmail { get; set; }
    [Required(ErrorMessage = "Organization must be selected")]
    public int? OrganizationId { get; set; }

    public virtual Organization? Organization { get; set; }

    public virtual ICollection<TrainingEmployee> TrainingEmployees { get; set; } = new List<TrainingEmployee>();
}
