<%@ Page Language="C#" AutoEventWireup="true" Inherits="ReportView_TAndAView" Codebehind="TAndAView.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>T & A Status</title>
     <style>
    .buttonStyle
    {
    background-color: #ffc080; background-image: none; border-style:solid; border-width:1; border-color: Gray ; border-radius: 5px;
    }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <br />
    <button id="btnPrint" onclick="window.print();" class="buttonStyle">Print</button>
    &nbsp; &nbsp; <asp:Button ID="btnExpertToExcelAll" runat="server" CssClass="buttonStyle"
                            onclick="btnExpertToExcelAll_Click" Text="Export To Excel" />
    <br />
    <br />
    <div>
     <table id="tblReport" runat="server" width="100%">
    <tr>
    <td>
    <asp:Literal ID="litTAStatus" runat="server"></asp:Literal>
    </td>
    </tr>
    </table>
    
    </div>
    </form>
</body>
</html>
