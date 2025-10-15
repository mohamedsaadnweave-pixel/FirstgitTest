using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EmedicineBack.Models;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
namespace EmedicineBack.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {

        private readonly IConfiguration _configuraiton;

       public UsersController(IConfiguration configuraiton)
        {
            _configuraiton = configuraiton;
        }
        [HttpPost]
        [Route("registration")]
        public Response register(User users)
        {
            Response response = new Response();
            SqlConnection

            return response;
        }

        

    }

}
