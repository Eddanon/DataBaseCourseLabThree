using System;
using System.Collections.Generic;

namespace DateBaseCourseLabThree.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<AwardedGrade> AwardedGrades { get; set; } = new List<AwardedGrade>();
}
