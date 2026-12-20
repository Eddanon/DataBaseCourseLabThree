using System;
using System.Collections.Generic;

namespace DateBaseCourseLabThree.Models;

public partial class EmployeePosition
{
    public int EmployeePositionId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
