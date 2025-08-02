using System;
using System.Collections.Generic;

namespace TrainingManagement.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string? EnployeeName { get; set; }

    public string? EmployeeEmail { get; set; }

    public int? OrganizationId { get; set; }

    public virtual Organization? Organization { get; set; }

    public virtual ICollection<TrainingEmployee> TrainingEmployees { get; set; } = new List<TrainingEmployee>();
}
