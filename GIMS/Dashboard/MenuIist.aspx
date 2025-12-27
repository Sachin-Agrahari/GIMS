<%@ Page Language="C#" AutoEventWireup="true" Inherits="Dashboard_MenuIist" Codebehind="MenuIist.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link rel="stylesheet" href="assets/css/bootstrap.css" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <link href="assets/css/app.css" rel="stylesheet" />
    <script src="Multiselect/jquery-editable-select.js"></script>
    <link href="Multiselect/jquery-editable-select.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Literal ID="ltrList" runat="server" ></asp:Literal>
           <%-- <div class="row"  >
                <div class="col-md-12  col-sm-12">
                    <h4>Dashboard</h4>
                </div>
                <div class="col-md-2  col-sm-12">
                    <div style="text-align: center;">
                        <img src="../images/business-report-icon-vector-10473600.jpg" style="height: 70px;" />
                    </div>
                    <div style="text-align: center;">
                        <a href="/Dashboard/Dashboard.aspx" target="iframe">Buyer Orders</a>
                    </div>
                </div>
            </div>--%>
        </div>
    </form>
</body>
</html>
