using System;
using System.Collections.Generic;

namespace Avalonia_1.Models;

public partial class User
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? PhoneNumber { get; set; }
}
