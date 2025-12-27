<%@ Page Language="C#" AutoEventWireup="true" Inherits="TandAapproval_TnAStatusPopup" Codebehind="TnAStatusPopup.aspx.cs" %>

<%@ Register Src="TnAStatus.ascx" TagName="TnAStatus" TagPrefix="uc1" %>

<%@ Register Src="Controls/Order_Detail_TNA.ascx" TagName="Order_Detail_TNA" TagPrefix="uc2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script language="javascript" type="text/javascript">
       

    function popitupLogCodeBehind(parameter) {

        var url = 'logDetails.aspx' + parameter;
        if (newwindow.location && !newwindow.closed) {
            newwindow.location.href = url;
            newwindow.focus();
        }
        else {
            //newwindow = window.open(url, 'htmlname', 'width=1300,height=320,resizable=1');
            newwindow = window.open(url, 'htmlname', 'titlebar = no, toolbar = no,scrollbars=1, resizable = 1, status = no, height = 300, width = 800');

        }
    }

</script>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <span style="float: right; padding-right: 10px">
                <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                    Height="25px" Width="25px" OnClientClick="javascript:window.print();" CssClass="myButtons" /></span>
            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" RepeatColumns="20">
                <ItemTemplate>
                    |&nbsp; 
                    <asp:LinkButton ID="lnkbtn_KeyNumber" runat="server" Text='<%#Eval("STYLENO") %>'  ToolTip='<%#Eval("StyleID") %>' CssClass='<%#Eval("KEY_NUMBER") %>' OnClick="lnkbtn_KeyNumber_Click" Font-Bold="false" ForeColor="Navy" Font-Names="Calibri (Body)" Font-Size="Small"></asp:LinkButton>

                 
                    &nbsp; 
                </ItemTemplate>
            </asp:DataList>
            <uc2:Order_Detail_TNA ID="Order_Detail_TNA1" runat="server" />
            <br />
            <uc1:TnAStatus ID="TnAStatus1" runat="server" />


            <br />

        </div>
    </form>
</body>
</html>
