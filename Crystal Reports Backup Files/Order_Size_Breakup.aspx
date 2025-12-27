<%@ Page Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Controls_Default" StylesheetTheme="SkinBuyer_Order" Codebehind="Order_Size_Breakup.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="Order_Size_Break_Up_UC.ascx" TagName="Order_Size_Break_Uc" TagPrefix="uc2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
   
   
</head>
<body>
    <form id="form1" runat="server">
       <asp:UpdatePanel ID="UP" runat="server" ><ContentTemplate>
                <uc2:Order_Size_Break_Uc ID="Order_Size_Break_Uc" runat="server" />
           </ContentTemplate></asp:UpdatePanel>
     
    </form>
</body>
</html>
