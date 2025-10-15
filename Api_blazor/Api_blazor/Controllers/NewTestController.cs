using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api_blazor.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NewTestController : ControllerBase
    {
        [HttpGet]
        [Route("GetCategories")]
        public JsonResult GetCategories()
        {
            string 
        }
    }
}
