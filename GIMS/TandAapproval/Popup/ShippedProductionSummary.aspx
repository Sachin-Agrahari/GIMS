<%@ Page Language="C#" AutoEventWireup="True" Inherits="TandAapproval_ShippedProductionSummary" Codebehind="ShippedProductionSummary.aspx.cs" %>


<%@ Register Src="../Controls/PO_Status.ascx" TagName="PO_Status" TagPrefix="uc1" %>
 


<%@ Register src="../Controls/PO_Status_Accessory.ascx" tagname="PO_Status_Accessory" tagprefix="uc2" %>
 


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title id="title1" runat="server"></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div>
            <asp:DataList ID="DataList1" runat="server" OnItemDataBound="DataList1_ItemDataBound">
                <ItemTemplate>
                    <span style="padding-left: 30px; font-family: Calibri; visibility: hidden">Key Number :
                        <asp:Label ID="lbl_KeyNumber" runat="server" Text='<%#Eval("Key") %>' ForeColor="Navy" Font-Names="Calibri (Body)"></asp:Label></span>
                    <asp:Label ID="lbl_MatType" runat="server" Text='<%#Eval("Type") %>' Visible="false"></asp:Label>
                    <uc1:PO_Status ID="PO_Status1" runat="server"  Visible="false"/>
                    <uc2:PO_Status_Accessory ID="PO_Status_Accessory1" runat="server" Visible="false" />
                </ItemTemplate>
            </asp:DataList>
            
            
            
        </div>
    </form>
</body>
</html>
