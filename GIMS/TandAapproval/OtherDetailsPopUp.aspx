<%@ Page Language="C#" AutoEventWireup="true" Inherits="OtherDetailsPopUp" Codebehind="OtherDetailsPopUp.aspx.cs" %>


<%@ Register Src="User_OtherDetails.ascx" TagName="User_OtherDetails" TagPrefix="uc1" %>


<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Other Details</title>
    <%--  <script>
        function disable() {             
            document.getElementById("ImageButton1").hidden = true;
        }
    </script>--%>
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
        <asp:ScriptManager runat="server"></asp:ScriptManager>
        <div id="DvdPop" style="text-align: right; width: 550px;">
            <span style="float: left; font-weight: 700; padding-left: 25px; font-size: smaller; color: Gray">Style :
                <asp:Label ID="lbl_Style" runat="server"></asp:Label>
                &nbsp;   &nbsp;Key Number :
            <asp:Label ID="lblKeyNum" runat="server"></asp:Label></span>
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
            &nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click"   />
        </div>
        <div>

            <uc1:User_OtherDetails ID="User_OtherDetails1" runat="server" />

        </div>
    </form>
</body>
</html>
