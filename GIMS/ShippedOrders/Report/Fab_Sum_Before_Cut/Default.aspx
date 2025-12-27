<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_Fab_Sum_Before_Cut_Fab_SumAfterCutting" Codebehind="Default.aspx.cs" %>

<%@ Register Src="Fab_SumAfterCut.ascx" TagName="Fab_SumAfterCut" TagPrefix="uc1" %>



<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>

            <uc1:Fab_SumAfterCut ID="Fab_SumAfterCut1" runat="server" />

        </div>
     
    </form>
</body>
</html>
