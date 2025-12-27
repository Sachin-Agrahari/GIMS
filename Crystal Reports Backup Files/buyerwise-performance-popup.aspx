<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="true" Inherits="TandAapproval_Popup_buyerwise_performance_popup" Codebehind="buyerwise-performance-popup.aspx.cs" %>
<%@ Register Src="~/TandAapproval/Controls/ViewSketch.ascx" TagPrefix="uc1" TagName="ViewSketch" %>
<%@ Register Src="~/TandAapproval/Controls/Style_Details.ascx" TagPrefix="uc1" TagName="Style_Details" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager" runat="server"></asp:ScriptManager>
        <div>
            <asp:Panel ID="Panel1" runat="server">
                <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" RepeatColumns="20">
                    <ItemTemplate>
                        |&nbsp; 
                    <asp:LinkButton ID="lnkbtn_KeyNumber" runat="server" Text='<%#Eval("Key") %>' OnClick="lnkbtn_KeyNumber_Click" Font-Bold="false" ForeColor="Navy" Font-Names="Calibri (Body)" Font-Size="Small"></asp:LinkButton>
                        &nbsp; 
                    </ItemTemplate>
                </asp:DataList>
                <hr />
                <br />
            </asp:Panel>
            <uc1:ViewSketch runat="server" ID="ViewSketch" />

            <uc1:Style_Details ID="Style_Details1" runat="server" />
            <br />

        </div>
    </form>
</body>
</html>
