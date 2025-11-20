using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CropPrediction.Sales
{
    public partial class index : System.Web.UI.Page
    {
      
        MySqlConnection con = new MySqlConnection(ConfigurationManager.AppSettings["Constr"]);
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {

                Response.Redirect("../index.aspx");
            }
            if (!Page.IsPostBack)
            {
                Loadcounts();
            }
        }
        private void Loadcounts()
        {
            string sql = "SELECT count(id) FROM tablename;";


            try
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand(sql, con);
                Int32 count = Convert.ToInt32(cmd.ExecuteScalar());
                Label1.Text = Convert.ToString(count);
                cmd.Dispose();
                con.Close();

            }
            catch (Exception ex)
            {

            }

     
        }
    }
}