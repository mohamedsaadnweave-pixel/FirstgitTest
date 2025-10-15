using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class HrAttendrole
{
    public int Id { get; set; }

    public TimeOnly? Satarttimeattdend { get; set; }

    public TimeOnly? Endstarttimeattend { get; set; }

    public TimeOnly? Starttimeatdepartur { get; set; }

    public TimeOnly? Endtimeatdepartur { get; set; }

    public string? Nameshift { get; set; }
}
