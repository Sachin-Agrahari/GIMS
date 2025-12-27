<%@ Control Language="C#" AutoEventWireup="true" Inherits="TNA_AdvanceTNA_UC" Codebehind="AdvanceTNA_UC.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<link href="../lw/lightwindow.css" rel="stylesheet" type="text/css" />

<script src="../lw/prototype.js" type="text/javascript"></script>

<script src="../lw/effects.js" type="text/javascript"></script>
<link href="css/NewStyle.css" rel="stylesheet" />
<script src="../lw/lightwindow.js" type="text/javascript"></script>
<style>
    .CheckBox {
        font-family: Calibri;
        font-size: 12px;
    }
    .TdHead {
        font-family: Calibri;
        font-size: 12px;
    }
    .TxtNormal {
        font-family: Calibri;
        font-size: 12px;
        width: 60px;
    }
    .auto-style1 {
        width: 84px;
    }
    .auto-style3 {
        font-family: Calibri;
        font-size: 12px;
        width: 98px;
    }
    .auto-style4 {
        font-family: Calibri;
        font-size: 12px;
        width: 67px;
    }

    .auto-style5 {
        width: 59px;
    }

    .auto-style6 {
        font-family: Calibri;
        font-size: 12px;
        width: 77px;
    }

    .DropDown {
        font-family: Calibri;
        font-size: 12px;
    }
</style>

