<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_Update_StyleGroupDetail_grp_revise" EnableEventValidation="false" MaintainScrollPositionOnPostback="true" Codebehind="grp-revise.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Richa Group</title>
    <link href="css/main.css" rel="stylesheet" type="text/css" />

    <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
        <script type="text/javascript">
            function CloseAndRebind(args) {
                //alert(GetRadWindow());
                GetRadWindow().BrowserWindow.refreshGrid(args);
                GetRadWindow().close();
            }
            function CloseAndRebindFab(args) {
                //alert(GetRadWindow());
                GetRadWindow().BrowserWindow.refreshGridFab(args);
                GetRadWindow().close();
            }

            function GetRadWindow() {
                var oWindow = null;
                if (window.radWindow) oWindow = window.radWindow; //Will work in Moz in all cases, including clasic dialog
                else if (window.frameElement.radWindow) oWindow = window.frameElement.radWindow; //IE (and Moz as well)

                return oWindow;
            }

            function CancelEdit() {
                GetRadWindow().close();
            }
            function Popup(sender, args) {
                sender.Owner.showPopup();
            }




        </script>
    </telerik:RadCodeBlock>

    <style type="text/css">
        .loading {
            background-color: #eeeefd;
            height: 100%;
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
    </style>


    <telerik:RadCodeBlock runat="server" ID="CodeBlock1">
        <script language="javascript" type="text/javascript">

            function Popup(sender, args) {
                sender.Owner.showPopup();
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

                    if (objChk.checked) {
                        count = count + 1;
                        if (objRemark.value == "" && (objRevisedDt.value != "" || objExpectedDt.value != "")) {
                            if (objExpectedDt.value == "") {

                                alert('Enter Revised Start Date');
                                objExpectedDt.focus();
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }


                            else if (objRevisedDt.value == "") {

                                alert('Enter Revised End Date');
                                objRevisedDt.focus();
                                args.IsValid = false;
                                CheckAllMandatory = "false";
                                break;
                            }
                            else if (objRemark.value == "") {
                                alert('Enter Del Date Comment.');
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






        </script>

    </telerik:RadCodeBlock>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:HiddenField runat="server" ID="hdn12345" />
            <table width="990" border="0" cellspacing="0" cellpadding="0" align="center">
                <tr>
                    <td>
                        <telerik:RadScriptManager ID="RadScriptManager1" runat="server">
                        </telerik:RadScriptManager>
                    </td>
                </tr>
                <tr>
                    <%--<td>
                        <h2>PO Date Revision</h2>

                    </td>--%>
                    <td><%--Revised Start Date:--%>
                        <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" Visible="false">
                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
                        </telerik:RadDatePicker>
                    </td>
                    <td><%--Revised End Date:--%>
                        <telerik:RadDatePicker ID="DP_ReviseEndDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" Visible="false">
                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseEndDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
                        </telerik:RadDatePicker>

                    </td>
                    <td><%--Remarks:--%>
                        <telerik:RadTextBox ID="tbRemarks" runat="server" Skin="Office2007" Width="75px" Height="13px" Font-Size="11px" Visible="false">
                        </telerik:RadTextBox>

                    </td>

                </tr>
                <tr>
                    <td class="blk-text" align="right"><%--Approval From:--%></td>

                    <td colspan="2" align="left">
                        <telerik:RadComboBox runat="server" ID="CB_Approval" Height="190px" Width="480px"
                            Skin="Office2007" EnableLoadOnDemand="true" MarkFirstMatch="true"
                            HighlightTemplatedItems="true" DataValueField="Email"
                            DataTextField="Login" Visible="false">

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
                    </td>
                    <td align="left">&nbsp;</td>

                </tr>
                <tr>
                    <td colspan="7"></td>
                </tr>
                <tr>
                    <td colspan="4">
                        <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateRevise"
                            runat="server" GridLines="None" Width="1070px"
                            Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                            AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                            AllowPaging="false" OnNeedDataSource="GV_PODateRevise_NeedDataSource"
                            AllowFilteringByColumn="True" AllowCustomPaging="true" OnItemDataBound="GV_PODateRevise_ItemDataBound">
                            <PagerStyle Mode="NextPrevAndNumeric" />
                            <HeaderContextMenu EnableTheming="True">
                                <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                            </HeaderContextMenu>

                            <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                <CommandItemTemplate>
                                    <div>
                                        <asp:Button ID="BTN_ReviseFab" runat="server" Text="Revise" Width="78px" padding="6px 10px" Font-Size="10px"
                                            OnClick="BTN_Revise_Click" ValidationGroup="ValidSaveFab" />
                                        <asp:Button ID="BTN_Close" runat="server" Text="Close" Width="78px" padding="6px 10px" Font-Size="10px"
                                            OnClick="BTN_CloseFab_Click" ValidationGroup="validReviseFab" Visible="false" />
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
                                        <ItemTemplate>
                                            <asp:CheckBox ID="CHK_Select" runat="server" Checked="true" />
                                            <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" Visible="false">
                                        <ItemStyle Width="15%" />
                                    </telerik:GridBoundColumn>
                                    <%--    <telerik:GridBoundColumn UniqueName="FabricID" HeaderText="FabricID" DataField="FabricID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>--%>
                                    <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px" Visible="false">
                                        <ItemStyle Width="8%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridTemplateColumn HeaderText="Style No" FilterControlWidth="45px">
                                        <HeaderStyle />
                                        <ItemStyle Width="2%" />
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_StyleNo" runat="server" Text='<%# Eval("styleNo")%>'></asp:Label>
                                            <asp:Label ID="lbl_po_no" runat="server" Text='<%# Eval("po_no")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Item1" runat="server" Text='<%# Eval("Item1")%>' Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_buyer" runat="server" Text='<%# Eval("buyer")%>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" Visible="false">
                                        <ItemStyle Width="8%" />
                                    </telerik:GridBoundColumn>




                                    <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" FilterControlWidth="60px" Visible="false">
                                        <ItemStyle Width="32%" />
                                    </telerik:GridBoundColumn>


                                    <telerik:GridBoundColumn UniqueName="Req_No" HeaderText="Req_No" DataField="Req_No" FilterControlWidth="60px">
                                        <ItemStyle Width="32%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn UniqueName="Req_Date" HeaderText="Req_Date" DataField="Req_Date2" FilterControlWidth="60px">
                                        <ItemStyle Width="32%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn UniqueName="Merchandiser" HeaderText="Merchandiser" DataField="Merchandiser" FilterControlWidth="60px">
                                        <ItemStyle Width="32%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false">

                                        <ItemStyle Width="15%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">

                                        <ItemStyle Width="15%" />
                                    </telerik:GridBoundColumn>


                                    <%--     <telerik:GridBoundColumn UniqueName="Ordered_qty" HeaderText="Ord. Qty" DataField="Ordered_qty" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" AllowFiltering="false">
                                        <ItemStyle HorizontalAlign="Center" Width="8%" />
                                    </telerik:GridBoundColumn>--%>

                                    <telerik:GridTemplateColumn HeaderText="Ord. Qty" AllowFiltering="false">
                                        <HeaderStyle />
                                        <ItemStyle Width="2%" />
                                        <ItemTemplate>
                                            <asp:Label ID="LblOrder" runat="server" Text='<%# Eval("Ordered_qty")%>'></asp:Label>
                                            <asp:Label ID="LblUOM" runat="server" Text='<%# Eval("UOM")%>'></asp:Label>

                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Balance" DataField="balance_qty" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                        <ItemStyle Width="5%" />
                                    </telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" Visible="false">
                                        <ItemStyle HorizontalAlign="Center" Width="6%" />
                                    </telerik:GridBoundColumn>

                                    <%--   <telerik:GridBoundColumn UniqueName="Rate" HeaderText="Rate" DataField="Rate" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                        <ItemStyle HorizontalAlign="Center" Width="6%" />
                                    </telerik:GridBoundColumn>--%>
                                    <telerik:GridTemplateColumn HeaderText="Rate" UniqueName="Rate"
                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate">
                                        <ItemTemplate>
                                            <asp:TextBox ID="txtRate" runat="server" Text='<%# Eval("Rate") %>' Width="30px" />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn HeaderText="Supplier StartDt/ Rev.StartDt"
                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate">
                                        <HeaderStyle Wrap="true" />
                                        <ItemStyle Width="6%" />
                                        <ItemTemplate>

                                            <asp:Label ID="lbl_StartDt" runat="server" Text='<%# Eval("delDateStr") %>'></asp:Label>
                                            / 
           <telerik:RadDatePicker ID="DP_RevStartDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
               <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_RevStartDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
           </telerik:RadDatePicker>
                                            <asp:Label ID="lbl_DP_RevStartDate" runat="server" Text='<%# Eval("Rev_Del_Date") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Supplier EndDt/ Rev.EndDt"
                                        EditFormColumnIndex="1" AllowFiltering="false" SortExpression="NuDel_Date">
                                        <HeaderStyle Wrap="true" />
                                        <ItemStyle Width="6%" />
                                        <ItemTemplate>

                                            <asp:Label ID="lbl_EndDt" runat="server" Text='<%# Eval("Nu_delDateStr") %>'></asp:Label>
                                            /
           <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
               <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MM-yyyy" />
           </telerik:RadDatePicker>
                                            <asp:Label ID="lbl_DP_ReviseDate" runat="server" Text='<%# Eval("Rev_NuDel_Date") %>' Visible="false"></asp:Label>
                                            <asp:HiddenField ID="HD_Expon2" runat="server" Value='<%# Eval("deldate") %>' />
                                            <asp:HiddenField ID="HD_EndOn" runat="server" Value='<%# Eval("NuDel_Date") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Del. Date Comment" AllowFiltering="false">
                                        <ItemStyle Width="6%" />
                                        <ItemTemplate>
                                            <telerik:RadTextBox ID="tbRemarks" TextMode="MultiLine" runat="server" Skin="Office2007" Width="75px" Font-Size="11px" Text='<%# Eval("PoDateRevisionRemarks") %>'>
                                            </telerik:RadTextBox>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridTemplateColumn HeaderText="Remark" AllowFiltering="false">
                                        <ItemStyle Width="6%" />
                                        <ItemTemplate>
                                            <telerik:RadTextBox ID="tbRemarks2" runat="server" Skin="Office2007" Width="75px" Font-Size="11px" Text='<%# Eval("Remark2") %>' TextMode="MultiLine">
                                            </telerik:RadTextBox>

                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>

                            </MasterTableView>

                        </telerik:RadGrid>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ErrorMessage="Fill Remarks" ControlToValidate="tbRemarks" Display="None" SetFocusOnError="True" ValidationGroup="validRevise"></asp:RequiredFieldValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ErrorMessage="Fill Revised Date" ControlToValidate="DP_ReviseDate" Display="None" SetFocusOnError="True" ValidationGroup="validRevise"></asp:RequiredFieldValidator>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="validRevise"
                            ShowMessageBox="True" ShowSummary="False" />

                        <tr>
                            <td colspan="4">
                                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_PODateReviseFab"
                                    runat="server" GridLines="None" Width="990px"
                                    Skin="Office2007" AutoGenerateColumns="False" AllowSorting="True" PageSize="15"
                                    AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                                    AllowPaging="false" OnNeedDataSource="GV_PODateReviseFab_NeedDataSource"
                                    AllowFilteringByColumn="True" AllowCustomPaging="true" OnItemDataBound="GV_PODateReviseFab_ItemDataBound">
                                    <PagerStyle Mode="NextPrevAndNumeric" />
                                    <HeaderContextMenu EnableTheming="True">
                                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                    </HeaderContextMenu>

                                    <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                                        <CommandItemTemplate>
                                            <div>
                                                <asp:Button ID="BTN_ReviseFab" runat="server" Text="Revise" Width="78px" padding="6px 10px" Font-Size="10px"
                                                    OnClick="BTN_ReviseFab_Click" ValidationGroup="validReviseFab" Visible="false" />
                                                <asp:Button ID="BTN_Close" runat="server" Text="Close" Width="78px" padding="6px 10px" Font-Size="10px"
                                                    OnClick="BTN_CloseFab_Click" ValidationGroup="validReviseFab" Visible="false" />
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
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="CHK_Select" runat="server" Checked="true" />
                                                    <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer" Visible="false">
                                                <ItemStyle Width="15%" />
                                            </telerik:GridBoundColumn>
                                            <%--    <telerik:GridBoundColumn UniqueName="FabricID" HeaderText="FabricID" DataField="FabricID" AllowFiltering="false" Visible ="false" > 
       </telerik:GridBoundColumn>--%>
                                            <%--  <telerik:GridBoundColumn UniqueName="styleNo" HeaderText="style No" DataField="styleNo" FilterControlWidth="45px">
                                                <ItemStyle Width="8%" />
                                            </telerik:GridBoundColumn>--%>
                                            <telerik:GridTemplateColumn UniqueName="styleNo">
                                                <HeaderTemplate>
                                                    <table>
                                                        <tr>
                                                            <td>style No</td>

                                                        </tr>
                                                    </table>

                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_styleNo" runat="server" Text='<%# Eval("styleNo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn UniqueName="FIRST_DELIVERY_DATE" HeaderText="Garment Delivery Date" DataField="FIRST_DELIVERY_DATE" FilterControlWidth="45px">
                                                <ItemStyle Width="8%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px" Visible="false">
                                                <ItemStyle Width="8%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="vendor" HeaderText="Vendor" DataField="vendor" FilterControlWidth="60px" Visible="false">
                                                <ItemStyle Width="32%" />
                                            </telerik:GridBoundColumn>


                                            <telerik:GridBoundColumn UniqueName="Req_No" HeaderText="Req_No" DataField="Req_No" FilterControlWidth="60px">
                                                <ItemStyle Width="32%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="Req_Date" HeaderText="Req_Date" DataField="Req_Date" FilterControlWidth="60px">
                                                <ItemStyle Width="32%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="Merchandiser" HeaderText="Merchandiser" DataField="Merchandiser" FilterControlWidth="60px">
                                                <ItemStyle Width="32%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false">

                                                <ItemStyle Width="15%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">

                                                <ItemStyle Width="15%" />
                                            </telerik:GridBoundColumn>


                                            <%--<telerik:GridBoundColumn UniqueName="Ordered_qty" HeaderText="Ord. Qty" DataField="Ordered_qty" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                                <ItemStyle HorizontalAlign="Right" Width="8%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="UOM" HeaderText="UOM" DataField="UOM" AllowFiltering="false">
                                                <ItemStyle HorizontalAlign="Center" Width="8%" />
                                            </telerik:GridBoundColumn>--%>
                                            <%-- ************************* --%>

                                            <telerik:GridTemplateColumn HeaderText="Ord. Qty"
                                                EditFormColumnIndex="1" AllowFiltering="false">
                                                <HeaderStyle Wrap="true" />
                                                <ItemStyle Width="6%" HorizontalAlign="Right" />
                                                <ItemTemplate>
                                                    <asp:Label ID="LblOrdQty" runat="server" Text='<%# Eval("Ordered_qty") %>'></asp:Label>
                                                    <asp:Label ID="LblUOM" runat="server" Text='<%# Eval("UOM") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <%-- ************************* --%>
                                            <telerik:GridBoundColumn UniqueName="balance_qty" HeaderText="Balance" DataField="balance_qty" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                                <ItemStyle Width="5%" />
                                            </telerik:GridBoundColumn>
                                            <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" Visible="false">
                                                <ItemStyle HorizontalAlign="Center" Width="6%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn UniqueName="Rate" HeaderText="Rate" DataField="Rate" AllowFiltering="false" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                                <ItemStyle HorizontalAlign="Center" Width="6%" />
                                            </telerik:GridBoundColumn>

                                            <telerik:GridTemplateColumn HeaderText="Supplier StartDt/ Rev.StartDt"
                                                EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate">
                                                <HeaderStyle Wrap="true" />
                                                <ItemStyle Width="6%" />
                                                <ItemTemplate>

                                                    <asp:Label ID="lbl_StartDt" runat="server" Text='<%# Eval("delDateStr") %>'></asp:Label>
                                                    / 
           <telerik:RadDatePicker ID="DP_RevStartDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_Del_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_Del_Date") : System.DBNull.Value %>'>
               <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_RevStartDt" runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_Del_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_Del_Date") : System.DBNull.Value %>' Enabled="false" />
           </telerik:RadDatePicker>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Supplier EndDt/ Rev.EndDt"
                                                EditFormColumnIndex="1" AllowFiltering="false" SortExpression="NuDel_Date">
                                                <HeaderStyle Wrap="true" />
                                                <ItemStyle Width="6%" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_EndDt" runat="server" Text='<%# Eval("Nu_delDateStr") %>'></asp:Label>
                                                    /
           <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_NuDel_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_NuDel_Date") : System.DBNull.Value %>'>
               <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("Rev_NuDel_Date").ToString()) != System.DateTime.MinValue ? Eval("Rev_NuDel_Date") : System.DBNull.Value %>' Enabled="false" />
           </telerik:RadDatePicker>
                                                    <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                                    <asp:HiddenField ID="HD_EndOn" runat="server" Value='<%# Eval("NuDel_Date") %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Del. Date Comment" AllowFiltering="false">
                                                <ItemStyle Width="6%" />
                                                <ItemTemplate>
                                                    <telerik:RadTextBox ID="tbRemarks" runat="server" Skin="Office2007" Width="75px" Font-Size="11px" Text='<%# Eval("PoDateRevisionRemarks") %>' TextMode="MultiLine">
                                                    </telerik:RadTextBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Remark" AllowFiltering="false">
                                                <ItemStyle Width="6%" />
                                                <ItemTemplate>
                                                    <telerik:RadTextBox ID="tbRemarks2" runat="server" Skin="Office2007" Width="75px" Font-Size="11px" Text='<%# Eval("Remark2") %>' TextMode="MultiLine">
                                                    </telerik:RadTextBox>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>

                                    </MasterTableView>

                                </telerik:RadGrid>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3">


                                <asp:CustomValidator runat="server" ID="custValidFab" ClientValidationFunction="CheckValidDataFab"
                                    ValidationGroup="ValidSaveFab" Display="None"></asp:CustomValidator>

                                <asp:CustomValidator runat="server" ID="custValidFabClose" ClientValidationFunction="CheckValidDataFabClose"
                                    ValidationGroup="ValidSaveFabClose" Display="None"></asp:CustomValidator>
                                <asp:CustomValidator runat="server" ID="CustomValidator2" ClientValidationFunction="CheckValidDataFab"
                                    ValidationGroup="ValidSaveFab" Display="None"></asp:CustomValidator>

                                <asp:CustomValidator runat="server" ID="CustomValidator4" ClientValidationFunction="CheckValidDataFabClose"
                                    ValidationGroup="ValidSaveFabClose" Display="None"></asp:CustomValidator>
                            </td>
                        </tr>
            </table>
        </div>
    </form>
</body>
</html>
