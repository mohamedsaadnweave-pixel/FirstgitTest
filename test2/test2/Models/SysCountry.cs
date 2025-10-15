using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class SysCountry
{
    public int CountryId { get; set; }

    public string CountryCode { get; set; } = null!;

    public string? CountryName { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public virtual ICollection<CodCountry> CodCountries { get; set; } = new List<CodCountry>();
}
