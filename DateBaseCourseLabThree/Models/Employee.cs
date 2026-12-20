using System;
using System.Collections.Generic;

namespace DateBaseCourseLabThree.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly? EmploymentDate { get; set; }

    public int EmployeePositionId { get; set; }

    public virtual EmployeePosition EmployeePosition { get; set; } = null!;

    public virtual Teacher? Teacher { get; set; }
}
