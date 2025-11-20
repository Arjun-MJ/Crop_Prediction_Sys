<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="prediction.aspx.cs" Inherits="CropPrediction.prediction" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Crop Prediction</title>
    <script src="https://www.gstatic.com/charts/loader.js"></script>
    <style>
        table {
            border-collapse: collapse;
            width: 100%;
            margin-top: 20px;
        }

        th, td {
            text-align: left;
            padding: 8px;
            border: 1px solid #ddd;
        }

        th {
            background-color: #f4f4f4;
        }

        /* General GridView styles */
        .grid {
            width: 100%;
            border-collapse: collapse;
            font-family: Arial, sans-serif;
            margin-top: 20px;
        }

            /* Table header styling */
            .grid th {
                background-color: #4CAF50;
                color: white;
                padding: 10px;
                text-align: left;
                position: sticky;
                top: 0;
                z-index: 1;
            }

            /* Regular row styling */
            .grid td {
                padding: 10px;
                border: 1px solid #ddd;
            }

            /* Zebra striping for alternate rows */
            .grid tr:nth-child(even) {
                background-color: #f9f9f9;
            }

            .grid tr:nth-child(odd) {
                background-color: #ffffff;
            }

            /* Row hover effect */
            .grid tr:hover {
                background-color: #f1f1f1;
                cursor: pointer;
            }

        .custom-dropdown {
            padding: 10px 14px;
            border: 1px solid #ccc;
            border-radius: 5px;
            font-size: 16px;
            background-color: #f9f9f9;
            box-shadow: 0px 2px 5px rgba(0,0,0,0.1);
            font-family: Arial, sans-serif;
            color: #333;
            width: 250px;
        }

        #cropInfo {
            background-color: #f0fff0;
            padding: 20px 30px;
            border: 1px solid #c8e6c9;
            border-radius: 8px;
            text-align: left; /* Align content inside box to left */
            max-width: 600px;
            width: 100%;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- Location Dropdown -->
        <!-- Prediction Heading -->
        <h2 style="color: #2e7d32; font-family: Arial, sans-serif;">🌾 Prediction</h2>

        <!-- Styled Dropdown -->
        <div style="margin-left: 20px; margin-top: 10px;">
            <asp:DropDownList
                ID="ddlLocation"
                runat="server"
                AutoPostBack="True"
                OnSelectedIndexChanged="ddlLocation_SelectedIndexChanged"
                CssClass="custom-dropdown" />
        </div>


        <!-- GridView for Data Table -->
        <!-- Scrollable GridView Container -->
        <div style="max-height: 300px; overflow-y: auto; border: 1px solid #ccc; margin-top: 20px;">
            <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="grid">
                <Columns>
                    <asp:BoundField DataField="Crop" HeaderText="Crop Name" />
                    <asp:BoundField DataField="Investment" HeaderText="Investment Per Hectare" />
                    <asp:BoundField DataField="Profit" HeaderText="Profit" />
                    <asp:BoundField DataField="Per_Acre" HeaderText="Seeds Per Acre" />
                    <asp:BoundField DataField="Fetilizers_per_hectare" HeaderText="Fertilizers Per Acre" />
                    <asp:BoundField DataField="Total_Inv" HeaderText="Approx Investment" />
                </Columns>
            </asp:GridView>
        </div>
        <br />

        <!-- Hidden container for chart -->
        <asp:Literal ID="ltScript" runat="server"></asp:Literal>

        <!-- Dynamic Recommendations section -->
        <div style="display: flex; justify-content: center;">
            <div id="cropInfo">
                <h3>📍 Location: <span id="locationName"></span></h3>
                <p><strong>🌱 Crop:</strong> <span id="cropName"></span></p>
                <p><strong>💸 Avg. Investment per Acre:</strong> <span id="avgInvestment"></span></p>
                <p><strong>💰 Avg. Profit per Acre:</strong> <span id="avgProfit"></span></p>
                <p><strong>🌾 Seeds per Hectare:</strong> <span id="seedsPerHectare"></span></p>
                <p><strong>🌿 Fertilizers per Hectare:</strong> <span id="fertilizersPerHectare"></span></p>
                <p><strong>💼 Approx Total Investment:</strong> <span id="totalInvestment"></span></p>
                <p><strong>⚠️ Loss Status:</strong> <span id="lossStatus"></span></p>
            </div>
        </div>


        <div id="chart_div" style="width: 100%; height: 400px;"></div>
        <asp:Literal ID="Literal2" runat="server"></asp:Literal>
        <asp:Literal ID="Literal1" runat="server"></asp:Literal>
        <asp:Label ID="lblBestCrop" runat="server" Font-Bold="true" ForeColor="Green">
            Best Crop for Selected Location (Based on Avg. Profit)
        </asp:Label>
    </form>
</body>
</html>
