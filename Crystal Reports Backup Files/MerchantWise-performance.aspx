<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_buyerwise_performance" Codebehind="MerchantWise-performance.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
 <%@ Register TagPrefix="ajaxtoolkit" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit"%>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<link href="../lw/lightwindow.css" rel="stylesheet" type="text/css" />
 <script src="../lw/lightwindow.js" type="text/javascript"></script>
    <script src="../lw/prototype.js" type="text/javascript"></script>
    <script src="../lw/effects.js" type="text/javascript"></script>--%>

    <link type="text/css" href="../DrillDownReport/_assets/css/thickbox.css" rel="stylesheet" />
    <script type="text/javascript" src="../DrillDownReport/_assets/js/jquery-1.2.6.min.js"></script>
    <script type="text/javascript" src="../DrillDownReport/_assets/js/thickbox-compressed.js"></script>
    <script src="../DrillDownReport/_assets/js/thickbox.js" type="text/javascript"></script>
    
    <script language="javascript" type="text/javascript">

        function PoPup1() {
            winodw.open("www.youtube.com");
            alert("Test");
        }
        

function printTable() {
    var printContent = document.getElementById("<%=tblReport.ClientID %>");
    var windowUrl = 'about:blank';
    var num;
    var uniqueName = new Date();
    var windowName = 'Print' + uniqueName.getTime()+ 'All';
    var printWindow = window.open(num, windowName, 'left=50000,scroll=1, top=50000,width=0,height=0');
    printWindow.document.write(printContent.innerHTML);
    printWindow.document.close();
    printWindow.focus();
    printWindow.print();
    printWindow.close();
}
function ViewTable() {
    var printContent = document.getElementById("<%=tblReport.ClientID %>");
    var windowUrl = 'about:blank';
    var num;
    var uniqueName = new Date();
    var windowName = 'Print' + uniqueName.getTime();
    var printWindow = window.open(num, windowName, 'scrollbars=1,left=0,top=0,width=10000,height=10000');
    printWindow.document.write(printContent.innerHTML);
}
function printTAStatus() {

    var printContent = document.getElementById("<%=tblTAStatusMerchant.ClientID%>");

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





function popitup1(parameter) {
    var url = '../DrillDownReport/material-status_F.aspx' + parameter;
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                //newwindow = window.open(url, 'htmlname', 'width=1300,height=320,resizable=1');
                newwindow = window.open(url, 'htmlname', 'titlebar = no, toolbar = no,scrollbars=1, resizable = 1, status = no, height = 400, width = 1300');
    
            }
        }
        function popitup2(parameter) {
            var url = '../DrillDownReport/material-status_A.aspx' + parameter;
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                //newwindow = window.open(url, 'htmlname', 'width=1300,height=320,resizable=1');
                newwindow = window.open(url, 'htmlname', 'titlebar = no, toolbar = no,scrollbars=1, resizable = 1, status = no, height = 400, width = 1300');

            }
        }
        function popitup3(parameter) {            
            var url = '../DrillDownReport/ProductionStatus.aspx' + parameter;
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                //newwindow = window.open(url, 'htmlname', 'width=1300,height=320,resizable=1');
                newwindow = window.open(url, 'htmlname', 'titlebar = no, toolbar = no,scrollbars=1, resizable = 1, status = no, height = 400, width = 1300');

            }
        }

        function popitup4(parameter) {
            var url = '../DrillDownReport/ie-status.aspx' + parameter;
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                //newwindow = window.open(url, 'htmlname', 'width=1300,height=320,resizable=1');
                newwindow = window.open(url, 'htmlname', 'titlebar = no, toolbar = no,scrollbars=1, resizable = 1, status = no, height = 400, width = 800');

            }
        }

        var newwindow = ''
        function popitup(url) {
            
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                newwindow = window.open(url, 'htmlname', 'width=1300,height=320,resizable=1');
            }
        }
        function popitupLog(url) {
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                newwindow = window.open(url, 'htmlname', 'width=1000,height=300,resizable=1');
            }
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
        function popitupRemark(url) {
            if (newwindow.location && !newwindow.closed) {
                newwindow.location.href = url;
                newwindow.focus();
            }
            else {
                newwindow = window.open(url, 'htmlname', 'width=400,height=300,resizable=1');
            }
        }


        function Popup(sender, args) {
            sender.Owner.showPopup();
        }

    </script>
    <style type="text/css">
        .loading
        {
            background-color: #eeeefd;
            height: 100%;
            width: 100%;
            text-align: center;
        }
        .loading img
        {
            margin-top: 120px;
            height: 33px;
        }
    </style>
    <style type="text/css">
       
        
        .style1
        {      background-color: #eeeefd;
             border: 1px solid #000000;
            padding: 1px;
        }
        .style2
        {
            border: 1px solid #000000;
            padding: 1px;
            color: #000000;
       
        }
        .style3
        {
            border: 1px solid #000000;
            padding: 1px;
            color: #000000;
      
        }
       
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

