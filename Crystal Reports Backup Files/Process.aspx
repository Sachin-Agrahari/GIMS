<%@ Page Language="C#" AutoEventWireup="true" Inherits="ReportView_Process" Codebehind="Process.aspx.cs" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Production Status</title>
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
    <div>
     <table id="tblReport" runat="server" width="40%" align="center">
     
      <tr>
    <td>
  <button id="btnPrint" onclick="window.print();" class="buttonStyle">Print</button>
    &nbsp; &nbsp; <asp:Button ID="btnExpertToExcelAll" runat="server" CssClass="buttonStyle"
                            onclick="btnExpertToExcelAll_Click" Text="Export To Excel" />
    </td>
    </tr>
    <tr>
    <td>
    &nbsp;
    </td>
    </tr>
     
    <tr>
    <td>
    <table border="1" width="100%" cellspacing="0" cellpadding="3" style="font:normal 12px Arial, Helvetica, sans-serif; color:#000000; border-collapse:collapse;">
        <asp:Literal ID="litProcess" runat="server"></asp:Literal>
    </table> 
    </td>
    </tr>
    </table>
    
    </div>
    </form>
</body>
</html>
