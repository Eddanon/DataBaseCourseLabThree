using System;
using System.Collections.Generic;

namespace DateBaseCourseLabThree.Models;

public partial class Teacher
{
    public int TeacherId { get; set; }

    public int EmployeeId { get; set; }

    public virtual ICollection<AwardedGrade> AwardedGrades { get; set; } = new List<AwardedGrade>();

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual Employee Employee { get; set; } = null!;
}