<asp:Label ID="lblError" runat="server"></asp:Label>
    <table width="85%">
        <tr>
            <td width="100%" style="height: 500px;" valign="top" align="left">
                <table width="100%">
                    <tr>
                        <td colspan="2">
                            <h2>
                                MerchantWise Performance</h2>
                        </td>
                        <td align="left" colspan="3">
                            <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="gvBuyer" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:Button ID="Button1" runat="server" onclick="Button1_Click" 
                                        Text="Show Graph" />
                                    <table width="100%">
                                        <tr>
                                            <td style="width: 20%;" align=left>
                                                <asp:ImageButton ID="lnViewGraph" runat="server" OnClick="lnViewGraph_Click" 
                                                    ></asp:ImageButton>
                                            </td>
                                            <td align="left">
                                                <asp:ImageButton ID="lnRemoveFilters" runat="server" 
                                                    OnClick="lnRemoveFilters_Click">
                                                </asp:ImageButton>
                                            </td>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    <tr>
                    <td colspan="6">                     
                    </td>
                    </tr>
                    <tr>
                        <td colspan="6">
                        <table cellpadding="0" cellspacing="0" border="0" width="100%">
                                         <tr>
                        <td class="blk-text" style="width: 5%;" align="center">
                            Status:
                        </td>
                        <td class="blk-text" style="width: 5%;" align="center">
                            Activities :
                        </td>
                        <td class="blk-text" style="width: 20%;" align="center">
                            <asp:CheckBox ID="RdPCD" runat="server" Text = "PCD:"  oncheckedchanged="RdPCD_CheckedChanged" AutoPostBack ="true"/>
                             <asp:CheckBox ID="RdExDate" runat="server" Text = "Exfactory Date:"  Checked ="true"  oncheckedchanged="RdExDate_CheckedChanged"  AutoPostBack ="true" />
                        </td>
                        
                        <td class="blk-text" style="width: 10%;" align="center">
                            Merchant:
                        </td>
                        <td class="blk-text" style="width: 15%;" align="center">
                            Buyer:
                        </td>
                        <td class="blk-text" style="width: 15%;" align="center">
                            Brand:
                        </td>
                        <td class="blk-text" style="width: 15%;" align="center">
                            Style:
                        </td>
                        <td class="blk-text" style="width: 15%;" align="center">
                            Key No:
                        </td>
                        </tr>

                        <tr>
                        <td class="blk-text" align="center" style="height: 50px;width: 5%;" valign="top">
                             <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="gvBuyer" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="DDL_shipped" runat="server" AutoPostBack="true" CssClass="input-box-new"
                                        OnSelectedIndexChanged="DDL_shipped_SelectedIndexChanged">
                                        <asp:ListItem Text="Un Shipped" Value="Unshipped"></asp:ListItem>
                                        <asp:ListItem Text="Shipped" Value="Shipped"></asp:ListItem>
                                        <asp:ListItem Text="Both" Value="Both"></asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                             
                         <td class="blk-text" align="center" style="height: 50px;width: 15%;" valign="top">
                          <asp:UpdatePanel ID="UpdatePanel13" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="gvBuyer" />
                                </Triggers>
                                <ContentTemplate>
                                 <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true" 
                                        CssClass="input-box-new" 
                                        onselectedindexchanged="ddlStatus_SelectedIndexChanged">
                                        <asp:ListItem Text="Completed" Value="Completed"></asp:ListItem>
                                        <asp:ListItem Text="Delayed" Value="Delayed"></asp:ListItem>
                                        <asp:ListItem>Due</asp:ListItem>
                                        <asp:ListItem Selected="True" Text="All" Value="All"></asp:ListItem>
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                         </td>
                         
                         <td class="blk-text" align="center" style="height: 50px;width: 20%;" valign="top">
                         <telerik:RadDatePicker ID="DP_Date" runat ="server" AutoPostBack="true" 
                                 Skin="Office2007" Width="150px" Height="13px" Font-Size="10px" 
                                 DatePopupButton-Visible="true" 
                                 onselecteddatechanged="DP_Date_SelectedDateChanged">
            <DateInput ReadOnly ="true"    DateFormat="dd-MM-yyyy" ID ="DI_HDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
                         </td>
                        
                         <td class="blk-text" align ="center" valign="top"  style="width: 10%;">
                          <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="gvBuyer" />                         
                                </Triggers>
                                <ContentTemplate>
                             <asp:DropDownList ID="ddlMerchant" runat="server" AutoPostBack="true"  
                                style="width:150px; height: 17px;"   
                                CssClass="input-box-new" 
                                onselectedindexchanged="ddlMerchant_SelectedIndexChanged" >
                            </asp:DropDownList>               
                            </ContentTemplate>
                           </asp:UpdatePanel>
                        </td>
                        
                        <td class="blk-text" align="center" valign="top" style="width: 15%;">
                            <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="gvBuyer" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBuyer" runat="server" AutoPostBack="true" DataTextField="buyer"
                                        Style="width: 150px;" DataValueField="ID" CssClass="input-box-new" OnSelectedIndexChanged="ddlBuyer_SelectedIndexChanged">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            
                        </td>
                        <td class="blk-text" align="center" valign="top" style="width: 15%;">
                            <asp:UpdatePanel ID="up1" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlBrand" DataTextField="brand" DataValueField="brand" Style="width: 180px;"
                                        runat="server" AutoPostBack="true" CssClass="input-box-new" 
                                        OnSelectedIndexChanged="ddlBrand_SelectedIndexChanged" Height="16px" 
                                        Width="100px">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                        <td class="blk-text" align="center" valign="top"  style="width: 15%;">
                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                    <%--<asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />--%>
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlStyle" runat="server" DataTextField="STYLENO" Style="width: 180px;"
                                        DataValueField="STYLENO" AutoPostBack="true" CssClass="input-box-new" OnSelectedIndexChanged="ddlStyle_SelectedIndexChanged" OnClientClick="return YourJavaScriptFunction();">
                                    </asp:DropDownList>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            
                            
                            
                    
                 <%--   <ajaxtoolkit:modalpopupextender ID="modalPopup" runat="server" TargetControlID="UpdateProgress1"
          PopupControlID="UpdateProgress" BackgroundCssClass="modalPopup" />--%>
                            
                            
                        </td>
                        <td class="blk-text" align="center" valign="top"  style="width: 15%;">
                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                <Triggers>
                                <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                </Triggers>
                                <ContentTemplate>
                                    <asp:DropDownList ID="ddlKeyNo" DataTextField="orderDate" DataValueField="Key_No"
                                        runat="server" AutoPostBack="true" Style="width: 180px;" CssClass="input-box-new"
                                        OnSelectedIndexChanged="ddlKeyNo_SelectedIndexChanged" 
                                        onload="ddlKeyNo_Load" onunload="ddlKeyNo_Unload">
                                    </asp:DropDownList>
                                    
                                   
                                    
                                </ContentTemplate>
                            </asp:UpdatePanel>
                            </td>
                        </tr>
                        </table>

                        </td>
                    </tr>
                    
                   
                    
                    
                   <%-- <tr id="trSearch" runat="server">
                    <td colspan="5" align="center">
                      <asp:UpdateProgress ID="UpdateProgress1" AssociatedUpdatePanelID="UpdatePanel1" runat="server">
                        <ProgressTemplate>
                          <img src="../images/SearchSym.gif" />
                        </ProgressTemplate>
                        </asp:UpdateProgress>
                    </td>
                    </tr>--%>
                    <tr>
                        <td colspan="5" align="center" style="width: 100%;">
                            <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="lnViewGraph" />
                                </Triggers>
                                <ContentTemplate>
                                     <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvBuyer" runat="server" Skin="Office2007" 
            GridLines="None" Width="900px" AutoGenerateColumns="False" AllowSorting="True" PageSize="25"  
        AllowAutomaticUpdates="True" PagerStyle-Position="Top" 
        AllowPaging="True" AllowFilteringByColumn="True" style="margin-bottom: 0px" 
                EnableViewState="False" onitemdatabound="gvBuyer_ItemDataBound" 
                onneeddatasource="gvBuyer_NeedDataSource" 
                onitemcommand="gvBuyer_ItemCommand">      
        <PagerStyle Mode="NextPrevAndNumeric" />     
           <HeaderContextMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</HeaderContextMenu>

<MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">

<CommandItemTemplate>
          <div align ="left">
          MERCHANT WISE FORM
          <div align="center">  <img src="images/GreenDot.png" style ="margin :0px 3px 0px 9px;" />Complete
              <%--<img src="images/OrangeDot.png" style ="margin :0px 3px 0px 9px;" />Pending (0-5 Days)--%>
                <img src="images/RedDot.png" style ="margin :0px 3px 0px 9px;" />Delayed <%--(Greater than 5 Days)--%>
                  <img src="images/OrangeDot.png" style="margin: 0px 3px 0px 9px;" />Due 
                </div>
            </div>
</CommandItemTemplate>
<RowIndicatorColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</RowIndicatorColumn>
<ExpandCollapseColumn>
<HeaderStyle Width="20px"></HeaderStyle>
</ExpandCollapseColumn>           
  <Columns> 
    <telerik:GridTemplateColumn UniqueName="Merchant" HeaderText="Merchant" DataField="Merchant" 
       FilterControlWidth="45px" AllowFiltering="false">        
        <ItemStyle Width ="5%"  Height="30px" />
        <ItemTemplate>
            <asp:Label ID="lblMerchant" runat ="server" Text='<%# Eval("Merchant") %>'></asp:Label>       
        </ItemTemplate>
       </telerik:GridTemplateColumn>
         
       <telerik:GridTemplateColumn HeaderText="Performance" FilterControlWidth="45px" AllowFiltering="false">        
       <ItemStyle Width ="5%" />
       <ItemTemplate>                  
            <asp:Label ID="lblInner" runat ="server"></asp:Label> 
       </ItemTemplate>
       </telerik:GridTemplateColumn>
       
       </Columns> 

 </MasterTableView>
                <GroupingSettings CaseSensitive="False" />
 <ClientSettings>
            <Selecting AllowRowSelect="True"  />
        </ClientSettings>

<FilterMenu EnableTheming="True">
<CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
</FilterMenu>
</telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                    
                    
                    
                    <tr align="center">
        <td colspan="5">
       
        <asp:UpdatePanel ID="updatepannelexport" runat="server" UpdateMode="Always">

<ContentTemplate>
<asp:ImageButton ID="lnkExport" Height="134px" Width="128px" ToolTip="Download" runat="server"  Visible="false" ImageUrl="~/TandAapproval/images/ete.jpg" onclick="lnkExport_Click" />
            <asp:GridView ID="DataGrid1" Visible="false" runat="server" AutoGenerateColumns="true"></asp:GridView>
           </ContentTemplate>
           <Triggers> 
