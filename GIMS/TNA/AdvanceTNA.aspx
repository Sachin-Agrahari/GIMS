<%@ Page Language="C#" AutoEventWireup="true" Inherits="TNA_AdvanceTNA" Codebehind="AdvanceTNA.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Src="AdvanceTNA_UC.ascx" TagName="AdvanceTNA_UC" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style>
        .CheckBox {
            font-family: Calibri;
            font-size: 12px;
        }

        .TdHead {
            font-family: Calibri;
            font-size: 12px;
        }

        .TxtNormal {
            font-family: Calibri;
            font-size: 12px;
            width: 80px;
        }

        .auto-style1 {
            width: 84px;
        }

        .auto-style3 {
            font-family: Calibri;
            font-size: 12px;
            width: 98px;
        }

        .auto-style4 {
            font-family: Calibri;
            font-size: 12px;
            width: 67px;
        }

        .auto-style5 {
            width: 59px;
        }

        .auto-style6 {
            font-family: Calibri;
            font-size: 12px;
            width: 77px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
  
        <center>
            <h2> TNA Activity
            </h2>
            <table border="1" cellSpacing="0">
               
                <tr><td>
        <uc1:AdvanceTNA_UC ID="AdvanceTNA_UC1" runat="server" />
                </td></tr></table>
            </center>
    </form>


</body>
</html>
