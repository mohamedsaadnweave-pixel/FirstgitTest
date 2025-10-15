using Microsoft.Data.SqlClient;
using System.Data;

namespace EmedicineBack.Models
{
    public class DAL
    {


        public Response register(User user, SqlConnection conn)
        {
            Response response = new Response ();
            SqlCommand cd = new SqlCommand("sp_regiester", conn);
            cd.CommandType = CommandType.StoredProcedure;
            cd.Parameters.AddWithValue("@FirstName", user.FirstName);


            return response;
        }
    }
}
