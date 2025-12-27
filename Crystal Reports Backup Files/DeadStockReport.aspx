<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_DeadStock_DeadStockReport" Codebehind="DeadStockReport.aspx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="DeadStock_UC.ascx" TagName="DeadStock_UC" TagPrefix="uc1" %>
<%@ Register Src="../../../TNA/FillterWebControl.ascx" TagName="FillterWebControl" TagPrefix="uc2" %>

<!DOCTYPE html>



<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div>
            <center>
            <table style="width:100%">
          <tr><td>
              <uc2:FillterWebControl ID="FillterWebControl1" runat="server" />
              </td></tr>
                <tr><td style="text-align:center">
                       <asp:Button ID="btn_Show" runat="server" Text="Show" OnClick="btn_Show_Click" BorderStyle="Ridge"  />

                    </td></tr>

                
            </table>
                 <uc1:DeadStock_UC ID="DeadStock_UC1" runat="server" Visible="false" />   
                </center>
        </div>



    </form>
</body>
</html>