<style type="text/css">
    .Display {
        display: none;
    }

    .calPosition {
        position: absolute;
    }

    .loading {
        background-color: #eeeefd;
        height: 100%;
        width: 100%;
        text-align: center;
    }

    .txtAlign {
        text-align: right;
    }

    .loading img {
        margin-top: 120px;
        height: 33px;
    }

    .ME {
        -moz-box-shadow: inset 0px 1px 0px 0px #a4e271;
        -webkit-box-shadow: inset 0px 1px 0px 0px #a4e271;
        box-shadow: inset 0px 1px 0px 0px #a4e271;
        background: -webkit-gradient(linear, left top, left bottom, color-stop(0.05, #89c403), color-stop(1, #577511));
        background: -moz-linear-gradient(top, #89c403 5%, #577511 100%);
        background: -webkit-linear-gradient(top, #89c403 5%, #577511 100%);
        background: -o-linear-gradient(top, #89c403 5%, #577511 100%);
        background: -ms-linear-gradient(top, #89c403 5%, #577511 100%);
        background: linear-gradient(to bottom, #89c403 5%, #577511 100%);
        filter: progid:DXImageTransform.Microsoft.gradient(startColorstr= '#89c403', endColorstr= '#577511',GradientType=0);
        background-color: #89c403;
        -moz-border-radius: 6px;
        -webkit-border-radius: 6px;
        border-radius: 6px;
        border: 1px solid #74b807;
        display: inline-block;
        cursor: pointer;
        color: #ffffff;
        font-family: arial;
        font-size: 15px;
        font-weight: bold;
        padding: 6px 24px;
        text-decoration: none;
        text-shadow: 0px 1px 0px #528009;
    }

        .ME:hover {
            background: -webkit-gradient(linear, left top, left bottom, color-stop(0.05, #577511), color-stop(1, #89c403));
            background: -moz-linear-gradient(top, #577511 5%, #89c403 100%);
            background: -webkit-linear-gradient(top, #577511 5%, #89c403 100%);
            background: -o-linear-gradient(top, #577511 5%, #89c403 100%);
            background: -ms-linear-gradient(top, #577511 5%, #89c403 100%);
            background: linear-gradient(to bottom, #577511 5%, #89c403 100%);
            filter: progid:DXImageTransform.Microsoft.gradient(startColorstr= '#577511', endColorstr= '#89c403',GradientType=0);
            background-color: #577511;
        }

        .ME:active {
            position: relative;
            top: 1px;
        }

    .style2 {
        height: 22px;
        font-weight: bold;
        font-size: medium;
    }

    .style3 {
    }

    .style5 {
        width: 147px;
        text-align: left;
    }

    .style6 {
        width: 612px;
    }



    .style7 {
        width: 6px;
    }

    .modalBackground {
        background-color: #605f5f;
        filter: alpha(opacity=80);
        opacity: 0.8;
        z-index: 10000;
    }

    .modalBackgroundPanel {
        background-color: white;
        filter: alpha(opacity=80);
        opacity: 0.8;
        z-index: 10000;
    }

    #calendarContainerOverride table {
        width: 0px;
        height: 0px;
    }

        #calendarContainerOverride table tr td {
            padding: 0;
            margin: 0;
        }

    .content {
        min-width: 300px;
        width: 307px;
        min-height: 150px;
        margin: 20px auto;
        background: white;
        position: relative;
        z-index: 103;
        padding: 10px;
        border-radius: 5px;
        box-shadow: 0 2px 5px #605f5f;
    }

    .bgClr {
        background-color: Green;
    }

    .ActiveBtn {
        background-color: #ff9000;
    }

    .NormalBtn {
        background-color: #ececec;
    }

    .divWaiting {
        position: absolute;
        background-color: #bdb9b9;
        z-index: 2147483647 !important;
        opacity: 0.8;
        overflow: hidden;
        text-align: center;
        top: 0;
        left: 0;
        height: 125%;
        width: 100%;
        padding-top: 20%;
    }

    .GridBAckGroundColor {
        background-color: #eeeefd;
        -moz-box-shadow: 0px -6px 11px 2px #000000;
    }
</style>


<script language="javascript" type="text/javascript">
    function Popup(sender, args) {
        sender.Owner.showPopup();
    }

</script>


<telerik:RadCodeBlock ID="RadCodeBlock" runat="server">

    <script language="javascript" type="text/javascript">
        function ChkStatus(rowindex) {
            <%-- var masterTable = $find("<%= RdTNAAdvanced.ClientID %>").get_masterTableView();
            var txtQuantityE = masterTable.get_dataItems()[rowindex].findElement('DDL_Status');

            if (txtQuantityE.value == 1) {
                txtQuantityE.value = 6;
                alert('Enter Completion Date first');
            }
            else {
                masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;
            }--%>

            alert(rowindex);
        }


    </script>
</telerik:RadCodeBlock>
<%--<asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
    runat="server" AssociatedUpdatePanelID="UpdtPnlExpandableGrid">
    <ProgressTemplate>
        <div class="divWaiting">
            <asp:Image ID="imgWait" runat="server"
                ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>--%>

<asp:UpdatePanel ID="UpdtPnlExpandableGrid" runat="server">
    <ContentTemplate>
        <table style="width: 1000px">

            <tr>
                <td style="font-family: Calibri; font-size: 12px">

                    <asp:HiddenField ID="HDueStart" runat="server" Value="0" />
                    <asp:HiddenField ID="HDueSelectedDate" runat="server" />
                    <asp:HiddenField ID="HShippedStatus" runat="server" Value="0" />
                    <asp:HiddenField ID="HSmlBO" runat="server" Value="0" />

                </td>
            </tr>
            <tr>
                <td colspan="14">
                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RdTNAAdvanced" runat="server"
                        Skin="Office2007" GridLines="None" Width="1250px" AutoGenerateColumns="False"
                        AllowSorting="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                        EnableLinqExpressions="False" AllowPaging="True" AllowFilteringByColumn="True"
                        Style="margin-bottom: 0px" OnNeedDataSource="RdTNAAdvanced_NeedDataSource" OnItemDataBound="RdTNAAdvanced_ItemDataBound"
                        AllowAutomaticInserts="True" MasterTableView-DetailTables="RdTNAAdvanced_DetailTableDataBind" OnItemCommand="RdTNAAdvanced_ItemCommand"
                         OnItemCreated="RdTNAAdvanced_ItemCreated" OnDetailTableDataBind="RdTNAAdvanced_DetailTableDataBind" OnPreRender="RdTNAAdvanced_PreRender"
                           ShowGroupPanel="True">
                        <ClientSettings AllowDragToGroup="True" >
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>

                        <PagerStyle Mode="NextPrevAndNumeric" />

                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>
                        
                       

                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" DataKeyNames="BuyerStyleGroup"  ClientDataKeyNames="BuyerStyleGroup">

                            <DetailTables>

                                <telerik:GridTableView Name="AccDetails" runat="server" AllowPaging="false" ShowHeader="false" CssClass="GridBAckGroundColor">
                                    <%--BackColor="#cccccc"--%>
                                    <ParentTableRelation>
                                        <telerik:GridRelationFields DetailKeyField="BuyerStyleGroup" MasterKeyField="BuyerStyleGroup"></telerik:GridRelationFields>
                                    </ParentTableRelation>
                                    <RowIndicatorColumn>
                                        <HeaderStyle Width="20px" />
                                    </RowIndicatorColumn>
                                    <ExpandCollapseColumn>
                                        <HeaderStyle Width="20px" />
                                    </ExpandCollapseColumn>
                                    <Columns>
                                        <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
                                            EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-Width="45px">
                                            <ItemTemplate>
                                                <div style="display: none">
                                                    <asp:Label runat="server" ID="lbl_ClosureDT" Text='<%# Eval("TargetDate") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="lbl_StatusDtAllowed" Text='<%# Eval("StatusDtAllowed") %>'></asp:Label>
                                                </div>
                                                <asp:CheckBox ID="CHK_Select" runat="server" Width="35px" />
                                                <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server">
                                                </telerik:GridCheckBoxColumnEditor>
                                            </ItemTemplate>
                                            <ItemStyle Width="45px" />
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Log" AllowFiltering="false">
                                            <ItemStyle Wrap="false" Width="55px" />
                                            <ItemTemplate>
                                                <a href="logDetails.aspx?logID=<%# Eval("ID") %>" style="z-index: 9999; left: 0;"
                                                    class="lightwindow" title="" caption="" params="lightwindow_width=900,lightwindow_height=240,lightwindow_type=external">
                                                    <img src="../TandAapproval/images/log.png" border="0" /></a> <a href="DescriptiveRemarks.aspx?RemarkID=<%# Eval("ID") %>"
                                                        style="z-index: 9999; left: 0;" class="lightwindow" title="" caption="" params="lightwindow_width=370,lightwindow_height=250,lightwindow_type=external">
                                                        <img src="../TandAapproval/images/write_icon.gif" border="0" /></a>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <%--  <telerik:GridTemplateColumn HeaderText="ID" SortExpression="ID" UniqueName="ID" Visible="false"
                                            EditFormColumnIndex="1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDP_NUMBER" UniqueName="EDP_NUMBER"
                                            Visible="false" EditFormColumnIndex="1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EdpNo") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="PO No OR Brand" SortExpression="PONO" UniqueName="PONO"
                                            Visible="false" EditFormColumnIndex="1">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_PONO" Text='<%# Eval("PONo")!= System.DBNull.Value  ? Eval("PONo").ToString() :  Eval("Brand").ToString() %>'></asp:Label>
                                            </ItemTemplate>

                                        </telerik:GridTemplateColumn>
                                        <telerik:GridBoundColumn UniqueName="Brand" HeaderText="Brand" DataField="Brand"
                                            Visible="false" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">

                                            <ItemStyle Width="2px" />                                              
                                        </telerik:GridBoundColumn>--%>

                                        <telerik:GridTemplateColumn HeaderText="Responsible" SortExpression="UserName1" UniqueName="UserName1"
                                            EditFormColumnIndex="1" DataField="Login"
                                            FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_Login" Text='<%# Eval("Login") %>' Width="110px"></asp:Label>
                                                <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>' Visible="false"></asp:Label>
                                                <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EdpNo") %>' Visible="false"></asp:Label>
                                                <asp:Label runat="server" ID="lbl_PONO" Text='<%# Eval("PONo")!= System.DBNull.Value  ? Eval("PONo").ToString() :  Eval("Brand").ToString() %>' Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="110px" />
                                        </telerik:GridTemplateColumn>


                                        <telerik:GridTemplateColumn HeaderText="Buyer" SortExpression="Name" UniqueName="Name"
                                            EditFormColumnIndex="1" DataField="Name"
                                            FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_Buyer" Text='<%# Eval("Name") %>' Width="70px"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="88px" />
                                        </telerik:GridTemplateColumn>




                                        <telerik:GridTemplateColumn UniqueName="STYLENO1" HeaderText="Style No" DataField="STYLENO"
                                            FilterControlWidth="60px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkStyle" runat="server" Text='<%# Eval("STYLENO") %>' Width="90px"
                                                    CommandName="StyleNoPopup" CommandArgument='<%# Eval("EDPNO") %>' />
                                            </ItemTemplate>
                                            <ItemStyle Width="90px" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn UniqueName="quantity" HeaderText="Qty">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_quantity" Text='<%# Eval("quantity") %>' Width="35px"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="35px" />
                                        </telerik:GridTemplateColumn>



                                        <telerik:GridTemplateColumn HeaderText="Activity" DataField="act_name"
                                            AllowFiltering="false" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="HDDTM" runat="server" Value='<%#Eval("DTTM") %>' />
                                                <asp:HiddenField ID="HTNAentry" runat="server" Value='<%#Eval("TNA_ENTRY_DATE") %>' />
                                                <asp:Label ID="LblActivity" runat="server" Text='<%#Eval("act_name") %>' Font-Underline="true" Width="75px"></asp:Label>
                                            </ItemTemplate>

                                            <ItemStyle Width="75px"></ItemStyle>
                                        </telerik:GridTemplateColumn>



                                        <telerik:GridTemplateColumn UniqueName="Color" HeaderText="Print/Color" DataField="Color">
                                            <ItemTemplate>
                                                <asp:Label runat="server" ID="lbl_Color" Text='<%# Eval("Color") %>' Width="65px"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="65px" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Target Closure Dt" SortExpression="TargetDate"
                                            UniqueName="TargetDate" EditFormColumnIndex="1" AllowFiltering="false">
                                            <ItemStyle Width="60px" />

                                            <ItemTemplate>

                                                <telerik:RadDatePicker ID="DP_TargetDate" runat="server" Skin="Office2007" Width="60px"
                                                    Height="13px" Font-Size="9px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("TargetDate").ToString()) != System.DateTime.MinValue ? Eval("TargetDate") : System.DBNull.Value %>' Enabled="false">
                                                    <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DI_TargetDt2"
                                                        runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("TargetDate").ToString()) != System.DateTime.MinValue ? Eval("TargetDate") : System.DBNull.Value %>' />
                                                </telerik:RadDatePicker>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Expected Closure Dt." ItemStyle-Width="70px"
                                            AllowFiltering="false">
                                            <ItemTemplate>

                                                <telerik:RadDatePicker ID="DP_ExpCloserDt" runat="server" Skin="Office2007" Width="60px"
                                                    Height="13px" Font-Size="9px" DatePopupButton-Visible="false" DbSelectedDate='<%# Eval("Ex_Closure_dt").ToString() != "" ? Eval("Ex_Closure_dt") : System.DBNull.Value %>' AutoPostBack="true" OnSelectedDateChanged="DP_ExpCloserDt_SelectedDateChanged">
                                                    <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DI_TargetDt"
                                                        runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# Eval("Ex_Closure_dt").ToString() != "" ? Eval("Ex_Closure_dt") : System.DBNull.Value %>' />
                                                </telerik:RadDatePicker>
                                            </ItemTemplate>
                                            <ItemStyle Width="70px" />
                                        </telerik:GridTemplateColumn>


                                        <telerik:GridTemplateColumn HeaderText="Current Status" SortExpression="Status" UniqueName="Status"
                                            AllowFiltering="false">
                                            <ItemStyle Width="63px" />
                                            <ItemTemplate>
                                                <asp:DropDownList ID="DDL_Status" runat="server" Width="63px" Height="18px" Font-Size="9px" AutoPostBack="true" OnSelectedIndexChanged="DDL_Status_SelectedIndexChanged">
                                                    <asp:ListItem Text="Not Started" Value="0"></asp:ListItem>
                                                    <asp:ListItem Text="Complete" Value="1"></asp:ListItem>
                                                    <asp:ListItem Text="N/A" Value="2"></asp:ListItem>
                                                </asp:DropDownList>
                                                <asp:Label ID="lbl_Status" runat="server" Text='<%# Eval("Status") %>' Visible="false"></asp:Label>
                                                <asp:HiddenField ID="HD_Status" runat="server" />

                                                <asp:ModalPopupExtender ID="modelPopup_StatusDate" runat="server" TargetControlID="ds"
                                                    PopupControlID="CalDAte" CancelControlID="btnCancel" BackgroundCssClass="modalBackground">
                                                </asp:ModalPopupExtender>
                                                <asp:Button ID="ds" runat="server" CssClass="Display" />
                                                <telerik:RadCalendar ID="CalDAte" runat="server" CssClass="Display" DisplayDateFormat="dd-MM-yyyy" AutoPostBack="true" Font-Names="Arial, Verdana, Tahoma" ForeColor="Black" Style="border-color: #ececec" Skin="Office2007"></telerik:RadCalendar>

                                                <asp:Panel ID="Panel_StatusDate" runat="server" Width="307px" Height="150px" Style="display: none">
                                                    <div class='content'>
                                                        <table width="290px" border="1" style="border-style: double; border-color: #FFCC00;">

                                                            <tr align="center" id="calendarContainerOverride">
                                                                <td style="float: left; padding: 70px; font-weight: bold; font-size: small; color: black;">Select Completion Date
                                                   <br />
                                                                    <asp:TextBox ID="txtStatusDate1" runat="server" Width="150px"></asp:TextBox>
                                                                    <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtStatusDate1" Format="dd-MMM-yyyy"></asp:CalendarExtender>

                                                                    <asp:Button ID="btnOK" runat="server" Text="Ok" ValidationGroup="req" />
                                                                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" /></td>
                                                            </tr>

                                                        </table>
                                                    </div>


                                                </asp:Panel>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="Status Remarks" SortExpression="Remarks"
                                            UniqueName="Remarks" AllowFiltering="false">
                                            <ItemStyle Width="60px" />
                                            <ItemTemplate>
                                                <telerik:RadTextBox ToolTip='<%# Eval("Remark") %>' ID="tbRemarks" runat="server"
                                                    Text='<%# Eval("Remark") %>' Skin="Office2007" Width="60px" Font-Size="9px">
                                                </telerik:RadTextBox>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Completion Date" ItemStyle-Width="68px"
                                            AllowFiltering="false">
                                            <ItemTemplate>

                                                <telerik:RadDatePicker ID="DP_StatusDate" runat="server" Skin="Office2007" Width="68px"
                                                    Height="13px" Font-Size="9px" DatePopupButton-Visible="false" Calendar-RangeMaxDate='<%# DateTime.Now  %>' DbSelectedDate='<%# Eval("statusDateRevised").ToString() != "" ? Eval("statusDateRevised") : System.DBNull.Value %>' AutoPostBack="true" OnSelectedDateChanged="DP_StatusDate_SelectedDateChanged">
                                                    <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DI_TargetDt"
                                                        runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# Eval("statusDateRevised").ToString() != "" ? Eval("statusDateRevised") : System.DBNull.Value %>' />
                                                </telerik:RadDatePicker>
                                            </ItemTemplate>
                                            <ItemStyle Width="68px" />
                                        </telerik:GridTemplateColumn>


                                        <telerik:GridBoundColumn UniqueName="PCDString" HeaderText="PCD" DataField="PCDString"
                                            AllowFiltering="false">
                                            <ItemStyle Width="145px" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn HeaderText="Days Delayed" AllowFiltering="false">
                                            <ItemTemplate>
                                                <asp:HiddenField ID="hdnDayDelayed" Value='<%#Eval("DaysDelayedStr") %>' runat="server" />
                                                <asp:Label ID="lblTextDayDelay" runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="80px" HorizontalAlign="Right"></ItemStyle>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Closure Remark" SortExpression="ClosureRemark"
                                            UniqueName="ClosureRemark" AllowFiltering="false">

                                            <ItemTemplate>
                                                <telerik:RadTextBox ID="tbClosureRemark" runat="server" Text='<%# Eval("ClosureRemark") %>'
                                                    Skin="Office2007" Width="77px" Height="13px" Font-Size="11px">
                                                </telerik:RadTextBox>
                                            </ItemTemplate>
                                            <ItemStyle Width="92px"></ItemStyle>
                                        </telerik:GridTemplateColumn>

                                    </Columns>

                                </telerik:GridTableView>
                            </DetailTables>

                            <CommandItemTemplate>
                                <table width="100%">
                                    <tr valign="middle">
                                        <td align="left" style="width: 305px">

                                            <asp:Button ID="BTN_Save" runat="server" Text="Save" Width="78px" Font-Size="10px"
                                                ValidationGroup="ValidSave" OnClick="BTN_Save_Click" />

                                            <asp:Button ID="BTN_ExpectedCloser" runat="server" Text="Clear Ex.Closer Dt." Width="100px" Font-Size="10px"
                                                ValidationGroup="ValidSave" OnClick="BTN_ExpectedCloser_Click" />

                                            <asp:Button ID="BTN_Completion" runat="server" Text="Clear Completion Dt." Width="110px" Font-Size="10px"
                                                ValidationGroup="ValidSave" OnClick="BTN_Completion_Click" />



                                        </td>
                                        <td align="right">
                                            <asp:Button ID="btn_ByOrder" runat="server" Text="●Buyer Order" Width="78px" Font-Size="10px"
                                                BorderStyle="Double" CssClass="ActiveRow_Office2007" OnClick="btn_ByOrder_Click" />
                                            <asp:Button ID="btnSampleOrer" runat="server" Text="Sample Order" Width="78px" Font-Size="10px"
                                                BorderStyle="Double" CssClass="GridRow_Office2007" OnClick="btnSampleOrer_Click" />

                                        </td>
                                        <td align="center">
                                            <telerik:RadDatePicker ID="DP_HDate" runat="server" Visible="false" AutoPostBack="true"
                                                Skin="Office2007" Width="70px" Font-Size="10px" DatePopupButton-Visible="false">
                                                <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DateInput1"
                                                    runat="server" DisplayDateFormat="dd-MM-yyyy" />
                                            </telerik:RadDatePicker>
                                            Shipped Status :
                                    <asp:DropDownList ID="DDLShippedStatus" runat="server" CssClass="DropDown" OnSelectedIndexChanged="DDLShippedStatus_SelectedIndexChanged" AutoPostBack="true">
                                        <asp:ListItem Text="Un Shipped" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Shipped" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Both" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                        </td>

                                        <td style="width: 550px" align="right">


                                            <asp:Button ID="BtnChallan" runat="server" Text="Genrate Challan" BorderStyle="Double"
                                                CssClass="GridRow_Office2007" Width="120px" OnClick="BtnChallan_Click" Visible="false" />


                                            <asp:Button ID="BtnAll" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                                                Width="100px" OnClick="BtnAll_Click" />

                                            <asp:Button ID="BtnComplete" runat="server" Text="Completed" CssClass="GridRow_Office2007"
                                                BorderStyle="Double" Width="100px" OnClick="BtnComplete_Click" />

                                            <asp:Button ID="BtnDue" runat="server" Text="Due" CssClass="ActiveRow_Office2007"
                                                BorderStyle="Double" Width="100px" OnClick="BtnDue_Click" />

                                            <asp:Label ID="LblasON" runat="server" Text="As On" Visible="false"></asp:Label>

                                            <telerik:RadDatePicker ID="DP_CompairDt" runat="server" Skin="Office2007" Width="70px" SelectedDate='<%# DateTime.Now %>'
                                                Height="13px" Font-Size="10px" DatePopupButton-Visible="false" AutoPostBack="true" Visible="false" OnSelectedDateChanged="DP_CompairDt_SelectedDateChanged">
                                                <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MMM-yyyy" ID="DI_CompairDt"
                                                    runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                            </telerik:RadDatePicker>

                                            <asp:Button ID="BtnDelayed" runat="server" Text="Delayed" CssClass="GridRow_Office2007"
                                                BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />

                                        </td>
                                    </tr>
                                </table>

                            </CommandItemTemplate>
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>
                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
                                    EditFormColumnIndex="1" AllowFiltering="false" ItemStyle-Width="50px">
                                    <ItemTemplate>
                                        <div style="display: none">
                                            <asp:Label runat="server" ID="lbl_ClosureDT" Text="" ></asp:Label>
                                        </div>
                                        <asp:CheckBox ID="CHK_Select" runat="server" Visible="false" />
                                        <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server">
                                        </telerik:GridCheckBoxColumnEditor>
                                    </ItemTemplate>
                                    <ItemStyle Width="50px" />
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Log" AllowFiltering="false">
                                    <ItemStyle Wrap="false" Width="50" />
                                    <ItemTemplate>
                                        <a href="logDetails.aspx?logID=1" style="z-index: 9999; left: 0;"
                                            class="lightwindow" title="" caption="" params="lightwindow_width=900,lightwindow_height=240,lightwindow_type=external">
                                            <img src="../TandAapproval/images/log.png" border="0" /></a> <a href="DescriptiveRemarks.aspx?RemarkID=1"
                                                style="z-index: 9999; left: 0;" class="lightwindow" title="" caption=""
                                                params="lightwindow_width=370,lightwindow_height=250,lightwindow_type=external">
                                                <img src="../TandAapproval/images/write_icon.gif" border="0" /></a>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <%--<telerik:GridTemplateColumn HeaderText="ID" SortExpression="ID" UniqueName="ID" Visible="false"
                                    EditFormColumnIndex="1">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDP_NUMBER" UniqueName="EDP_NUMBER"
                                    Visible="false" EditFormColumnIndex="1">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EdpNo") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="PO No OR Brand" SortExpression="PONO" UniqueName="PONO"
                                    Visible="false" EditFormColumnIndex="1">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="lbl_PONO" Text='<%# Eval("PONo")!= System.DBNull.Value  ? Eval("PONo").ToString() :  Eval("Brand").ToString() %>'></asp:Label>
                                    </ItemTemplate>

                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="Brand" HeaderText="Brand" DataField="Brand"
                                    Visible="false" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">

                                    <ItemStyle Width="2px" />
                                </telerik:GridBoundColumn>--%>


                                <telerik:GridBoundColumn UniqueName="UserName1" HeaderText="Responsible" DataField="Login"
                                    FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="135px" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="Name1" HeaderText="Buyer" DataField="Name" FilterControlWidth="45px"
                                    AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="90px" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn UniqueName="STYLENO1" HeaderText="Style No" DataField="STYLENO"
                                    FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkStyle" runat="server" Text='<%# Eval("STYLENO") %>' Width="80px" CommandName="StyleNoPopup" CommandArgument='<%# Eval("STYLENO") %>' />

                                    </ItemTemplate>
                                    <ItemStyle Width="100px" />
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="quantity" HeaderText="Qty"  DataField="quantity"
                                    AllowFiltering="false">
                                    <ItemStyle Width="40px" HorizontalAlign="Right" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Activity" DataField="act_name" UniqueName="ActExpand"
                                    AllowFiltering="false" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemTemplate>
                                        <asp:Label ID="LblActivity" runat="server" Text="" Font-Underline="true" Visible="false"></asp:Label>
                                           <asp:HiddenField ID="HDDTM" runat="server" Value="01-Jan-2015" />
                                                <asp:HiddenField ID="HTNAentry" runat="server" Value="01-Jan-2015" />
                                               
                                        <asp:ImageButton ID="ImgBtn" runat="server" ImageUrl="~/TandAapproval/images/Plus1.png" CommandName="Expand" />
                                    </ItemTemplate>

                                    <ItemStyle Width="100px"></ItemStyle>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="Color" HeaderText="Print/Color" DataField="Qty"
                                    FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="50px" />
                                </telerik:GridBoundColumn>
                                <telerik:GridTemplateColumn HeaderText="Target Closure Dt" SortExpression="TargetDate"
                                    UniqueName="TargetDate" EditFormColumnIndex="1" AllowFiltering="false">
                                    <ItemStyle Width="80px" />

                                    <ItemTemplate>

                                        <telerik:RadDatePicker ID="DP_TargetDate" runat="server" Skin="Office2007" Width="70px"
                                            Height="13px" Font-Size="10px" DatePopupButton-Visible="false"
                                            Visible="false">
                                          
                                        </telerik:RadDatePicker>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Expected Closure Dt." ItemStyle-Width="80px"
                                    AllowFiltering="false">
                                    <ItemTemplate>
                                        <telerik:RadDatePicker ID="DP_ExpCloserDt" runat="server" Skin="Office2007" Width="70px"
                                            Height="13px" Font-Size="10px" DatePopupButton-Visible="false"
                                            Visible="false">
                                         
                                        </telerik:RadDatePicker>
                                    </ItemTemplate>
                                    <ItemStyle Width="80px" />
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Current Status" SortExpression="Status" UniqueName="Status"
                                    AllowFiltering="false">
                                    <ItemStyle Width="80px" />
                                    <ItemTemplate>
                                        <asp:DropDownList ID="DDL_StatusMain" runat="server" Width="79px" Height="18px" Font-Size="11px" AutoPostBack="false" Visible="false">
                                            <asp:ListItem Text="Not Started"></asp:ListItem>
                                            <asp:ListItem Text="Complete"></asp:ListItem>
                                            <asp:ListItem Text="N/A"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="lbl_Status" runat="server" Text="" Visible="false"></asp:Label>
                                        <asp:HiddenField ID="HD_Status" runat="server" />

                                        <asp:ModalPopupExtender ID="modelPopup_StatusDate" runat="server" TargetControlID="ds"
                                            PopupControlID="CalDAte" CancelControlID="btnCancel" BackgroundCssClass="modalBackground">
                                        </asp:ModalPopupExtender>
                                        <asp:Button ID="ds" runat="server" CssClass="Display" />
                                        <telerik:RadCalendar ID="CalDAte" runat="server" CssClass="Display" DisplayDateFormat="dd-MM-yyyy" AutoPostBack="true" Font-Names="Arial, Verdana, Tahoma" ForeColor="Black" Style="border-color: #ececec" Skin="Office2007"></telerik:RadCalendar>

                                        <asp:Panel ID="Panel_StatusDate" runat="server" Width="307px" Height="150px" Style="display: none">
                                            <div class='content'>
                                                <table width="290px" border="1" style="border-style: double; border-color: #FFCC00;">
                                                    <tr align="center" id="calendarContainerOverride">
                                                        <td style="float: left; padding: 70px; font-weight: bold; font-size: small; color: black;">Select Completion Date
                                                   <br />
                                                            <asp:TextBox ID="txtStatusDate1" runat="server" Width="150px"></asp:TextBox>
                                                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtStatusDate1" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                                                            <asp:Button ID="btnOK" runat="server" Text="Ok" ValidationGroup="req" />
                                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" /></td>
                                                    </tr>
                                                </table>
                                            </div>


                                        </asp:Panel>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Status Remarks" SortExpression="Remarks"
                                    UniqueName="Remarks" AllowFiltering="false">
                                    <ItemStyle Width="80px" />
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="tbRemarks" runat="server"
                                          Text="" Skin="Office2007" Width="75px" Height="13px" Font-Size="11px" Visible="false">
                                        </telerik:RadTextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Completion Date" SortExpression="statusDateRevised"
                                    UniqueName="statusDateRevised" DataField="statusDateRevised" EditFormColumnIndex="1"
                                    AllowFiltering="false">
                                    <ItemStyle Width="80px" />
                                    <ItemTemplate>

                                        <asp:HiddenField ID="HD_Expon" runat="server" Value="" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="PCD" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:Label ID="LblPCD" runat="server" Visible="false" Text=""></asp:Label>
                                    </ItemTemplate>

                                    <ItemStyle Width="120px" HorizontalAlign="Right"></ItemStyle>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Days Delayed" AllowFiltering="false">
                                    <ItemTemplate>
                                        <asp:HiddenField ID="hdnDayDelayed" Value="" runat="server" />
                                        <asp:Label ID="lblTextDayDelay" runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>

                                    <ItemStyle Width="35px" HorizontalAlign="Right"></ItemStyle>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Closure Remark" SortExpression="ClosureRemark"
                                    UniqueName="ClosureRemark" AllowFiltering="false">
                                    <ItemStyle Width="125PX" />
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="tbClosureRemark" runat="server"
                                            Skin="Office2007" Width="75px" Height="13px" Font-Size="11px" Visible="false">
                                        </telerik:RadTextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                            </Columns>
                            <EditFormSettings>
                                <EditColumn UniqueName="EditCommandColumn1" ButtonType="ImageButton" EditImageUrl="../images/BarButton.jpeg">
                                </EditColumn>
                                <PopUpSettings Modal="true" />
                            </EditFormSettings>
                        </MasterTableView>
                        <GroupingSettings CaseSensitive="False"></GroupingSettings>
                        <ClientSettings AllowDragToGroup="True">
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>
                        <FilterMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="300"></CollapseAnimation>
                        </FilterMenu>
                   <%--         <GroupByExpressions>
                                <telerik:GridGroupByExpression>
                               <SelectFields>
                                 <telerik:GridGroupByField FieldName="Country" />
                                   </SelectFields> 
                                </telerik:GridGroupByExpression> 
                               </GroupByExpressions> --%>
                    </telerik:RadGrid>
                </td>
            </tr>
        </table>

    </ContentTemplate>
</asp:UpdatePanel>
