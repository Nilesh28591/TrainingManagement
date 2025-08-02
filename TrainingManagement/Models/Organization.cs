using System;
using System.Collections.Generic;

namespace TrainingManagement.Models;

public partial class Organization
{
    public int OrganizationId { get; set; }

    public string? OrganisationName { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
