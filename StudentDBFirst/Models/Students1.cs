using System;
using System.Collections.Generic;

namespace StudentDBFirst.Models;

public partial class Students1
{
    public int StudentId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int Age { get; set; }
}
