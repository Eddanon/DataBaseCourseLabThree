using System;
using System.Collections.Generic;

namespace DateBaseCourseLabThree.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string SocialSecurityNumber { get; set; } = null!;

    public int ClassId { get; set; }

    public virtual ICollection<AwardedGrade> AwardedGrades { get; set; } = new List<AwardedGrade>();

    public virtual Class Class { get; set; } = null!;
}
