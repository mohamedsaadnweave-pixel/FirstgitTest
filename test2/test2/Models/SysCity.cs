using System;
using System.Collections.Generic;

namespace test2.Models;

public partial class SysCity
{
    public int SysCityId { get; set; }

    public string? CityName { get; set; }

    public string? CountryCode { get; set; }

    public string? Latitude { get; set; }

    public string? Longitude { get; set; }

    public virtual ICollection<CodCity> CodCities { get; set; } = new List<CodCity>();
}
