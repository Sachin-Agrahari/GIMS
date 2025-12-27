<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_MatCompleteDet_MatCompleteDetail" CodeFile="MatCompleteDetail.aspx.cs" %>

<%@ Register Src="MatCompleteDetUC.ascx" TagName="MatCompleteDetUC" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title id="Title" runat="server"></title>
</head>
<body>
    <form id="form1" runat="server">
 <%--       <asp:ScriptManager runat="server"></asp:ScriptManager>--%>
            
        
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager> 
        

        <table width="90%">
            <tr>
                <td style="text-align: center; font-weight: 700; font-size:large; color: Gray">
                
                        <asp:Label ID="lblStyle" runat="server" Visible="false"></asp:Label>
                    <asp:Label ID="lbl_KeyNumber" runat="server" Visible="false"></asp:Label>

                    Item :
                   <asp:Label ID="lbl_Item" runat="server"></asp:Label>
                </td>
                <td align="right">
                    <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                        Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
                </td>
            </tr>
        </table>


        <div>
            <uc1:MatCompleteDetUC ID="MatCompleteDetUC1" runat="server" />

        </div>
    </form>
</body>
</html>
