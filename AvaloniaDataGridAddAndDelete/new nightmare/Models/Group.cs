using System;
using System.Collections.Generic;

namespace new_nightmare.Models;

public partial class Group
{
    public int GroupId { get; set; }

    public string? GroupName { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
