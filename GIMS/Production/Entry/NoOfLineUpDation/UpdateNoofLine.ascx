<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_Controls_UploadNoOfLine" Codebehind="UpdateNoofLine.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<style type="text/css">
    .ToolTip {
        background-color: #FFFFFF;
        width: 650px;
        height: 190px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }
</style>
 <asp:HiddenField ID="HDDate" runat="server" />
<asp:HiddenField ID="HDCompCode" runat="server" />
<table>
    <tr>        
        <td style="font-family: Calibri">No of Line :
        </td>
        <td>
            <asp:TextBox ID="TxtNofLine" runat="server" Width="30px"></asp:TextBox>
        </td>
        <td style="float: right; text-align: right">
            <asp:Button ID="BtnUpdate" runat="server" Text="Save" Width="63px" Height="25px" OnClick="BtnUpdate_Click" />
            </td>
    </tr>


</table>






