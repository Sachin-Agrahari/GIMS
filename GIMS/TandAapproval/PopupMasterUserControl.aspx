<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_PopupMasterUserControl"  EnableEventValidation="true"   Codebehind="PopupMasterUserControl.aspx.cs" %>

<%@ Register Src="Production_Detail.ascx" TagName="Production_Detail" TagPrefix="uc1" %>

<%@ Register Src="Controls/Ordered_Detail.ascx" TagName="Ordered_Detail" TagPrefix="uc2" %>

<%@ Register Src="Controls/ProductionDetailIE.ascx" TagName="ProductionDetailIE" TagPrefix="uc3" %>

<%@ Register Src="Controls/JobWork.ascx" TagName="JobWork" TagPrefix="uc4" %>

<%--<%@ Register Src="ProductionDetail.ascx" TagName="ProductionDetail" TagPrefix="uc1" %>--%>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Production phase</title>
    <link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
    <link href="css/WebResource_006.css" rel="stylesheet" type="text/css" />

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
</head>
<body>
    <form id="form1" runat="server">
        <div id="DvdPop" style="text-align: right; width: 550px;">
            <span style="float: left; font-weight: 700; padding-left: 8px; font-size: smaller; color: Gray">
                 
                <asp:Label ID="LblBuyer" runat="server"></asp:Label>
                 &nbsp;&nbsp;&nbsp;   &nbsp;
                Style :
                <asp:Label ID="lbl_Style" runat="server"></asp:Label>
                &nbsp;   &nbsp;Key Number :
            <asp:Label ID="lblKeyNum" runat="server"></asp:Label>
                <%--Production Phase--%> 
        &nbsp;&nbsp;   
                <asp:Label ID="LblTyle" runat="server"></asp:Label>
            </span>
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
            &nbsp;
        <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
            Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" />
        </div>

        <div>


            <telerik:RadScriptManager ID="RadScriptManager1" runat="server" >
            </telerik:RadScriptManager>

            <%--  <uc1:ProductionDetail ID="ProductionDetail1" runat="server" />--%>
            <uc1:Production_Detail ID="Production_Detail1" runat="server" />


            <uc3:ProductionDetailIE ID="ProductionDetailIE1" runat="server" />


            <uc2:Ordered_Detail ID="Ordered_Detail1" runat="server" Visible="false" />
            <br />


        </div>
        <div>
            <uc4:JobWork ID="JobWork1" runat="server" Visible="false" />
        </div>

    </form>
</body>
</html>
