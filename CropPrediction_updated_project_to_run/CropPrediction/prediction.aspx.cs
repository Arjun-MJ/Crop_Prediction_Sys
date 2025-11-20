using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MySql.Data.MySqlClient;

namespace CropPrediction
{
	public partial class prediction : System.Web.UI.Page
	{

        string conStr = ConfigurationManager.AppSettings["Constr"];

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadLocations();
        }

        private void LoadLocations()
        {
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = "SELECT DISTINCT Location FROM cpnewdataset";
                MySqlCommand cmd = new MySqlCommand(query, con);
                con.Open();
                ddlLocation.Items.Clear();
                ddlLocation.Items.Add("Select Location");
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    ddlLocation.Items.Add(reader["Location"].ToString());
                }
            }
        }

        protected void ddlLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlLocation.SelectedIndex != 0)
            {
                string selectedLocation = ddlLocation.SelectedValue;
                BindTable(selectedLocation);
                ShowBestCropAndChart(selectedLocation);
            }
        }

        private void BindTable(string location)
        {
            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                string query = "SELECT Crop, Investment, Profit, Per_Acre, Fetilizers_per_hectare, Total_Inv FROM cpnewdataset WHERE Location = @location";
                MySqlCommand cmd = new MySqlCommand(query, con);
                cmd.Parameters.AddWithValue("@location", location);
                MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        private void ShowBestCropAndChart(string location)
        {
            StringBuilder script = new StringBuilder();

            using (MySqlConnection con = new MySqlConnection(conStr))
            {
                // Query for best crop data
                string bestCropQuery = @"
                    SELECT 
                        Crop, 
                        AVG(Investment) AS AvgInvestment, 
                        AVG(Profit) AS AvgProfit, 
                        AVG(Per_Acre) AS SeedsPerHectare, 
                        AVG(Fetilizers_per_hectare) AS FertilizersPerHectare,
                        AVG(Total_Inv) AS TotalInvestment
                    FROM cpnewdataset 
                    WHERE Location = @location 
                    GROUP BY Crop 
                    ORDER BY AvgProfit DESC LIMIT 1";

                MySqlCommand cropCmd = new MySqlCommand(bestCropQuery, con);
                cropCmd.Parameters.AddWithValue("@location", location);
                con.Open();
                MySqlDataReader dr = cropCmd.ExecuteReader();

                string crop = "", avgInvestment = "", avgProfit = "", seedsPerHectare = "", fertilizersPerHectare = "", totalInvestment = "";
                bool hasData = false;

                if (dr.Read())
                {
                    hasData = true;
                    crop = dr["Crop"].ToString();
                    avgInvestment = Convert.ToDecimal(dr["AvgInvestment"]).ToString("N2");
                    avgProfit = Convert.ToDecimal(dr["AvgProfit"]).ToString("N2");
                    seedsPerHectare = Convert.ToDecimal(dr["SeedsPerHectare"]).ToString("N2");
                    fertilizersPerHectare = Convert.ToDecimal(dr["FertilizersPerHectare"]).ToString("N2");
                    totalInvestment = Convert.ToDecimal(dr["TotalInvestment"]).ToString("N2");
                }

                dr.Close();

                // Query for chart data
                string chartQuery = "SELECT Crop, Profit FROM cpnewdataset WHERE Location = @location";
                MySqlCommand chartCmd = new MySqlCommand(chartQuery, con);
                chartCmd.Parameters.AddWithValue("@location", location);
                MySqlDataAdapter da = new MySqlDataAdapter(chartCmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Inject JS
                script.AppendLine("<script type='text/javascript'>");
                script.AppendLine("window.onload = function () {");

                if (hasData)
                {
                    script.AppendLine($@"document.getElementById('locationName').innerText = '{location}';
                        document.getElementById('cropName').innerText = '{crop}';
                        document.getElementById('avgInvestment').innerText = '₹{avgInvestment}';
                        document.getElementById('avgProfit').innerText = '₹{avgProfit}';
                        document.getElementById('seedsPerHectare').innerText = '{seedsPerHectare}';
                        document.getElementById('fertilizersPerHectare').innerText = '{fertilizersPerHectare}';
                        document.getElementById('totalInvestment').innerText = '₹{totalInvestment}';
                        document.getElementById('lossStatus').innerText = 'profitable crop ✅';");
                }
                else
                {
                    script.AppendLine("alert('No data available for the selected location.');");
                }

                // Google Chart
                script.AppendLine("google.charts.load('current', { packages: ['corechart'] });");
                script.AppendLine("google.charts.setOnLoadCallback(drawChart);");
                script.AppendLine("function drawChart() {");
                script.AppendLine("var data = google.visualization.arrayToDataTable([['Crop', 'Profit'],");

                foreach (DataRow row in dt.Rows)
                {
                    script.AppendLine("['" + row["Crop"] + "', " + row["Profit"] + "],");
                }

                script.AppendLine("]);");
                script.AppendLine("var options = { title: 'Crop Profit Comparison - " + location + "', legend: { position: 'none' } };");
                script.AppendLine("var chart = new google.visualization.ColumnChart(document.getElementById('chart_div'));");
                script.AppendLine("chart.draw(data, options);");
                script.AppendLine("}");

                script.AppendLine("};</script>");

                ltScript.Text = script.ToString();
            }
        }
    }
}