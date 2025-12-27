<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Purchase_PoDateRevision" Codebehind="PoDateRevision.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .loading {
            background-color: #eeeefd;
            width: 100%;
            text-align: center;
        }

            .loading img {
                margin-top: 120px;
            }

        .col1 {
            float: left;
            width: 140px;
            margin: 4px 0px 4px 0px;
            padding: 4px 5px 4px 0px;
            height: 14px;
        }

        .col2 {
            float: left;
            width: 280px;
            margin: 4px 0px 4px 0px;
            padding: 4px 0px 4px 0px;
            height: 14px;
        }

        .rcbHeader ul,
        .rcbFooter ul, .rcbItem ul, .rcbHovered ul, .rcbDisabled ul {
            width: 100%;
            display: inline-block;
            margin: 0;
            padding: 0;
            list-style-type: none;
        }

        .multipleRowsColumns .rcbItem, .multipleRowsColumns .rcbHovered {
            float: left;
            margin: 0 1px;
            min-height: 13px;
            overflow: hidden;
            padding: 2px 19px 2px 6px;
            width: 125px;
        }

        .auto-style2 {
            width: 60px;
        }
    </style>
    <telerik:RadCodeBlock runat="server" ID="CodeBlock1">
        <script language="javascript" type="text/javascript">

            function Popup(sender, args) {
                sender.Owner.showPopup();
            }
            function CheckValidData(sender, args) {
                var count = 0;
                var tot = document.getElementById('<%=hdn12345.ClientID%>').value;
                for (var i = 0; i < parseInt(tot) ; i++) {

                    var objChk = document.getElementById(arrChk[i]);
                    var objRemark = document.getElementById(arrRemark[i]);
                    var objRevisedDt = document.getElementById(arrRevisedDt[i]);
                    var objExpectedDt = document.getElementById(arrExpectedOn[i]);
                    var objClosePO = document.getElementById(arrClosePO[i]);
                    var objStartDt = document.getElementById(arrOstart[i]);
                    var objEndDt = document.getElementById(arrOend[i]);

                    var RevDt = objRevisedDt.value;
                    var ExpDt = objExpectedDt.value;

                    var startDt = objStartDt.value;
                    var endDt = objEndDt.value;

                <%--    var masterTable = $find("<%= GV_PODateRevise.ClientID %>").get_masterTableView();
                    var row = masterTable.get_dataItems();
                    var DDLClosePO = row[i].findElement("DDLClosePO");--%>
                   

                    if (objChk.checked) {
                        count = count + 1;
                        if (objExpectedDt.value == "" && objClosePO.value == "N") {

                            alert('Enter Revised Start Date');
                            objExpectedDt.focus();
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }


                        else if (objRevisedDt.value == "" && objClosePO.value == "N") {

                            alert('Enter Revised End Date');
                            objRevisedDt.focus();
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }
                        else if (objRemark.value == "") {

                            alert('Enter Remark');
                            objRemark.focus();
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }

                        else if ((Date.parse(startDt)) >= (Date.parse(ExpDt))) {
                            alert('Revised Start Date must be greater than Start Date!!');
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }

                        else if ((Date.parse(endDt)) >= (Date.parse(RevDt))) {
                            alert('Revised End Date must be greater than End Date!!');
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }


                        else {


                            if ((Date.parse(ExpDt)) >= (Date.parse(RevDt))) {
                                alert('Revised End Date must be greater than Revised Start Date!!');
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }
                            else {
                                CheckAllMandatory = "true";
                            }
                        }
                    }
                }

                if (count == 0) {

                    alert("Select Rows For PO Date Revision");
                    CheckAllMandatory = "false";
                    args.IsValid = false;
                }

            }

            function CheckValidDataFab(sender, args) {
                var count = 0;
                var tot = document.getElementById('<%=hdn12345.ClientID%>').value;
                for (var i = 0; i < parseInt(tot) ; i++) {

                    var objChk = document.getElementById(arrChk[i]);
                    var objRemark = document.getElementById(arrRemark[i]);
                    var objRevisedDt = document.getElementById(arrRevisedDt[i]);
                    var objExpectedDt = document.getElementById(arrExpectedOn[i]);

                    var objStartDt = document.getElementById(arrOstart[i]);
                    var objEndDt = document.getElementById(arrOend[i]);

                    var RevDt = objRevisedDt.value;
                    var ExpDt = objExpectedDt.value;

                    var startDt = objStartDt.value;
                    var endDt = objEndDt.value;
                    var objClosePO = document.getElementById(arrClosePO[i]);

                    if (objChk.checked) {
                        count = count + 1;

                        if (objExpectedDt.value == "" && objClosePO.value=="N") {

                            alert('Enter Revised Start Date');
                            objExpectedDt.focus();
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }


                        else if (objRevisedDt.value == "" && objClosePO.value == "N") {

                            alert('Enter Revised End Date');
                            objRevisedDt.focus();
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }

                        else if (objRemark.value == "") {

                            alert('Enter Remark');
                            objRemark.focus();
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }

                        else  
                            if ((Date.parse(startDt)) >= (Date.parse(ExpDt))) {
                            alert('Revised Start Date must be greater than Start Date!!');
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }

                        else if ((Date.parse(endDt)) >= (Date.parse(RevDt))) {
                            alert('Revised End Date must be greater than End Date!!');
                            args.IsValid = false;
                            CheckAllMandatory = "false";
                            break;
                        }


                        else {

                            if ((Date.parse(ExpDt)) >= (Date.parse(RevDt))) {
                                alert('Revised End Date must be greater than Revised Start Date!!');
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }
                            else {
                                CheckAllMandatory = "true";
                            }
                        }
                    }
                }

                if (count == 0) {

                    alert("Select Rows For PO Date Revision");
                    CheckAllMandatory = "false";
                    args.IsValid = false;
                }

            }



            function checkValues(sender, args) {
                var objCheckbox = document.getElementById(arrChkHead[0]);
                if (objCheckbox.checked) {
                    for (var i = 0; i < arrChk.length; i++) {

                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = true;
                    }
                }
                else {
                    for (var i = 0; i < arrChk.length; i++) {
                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = false;
                    }
                }
            }


            function checkValuesFab(sender, args) {
                var objCheckbox = document.getElementById(arrChkHead[0]);
                if (objCheckbox.checked) {
                    for (var i = 0; i < arrChk.length; i++) {

                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = true;
                    }
                }
                else {
                    for (var i = 0; i < arrChk.length; i++) {
                        var objChk = document.getElementById(arrChk[i]);
                        objChk.checked = false;
                    }
                }
            }



            function CheckValidDataClose(sender, args) {
                var count = 0;
                var tot = document.getElementById('<%=hdn12345.ClientID%>').value;
                for (var i = 0; i < parseInt(tot) ; i++) {

                    var objChk = document.getElementById(arrChk[i]);

                    if (objChk.checked) {
                        count = count + 1;

                    }

                }

                if (count == 0) {

                    alert("Select Rows To Close Pending/Delayed Items");
                    CheckAllMandatory = "false";
                    args.IsValid = false;
                }

            }

            function CheckValidDataFabClose(sender, args) {
                var count = 0;
                var tot = document.getElementById('<%=hdn12345.ClientID%>').value;
                for (var i = 0; i < parseInt(tot) ; i++) {

                    var objChk = document.getElementById(arrChk[i]);

                    if (objChk.checked) {
                        count = count + 1;

                    }

                }

                if (count == 0) {

                    alert("Select Rows To Close Pending/Delayed Items");
                    CheckAllMandatory = "false";
                    args.IsValid = false;
                }

            }

            function refreshGrid(arg) {
                if (!arg) {
                    $find("<%= RadAjaxManager1.ClientID %>").ajaxRequest("Rebind");
                }
            }
            function refreshGridFab(arg) {
                if (!arg) {
                    $find("<%= RadAjaxManager1.ClientID %>").ajaxRequest("RebindFab");
                }
            }

            function onlyNumbers(event) {
                var charCode = (event.which) ? event.which : event.keyCode
                if (charCode > 31 && (charCode < 36 || charCode > 57)) {
                    return false;
                }

                return true;
            }

            function Chk_SelectAcc(rowindex) {
                var masterTable = $find("<%= GV_PODateRevise.ClientID %>").get_masterTableView();
                masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

            }

            function Chk_Select(rowindex) {
                var masterTable = $find("<%= GV_PODateReviseFab.ClientID %>").get_masterTableView();
                masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

            }




        </script>

    </telerik:RadCodeBlock>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <table>

        <tr>
            <%--  <b>For</b>--%>
            <td width="300px" align="left">
                <h4>List of Items (Pending/Delayed) upto</h4>
            </td>
            <td align="left" width="78px">
                <telerik:RadDatePicker ID="DP_Date" runat="server" Skin="Office2007" Width="75px"
                    Height="13px" Font-Size="12px" DatePopupButton-Visible="false"
                    Font-Names="Arial" AutoPostBack="True"
                    OnSelectedDateChanged="DP_Date_SelectedDateChanged">
                    <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ID="DI_Date" runat="server"
                        DisplayDateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup"
                        Width="75px" AutoPostBack="True">
                        <ClientEvents OnFocus="Popup"></ClientEvents>
                    </DateInput>

                    <Calendar ID="Calendar1" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" runat="server" ViewSelectorText="x" Skin="Office2007"></Calendar>

                    <DatePopupButton Visible="False" CssClass="" ImageUrl="" HoverImageUrl=""></DatePopupButton>
                </telerik:RadDatePicker>
            </td>
            <td align="left">
                <%--   <b>For</b>--%>
            </td>
            <td align="left" width="120px">
                <asp:DropDownList ID="DDL_Type" runat="server" CssClass="list-box"
                    OnSelectedIndexChanged="DDL_Type_SelectedIndexChanged"
                    AutoPostBack="True" Visible="false">
                </asp:DropDownList>
                <%--    <telerik:GridBoundColumn UniqueName="FabricID" HeaderText="FabricID" DataField="FabricID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>--%>
            </td>
            <td align="left" width="250px">
                <%--  <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px"
                                SortExpression="styleNo" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" Visible="false">
                                <ItemStyle Width="15%" />
                            </telerik:GridBoundColumn>--%>
                <asp:DropDownList ID="DDL_Items" runat="server" CssClass="list-box"
                    OnSelectedIndexChanged="DDL_Items_SelectedIndexChanged"
                    AutoPostBack="True" Width="200px" Visible="false">
                </asp:DropDownList>

            </td>
            <td align="right" class="auto-style2">
                <asp:ImageButton ID="BTN_Excel" runat="server" ImageUrl="~/images/excel_icon.jpg" Width="25px" Height="25px"
                    OnClick="BTN_Excel_Click" /></td>
        </tr>

        <tr>
            <td colspan="6">
                <div id="DivFab" runat="server">
                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateRevise"
                        runat="server" GridLines="None" Width="1200px"
                        Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                        AllowPaging="True" OnNeedDataSource="GV_PODateRevise_NeedDataSource"
                        AllowFilteringByColumn="True" AllowCustomPaging="true" OnItemCommand="GV_PODateRevise_ItemCommand"
                        OnItemCreated="GV_PODateRevise_ItemCreated" OnItemDataBound="GV_PODateRevise_ItemDataBound" MasterTableView-AllowCustomPaging="false">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>

                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">
                            <CommandItemTemplate>
                                <div>
                                    <asp:Button ID="BTN_Revise" runat="server" Text="Save" Width="78px" padding="6px 10px" Font-Size="10px"
                                        ValidationGroup="ValidSaveFab" OnClick="BTN_Revise_Click1" />
                                    <asp:Button ID="BTN_Close" runat="server" Text="Close" Width="78px" padding="6px 10px" Font-Size="10px"
                                        OnClick="BTN_Close_Click" ValidationGroup="ValidSaveFabClose" Visible="false" />

                                    <telerik:RadDatePicker ID="DP_Date" runat="server" Skin="Office2007" Width="75px"
                                        Height="13px" Font-Size="12px" DatePopupButton-Visible="false"
                                        Font-Names="Arial" AutoPostBack="True"
                                        OnSelectedDateChanged="DP_Date_SelectedDateChanged" Visible="false">
                                        <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ID="DI_Date" runat="server"
                                            DisplayDateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup"
                                            Width="75px" AutoPostBack="True">
                                            <ClientEvents OnFocus="Popup"></ClientEvents>
                                        </DateInput>
                                        <Calendar ID="Calendar1" UseRowHeadersAsSelectors="False" UseColumnHeadersAsSelectors="False" runat="server" ViewSelectorText="x" Skin="Office2007"></Calendar>

                                        <DatePopupButton Visible="False"></DatePopupButton>
                                    </telerik:RadDatePicker>
                                </div>
                            </CommandItemTemplate>
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>

                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
                                    EditFormColumnIndex="1" AllowFiltering="false">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValuesFab();" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="CHK_Select" runat="server" />
                                        <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" SortExpression="buyer" AutoPostBackOnFilter="true"
                                    CurrentFilterFunction="Contains">
                                    <ItemStyle Width="15%" />
                                </telerik:GridBoundColumn>
                                <%--    <telerik:GridBoundColumn UniqueName="FabricID" HeaderText="FabricID" DataField="FabricID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>--%>
                                <%--  <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px"
                                SortExpression="styleNo" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" Visible="false">
                                <ItemStyle Width="15%" />
                            </telerik:GridBoundColumn>--%>
                                <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px"
                                    SortExpression="po_no" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="8%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="Po_date" HeaderText="PO Date" DataField="Po_date" FilterControlWidth="45px"
                                    SortExpression="Po_date">
                                    <ItemStyle Width="8%" />
                                </telerik:GridBoundColumn>


                                <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" AutoPostBackOnFilter="true"
                                    CurrentFilterFunction="Contains">
                                    <ItemStyle Width="25%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false">
                                    <ItemStyle Width="20%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">
                                    <ItemStyle Width="20%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="ImportedVal" HeaderText="Import" DataField="ImportedVal" AllowFiltering="false"
                                    SortExpression="ImportedVal">
                                    <ItemStyle Width="8%" />
                                </telerik:GridBoundColumn>


                                <telerik:GridTemplateColumn HeaderText="Style Detail" AllowFiltering="true" FilterImageToolTip="Stylewise Details" AutoPostBackOnFilter="true" DataField="StyleNO" UniqueName="StyleNO"
                                    CurrentFilterFunction="Contains">
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IMG_Group" runat="server" ImageUrl="~/Purchase/images/join1.gif" CommandName="IMG_Group_Click" ToolTip='<%# Eval("StyleNO") %>' Visible="false" />

                                        <asp:Label ID="lblStyleNO" runat="server" Text='<%# Eval("StyleNO").ToString().IndexOf(",") > 0 ? Eval("StyleNO").ToString().Substring(0,Eval("StyleNO").ToString().IndexOf(",")) : Eval("StyleNO").ToString() %>' ToolTip='<%# Eval("StyleNO") %>' Width="50px" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Ord. Qty"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Ordered_qty" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="2%" HorizontalAlign="Right" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblOrdered_qty" runat="server" Text='<%# Eval("Ordered_qty") %>'></asp:Label>
                                        <asp:Label ID="lBLUOM" runat="server" Text='<%# Eval("UOM") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Balance" DataField="balance_qty" AllowFiltering="false" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                    <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                                    <ItemStyle Width="5%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Close PO"
                                    EditFormColumnIndex="1" AllowFiltering="false">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <asp:DropDownList ID="DDLClosePO" runat="server" ToolTip="Close Further recieving" Font-Names="Calibri">
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                        </asp:DropDownList>

                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="6%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Rate"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Rate" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="TxtRate" runat="server" MaxLength="5" Width="30px" Style="text-align: right" Text='<%# Eval("Rate") %>' onkeypress="return onlyNumbers(event)" Font-Names="Calibri"></asp:TextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Supplier StartDt/ Rev.StartDt"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <telerik:RadDatePicker ID="lbl_StartDtedit" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                            <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="Dlbl_StartDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                        </telerik:RadDatePicker>
                                        <asp:Label ID="lbl_StartDt" runat="server" Text='<%# Eval("delDateStr") %>'></asp:Label>

                                        <telerik:RadDatePicker ID="DP_RevStartDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_Del_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_Del_Date") : System.DBNull.Value %>'>
                                            <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_RevStartDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_Del_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_Del_Date") : System.DBNull.Value %>' />
                                        </telerik:RadDatePicker>


                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Supplier EndDt/ Rev.EndDt"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="NuDel_Date">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>

                                        <telerik:RadDatePicker ID="lbl_EndDtedit" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                            <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="Dlbl_EndDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                        </telerik:RadDatePicker>

                                        <asp:Label ID="lbl_EndDt" runat="server" Text='<%# Eval("Nu_delDateStr") %>'></asp:Label>
                                        <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_NuDel_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_NuDel_Date") : System.DBNull.Value %>'>
                                            <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_NuDel_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_NuDel_Date") : System.DBNull.Value %>' />
                                        </telerik:RadDatePicker>
                                        <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                        <asp:HiddenField ID="HD_EndOn" runat="server" Value='<%# Eval("NuDel_Date") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Del. Date Comment" AllowFiltering="false">
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="tbRemarks" runat="server" Skin="Office2007" Width="75px" Font-Size="11px" Text='<%# Eval("remarks") %>' TextMode="MultiLine">
                                        </telerik:RadTextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Remark" AllowFiltering="false">
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblRemks" runat="server" Text="View" ToolTip='<%# Eval("Remark") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridTemplateColumn HeaderText="St-End Dt." AllowFiltering="false" Visible="false">
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IMG_Date" Height="25" Width="26" runat="server" ImageUrl="~/Purchase/images/Calendar_icon.gif" CommandName="IMG_Date_Click" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="Balance" HeaderText="Balance" DataField="balance_qty" AllowFiltering="false" Visible="false">
                                    <ItemStyle Width="5%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Fabric-Flow." AllowFiltering="false" Visible="false">
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IMGFabFlow" runat="server" ImageUrl="~/Purchase/images/arrow.png" CommandName="IMG_Fabric" Width="26" Height="25" />
                                        <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                        <asp:HiddenField ID="HItemID" runat="server" Value='<%# Eval("ItemID") %>' />
                                        <asp:HiddenField ID="HPrintID" runat="server" Value='<%# Eval("PrintID") %>' />
                                        <asp:HiddenField ID="HColorID" runat="server" Value='<%# Eval("ColorID") %>' />
                                        <asp:HiddenField ID="HQualityID" runat="server" Value='<%# Eval("QualityID") %>' />
                                        <asp:HiddenField ID="HBuyerID" runat="server" Value='<%# Eval("BuyerID") %>' />
                                        <asp:HiddenField ID="HStyleID" runat="server" Value='<%# Eval("StyleID") %>' />
                                        <asp:HiddenField ID="HUOM" runat="server" Value='<%# Eval("Punitid") %>' />
                                        <asp:HiddenField ID="HCompCode" runat="server" Value='<%# Eval("CompCode") %>' />
                                        <asp:HiddenField ID="HProcess" runat="server" Value='<%# Eval("process") %>' />
                                        <asp:HiddenField ID="HProcessWF" runat="server" Value='<%# Eval("processwf") %>' />
                                        <asp:HiddenField ID="HPO_Date" runat="server" Value='<%# Eval("Po_Date") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                            </Columns>

                            <EditFormSettings>
                                <EditColumn UniqueName="EditCommandColumn1"></EditColumn>
                            </EditFormSettings>
                        </MasterTableView>
                        <GroupingSettings CaseSensitive="False"></GroupingSettings>

                        <ClientSettings>
                            <Selecting AllowRowSelect="True" />
                        </ClientSettings>

                        <FilterMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </FilterMenu>
                    </telerik:RadGrid>

                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateReviseFab"
                        runat="server" GridLines="None" Width="1200px"
                        Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                        AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                        AllowPaging="True" OnNeedDataSource="GV_PODateReviseFab_NeedDataSource"
                        AllowFilteringByColumn="True" AllowCustomPaging="true"
                        OnItemCommand="GV_PODateReviseFab_ItemCommand" Visible="false" OnItemDataBound="GV_PODateReviseFab_ItemDataBound" OnItemCreated="GV_PODateReviseFab_ItemCreated" OnDataBound="GV_PODateReviseFab_DataBound">
                        <PagerStyle Mode="NextPrevAndNumeric" />
                        <HeaderContextMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </HeaderContextMenu>

                        <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="TopAndBottom">
                            <CommandItemTemplate>
                                <div>
                                    <asp:Button ID="BTN_ReviseFab" runat="server" Text="Save" Width="78px" padding="6px 10px" Font-Size="10px"
                                        OnClick="BTN_ReviseFab_Click" ValidationGroup="ValidSaveFab" />
                                    <asp:Button ID="BTN_Close" runat="server" Text="Close" Width="78px" padding="6px 10px" Font-Size="10px"
                                        OnClick="BTN_CloseFab_Click" ValidationGroup="ValidSaveFabClose" Visible="false" />
                                </div>

                            </CommandItemTemplate>
                            <RowIndicatorColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </RowIndicatorColumn>

                            <ExpandCollapseColumn>
                                <HeaderStyle Width="20px"></HeaderStyle>
                            </ExpandCollapseColumn>
                            <Columns>
                                <telerik:GridTemplateColumn SortExpression="Select" UniqueName="Select"
                                    EditFormColumnIndex="1" AllowFiltering="false">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="CHK_HeadSelect" runat="server" onclick="checkValuesFab();" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="CHK_Select" runat="server" />
                                        <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server"></telerik:GridCheckBoxColumnEditor>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" SortExpression="buyer" AutoPostBackOnFilter="true"
                                    CurrentFilterFunction="Contains">
                                    <ItemStyle Width="15%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px"
                                    SortExpression="styleNo" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" Visible="false">
                                    <ItemStyle Width="15%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px"
                                    SortExpression="po_no" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                    <ItemStyle Width="8%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="Po_date" HeaderText="PO Date" DataField="Po_date" FilterControlWidth="45px"
                                    SortExpression="Po_date">
                                    <ItemStyle Width="8%" />
                                </telerik:GridBoundColumn>


                                <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" AutoPostBackOnFilter="true"
                                    CurrentFilterFunction="Contains">
                                    <ItemStyle Width="25%" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false">
                                    <ItemStyle Width="20%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">
                                    <ItemStyle Width="20%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="ImportedVal" HeaderText="Import" DataField="ImportedVal"
                                    SortExpression="ImportedVal" AllowFiltering="false">
                                    <ItemStyle Width="5%" />
                                </telerik:GridBoundColumn>


                                <telerik:GridTemplateColumn HeaderText="StyleNO" DataField="StyleNO" FilterImageToolTip="Stylewise Details"
                                    AutoPostBackOnFilter="true" CurrentFilterFunction="Contains" FilterControlWidth="50px">
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:Label ID="lblStyleNO" runat="server" Text='<%# Eval("StyleNO").ToString().IndexOf(",") > 0 ? Eval("StyleNO").ToString().Substring(0,Eval("StyleNO").ToString().IndexOf(",")) : Eval("StyleNO").ToString() %>' ToolTip='<%# Eval("StyleNO") %>' Width="50px" />
                                        <asp:ImageButton ID="IMG_Group" runat="server" ImageUrl="~/Purchase/images/join1.gif" CommandName="IMG_Group_Click" Visible="false" ToolTip="Stylewise Details" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="Ordered_qty" HeaderText="Ord. Qty" DataField="Ordered_qty" AllowFiltering="false" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="false">
                                    <HeaderStyle HorizontalAlign="Right"></HeaderStyle>

                                    <ItemStyle HorizontalAlign="Right" Width="8%" />

                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" AllowFiltering="false" Visible="false">
                                    <ItemStyle HorizontalAlign="Left" Width="8%" />
                                </telerik:GridBoundColumn>
                                <%--********************--%>
                                <telerik:GridTemplateColumn HeaderText="Ord. Qty"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Ordered_qty">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" HorizontalAlign="Right" />
                                    <ItemTemplate>

                                        <asp:Label ID="LblOrdered_qty" runat="server" Text='<%# Eval("Ordered_qty") %>'></asp:Label>
                                        <asp:Label ID="LblUOM" runat="server" Text='<%# Eval("UOM") %>'></asp:Label>

                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <%-- ************* --%>


                                <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Balance" DataField="balance_qty" AllowFiltering="false" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                    <HeaderStyle HorizontalAlign="Right"></HeaderStyle>

                                    <ItemStyle Width="5%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Close PO"
                                    EditFormColumnIndex="1" AllowFiltering="false">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <asp:DropDownList ID="DDLClosePO" runat="server" ToolTip="Close Further recieving" Font-Names="Calibri">
                                            <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                            <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                        </asp:DropDownList>

                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" Visible="false">
                                    <ItemStyle HorizontalAlign="Center" Width="6%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Rate"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Rate" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:TextBox ID="TxtRate" runat="server" MaxLength="5" Width="30px" Style="text-align: right" Text='<%# Eval("Rate") %>' onkeypress="return onlyNumbers(event)" Font-Names="Calibri"></asp:TextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Supplier StartDt/ Rev.StartDt"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <telerik:RadDatePicker ID="lbl_StartDtedit" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="Dlbl_StartDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
                                        </telerik:RadDatePicker>

                                        <asp:Label ID="lbl_EndDt" runat="server" Text='<%# Eval("delDateStr") %>'></asp:Label>

                                        <telerik:RadDatePicker ID="DP_RevStartDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_Del_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_Del_Date") : System.DBNull.Value %>'>
                                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_RevStartDt" runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_Del_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_Del_Date") : System.DBNull.Value %>' />
                                        </telerik:RadDatePicker>


                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                                <telerik:GridTemplateColumn HeaderText="Supplier EndDt/ Rev.EndDt"
                                    EditFormColumnIndex="1" AllowFiltering="false" SortExpression="NuDel_Date">
                                    <HeaderStyle Wrap="true" />
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>

                                        <telerik:RadDatePicker ID="lbl_EndDtedit" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="Dlbl_EndDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
                                        </telerik:RadDatePicker>


                                        <asp:Label ID="lbl_StartDt" runat="server" Text='<%# Eval("Nu_delDateStr") %>'></asp:Label>

                                        <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_NuDel_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_NuDel_Date") : System.DBNull.Value %>'>
                                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_NuDel_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_NuDel_Date") : System.DBNull.Value %>' />
                                        </telerik:RadDatePicker>
                                        <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                        <asp:HiddenField ID="HD_EndOn" runat="server" Value='<%# Eval("NuDel_Date") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Del. Date Comment" AllowFiltering="false">
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <telerik:RadTextBox ID="tbRemarks" runat="server" Skin="Office2007" Width="75px" Height="50px" Font-Size="11px" Text='<%# Eval("remarks") %>' ToolTip='<%# Eval("remarks") %>' TextMode="MultiLine">
                                        </telerik:RadTextBox>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridTemplateColumn HeaderText="Remark" AllowFiltering="false">
                                    <ItemStyle Width="6%" />
                                    <ItemTemplate>
                                        <asp:Label ID="LblRemks" runat="server" Text="View" ToolTip='<%# Eval("Remark") %>'></asp:Label>
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>


                                <telerik:GridTemplateColumn HeaderText="St-End Dt." AllowFiltering="false" Visible="false">
                                    <ItemStyle Width="2%" />
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IMG_Date" Height="25" Width="26" runat="server" ImageUrl="~/Purchase/images/Calendar_icon.gif" CommandName="IMG_Date_Click" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                                <telerik:GridBoundColumn UniqueName="Balance" HeaderText="Balance" DataField="balance_qty" AllowFiltering="false" Visible="false">
                                    <ItemStyle Width="5%" />
                                </telerik:GridBoundColumn>

                                <telerik:GridTemplateColumn HeaderText="Fabric- Flow." AllowFiltering="false">
                                    <ItemStyle Width="20px" />
                                    <ItemTemplate>
                                        <asp:ImageButton ID="IMGFabFlow" runat="server" ImageUrl="~/Purchase/images/arrow.png" CommandName="IMG_Fabric" Width="26" Height="25" />
                                        <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                        <asp:HiddenField ID="HItemID" runat="server" Value='<%# Eval("ItemID") %>' />
                                        <asp:HiddenField ID="HPrintID" runat="server" Value='<%# Eval("PrintID") %>' />
                                        <asp:HiddenField ID="HColorID" runat="server" Value='<%# Eval("ColorID") %>' />
                                        <asp:HiddenField ID="HQualityID" runat="server" Value='<%# Eval("QualityID") %>' />
                                        <asp:HiddenField ID="HBuyerID" runat="server" Value='<%# Eval("BuyerID") %>' />
                                        <asp:HiddenField ID="HStyleID" runat="server" Value='<%# Eval("StyleID") %>' />
                                        <asp:HiddenField ID="HUOM" runat="server" Value='<%# Eval("Punitid") %>' />
                                        <asp:HiddenField ID="HCompCode" runat="server" Value='<%# Eval("CompCode") %>' />
                                        <asp:HiddenField ID="HProcess" runat="server" Value='<%# Eval("process") %>' />
                                        <asp:HiddenField ID="HProcessWF" runat="server" Value='<%# Eval("processwf") %>' />
                                        <asp:HiddenField ID="HPO_Date" runat="server" Value='<%# Eval("Po_Date") %>' />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>

                            </Columns>

                            <EditFormSettings>
                                <EditColumn UniqueName="EditCommandColumn1"></EditColumn>
                            </EditFormSettings>
                        </MasterTableView>
                        <GroupingSettings CaseSensitive="False"></GroupingSettings>

                        <ClientSettings>
                            <Selecting AllowRowSelect="False" />
                        </ClientSettings>

                        <FilterMenu EnableTheming="True">
                            <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                        </FilterMenu>
                    </telerik:RadGrid>
                </div>
            </td>
        </tr>
        <tr>
            <td>

                <asp:CustomValidator runat="server" ID="custValid" ClientValidationFunction="CheckValidData"
                    ValidationGroup="ValidSave" Display="None"></asp:CustomValidator>
                <asp:CustomValidator runat="server" ID="custValidFab" ClientValidationFunction="CheckValidDataFab"
                    ValidationGroup="ValidSaveFab" Display="None"></asp:CustomValidator>

                <asp:CustomValidator runat="server" ID="custValidClose" ClientValidationFunction="CheckValidDataClose"
                    ValidationGroup="ValidSaveClose" Display="None"></asp:CustomValidator>
                <asp:CustomValidator runat="server" ID="custValidFabClose" ClientValidationFunction="CheckValidDataFabClose"
                    ValidationGroup="ValidSaveFabClose" Display="None"></asp:CustomValidator>

                <%--     <telerik:GridBoundColumn UniqueName="Ordered_qty" HeaderText="Ord. Qty" DataField="Ordered_qty" AllowFiltering="false" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right">
                           <HeaderStyle HorizontalAlign="Right"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" Width="8%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" AllowFiltering="false">
                                <ItemStyle HorizontalAlign="Left" Width="8%" />
                            </telerik:GridBoundColumn>--%>
                <asp:HiddenField runat="server" ID="hdn12345" />

                <telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True">
                    <Windows>
                        <telerik:RadWindow ID="windowTnA" runat="server" VisibleOnPageLoad="false" Width="1020px" Height="400px"
                            VisibleStatusbar="false" Skin="Office2007"
                            NavigateUrl="grp-revise.aspx">
                        </telerik:RadWindow>
                    </Windows>
                </telerik:RadWindowManager>

                <asp:TextBox ID="TXT_PONo" runat="server" CssClass="input-box-new" Visible="false"></asp:TextBox>
                <telerik:RadComboBox runat="server" ID="CB_Approval" Height="190px" Width="150px"
                    Skin="Office2007" EnableLoadOnDemand="true" MarkFirstMatch="true"
                    HighlightTemplatedItems="true" DataValueField="Email" Visible="false"
                    DataTextField="Login">

                    <HeaderTemplate>
                        <ul style="line-height: 14px;">
                            <li class="col1">Approval By</li>
                            <li class="col2">Email</li>
                        </ul>
                    </HeaderTemplate>

                    <ItemTemplate>

                        <ul style="line-height: 14px;">
                            <li class="col1">
                                <%# DataBinder.Eval(Container.DataItem, "Login")%></li>
                            <li class="col2">
                                <%# DataBinder.Eval(Container.DataItem, "Email")%></li>

                        </ul>
                    </ItemTemplate>

                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>

                </telerik:RadComboBox>

                <telerik:RadWindowManager ID="RadWindowManager2" runat="server" Modal="True">
                    <Windows>
                        <telerik:RadWindow ID="windowTnA0" runat="server" VisibleOnPageLoad="false"
                            Width="1150px" Height="400px" VisibleStatusbar="false" Skin="Office2007"
                            NavigateUrl="PoQtyChange.aspx">
                        </telerik:RadWindow>
                    </Windows>
                </telerik:RadWindowManager>



                <telerik:RadWindowManager ID="RadWindowManager3" runat="server" Modal="True">
                    <Windows>
                        <telerik:RadWindow ID="RadWindow2" runat="server" VisibleOnPageLoad="false"
                            Width="630px" Height="290px" VisibleStatusbar="false" Skin="Office2007"
                            NavigateUrl="po-startDt-endDtInsert.aspx">
                        </telerik:RadWindow>
                    </Windows>
                </telerik:RadWindowManager>

                <telerik:RadWindowManager ID="RadWindowManager4" runat="server" Modal="True">
                    <Windows>
                        <telerik:RadWindow ID="RadWindow4" runat="server" VisibleOnPageLoad="false"
                            Width="500px" Height="700px" VisibleStatusbar="false" Skin="Office2007"
                            NavigateUrl="BreakupPage.aspx" Top="100px">
                        </telerik:RadWindow>
                    </Windows>
                </telerik:RadWindowManager>
                <%-- <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />--%>
            </td>
        </tr>
        <tr>
            <td>

                <asp:CustomValidator runat="server" ID="CustomValidator1" ClientValidationFunction="CheckValidData"
                    ValidationGroup="ValidSave" Display="None"></asp:CustomValidator>
                <asp:CustomValidator runat="server" ID="CustomValidator2" ClientValidationFunction="CheckValidDataFab"
                    ValidationGroup="ValidSaveFab" Display="None"></asp:CustomValidator>

                <asp:CustomValidator runat="server" ID="CustomValidator3" ClientValidationFunction="CheckValidDataClose"
                    ValidationGroup="ValidSaveClose" Display="None"></asp:CustomValidator>
                <asp:CustomValidator runat="server" ID="CustomValidator4" ClientValidationFunction="CheckValidDataFabClose"
                    ValidationGroup="ValidSaveFabClose" Display="None"></asp:CustomValidator>


                <asp:HiddenField runat="server" ID="HiddenField1" />

                <telerik:RadWindowManager ID="RadWindowManager5" runat="server" Modal="True">
                    <Windows>
                        <telerik:RadWindow ID="RadWindow1" runat="server" VisibleOnPageLoad="false" Width="1020px" Height="400px"
                            VisibleStatusbar="false" Skin="Office2007"
                            NavigateUrl="grp-revise.aspx">
                        </telerik:RadWindow>
                    </Windows>
                </telerik:RadWindowManager>

                <%-- <asp:HiddenField ID="HPrintID" runat="server" Value='<%# Eval("PrintID") %>' />--%>
                <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" OnAjaxRequest="RadAjaxManager1_AjaxRequest">
                </telerik:RadAjaxManager>
            </td>
        </tr>
    </table>
</asp:Content>
