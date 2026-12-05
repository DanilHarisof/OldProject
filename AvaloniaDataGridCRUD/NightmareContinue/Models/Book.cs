using System;
using System.Collections.Generic;

namespace NightmareContinue.Models;

public partial class Book
{
    public int BookId { get; set; }

    public string? Name { get; set; }

    public string? Author { get; set; }

    public int? Year { get; set; }

    public int? GenreId { get; set; }

    public virtual Genre? Genre { get; set; }
}
