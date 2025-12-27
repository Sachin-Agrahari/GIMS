<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_ProcessFabricLaser" Codebehind="ProcessFabricLaser.aspx.cs" %>

<%@ Register Src="Controls/ProcessFabricLaser.ascx" TagName="ProcessFabricLaser" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint="">
<head runat="server">
    <title id="Title" runat="server"></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <div id="DvdPop" runat="server" style="text-align: right; width: 700px;">
            <span id="SpanStyle" runat="server" style="float: left; font-weight: 700; padding-left: 5px; font-size: smaller; color: Gray">Style :
            <asp:Label ID="lblStyle" runat="server"></asp:Label>

                &nbsp; &nbsp; |&nbsp; &nbsp;Key Number :
            <asp:Label ID="lbl_KeyNumber" runat="server"></asp:Label>
                &nbsp; &nbsp;| &nbsp; &nbsp;
            </span>
            <span id="SpanItem" runat="server" style="float: left; font-weight: 700; padding-left: 5px; font-size: smaller; color: Gray">Item :
            <asp:Label ID="lbl_Item" runat="server"></asp:Label>
            </span>
         <%--   <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />--%>


        </div>
        <br />
        <div>

            <uc1:ProcessFabricLaser ID="ProcessFabricLaser1" runat="server" />

        </div>
    </form>
</body>
</html>
