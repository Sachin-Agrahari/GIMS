<%@ Page Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionDetails_IE_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

 

<%@ Register src="ProductionDetail_IEUC.ascx" tagname="ProductionDetail_IEUC" tagprefix="uc1" %>

 

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            text-align: left;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div style ="text-align:center; width: 600px;padding-left : 50px;">
            <span style="font-weight: 700; text-align:center;  font-size:x-large ; color: Gray">
              <asp:Label ID="LblProcess" runat="server" ForeColor="Black"></asp:Label>
                </span> 
        </div> 
        
        <div style="padding-left : 50px;">
           
            <uc1:ProductionDetail_IEUC ID="ProductionDetail_IEUC1" runat="server" />
           
        </div>
    </form>
</body>
</html>
