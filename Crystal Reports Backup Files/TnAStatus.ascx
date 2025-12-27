<%@ Control Language="C#" AutoEventWireup="true" Inherits="TandAapproval_TnAStatus" Codebehind="TnAStatus.ascx.cs" %>

<script language="javascript" type="text/javascript">
    function printTAStatus1() {

        var printContent = document.getElementById("<%=tblGlobalTAStatus.ClientID%>");

     var windowUrl = 'about:blank';
     var num;
     var uniqueName = new Date();
     var windowName = 'Print' + uniqueName.getTime() + 'All';
     var printWindow = window.open(num, windowName, 'left=50000,scroll=1, top=50000,width=0,height=0');
     printWindow.document.write(printContent.innerHTML);
     printWindow.document.close();
     printWindow.focus();
     printWindow.print();
     printWindow.close();

    }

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
<table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblGlobalTAStatus"
    runat="server">
    <tr>
        <td style="padding-left: 3px">
            <asp:Literal ID="litGlobalTAndA" runat="server"></asp:Literal>
        </td>
    </tr>
</table>
<asp:HiddenField ID="HTnaKey_Number" runat="server" />
<asp:HiddenField ID="HTnaStyle" runat="server" />
<asp:HiddenField ID="HFilterType" runat="server" />
