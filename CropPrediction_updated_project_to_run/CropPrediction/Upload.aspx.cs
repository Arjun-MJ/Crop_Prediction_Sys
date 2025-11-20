using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CropPrediction
{
    public partial class Upload : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void upload_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(ConfigurationManager.AppSettings["Constr"]);
            if (FileUpload1.HasFile)

            {

                if (Path.GetExtension(FileUpload1.FileName).Equals(".xlsx"))
                {

                    string path = FileUpload1.FileName;

                    FileUpload1.SaveAs(Server.MapPath(@".\upload\") + FileUpload1.FileName);

                    string filePath = string.Empty;
                    string fileExt = string.Empty;


                    filePath = Server.MapPath(@".\upload\") + FileUpload1.FileName; //get the path of the file  
                    fileExt = Path.GetExtension(filePath); //get the file extension  
                    if (fileExt.CompareTo(".xls") == 0 || fileExt.CompareTo(".xlsx") == 0)
                    {
                        try
                        {
                            DataTable dtExcel = new DataTable();
                            dtExcel = ReadExcelFromSpire(filePath, fileExt);
                            try
                            {
                                con.Open();
                                for (int j = 0; j < dtExcel.Rows.Count; j++)
                                {
                                    string query = "insert into cpnewdataset values(";
                                    for (int i = 0; i < dtExcel.Columns.Count; i++)
                                    {
                                        query = query + "'" + dtExcel.Rows[j][i].ToString() + "',";
                                            //,'" + dtExcel.Rows[j][1].ToString() + "','" + dtExcel.Rows[j][2].ToString() + "','" + dtExcel.Rows[j][3].ToString() + "','" + dtExcel.Rows[j][4].ToString() + "','" + dtExcel.Rows[j][5].ToString() + "','" + dtExcel.Rows[j][6].ToString() + "')";
                                    }
                                    query = query.Substring(0, query.Length - 1);
                                    query = query + ")";
                                    MySqlCommand cmd1 = new MySqlCommand(query, con);
                                    cmd1.ExecuteNonQuery();
                                }
                              


                            }
                            catch (Exception ex)
                            {

                            }
                            finally
                            {
                                con.Close();
                            }

                    }
                        catch (Exception ex)
                        {

                        }
                        finally
                        {

                        }
                    }
                }
            }
        }



        public DataTable ReadExcelFromSpire(string fileName, string fileExt)
        {
            System.Data.DataTable dataTable = new DataTable();
            //Create a new workbook
            Spire.Xls.Workbook workbook = new Spire.Xls.Workbook();
            //Load a file and imports its data
            workbook.LoadFromFile(fileName);
            //Initialize worksheet
            Spire.Xls.Worksheet sheet = workbook.Worksheets[0];
            // get the data source that the grid is displaying data for
            dataTable = sheet.ExportDataTable();
            return dataTable;
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection(ConfigurationManager.AppSettings["Constr"]);

            con.Open();
            try
            {
                string query = "delete from cpnewdataset";
                // string query = "Select * From soilinfo Where Location = '" + Location.Value + "' AND Acre = '" + land.Value + "' AND SoilName = '" + soil.Value + "' ";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.ExecuteNonQuery();
            }
            catch
            {

            }
            Label1.Text = "Data has been Cleared";
        }
    }

}