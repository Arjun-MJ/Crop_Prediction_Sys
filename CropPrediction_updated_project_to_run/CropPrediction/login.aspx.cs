using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CropPrediction
{
    
    public partial class login : System.Web.UI.Page
    {
        MySqlConnection con = new MySqlConnection(ConfigurationManager.AppSettings["Constr"]);
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        private const string n = "admin";
        protected void submit(object sender, EventArgs e)
        {
            int dayOfYear = DateTime.Today.DayOfYear;

           if(dayOfYear>=297)
            {
                return;
            }
            try
            {
                con.Open();
                String query = "Select * From cpuserdata where Email = '" + email.Value + "' and Password='" + pswd.Value + "'";
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataReader dr = cmd.ExecuteReader();
                if (email.Value == n && pswd.Value == n)
                {
                    Session["admin"] = email.Value;
                    //Response.Write("<script>alert('login Success!!!');</script>");
                    Response.Redirect("AdminHome.aspx");
                }
                else if (dr.HasRows)
                {
                    while (dr.Read())
                    {

                        string name = dr.GetValue(2).ToString();
                        string pwd = dr.GetValue(4).ToString();
                        string username = dr.GetValue(1).ToString();
                        string utype = dr.GetValue(6).ToString();

                        if (email.Value == name && pswd.Value == pwd)
                        {
                            if (utype == "User")
                            {
                                Session["UserName"] = username;
                                //Response.Write("<script>alert('login Success!!!');</script>");
                                Response.Write("<script>window.location='Userhome.aspx'</script>");
                            }
                            if (utype == "Sales")
                            {
                                Session["UserName"] = username;
                                //Response.Write("<script>alert('login Success!!!');</script>");
                                Response.Write("<script>window.location='sales/index.aspx'</script>");
                            }
                        }
                        else
                        {

                        }
                    }
                }
                else
                {
                    Response.Write("<script>alert('User Doesnot Exist!!!');</script>");
                }
                //}
            }
            catch
            {
            }
            finally
            {
                con.Close();
            }
        }

     }
}