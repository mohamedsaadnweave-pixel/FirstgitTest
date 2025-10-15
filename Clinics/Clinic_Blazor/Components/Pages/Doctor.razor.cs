
using Microsoft.AspNetCore.Components;
using Clinics.Models;
using Clinic_Blazor.Services;

namespace Clinic_Blazor.Components.Pages
{
    public partial class Doctor
    {
        [Inject]
        public IDoctorsTBLServices doctorsTBLServices { get; set; }
        public IEnumerable<DoctorsTbl> DoctorsTbls { get; set; }
       // private List<Doctor> Doctors { get; set; } = new List<Doctor>();
        protected override async Task OnInitializedAsync()
        {
            DoctorsTbls = (await doctorsTBLServices.GetDoctors()).ToList();
        }
    }
}
