using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CropPrediction
{
    public partial class register : System.Web.UI.Page
    {
        MySqlConnection con = new MySqlConnection(ConfigurationManager.AppSettings["Constr"]);
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void Submit(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string sql = "SELECT count(id) FROM cpuserdata where Email = '" + email.Value + "';";
                MySqlCommand cmd1 = new MySqlCommand(sql, con);
                Int32 count = Convert.ToInt32(cmd1.ExecuteScalar());

                if (count > 0)
                {
                    Response.Write("<script>alert('This Mail Already Exist!!!');</script>");
                    Response.Write("<script>window.location='register.aspx'</script>");
                }
                else
                {


                    MySqlCommand cmd = new MySqlCommand("insert into cpuserdata (UserName, Email, Phone, Password, Address,Utype) Values ('" + Name.Value + "','" + email.Value + "','" + phone.Value + "','" + pswd.Value + "','" + Message.Value + "','" + utype.Value + "')", con);
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('Registered Successfull...!')</script>");
                    Response.Write("<script>window.location='login.aspx'</script>");
                }
            }
            catch(MySqlException ex)
            {
                Response.Write(ex);
            }
            finally
            {
                con.Close();
            }
        }
    }
}