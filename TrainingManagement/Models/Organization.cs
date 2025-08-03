using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TrainingManagement.Models;

public partial class Organization
{
    public int OrganizationId { get; set; }
    [Required(ErrorMessage = "Orgnisation name is required")]
    public string? OrganisationName { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
