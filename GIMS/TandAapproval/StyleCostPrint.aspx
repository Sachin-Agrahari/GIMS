<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_StyleCostPrint"
    Theme="SkinFile" CodeFile="StyleCostPrint.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>
<%@ Register Src="~/TandAapproval/StyleCostPrint.ascx" TagPrefix="uc1" TagName="StyleCostPrint" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <%--<link rel="stylesheet" type="text/css" href="css/NewStyle.css" />--%>
    <title>Untitled Page</title>
    <%--<link rel="stylesheet" type="text/css" href="css/WebResource_006.css" />--%>
    <style type="text/css">
        .styleCL {
            text-align: Left;
            font-family: Raavi;
            font-size: small;
            padding-left: 10px;
        }

        .styleCLR {
            font: normal 11px Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            border: 1px solid #000000;
            padding: 1px;
            color: Black;
            text-align: left;
        }

        .loading {
            background-color: #eeeefd;
            height: 100%;
            width: 100%;
            text-align: Left;
        }

            .loading img {
                margin-top: 120px;
                height: 33px;
            }

        .Display {
            display: none;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.7;
        }
    </style>
    <style type="text/css">
        .style1 {
            border: 1px solid #000000;
            padding: 1px;
        }

        .style2 {
            border: 1px solid #000000;
            padding: 1px;
            color: #000000;
            background-color: #F9F9F9;
        }

        .style15 {
            text-align: left;
            width: 83px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" style="padding: 5px">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div style="float: right; padding-right: 30px">
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" />
            &nbsp;
             <asp:ImageButton ID="img_ShippedDetails" Height="22px" Width="22px" runat="server" OnClick="img_ShippedDetails_Click" ImageUrl="~/TandAapproval/images/DetailImage.jpg" />
            &nbsp;
            <asp:ImageButton ID="img_OCR" Height="22px" Width="22px" runat="server" ImageUrl="~/TandAapproval/images/Copy.jpg" OnClick="img_OCR_Click" />
        </div>

        <uc1:StyleCostPrint runat="server" ID="StyleCostPrint1" />

        <br />

        <asp:GridView ID="DataGrid1" runat="server" AutoGenerateColumns="true" Visible="false">
        </asp:GridView>

    </form>


</body>
</html>
