<%@ Page Language="C#" AutoEventWireup="True" Inherits="ShippedOrders_Report_MaterialAnalysis_Default" Codebehind="Default.aspx.cs" %>

<%@ Register Src="MaterialAnalysisUC.ascx" TagName="MaterialAnalysisUC" TagPrefix="uc1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <script type="text/javascript">

        function PrintPanel() {

            var panel = document.getElementById("<%=Panel1.ClientID %>");
            var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
            printWindow.document.write('<html><head>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            setTimeout(function () {
                printWindow.close();
            }, 500);
            return false;
        }
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <center>
      <table>
          <tr>
                               <td style="text-align: left; padding-right: 5px">
                         <strong> Type : </strong>
                               </td>
                               <td style="text-align: left; padding-right: 5px">
                        <asp:DropDownList ID="DDLSchedule" runat="server" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="DDLSchedule_SelectedIndexChanged">
                            <asp:ListItem Text="Monthly" Value="1"></asp:ListItem>
                            <asp:ListItem Text="Quarterly" Value="3"></asp:ListItem>
                            <asp:ListItem Text="Half yearly" Value="6"></asp:ListItem>
                            <asp:ListItem Text="Yearly" Value="12"></asp:ListItem>
                        </asp:DropDownList> 
                               </td>
                               <td style="text-align: right; padding-right: 5px">
                            <asp:ImageButton ID="img_Print" runat="server" Width="30px" Height="30px" AlternateText="Print" CssClass="myButtons"
                                ImageAlign="Middle" ImageUrl="~/images/Print.jpg" ToolTip="Print" OnClientClick="return PrintPanel();" /></td>
          </tr>
                <tr>
                           


                    <td align="center" colspan="3">
                     
                        <asp:HiddenField ID="HFDate" runat="server" />
                        <asp:HiddenField ID="HTdate" runat="server" />
                           <asp:HiddenField ID="HKeys" runat="server" />
                          <hr />
           <asp:Panel ID="Panel1" runat="server">
          <uc1:MaterialAnalysisUC ID="MaterialAnalysisUC1" runat="server" />        
               </asp:Panel>            
                    </td>
                </tr>
            </table>
             </center>
        </div>


    </form>
</body>
</html>
