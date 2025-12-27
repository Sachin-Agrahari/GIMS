<%@ Page Language="C#" AutoEventWireup="True" Inherits="TandAapproval_Popup_MerchantPopup" Codebehind="MerchantPopup.aspx.cs" %>

<%@ Register Src="~/TandAapproval/MarchentUC.ascx" TagPrefix="uc1" TagName="MarchentUC" %>


<%@ Register src="../Controls/Style_Details.ascx" tagname="Style_Details" tagprefix="uc2" %>


<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" OnItemCommand="DataList1_ItemCommand" CellSpacing="10">
                <ItemTemplate>
                    <asp:LinkButton ID="LnkKey_Number" runat="server" Text='<%#Eval("STYLENO") %>' ToolTip='<%#Eval("StyleID") %>' CssClass='<%#Eval("KEY_NUMBER") %>'  CommandName="Item" ></asp:LinkButton>|
                </ItemTemplate>
            </asp:DataList>
            <telerik:RadScriptManager ID="RadScriptManager1" Runat="server">
            </telerik:RadScriptManager>
            <uc1:MarchentUC runat="server" ID="MarchentUC" />
        </div>
    </form>
</body>
</html>
