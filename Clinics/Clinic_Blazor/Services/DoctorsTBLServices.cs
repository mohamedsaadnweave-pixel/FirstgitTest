using Clinic_Blazor.Components.Pages;
using Clinics.Models;
using System.Net.Http.Json;


namespace Clinic_Blazor.Services
{
    public class DoctorsTBLServices : IDoctorsTBLServices
    {
        private readonly HttpClient httpClient;
        public DoctorsTBLServices(HttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IEnumerable<DoctorsTbl>> GetDoctors()
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<DoctorsTbl>> GetDoctorsTbls()
        {
            return await HttpClient.GetJsoneAsync<DoctorsTbl[]>("api/DoctorsTbls");
        }
    }
}
//
