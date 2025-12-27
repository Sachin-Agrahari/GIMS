<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StyleReportExcel.aspx.cs" Inherits="Test_StyleReportExcel" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="../JS/CommnUserControl/CSS/ui.all.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="../JS/CommnUserControl/ui.core.js"></script>
    <script src="../JS/CommnUserControl/ui.progressbar.js"></script>
    <script>

        function updateProgress(value) {
            
            if (value < 100) {
                $("#progressbar").progressbar("value", value);
                $("#lblStatus").text((value).toString() + "%");
            }
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <div id="progressbar" ></div>
            <div id="result"></div>
            <br />
            <asp:Label runat="server" ID="lbldisp" Text="Percentage Completed : " />

        </div>
    </form>
</body>
</html>
