<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_Report_ProductionReportUS" CodeBehind="ProductionReportUC.ascx.cs" %>
<%@ Register src="../../Entry/NoOfLineUpDation/UpdateNoofLine.ascx" tagname="UpdateNoofLine" tagprefix="uc1" %>
<style type="text/css">
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 100px;
    }

    .auto-style1 {
        width: 66px;
    }

    .auto-style2 {
        width: 1256px;
    }
 

     /*.Grid-Image {
            background-image: url('../images/Graph_BCN.png');
            background-repeat: repeat;
        }*/ 
</style>
<style type="text/css">
    .span {
        word-spacing: normal;
        letter-spacing: normal;
        display: inline-block;
    }
</style>
<style type="text/css">
    @media screen {
        .myButtons {
            visibility: visible;
        }
    }

    @media print {
        .myButtons {
            visibility: hidden;
        }
    }
</style>

<table style="width:100%" ><tr><td style="float: right;text-align:right;" ><uc1:UpdateNoofLine ID="UpdateNoofLine1" runat="server" /></td></tr>
    <tr><td><asp:Literal ID="Literal1" runat="server"></asp:Literal></td></tr>
</table>



