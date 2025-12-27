<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_MaterialReceived_Accessory_MatRecievedUC" Codebehind="MatRecievedUC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<script type="text/javascript">
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=1100,scrollbars=1');
        printWindow.document.write('<html><head><title></title>');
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

<center>
  <asp:Panel ID="Panel1" runat="server">       
        
        <table width="1000px">
             <td style="width: 100%; text-align: right">
          
                <asp:ImageButton ID="ImageButton2" runat="server" CssClass="myButtons" Height="25px" ImageUrl="~/images/printerImage.jpg"
                    OnClientClick="return PrintPanel();" Width="25px" />
            </td>
             <tr>
                <td  style="font-size:19px;font-weight:bold">
                   <asp:Label ID="lbl_Heading" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td >
                    <asp:Label ID="lbl_Style" runat="server"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GVAccMatRec"
                        runat="server" GridLines="both" Width="1000px"
                        Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="30"
                        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                        AllowPaging="True"
                        AllowFilteringByColumn="false" AllowCustomPaging="false" 
                        >
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>
                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="None">
                             
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                 <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer No." DataField="buyer" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith" >
                                </telerik:GridBoundColumn>  
                                <telerik:GridBoundColumn UniqueName="Grn_no" HeaderText="GRN No." DataField="Grn_no" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Grn_dt" HeaderText="GRN Date" DataField="Grn_dt" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Accessory" HeaderText="Accessory" DataField="Accessory" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Type" HeaderText="Type" DataField="Type" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Size" HeaderText="Size" DataField="Size" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Colour" HeaderText="Colour" DataField="Colour" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="Recvd_qty" HeaderText="Received Qty" DataField="Recvd_qty" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn>

                                   <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith">
                                </telerik:GridBoundColumn> 
                                
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>

                     

                </td>
            </tr>
        </table> 
      </asp:Panel>
    </center>