<asp:PostBackTrigger ControlID="lnkExport" />
</Triggers>
</asp:UpdatePanel>

        </td>
        </tr>
                    
                    
                    
                    
                    
                    <asp:HiddenField ID="Budgeting" runat="server" Value= "false" />
                    <asp:HiddenField ID="BOM" runat="server" Value= "false" />
                    <asp:HiddenField ID="TS" runat="server" Value= "false" />
                    <asp:HiddenField ID="FS" runat="server" Value="false" />
                    <asp:HiddenField ID="TNA" runat="server" Value= "false" />
                    <asp:HiddenField ID="MR" runat="server" Value= "false" />
                    <asp:HiddenField ID="PS" runat="server" Value= "false" />
                    <tr>
                        <td colspan="5" align="center" style="width: 100%;">
                            <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                </Triggers>
                                <ContentTemplate>
                                    <table style="width: 100%; background-color: #EDEDED;" id="tblLink" runat="server"
                                        align="center">
                                        <tr>
                                            <td class="blk-text" style="width: 14%;">
                                            
                                            <%if(Budgeting.Value =="true") { %>
                                                <asp:LinkButton ID="lnBOM" runat="server" Text="Budgeting" OnClick="lnBOM_Click"></asp:LinkButton>
                                                <%} %>
                                            </td>
                                            <td class="blk-text" style="width: 14%;">
                                            <%if (BOM.Value == "true")
                                              { %>
                                                <asp:Label ID="lnBOM2" runat="server" Text="Bill Of Material"></asp:Label>
                                            <%} %>
                                            </td>
                                            
                                            <td class="blk-text" style="width: 14%;">
                                            <%if (TS.Value == "true")
                                              { %>
                                                <asp:LinkButton ID="lnkTrimStatus" runat="server" Text="Trims Status" ></asp:LinkButton>
                                            <%} %>
                                            </td>
                                            <td class="blk-text" style="width: 14%;">
                                            <%if (FS.Value == "true")
                                              { %>
                                                <asp:LinkButton ID="lnkFabricStatus" runat="server" Text="Fabric Status" ></asp:LinkButton>
                                            <%} %>
                                            </td>
                                            <%--<td class="blk-text" style="width: 14%;">
                                                <asp:LinkButton ID="lnMS" runat="server" Text="Material Status" OnClick="lnMS_Click"></asp:LinkButton>
                                            </td>--%>
                                            <td class="blk-text" style="width: 10%;">
                                            <%if (TNA.Value == "true")
                                              { %>
                                                <asp:LinkButton ID="lnTNA" runat="server" Text="TNA" OnClick="lnTNA_Click"></asp:LinkButton>
                                            <%} %>
                                            </td>

                                             <td class="blk-text" style="width: 10%;">
                                             <%if (MR.Value == "true")
                                               { %>
                                                <asp:LinkButton ID="lnkRpt" runat="server" Text="Merchant report" onclick="lnkRpt_Click"></asp:LinkButton>
                                            <%} %>
                                            </td>

                                           <%-- <td class="blk-text" style="width: 14%;">
                                                <asp:LinkButton ID="lnMerchantStatus" runat="server" Text="Merchant Status" OnClick="lnMerchantStatus_Click"></asp:LinkButton>
                                            </td>--%>
                                            <td class="blk-text" style="width: 14%;">
                                            <%if (PS.Value == "true")
                                              { %>
                                                <asp:LinkButton ID="lnProdStatus" runat="server" Text="Production Status"></asp:LinkButton>
                                            <%} %>
                                            </td>
                                            <%--<td class="blk-text" style="width: 10%;">
                                                <asp:LinkButton ID="lnIECost" runat="server" Text="IE Cost"></asp:LinkButton>
                                            </td>--%>
                                        </tr>
                                    </table>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>

                <table width="100%">
                    <tr>
                        <td colspan="5">
                            <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <%--<asp:AsyncPostBackTrigger ControlID="lnMS" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                </Triggers>
                                <ContentTemplate>
                                    <div id="divLnk" runat="server">
                                        <img id="imgBOM" runat="server" />
                                        <asp:LinkButton ID="lnkViewBom" runat="server" Text="Order Details" CssClass="blk-text"
                                            ForeColor="#ff7c00" OnClick="lnkViewBom_Click"></asp:LinkButton>
                                        <span class="blk-text" style="margin-left: 180px; font-size:large">
                                            <%--<asp:Literal ID="lblShipment" runat="server"></asp:Literal>--%>
                                            <asp:Label ID="lblShipment" runat="server" Font-Size="Large"></asp:Label>
                                            </span>
                                    </div>
                                    
                                    <table style="width: 100%;font-size:small;" class="blk-txt" id="tblBom" runat="server">
                                        <tr>
                                            <td style="width: 160px;" class="style3">
                                                Style
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblStyle" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Qty
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblQty" runat="server"></asp:Label>
                                            </td>
                                            <td rowspan="7" align="right" style="width:290px">
                                                <asp:Image ID="imgStyle" runat="server" Height="140px" Width="140px" />
                                                &nbsp;<asp:Image ID="imgStyle2" runat="server" Height="140px" Width="140px" />
                                            </td>
                                        </tr>
                                        <tr>
                                        <td style="width: 160px;" class="style3">
                                                Description
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblDesc" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Season
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblsea" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                         <tr>
                                        <td style="width: 160px;" class="style3">
                                                Key Number
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblKeyNo" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Age Group
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblAgeGro" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                        <td style="width: 160px;" class="style3">
                                                Buyer
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblBuyer" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Brand
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblBrand" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                         <tr>
                                        <td style="width: 160px;" class="style3">
                                                Fabric
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblFabric" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Quality
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblQuality" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 160px;" class="style3">
                                                Order Confirmed
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblOrderConf" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Sampling
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblSampling" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 160px;" class="style3">
                                                Order Confirm T&amp;A Date
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblFabricOrder" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Production
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblProd" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td style="width: 160px;" class="style3">
                                                Delivery Date
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblDelDate" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Avg. Rate
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblAvgRate" runat="server"></asp:Label>
                                            </td>
                                            <td class="style1" rowspan="2">
                                            <table border="0" width="100%">
                                            <tr style="background-color: #c0c0c0">
                                            <th>Fabric</th>
                                            <th>Print/Color</th>
                                            </tr>
                                            <tr>
                                            <td><asp:Label ID="lblFabric2" runat="server"></asp:Label></td>
                                            <td><asp:Label ID="lblPrintColor" runat="server"></asp:Label></td>
                                            </tr>
                                            </table>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 160px;" class="style3">
                                                Total Lead Time Available
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblTotalLead" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                SMV
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblsmv" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        </table>
                                    
                                    <%--<table style="width: 100%;" class="blk-txt" id="tblBom" runat="server">
                                        <tr>
                                            <td style="width: 160px;" class="style3">
                                                Buyer
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblBuyer" runat="server"></asp:Label>
                                            </td>
                                            <td style="width: 195px;" class="style2">
                                                Fabric
                                            </td>
                                            <td class="style1" style="width: 180px;">
                                                <asp:Label ID="lblFabric" runat="server"></asp:Label>
                                            </td>
                                            <td rowspan="9" align="right" class="style1">
                                                <asp:Image ID="imgStyle" runat="server" Height="140px" Width="140px" />
                                                &nbsp;<asp:Image ID="imgStyle2" runat="server" Height="140px" Width="140px" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Style/Quality
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblStyle" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Print/Color
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblPrint" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Brand
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblBrand" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Garment Desc.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblDesc" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Season
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblSeason" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Total Qty / Unit
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblTotalQtyUnit" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Age Grp.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblAgeGrp" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Avg.Rate Currency Approx/Confmd.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblAvgRateAppCurr" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Samp/Prod
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblSampProd" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                SMV
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblSMV" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Order Dt.
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblOrderDt" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                PCD(Min)
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblPCD" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Country
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblCountry" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Ex-Factory Dt.(Min)
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblExFactory" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Ship Mode
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblShipMode" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                                Ex-Country Dt.(Min)
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblExCountry" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="style3">
                                                Prod. Premises
                                            </td>
                                            <td class="style1">
                                                <asp:Label ID="lblProdPremises" runat="server"></asp:Label>
                                            </td>
                                            <td class="style2">
                                            </td>
                                            <td class="style1">
                                            </td>
                                        </tr>
                                    </table>--%>
                                    <div id="divViewHideBOMGV" runat="server">
                                        <img id="imgBOM2" runat="server" />
                                        <asp:LinkButton ID="lnkViewBOMGV" runat="server" Text="Delivery Status" CssClass="blk-text"
                                            ForeColor="#ff7c00" OnClick="lnkViewBOMGV_Click"></asp:LinkButton></div>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV__BOM" runat="server"
                                        Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                                        PageSize="15" Width="1150px" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" AllowFilteringByColumn="false" Style="margin-bottom: 0px"
                                        EnableViewState="False" OnNeedDataSource="GV__BOM_NeedDataSource">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    DELIVERY STATUS
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="Edp_Number" HeaderText="EDP NO." DataField="Edp_Number"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="ORDER_DATE" HeaderText="OrderDt." DataField="ORDER_DATE1"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="FIRST_QUANTITY" HeaderText="Qty" DataField="FIRST_QUANTITY"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Qty_Unit" HeaderText="Unit" DataField="Qty_Unit"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="FOB" HeaderText="FOB Value+Currency" DataField="FOB"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="DELVERY_TERM" HeaderText="Delivery Term" DataField="DELVERY_TERM"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="COUNTRY" HeaderText="Country" DataField="COUNTRY"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="shipped_mode" HeaderText="ShipMode" DataField="shipped_mode"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PCD1" HeaderText="PCD" DataField="PCD1" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="First_delivery_date" HeaderText="Exfactory Dt"
                                                    DataField="First_delivery_date1" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="SECOND_DELIVERY_DATE" HeaderText="Excountry Dt"
                                                    DataField="SECOND_DELIVERY_DATE1" FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="SEGMENTS" HeaderText="Segments" DataField="SEGMENTS"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="PREMISES" HeaderText="Premises" DataField="PREMISES"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                    <br />
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_BomDtlsAccFab" runat="server"
                                        Skin="Office2007" GridLines="None" AutoGenerateColumns="False" AllowSorting="True"
                                        PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top" AllowPaging="True"
                                        AllowFilteringByColumn="True" Style="margin-bottom: 0px" EnableViewState="False"
                                        Width="1150px" OnNeedDataSource="GV_BomDtlsAccFab_NeedDataSource" 
                                        onitemdatabound="GV_BomDtlsAccFab_ItemDataBound">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    Budgeted Cost Details
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Fabric/Accessory" DataField="FabAcc"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn AllowFiltering="false">
                                                    <ItemTemplate>
                                                        <a href="javascript:popitup('bill-of-material.aspx?KeyNo=<%# Eval("Key_number") %>&FAB=<%# Eval("FabAcc") %>')">
                                                            <img src="images/Insert.gif" border="0" /></a>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                
                                                <telerik:GridTemplateColumn HeaderText="Qty" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:HiddenField ID="hdn_Cons" runat="server" Value='<%#Eval("Consumption") %>' />
                                                <asp:Label ID="lblConsumption" runat="server"></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                
                                                
                                               <telerik:GridTemplateColumn HeaderText="UOM" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblUOM" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                               
                                                
                                                <telerik:GridTemplateColumn HeaderText="Budgeted Value" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:HiddenField ID="hdn_Rate" runat="server" Value='<%#Eval("Rate") %>' />
                                                <asp:Label ID="lblRate" runat="server"></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <%--<telerik:GridBoundColumn UniqueName="Rate" HeaderText="Budgeted Value" DataField="Rate"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Extra_Per" HeaderText="%" DataField="Extra_Per"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                </telerik:GridBoundColumn>--%>
                                                <telerik:GridTemplateColumn HeaderText="%" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblCost" runat="server" Text='<%#Eval("Cost") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Purchase Type" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblImpExp" runat="server" Text='<%#Eval("ImpExp") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="PCD" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblPCD" runat="server" Text='<%#Eval("PCD1") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Required-InHouse Days" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblInhouse" runat="server" Text='<%#Eval("Inhouse") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Required-InHouse Date" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblRIH1" runat="server" Text='<%#Eval("RIH1") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                
                                                <telerik:GridTemplateColumn HeaderText="LeadTime" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblLeadTime" runat="server" Text='<%#Eval("LeadTime") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Must Order Date" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblMOD1" runat="server" Text='<%#Eval("MOD1") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="To Be Confirmed By" AllowFiltering="false">
                                                <ItemTemplate>
                                                <asp:Label ID="lblAuthorised_By" runat="server" Text='<%#Eval("Authorised_By") %>'></asp:Label>
                                                </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                
                                                
                                                
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                <table width="100%">
                    <tr>
                        <td colspan="5">
                            <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <%--<asp:AsyncPostBackTrigger ControlID="lnMS" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                    <asp:AsyncPostBackTrigger ControlID="lnViewGraph" />
                                </Triggers>
                                <ContentTemplate>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_MS" runat="server"
                                        Skin="Office2007" GridLines="None" Width="1050px" AutoGenerateColumns="False"
                                        AllowSorting="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" AllowFilteringByColumn="True" Style="margin-bottom: 0px" OnNeedDataSource="GV_MS_NeedDataSource"
                                        EnableViewState="False">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" EnableViewState="False">
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridBoundColumn UniqueName="Accessory" HeaderText="Accessory" DataField="Accessory"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="7%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Type" HeaderText="Type" DataField="Type" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="5%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Po_Date1" HeaderText="Po Date" DataField="Po_Date1"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="12%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Po_Qty" HeaderText="Po Qty" DataField="Po_Qty"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="16%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Rec_Qty" HeaderText="Rec Qty" DataField="Rec_Qty"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="16%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="NuDel_Date1" HeaderText="Del Date" DataField="NuDel_Date1"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="4%" HorizontalAlign="Right" />
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    MATERIAL STATUS
                                                </div>
                                            </CommandItemTemplate>
                                        </MasterTableView>
                                        <GroupingSettings CaseSensitive="False" />
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                
                <table width="100%">
                    <tr>
                        <td colspan="4">
                            <asp:UpdatePanel ID="UpdatePanel6" runat="server">
                                <Triggers>
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <%--<asp:AsyncPostBackTrigger ControlID="lnMS" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                    <asp:AsyncPostBackTrigger ControlID="DDL_shipped" />
                                    <asp:AsyncPostBackTrigger ControlID="lnViewGraph" />
                                </Triggers>
                                <ContentTemplate>
                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server"
                                        Skin="Office2007" GridLines="None" Width="990px" AutoGenerateColumns="False"
                                        AllowSorting="True" PageSize="15" ItemStyle-Font-Size="Small" HeaderStyle-Font-Size="Small"
                                        AlternatingItemStyle-Font-Size="Small" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                        AllowPaging="True" AllowFilteringByColumn="false" Style="margin-bottom: 0px"
                                        OnNeedDataSource="GV_TandA_NeedDataSource" OnItemDataBound="GV_TandA_ItemDataBound">
                                        <PagerStyle Mode="NextPrevAndNumeric" />
                                        <HeaderContextMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </HeaderContextMenu>
                                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                            <CommandItemTemplate>
                                                <div style="padding: 5px 5px;">
                                                    <div align="left">
                                                        TNA</div>
                                                    <div align="right">
                                                        <img src="images/RedDot.png" style="margin: 0px 3px 0px 9px;" />Delayed (Greater
                                                        than 5 Days)
                                                        <img src="images/OrangeDot.png" style="margin: 0px 3px 0px 9px;" />Delayed (0-5
                                                        Days)
                                                        <img src="images/BlueDot.png" style="margin: 0px 3px 0px 9px;" />Completed Delayed
                                                    </div>
                                                    <!-- <div align ="center">
             Target Date:
             <telerik:RadDatePicker ID="DP_HDate" runat ="server" AutoPostBack="true" Skin="Office2007" Width="150px" Height="13px" Font-Size="10px" DatePopupButton-Visible="true" OnSelectedDateChanged="DP_HDate_SelectedDateChanged">
            <DateInput ReadOnly ="true"    DateFormat="dd-MM-yyyy" ID ="DI_HDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
               </div> -->
                                                </div>
                                            </CommandItemTemplate>
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridTemplateColumn HeaderText="ID" SortExpression="ID" UniqueName="ID" Visible="false"
                                                    EditFormColumnIndex="1">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDPNO" UniqueName="EDPNO"
                                                    Visible="false" EditFormColumnIndex="1">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EDPNO") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO No" DataField="PONo" FilterControlWidth="45px"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="10%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="15%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="StatusComplete" SortExpression="StatusComplete"
                                                    HeaderText="Status" DataField="StatusComplete" AllowFiltering="false">
                                                    <ItemStyle Width="10%" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStatus" runat="server" Text='<%# Eval("StatusComplete") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn UniqueName="statusDateRevised" HeaderText="Status Dt" DataField="statusDateRevised"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="10%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="Remark" HeaderText="Remarks" DataField="Remark"
                                                    AllowFiltering="false">
                                                    <ItemStyle Width="17%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn UniqueName="DaysDelayed" SortExpression="DaysDelayed"
                                                    DataType="System.Int32" HeaderText="Days Delayed" DataField="DaysDelayed" AllowFiltering="false">
                                                    <ItemStyle Width="6%" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDaysDelayed" runat="server" Text='<%# Eval("DaysDelayed") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridBoundColumn UniqueName="login" HeaderText="UserName" DataField="login"
                                                    FilterControlWidth="45px" AllowFiltering="false">
                                                    <ItemStyle Width="17%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn UniqueName="TargetDate" HeaderText="Target Dt." DataField="TargetDate1"
                                                    SortExpression="TargetDate" AllowFiltering="false" FilterControlWidth="45px">
                                                    <ItemStyle Width="11%" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridTemplateColumn HeaderText="Log" AllowFiltering="false">
                                                    <ItemStyle Wrap="false" />
                                                    <ItemTemplate>
                                                        <a href="javascript:popitupLog('logDetails.aspx?logID=<%# Eval("ID") %>')">
                                                            <asp:Image ImageUrl="images/log.png" border="0" runat="server" ID="imgLOG" /></a>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                            </Columns>
                                            <EditFormSettings>
                                                <EditColumn UniqueName="EditCommandColumn1">
                                                </EditColumn>
                                            </EditFormSettings>
                                        </MasterTableView>
                                        <ClientSettings>
                                            <Selecting AllowRowSelect="True" />
                                        </ClientSettings>
                                        <FilterMenu EnableTheming="True">
                                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                        </FilterMenu>
                                    </telerik:RadGrid>
                                </ContentTemplate>
                            </asp:UpdatePanel>
                        </td>
                    </tr>
                </table>
                
                 
                
                             <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                              <Triggers>
                                     <asp:AsyncPostBackTrigger ControlID="ddlBrand" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlBuyer" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlStyle" />
                                    <asp:AsyncPostBackTrigger ControlID="ddlKeyNo" />
                                    <asp:AsyncPostBackTrigger ControlID="lnBOM" />
                                    <%--<asp:AsyncPostBackTrigger ControlID="lnMS" />--%>
                                    <asp:AsyncPostBackTrigger ControlID="lnTNA" />
                                    <asp:PostBackTrigger ControlID="btnExpertToExcelAll" />
         </Triggers>
                    <ContentTemplate>
                    
                    <div style="text-align:left;" id="PrintRpt" runat="server">
                    <asp:Button ID="btnPrint" runat="server" style="background-color: #ffc080; background-image: none; border-style:solid; border-width:1; border-color: Gray; border-radius: 5px;" OnClientClick="printTable();" Text="Print Merchant Report" /> &nbsp; 
                   <asp:Button ID="btnExpertToExcelAll" runat="server" style="background-color: #ffc080; background-image: none; border-style:solid; border-width:1; border-color: Gray; border-radius: 5px;" 
                            onclick="btnExpertToExcelAll_Click" Text="Export To Excel" />
                 </div>
                   
                   
