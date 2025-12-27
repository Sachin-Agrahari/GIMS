<%@ Page Language="C#" AutoEventWireup="true" Inherits="LinkClickTesting" Codebehind="LinkClickTesting.aspx.cs" %>

<%@ Register src="Production.ascx" tagname="Production" tagprefix="uc1" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Welcome to Richa Group</title>
</head>
<body>
    <form id="form1" runat="server">
    
    <%--<div>
    <asp:button id="BtnPrint" onclientclick="javascript:window.print();" runat="Server"
            cssclass="button" xmlns:asp="#unknown" text="Print"></asp:button>
    </div>--%>
     <div style="text-align:right; width: 525px;"  ><asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg" Height ="25px" Width="25px" onclientclick="javascript:window.print();"/></div>
    
    <div  style="text-align:center">
   
     <%--<asp:GridView ID="GrdLinkTest"   runat="server" CellPadding="1" BorderStyle="Double"  
             Font-Size="Small" ForeColor="Black" Skin="Office2007"  
            GridLines="Both"  
            onselectedindexchanged="GrdLinkTest_SelectedIndexChanged">
        <FooterStyle BackColor="#5D7B9D" ForeColor="White" Font-Bold="True" />
        <PagerStyle ForeColor="White" HorizontalAlign="Center" BackColor="#284775" />
        <SelectedRowStyle BackColor="#E2DED6" Font-Bold="True" ForeColor="#333333" />
        <HeaderStyle BackColor="ActiveBorder"    Font-Bold="True" Font-Size="Large"   
            ForeColor="White" />
        
        <RowStyle HorizontalAlign ="NotSet" BackColor="#F7F6F3" ForeColor="#333333"/>
        
        <EditRowStyle BackColor="#999999" />
        <AlternatingRowStyle BackColor="White" ForeColor="#284775" />
       
        
        </asp:GridView>--%>
    
     
        <uc1:Production ID="Production1" runat="server" />
    
     
    </div>


    </form>

</body>
</html>
