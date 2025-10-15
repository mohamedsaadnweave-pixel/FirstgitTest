using Clinic_Blazor.Components.Pages;
using Clinics.Models;

namespace Clinic_Blazor.Services
{
    public interface IDoctorsTBLServices
    {
        Task<IEnumerable<DoctorsTbl>> GetDoctors();
    }
}
