<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_FabricPop" Codebehind="FabricPop.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="User_FabricSummary.ascx" TagName="User_FabricSummary" TagPrefix="uc1" %>
<%@ Register Src="User_AccSummary.ascx" TagName="User_AccSummary" TagPrefix="uc2" %>
<%@ Register Src="Production.ascx" TagName="Production" TagPrefix="uc3" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title id="Title1" runat="server"></title>
    <link href="css/WebResource_006.css" rel="stylesheet" type="text/css" />
    <link href="css/NewStyle.css" rel="stylesheet" type="text/css" />
     <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>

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
       .Approvalcontainer {
        position:absolute;
        display:none;
        color:red;
        border:solid 1px blue;
        padding:10px;
        padding-left:50px;
        padding-right:50px;
        background-color:white;
        width: 200px;
    }
    </style>

    <script>

        $(document).ready(function () {   

            $(".ApprovalHead, .Approvalcontainer").hover(function () {
                var row = $(this).attr("title");          
                $('#dv_Approval-' + row).show('slow');

            }, function () {
                var row = $(this).attr("title");
                setTimeout(function () {
                    if (!($('.Approvalcontainer:hover').length > 0))
                        $('.Approvalcontainer').hide('slow');
                }, 500);
            });
        });

  
</script>

</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        <div id="DvdPop"  runat="server" style="text-align: right; width: 530px;">
            <asp:Label ID="LblBuyer" runat="server" Visible="false" ></asp:Label>
            <span style="float: left; font-weight: 700; padding-left: 25px; font-size: smaller; color: Gray">Style :
                <asp:Label ID="lbl_Style" runat="server"></asp:Label>
                &nbsp;   &nbsp;Key Number :
            <asp:Label ID="lblKeyNum" runat="server"></asp:Label>
                 &nbsp;   &nbsp;Bo Qty :
            <asp:Label ID="lblBoQty" runat="server"></asp:Label>

            </span>

            
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" />
            &nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" />
        </div>


      
        <uc1:User_FabricSummary ID="User_FabricSummary1" runat="server" Visible="false" />
        <uc2:User_AccSummary ID="User_AccSummary1" runat="server" Visible="false" />
        <uc3:Production ID="Production1" runat="server" Visible="false" />

    </form>
</body>
</html>