<div>
        <table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblReport" runat="server">
        <tr>
            <td align="left">
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td width="70%" align="left" style="font: normal 28px/50px Arial, Helvetica, sans-serif;
                            color: #000000;">
                           <b> <%=Session["CompanyName"]%> - </b> <%=Session["CompanyUnit"]%>
                        </td>
                        <td width="25%" align="right" style="font: bold 20px/28px Arial, Helvetica, sans-serif;">
                            <asp:Label ID="lblMerRep" runat="server"></asp:Label>
                        </td>
                        <td width="5%" align="right" style="font: bold 20px/28px Arial, Helvetica, sans-serif;">
                        &nbsp;
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="left">
                <table width="100%" border="0" cellspacing="0" cellpadding="0" style="font: normal 15px/28px Arial, Helvetica, sans-serif;
                    color: #000000;">
                    <tr>
                        <td align="left" style="font: bold 16px/28px Arial, Helvetica, sans-serif;width:82px;">
                            Style No :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblStyleNo" runat="server"></asp:Label>
                        </td>
                        <td align="left" style="font: bold 16px/28px Arial, Helvetica, sans-serif;width:82px;">
                            Ord.Date :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblOrderDate" runat="server"></asp:Label>
                        </td>
                        <td align="left" style="font: bold 16px/28px Arial, Helvetica, sans-serif;width:100px;">
                            Description :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblDescRep" runat="server"></asp:Label>
                        </td>
                        <td align="left" style="font: bold 16px/28px Arial, Helvetica, sans-serif;width:82px;">
                            Buyer :
                        </td>
                        <td align="left">
                            <asp:Label ID="lblBuyerRep" runat="server"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>

        <tr>
            <td align="left">
                <table width="100%" border="1" bordercolor="#000000" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top">
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top">
                                    <asp:Literal ID="litBuyerOrder" runat="server"></asp:Literal>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" valign="top">
                                     <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="0"
                                            style="font: bold 13px Arial, Helvetica, sans-serif; border-collapse: collapse">
                                            <tr>
                                                <td width="150px" height="150px" align="left" valign="top" style="padding: 10px 0 0 8px">&nbsp;
                                                    <%--<img src="../shirt-img.jpg" width="200" height="148" />--%>
                                                    <asp:Image ID="imgCloth" runat="server" Height="140px" Width="140px" />
                                                </td>
                                                <td width="40%" align="left" valign="bottom">
                                                    <table width="100%" border="1" bordercolor="#cccccc" cellspacing="0" cellpadding="0"
                                                        style="border-collapse: collapse; padding: 4px; font-size: 12px; font-weight: normal">
                                                        <tr>
                                                            <td align="left">
                                                                <strong>Fabrication Premises</strong> &nbsp; <%=Session["CompanyUnit"]%> 
                                                            </td>
                                                        </tr>
                                                        <%--<tr>
                                                            <td align="left">
                                                                <%=Session["CompanyUnit"]%> 
                                                            </td>
                                                        </tr>--%>
                                                        <tr>
                                                            <td align="left">
                                                                &nbsp;
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2" align="left" valign="top">
                                                    <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                                        <tr>
                                                            <td width="32%" height="25" align="left">
                                                                &nbsp; Cutting Order :- <asp:Label ID="lblCuttingOrder" runat="server"></asp:Label> / Recvd :- <asp:Label ID="lblCuttingRecv" runat="server"></asp:Label>
                                                            </td>
                                                        </tr>
                                                    </table>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </td>

                       
                        <td align="left" valign="top">
                                <asp:Literal ID="litFabricStatus" runat="server"></asp:Literal>    
                                <br /><br />
                                <table border="1" width="100%" cellspacing="0" cellpadding="3" style="font:normal 12px Arial, Helvetica, sans-serif; color:#000000; border-collapse:collapse;">
                               
                                    <asp:Literal ID="litProcess" runat="server"></asp:Literal>
                                </table> 
                                <br /><br />
                                <table border="1" width="100%" cellspacing="0" cellpadding="3" style="font:normal 12px Arial, Helvetica, sans-serif; color:#000000; border-collapse:collapse;">
                               
                                    <asp:Literal ID="litIE" runat="server"></asp:Literal>
                                </table> 
                                
                          </td>
                        <td align="left" valign="top">
                        <asp:Literal ID="litTrimStatus" runat="server"></asp:Literal>
                         </td>
                        <td align="left" valign="top" id="tblTAStatusMerchant" runat="server">
                        <asp:Literal ID="litTAStatus" runat="server"></asp:Literal>
                        
                         </td>
                    </tr>
                </table>
            </td>
        </tr>

       <%-- <tr id="trProcess" runat="server">
            <td align="left">
             <table border="1" cellspacing="0" cellpadding="0" style="font:normal 12px Arial, Helvetica, sans-serif; color:#000000; border-collapse:collapse; border:2px solid #000000;">
                    <asp:Literal ID="litProcess" runat="server"></asp:Literal>
                </table>
            </td>
            </tr>
        <tr>--%>
            </tr>
        
        </table>
        
        <table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblGlobalTAStatus" runat="server">
        <tr>
        <td>
        <asp:Literal ID="litGlobalTAndA" runat="server"></asp:Literal>
        </td>
        </tr>
        </table>
</div>

                               
                                    
         </ContentTemplate>
                    </asp:UpdatePanel>
                    
                <asp:UpdateProgress id="updateProgress" runat="server">
     <ProgressTemplate>
            <div style="position: fixed; text-align: center; height: 100%; width: 100%; top: 0; right: 0; left: 0; 
                z-index: 9999999; background-color: #000000; opacity: 0.7;">
                    <asp:Image ID="imgUpdateProgress" runat="server" 
                    ImageUrl="images/loading.gif" AlternateText="Loading ..." 
                    ToolTip="Loading ..." style="padding: 10px;position:fixed;top:45%;left:50%;" />
            </div>
     </ProgressTemplate>
</asp:UpdateProgress>
            </td>
        </tr>
    </table>

    
</asp:Content>
