<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Final_Fabric_Default" Codebehind="Default.aspx.cs" %>

<%--<%@ Register src="FinalFabric_UC.ascx" tagname="FinalFabric_UC" tagprefix="uc1" %>--%>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

<%--<style type="text/css">
  .br {      
            page-break-before: always;
        }
</style>--%>


</head>
<body>
    <form id="form1" runat="server">
    <div>
    
<asp:DataList ID="DTList" runat="server" OnItemDataBound="DTList_ItemDataBound" Width="100%">
    <ItemTemplate> 
        <asp:Label ID="LblNarration" runat="server"></asp:Label>   
        <asp:Label ID="lKeyNumber" runat="server" Text="" CssClass="br"></asp:Label>         
        <asp:HiddenField ID="HKeyNumber" runat="server" Value='<%#Eval("Key_Number")%>' />
   

        <asp:Literal ID="Literal1" runat="server"></asp:Literal> 
    </ItemTemplate>
</asp:DataList>

       <%-- <uc1:FinalFabric_UC ID="FinalFabric_UC1" runat="server" />--%>
    
    </div>
    </form>
</body>
</html>
