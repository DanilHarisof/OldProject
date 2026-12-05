using System;
using System.Collections.Generic;

namespace new_nightmare.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string Fio { get; set; } = null!;

    public DateOnly? Birthday { get; set; }

    public int AvgMark { get; set; }

    public int GroupId { get; set; }

    public virtual Group Group { get; set; } = null!;
}
