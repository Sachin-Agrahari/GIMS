<%@ Page Language="C#" AutoEventWireup="True" Inherits="TandAapproval_ProcessFabAccLaser" Codebehind="ProcessFabAccLaser.aspx.cs" %>
<%@ Register src="../Keynumber_wise_GRN_ISSUE/ProcessFabAccLaser.ascx" tagname="ProcessFabAccLaser" tagprefix="uc1" %>





<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title id="Title" runat="server"></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <div id="DvdPop" runat="server" style="text-align: right; width: 1150px;">
            <span style="float: left; font-weight: 700; padding-left: 5px; font-size: smaller; color: Gray">Style :
            <asp:Label ID="lblStyle" runat="server"></asp:Label>

                &nbsp; &nbsp; |&nbsp; &nbsp;Key Number :
            <asp:Label ID="lbl_KeyNumber" runat="server"></asp:Label>
                &nbsp; &nbsp;| &nbsp; &nbsp;
  <%--              Item :
            <asp:Label ID="lbl_Item" runat="server"></asp:Label>--%>
            </span>
            <span style="text-align: right; width: 800px">
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="~/images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
            </span>

        </div>
        <div>

            <%--    <uc1:ProcessFabricLaser ID="ProcessFabricLaser1" runat="server" />--%>



            <uc1:ProcessFabAccLaser ID="ProcessFabricLaser1" runat="server" />
           


        </div>
      
        
      
    </form>
</body>
</html>
