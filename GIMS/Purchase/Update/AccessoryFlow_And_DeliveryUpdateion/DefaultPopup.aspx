<%@ Page Language="C#" AutoEventWireup="true" Inherits="Purchase_Update_AccessoryFlow_And_DeliveryUpdateion_DefaultPopup" Codebehind="DefaultPopup.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        /*.btnCss {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }*/

        .none {
            display: none;
        }

        .btn {
            font: bold 11px Arial, Helvetica, sans-serif;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../images/btn1.png) 0px 0px no-repeat;
        }

        .labelstyle {
            font-size: 15px;
            font-weight: bold;
            font-family: Calibri;
        }

        .BorderStyle2 {
            /*background-color: #FFFFFF;
            width: 750px;
            height: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            position: absolute;
            z-index: 2147483647 !important;
            overflow: hidden;
            text-align: center;
            top: 30%;
            left: 25%;
            padding-left: 20px;*/
            background-color: #FFFFFF;
            width: 750px;
            height: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.8;
        }





        .qty {
            text-align: right;
            padding-right: 15px;
        }

        .header {
            font-weight: bold;
        }
    </style>
    <style type="text/css">
        .selectEditable {
            width: 200px;
            height: 31px;
            border-radius: 3px;
            border: 1px solid #CCC;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
        }

        .textboxEditable {
            width: 182px;
            height: 12px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 8px;
            font-weight: 200;
            font-size: 13px;
            font-family: Verdana;
            box-shadow: 1px 1px 5px #CCC;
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
            height: 100%;
            width: 100%;
            padding-top: 20%;
        }
    </style>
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


                        if (objRemark.value == "" && (objExpectedDt.value != "" && objClosePO.value == "N" || objRevisedDt.value != "" && objClosePO.value == "N")) {
                            //if (objExpectedDt.value == "" && objClosePO.value == "N") {

                            //    alert('Enter Revised Start Date');
                            //    objExpectedDt.focus();
                            //    args.IsValid = false;
                            //    CheckAllMandatory = "false";
                            //    break;
                            //}
                            //else if (objRevisedDt.value == "" && objClosePO.value == "N") {

                            //    alert('Enter Revised End Date');
                            //    objRevisedDt.focus();
                            //    args.IsValid = false;
                            //    CheckAllMandatory = "false";
                            //    break;
                            //}
                            //else
                                if (objRemark.value == "") {
                                alert('Enter Del Date Commment.');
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

            function checkValuesAndCopy() {
                var objCheckbox = document.getElementById(arrChkHead[0]);
                var Rate = document.getElementById(arrRate[0]).value;

                for (var i = 0; i < arrChk.length; i++) {

                    var objChk = document.getElementById(arrChk[i]);
                    var objdd_RateCheck = document.getElementById(arrdd_RateCheck[i]);
                    objdd_RateCheck.value = "0";
                    objChk.checked = true;
                    document.getElementById(arrRate[i]).value = Rate;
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


            function Chk_FOCRate(rowindex) {
                var masterTable = $find("<%= GV_PODateRevise.ClientID %>").get_masterTableView();

                if (masterTable.get_dataItems()[rowindex].findElement('ChkFocRateLock').checked == true) {
                    masterTable.get_dataItems()[rowindex].findElement('TxtRate').disabled = true;
                    masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

                }
                else {
                    masterTable.get_dataItems()[rowindex].findElement('TxtRate').disabled = false;

                }

            }

        </script>
    </telerik:RadCodeBlock>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server"></asp:ToolkitScriptManager>
        <div>
            <center>
        <asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
            runat="server" AssociatedUpdatePanelID="update2">
            <ProgressTemplate>
<%--                <div class="divWaiting">

                    <asp:Image ID="imgWait" runat="server"
                        ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
                </div>--%>
            </ProgressTemplate>
        </asp:UpdateProgress>

        <asp:UpdatePanel runat="server" ID="update2">
            <Triggers>
            </Triggers>
            <ContentTemplate>
                        </ContentTemplate>
        </asp:UpdatePanel>
                <table width="1000px">
                    <tr>
                        <td align="left" style="height: 30px; font-family: Calibri; font-size: 20px; font-weight: bold">
                               <asp:Label ID="LblHeading" runat="server" Text="Accessory Rate &amp; Delivery Updation"></asp:Label>
                            </td>

                    </tr>

                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td>
                            <table>

                                <tr>
                                    <asp:HiddenField runat="server" ID="hdn12345" />

                                    <td align="left" width="78px">
                                        <telerik:RadDatePicker ID="DP_Date" runat="server" Skin="Office2007" Width="75px" Visible="false"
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

                                    <td align="right"></td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <div id="DivFab" runat="server">
                                            <telerik:RadGrid ID="GV_PODateRevise" runat="server" GridLines="None" Width="100%" GroupingSettings-CaseSensitive="false"
                                                Skin="Office2007" AutoGenerateColumns="False" AllowSorting="false" PageSize="10" AllowAutomaticUpdates="True"
                                                PagerStyle-Position="Top" AllowPaging="false" OnNeedDataSource="GV_PODateRevise_NeedDataSource" AllowFilteringByColumn="false"
                                                OnItemDataBound="GV_PODateRevise_ItemDataBound1"
                                                OnItemCommand="GV_PODateRevise_ItemCommand" OnItemCreated="GV_PODateRevise_ItemCreated">


                                                <PagerStyle Mode="NextPrevAndNumeric" />
                                                <HeaderContextMenu EnableTheming="True">
                                                    <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                                                </HeaderContextMenu>

                                                <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top" PagerStyle-Position="Top" PagerStyle-Mode="NextPrevAndNumeric"
                                                    PagerStyle-Visible="true">
                                                    <PagerStyle Mode="NextPrevAndNumeric" Position="Top" />
                                                    <CommandItemTemplate>
                                                        <div>
                                                            <asp:Panel ID="Panel1" runat="server" DefaultButton="btn_Search">
                                                                <table style="width:100%">
                                                                    <tr>
                                                                        <td style="width:1106px">  
                                                                              <table  style="width:100%" id="tbl_SearchArea" runat="server" visible='<%# ((Request.QueryString["KeyNo"]!=null)?false:true) %>'>
                                                                    <tr> 
                                                                        <td>Buyer
                                                                        </td>
                                                                        <td>:</td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="txt_Buyer" Width="100PX" Font-Size="12px">                                  
                                                                            </asp:TextBox>

                                                                        </td>
                                                                        <td></td>
                                                                        <td>PO Number 
                                                                        </td>
                                                                        <td>:</td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="txt_PONumber" Width="100PX" Font-Size="12px" Enabled="false">                                  
                                                                            </asp:TextBox>
                                                                        </td>
                                                                        <td></td>

                                                                        <td style="display: none">PO Date
                                                                        </td>
                                                                        <td style="display: none">:</td>
                                                                        <td style="display: none">
                                                                            <asp:TextBox runat="server" ID="txt_PODate" Width="100PX" Font-Size="12px">                                   
                                                                            </asp:TextBox>
                                                                            <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_PODate" Format="dd/MMM/yyyy"></asp:CalendarExtender>
                                                                        </td>

                                                                        <td></td>
                                                                        <td>Vendor
                                                                        </td>
                                                                        <td>:</td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="txt_Vendor" Width="100PX" Font-Size="12px">                                  
                                                                            </asp:TextBox>
                                                                        </td>
                                                                        <td></td>
                                                                        <td>Style
                                                                        </td>
                                                                        <td>:</td>
                                                                        <td>
                                                                            <asp:TextBox runat="server" ID="txt_Style" Width="100PX" Font-Size="12px">                                  
                                                                            </asp:TextBox>
                                                                        </td>
                                                                        <td></td>
                                                                        <td >
                                                                            <asp:Button ID="btn_Search" runat="server" Text="Search" CssClass="btnCss" padding="6px 10px" Font-Size="12px" OnClick="btn_Search_Click" />
                                                                        </td>
                                                                        <td  >
                                                                            <asp:Button ID="btn_Refress" runat="server" Text="Refresh" CssClass="btnCss" padding="6px 10px" Font-Size="12px" OnClick="btn_Refress_Click" />
                                                                        </td>
                                                                        <td style="width: 5%"></td>
                                                                        <td></td>
                                                                        <td>
                                                                            <asp:Button ID="BTN_Close" runat="server" Text="Close" Width="78px" padding="6px 10px" Font-Size="12px"
                                                                                OnClick="BTN_Close_Click" ValidationGroup="ValidSaveFabClose" Visible="false" />
                                                                        </td> 
                                                                    </tr>
                                                                </table>

                                                                        </td>
                                                                         <td  >
                                                                           <table  style="width:100%">
                                                                                <tr>
                                                                                      <td style="width: 280px;" align="right">
                                                                                        <asp:Button ID="BTN_Revise" runat="server" Text="Save" Width="78px" padding="6px 10px" Font-Size="12px"
                                                                                            ValidationGroup="ValidSaveFab" OnClick="BTN_Revise_Click1" />
                                                                                    </td>
                                                                                    <td>
                                                                                       <%-- <asp:UpdatePanel runat="server" ID="update2">
                                                                                            <Triggers>
                                                                                                <asp:PostBackTrigger ControlID="BTN_Excel" />
                                                                                            </Triggers>
                                                                                            <ContentTemplate>--%>
                                                                                                <asp:Button ID="BTN_Excel" runat="server" Text="Export" Width="78px" padding="6px 10px" Font-Size="12px"
                                                                                                    OnClick="BTN_Excel_Click"  Visible="false"/>
                                                                                            <%--</ContentTemplate>
                                                                                        </asp:UpdatePanel>--%>
                                                                                    </td>
                                                                                </tr>
                                                                            </table>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            
                                                            </asp:Panel>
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
                                                        <%--       <telerik:GridBoundColumn UniqueName="buyer" HeaderText="Buyer" DataField="buyer"
                                                            SortExpression="buyer" AutoPostBackOnFilter="true"
                                                            CurrentFilterFunction="Contains">
                                                            <ItemStyle Width="15%" />
                                                        </telerik:GridBoundColumn>--%>


                                                        <telerik:GridTemplateColumn UniqueName="buyer">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Buyer</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_Sortbuyer" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="buyer" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_buyer" runat="server" Text='<%# Eval("buyer") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <%--      <telerik:GridBoundColumn UniqueName="po_no" HeaderText="PO NO" DataField="po_no" FilterControlWidth="45px"
                                                            SortExpression="po_no" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                                            <ItemStyle Width="8%" />
                                                        </telerik:GridBoundColumn>--%>

                                                        <telerik:GridTemplateColumn UniqueName="po_no">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>PO</td>
                                                                        <td>No.</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_Sortpo_no" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="po_no" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>PO</td>
                                                                        <td>Date</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortPo_dateSort" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Po_dateSort" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_po_no" runat="server" Text='<%# Eval("po_no") %>'></asp:Label>
                                                                <br />
                                                                 <asp:Label ID="lbl_Po_date" runat="server" Text='<%# Eval("Po_date") %>' ToolTip='<%#Eval("Po_dateSort") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                                                                               
                                                        <telerik:GridTemplateColumn UniqueName="vendor">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Vendor</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_Sortvendor" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="vendor" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_vendor" runat="server" Text='<%# Eval("vendor") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <%--    <telerik:GridBoundColumn UniqueName="Item1" HeaderText="Item" DataField="Item1" AllowFiltering="false">
                                                            <ItemStyle Width="20%" />
                                                        </telerik:GridBoundColumn>--%>
                                                        <telerik:GridTemplateColumn UniqueName="Item1">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Item</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortItem1" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Item1" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_Item" runat="server" Text='<%# Eval("Item1") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                        <telerik:GridTemplateColumn UniqueName="width">
                                                            <HeaderTemplate>
                                                              width     
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_width" runat="server" Text='<%# Eval("width") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>


                                                        <telerik:GridBoundColumn UniqueName="Process" HeaderText="Process" DataField="Process" AllowFiltering="false">
                                                            
                                                        </telerik:GridBoundColumn>

                                                        <%--    <telerik:GridBoundColumn UniqueName="ImportedVal" HeaderText="Import" DataField="ImportedVal" AllowFiltering="false"
                                                            SortExpression="ImportedVal">
                                                            <ItemStyle Width="6%" />
                                                        </telerik:GridBoundColumn>--%>

                                                        <telerik:GridTemplateColumn UniqueName="ImportedVal"  Visible="false">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Import</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortImportedVal" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="ImportedVal" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_Import" runat="server" Text='<%# Eval("ImportedVal") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridTemplateColumn HeaderText="Style Detail" AllowFiltering="true" FilterImageToolTip="Stylewise Details"
                                                            AutoPostBackOnFilter="true" DataField="StyleNO" UniqueName="StyleNO" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center"
                                                            CurrentFilterFunction="Contains">
                                                            <HeaderTemplate>
                                                                <table width="100%">
                                                                    <tr>
                                                                        <td>Style<br />
                                                                            Detail</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortStyleNO" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="StyleNO" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </HeaderTemplate>

                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="IMG_Group" runat="server" ImageUrl="~/Purchase/images/join1.gif" CommandName="IMG_Group_Click" ToolTip='<%# Eval("StyleNO") %>' Visible="false" />

                                                                <asp:Label ID="lblStyleNO" runat="server"  Text='<%# Eval("StyleNO") %>'                                                                    
                                                                     ToolTip='<%# Eval("StyleNO") %>' Width="100%" />
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                                 <telerik:GridTemplateColumn ItemStyle-Width="2%" HeaderText="Lock FOC Rate" UniqueName="LOCFOCRate">
                                                            <ItemTemplate>
                                                                <asp:CheckBox ID="ChkFocRateLock" runat="server" />
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                       <telerik:GridTemplateColumn HeaderText="Approx Rate"
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Rate" ItemStyle-HorizontalAlign="Right"
                                                            HeaderStyle-HorizontalAlign="Center" UniqueName="ApproxRate">
                                                            <HeaderStyle Wrap="true" />
                                                            <ItemStyle Width="2%" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_IsApproxRate" runat="server" Text='<%# Eval("Approx") %>' Visible="false"></asp:Label>
                                                                <asp:DropDownList ID="dd_RateCheck" runat="server" Width="40px" Font-Size="10px" Height="21px">
                                                                    <asp:ListItem Value="1" Text="Yes"></asp:ListItem>
                                                                    <asp:ListItem Value="0" Text="FIX"></asp:ListItem>
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>   

                                                           <telerik:GridTemplateColumn
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Rate" ItemStyle-HorizontalAlign="Right"
                                                            HeaderStyle-HorizontalAlign="Right" UniqueName="CopyRate">
                                                            <HeaderStyle Wrap="true" />
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Rate</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortRate" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Rate" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>CopyRate</td>
                                                                        <td> 
                                                                             <asp:CheckBox ID="CHK_CopySelect" runat="server" onclick="checkValuesAndCopy();" />
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemStyle Width="60px" />
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="TxtRate" runat="server" MaxLength="6" Width="45px" Height="15px" Style="text-align: right" Text='<%# Eval("Rate") %>' onkeypress="return onlyNumbers(event)" Font-Names="Calibri"></asp:TextBox>
                                                                <asp:TextBox ID="TxtOldRate" runat="server" MaxLength="6" Width="45px" Height="15px" Visible="false" Style="text-align: right" Text='<%# Eval("Rate") %>' onkeypress="return onlyNumbers(event)" Font-Names="Calibri"></asp:TextBox>
                                                                  <asp:Label ID="lbl_Currency" runat="server" Text='<%# Eval("Currency") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                        <telerik:GridTemplateColumn HeaderText="Ord. Qty"
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Ordered_qty" ItemStyle-HorizontalAlign="Right"
                                                            HeaderStyle-HorizontalAlign="Right">
                                                            <HeaderStyle Wrap="true" />
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Ord</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortOrdered_qty" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Ordered_qty" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                          <tr>
                                                                        <td>Rec</td>
                                                                        <td>
                                                                            <%-- <asp:ImageButton ID="imgbtn_SortOrdered_qty" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Ordered_qty" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>--%>
                                                                        </td>
                                                                    </tr>
                                                                            <tr>
                                                                        <td>Bal</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_Sortbalance_qty" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="balance_qty" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemStyle Width="2%" HorizontalAlign="Right" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="LblOrdered_qty" runat="server" Text='<%# Eval("Ordered_qty") %>'></asp:Label><br />
                                                               <asp:Label ID="lbl_Recqty" runat="server" Text='<%# Eval("Totrecvd_qty") %>'></asp:Label><br />
                                                                     <asp:Label ID="lbl_balance_qty" runat="server" Text='<%# Eval("balance_qty") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridTemplateColumn
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Ordered_qty" ItemStyle-HorizontalAlign="Right"
                                                            HeaderStyle-HorizontalAlign="Right" Display="false">
                                                            <HeaderStyle Wrap="true" />
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Rec</td>
                                                                        <td>
                                                                            <%-- <asp:ImageButton ID="imgbtn_SortOrdered_qty" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Ordered_qty" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>--%>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemStyle Width="2%" HorizontalAlign="Right" />
                                                            <ItemTemplate>
                                                               
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                        <telerik:GridTemplateColumn UniqueName="balance_qty" ItemStyle-HorizontalAlign="Right" Display="false">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Bal</td>
                                                                        <td>
                                                                            <%--<asp:ImageButton ID="imgbtn_Sortbalance_qty" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="balance_qty" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>--%>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                           
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                          <telerik:GridTemplateColumn HeaderText="Unit"
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="Ordered_qty" ItemStyle-HorizontalAlign="Right"
                                                            HeaderStyle-HorizontalAlign="Left">
                                                            <HeaderStyle Wrap="true" />
                                                            
                                                            <ItemStyle Width="2%" HorizontalAlign="Left" />
                                                            <ItemTemplate> 
                                                                <asp:Label ID="lBLUOM" runat="server" Text='<%# Eval("UOM") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                       <telerik:GridTemplateColumn
                                                            AllowFiltering="false" UniqueName="ClosePO">
                                                            <HeaderStyle Wrap="true" />

                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td style="text-align: center">Close
                                                                            <br />
                                                                            PO</td>
                                                                    </tr>
                                                                </table>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                  <asp:Label ID="lbl_IsClose" runat="server" Text='<%# Eval("fpoclose") %>' Visible="false"></asp:Label>
                                                                <asp:DropDownList ID="DDLClosePO" runat="server" ToolTip="Close Further recieving" Height="21px" Font-Size="11px" Font-Names="Calibri" Width="40px">
                                                                    <asp:ListItem Text="No" Value="N"></asp:ListItem>
                                                                    <asp:ListItem Text="Yes" Value="Y"></asp:ListItem>
                                                                </asp:DropDownList>

                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                        <%--    <telerik:GridBoundColumn UniqueName="DaysDelayed" HeaderText="Days Del." DataField="DaysDelayed" AllowFiltering="false" Visible="false">
                                                            <ItemStyle HorizontalAlign="Center" Width="6%" />
                                                        </telerik:GridBoundColumn>--%>

                                                        <telerik:GridTemplateColumn UniqueName="DaysDelayed" ItemStyle-HorizontalAlign="Right" Visible="false">
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td style="text-align: center">Days
                                                                            <br />
                                                                            Del.</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortDaysDelayed" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="DaysDelayed" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>

                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_DaysDelayed" runat="server" Text='<%# Eval("DaysDelayed") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>


                                                        <telerik:GridTemplateColumn
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="deldate" UniqueName="SupStartDt">
                                                            <HeaderStyle Wrap="true" />
                                                            <ItemStyle Width="6%" />
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Sup.</td>
                                                                        <td>StartDt       </td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortdelDateStrSort" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="delDateStrSort" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Rev.</td>
                                                                        <td>StartDt</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortRev_Del_DateSort" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Rev_Del_DateSort" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <telerik:RadDatePicker ID="lbl_StartDtedit" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                                                    <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="Dlbl_StartDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                                                </telerik:RadDatePicker>
                                                                <asp:Label ID="lbl_StartDt" runat="server" Text='<%# Eval("delDateStr") %>' ToolTip='<%#Eval("delDateStrSort") %>'></asp:Label>
                                                                <telerik:RadDatePicker ID="DP_RevStartDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                                                    <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_RevStartDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                                                </telerik:RadDatePicker>
                                                                <asp:Label ID="lbl_DP_RevStartDate" runat="server" Text='<%# Eval("Rev_Del_Date") %>' Visible="false" ToolTip='<%#Eval("Rev_Del_DateSort") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridTemplateColumn HeaderText="Supplier EndDt/ Rev.EndDt"
                                                            EditFormColumnIndex="1" AllowFiltering="false" SortExpression="NuDel_Date" UniqueName="SupEndDt">
                                                            <HeaderStyle Wrap="true" />
                                                            <ItemStyle Width="6%" />
                                                            <HeaderTemplate>
                                                                <table>
                                                                    <tr>
                                                                        <td>Sup.</td>
                                                                        <td>EndDt       </td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortNuDel_dateSort" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="NuDel_dateSort" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td>Rev.</td>
                                                                        <td>EndDt</td>
                                                                        <td>
                                                                            <asp:ImageButton ID="imgbtn_SortRev_NuDel_DateSort" runat="server" Width="12px" Height="12px"
                                                                                CommandName="Sort" ImageUrl="~/images/SortDesc2.png" CommandArgument="Rev_NuDel_DateSort" OnClick="imgbtn_Sort_Click" ToolTip="Sort"></asp:ImageButton>
                                                                        </td>
                                                                    </tr>
                                                                </table>
                                                            </HeaderTemplate>
                                                            <ItemTemplate>
                                                                <telerik:RadDatePicker ID="lbl_EndDtedit" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                                                    <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="Dlbl_EndDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                                                </telerik:RadDatePicker>
                                                                <asp:Label ID="lbl_EndDt" runat="server" Text='<%# Eval("Nu_delDateStr") %>' ToolTip='<%#Eval("NuDel_dateSort") %>'></asp:Label>
                                                                <telerik:RadDatePicker ID="DP_ReviseDate" runat="server" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false">
                                                                    <DateInput ReadOnly="true" DateFormat="dd-MMM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_ReviseDt" runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                                                </telerik:RadDatePicker>
                                                                <asp:Label ID="lbl_DP_ReviseDate" runat="server" Text='<%# Eval("Rev_NuDel_Date") %>' Visible="false" ToolTip='<%#Eval("Rev_NuDel_DateSort") %>'></asp:Label>
                                                                <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("deldate") %>' />
                                                                <asp:HiddenField ID="HD_EndOn" runat="server" Value='<%# Eval("NuDel_Date") %>' />
                                                                
                                                                <asp:HiddenField ID="HD_Dt_TNAStatus" runat="server" Value='<%# Eval("Dt_TNAStatus") %>' />
                                                                <asp:HiddenField ID="HD_RevDt_TNAStatus" runat="server" Value='<%# Eval("RevDt_TNAStatus") %>' />
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>



                                                        <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="PoDateRevisionRemarks">
                                                            <HeaderTemplate>
                                                                <span style="font-size: 11px">Del. Date Comment</span><br />
                                                                <span style="font-size: 9px">(Itemwise)</span>
                                                            </HeaderTemplate>

                                                            <ItemTemplate>
                                                                <%--<asp:Label ID="lbl_DelDateCmnt" runat="server" Text='<%# ((Eval("PoDateRevisionRemarks").ToString().Trim()=="")?"Add":"Edit") %>' ForeColor='<%# ((Eval("PoDateRevisionRemarks").ToString().Trim()=="")?System.Drawing.Color.Blue:System.Drawing.Color.Black) %>' ToolTip='<%# Eval("PoDateRevisionRemarks") %>'></asp:Label>
                                                                <asp:ModalPopupExtender ID="ModalPopup_DelDateCmnt" runat="server" BackgroundCssClass="modalBackground" PopupControlID="Panel_DelDateComnt"
                                                                    TargetControlID="lbl_DelDateCmnt" CancelControlID="imgbtn_CloseDelDateCmnt">
                                                                </asp:ModalPopupExtender>

                                                                <asp:Panel ID="Panel_DelDateComnt" runat="server" CssClass="BorderStyle2" ScrollBars="Auto" Height="260px" Width="280px" Style="display: none" AlternateText="Close">

                                                                    <span style="padding-right: 15px; float: right">
                                                                        <asp:ImageButton ID="imgbtn_CloseDelDateCmnt" runat="server" Width="15px" Height="20px" ImageUrl="~/Purchase/images/ClosebuttonImage.jpg" AlternateText="Close" /></span>
                                                                    <br />
                                                                  
                                                                    <span style="font-size: 15px; font-weight: bold; padding-left: 8px; float: left">Del. Date Comment(Itemwise)</span>
                                                                    <br />
                                                                    <span style="padding-left: 8px; float: left">--%>
                                                                        <telerik:RadTextBox ID="tbRemarks" runat="server" Skin="Office2007"  Width="100" Height="20px"
                                                                            Font-Size="13px" MaxLength="20" Text='<%# Eval("PoDateRevisionRemarks") %>' TextMode="MultiLine">
                                                                        </telerik:RadTextBox>

                                                                  <%--  </span> <br />
                                                                </asp:Panel>--%>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                        <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Remark">
                                                            <HeaderTemplate>
                                                                <span style="font-size: 11px">PO Remarks </span>
                                                            </HeaderTemplate>

                                                            <ItemTemplate>

                                                                <asp:Label ID="LblRemks" runat="server" Text='<%# ((Eval("Remark").ToString().Trim()=="")?"Add":"Edit") %>' ForeColor='<%# ((Eval("Remark").ToString().Trim()=="")?System.Drawing.Color.Blue:System.Drawing.Color.Black) %>' ToolTip='<%# Eval("Remark") %>'></asp:Label>
                                                                <asp:ModalPopupExtender ID="ModalPopup_Remark" runat="server" BackgroundCssClass="modalBackground" PopupControlID="Panel_Remark"
                                                                    TargetControlID="LblRemks" CancelControlID="imgbtn_CloseRemark">
                                                                </asp:ModalPopupExtender>

                                                                <asp:Panel ID="Panel_Remark" runat="server" CssClass="BorderStyle2" ScrollBars="Auto" Height="260px" Width="280px" Style="display: none">

                                                                    <span style="padding-right: 15px; float: right">
                                                                        <asp:ImageButton ID="imgbtn_CloseRemark" runat="server" Width="15px" Height="20px" ImageUrl="~/Purchase/images/ClosebuttonImage.jpg" AlternateText="Close" /></span>
                                                                    <br />

                                                                    <span style="font-size: 15px; font-weight: bold; padding-left: 8px; float: left">PO Remarks</span>
                                                                    <br />
                                                                    <span style="padding-left: 8px; float: left">
                                                                        <telerik:RadTextBox ID="tbPORemarks" runat="server" Skin="Office2007" Width="260" Height="210" Font-Size="11px" Text='<%# Eval("Remark") %>' TextMode="MultiLine">
                                                                        </telerik:RadTextBox>

                                                                        <br />
                                                                </asp:Panel>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>


                                                        <telerik:GridTemplateColumn AllowFiltering="false" UniqueName="Remark2">
                                                            <HeaderTemplate>
                                                                <span style="font-size: 11px">Remarks</span><br />
                                                                <span style="font-size: 9px">(Itemwise)</span>
                                                            </HeaderTemplate>
                                                            <ItemStyle />
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_Remark2" runat="server" Text='<%# ((Eval("Remark2").ToString().Trim()=="")?"Add":"Edit") %>' ForeColor='<%# ((Eval("Remark2").ToString().Trim()=="")?System.Drawing.Color.Blue:System.Drawing.Color.Black) %>' ToolTip='<%# Eval("Remark2") %>'></asp:Label>
                                                                <asp:ModalPopupExtender ID="ModalPopup_Remark2" runat="server" BackgroundCssClass="modalBackground" PopupControlID="Panel_Remark2"
                                                                    TargetControlID="lbl_Remark2" CancelControlID="imgbtn_CloseRemark2">
                                                                </asp:ModalPopupExtender>

                                                                <asp:Panel ID="Panel_Remark2" runat="server" CssClass="BorderStyle2" ScrollBars="Auto" Height="260px" Width="280px" Style="display: none">

                                                                    <span style="padding-right: 15px; float: right">
                                                                        <asp:ImageButton ID="imgbtn_CloseRemark2" runat="server" Width="15px" Height="20px" ImageUrl="~/Purchase/images/ClosebuttonImage.jpg" AlternateText="Close" /></span>
                                                                    <br />

                                                                    <span style="font-size: 15px; font-weight: bold; padding-left: 8px; float: left">Remarks (Itemwise)</span>
                                                                    <br />
                                                                    <span style="padding-left: 8px; float: left">
                                                                        <telerik:RadTextBox ID="tbRemarks2" runat="server" Skin="Office2007" Width="260" Height="210" Font-Size="11px" Text='<%# Eval("Remark2") %>' TextMode="MultiLine">
                                                                        </telerik:RadTextBox>

                                                                        <br />
                                                                </asp:Panel>

                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>

                                                        <telerik:GridTemplateColumn HeaderText="Fabric- Flow." AllowFiltering="false" UniqueName="FabricFlow" Display="false">
                                                            <ItemStyle Width="20px" />
                                                            <ItemTemplate>
                                                                <asp:ImageButton ID="IMGFabFlow" runat="server" ImageUrl="~/Purchase/images/arrow.png" CommandName="IMG_Fabric" Width="26" Height="25" />
                                                                <asp:HiddenField ID="HKey_Number" runat="server" Value='<%# Eval("Key_Number") %>' />
                                                                <asp:HiddenField ID="HItemID" runat="server" Value='<%# Eval("ItemID") %>' />
                                                                <asp:HiddenField ID="HPrintID" runat="server" Value='<%# Eval("PrintID") %>' />
                                                                <asp:HiddenField ID="HColorID" runat="server" Value='<%# Eval("ColorID") %>' />
                                                                
                                                                <asp:HiddenField ID="HBuyerID" runat="server" Value='<%# Eval("BuyerID") %>' />
                                                                <asp:HiddenField ID="HStyleID" runat="server" Value='<%# Eval("StyleID") %>' />
                                                                <asp:HiddenField ID="HUOM" runat="server" Value='<%# Eval("Punitid") %>' />
                                                                <asp:HiddenField ID="HCompCode" runat="server" Value='<%# Eval("CompCode") %>' />
                                                                <asp:HiddenField ID="HProcess" runat="server" Value='<%# Eval("process") %>' />                                                                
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

                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">

                                        <asp:HiddenField runat="server" ID="HiddenField1" />

                                        <telerik:RadWindowManager ID="RadWindowManager1" runat="server" Modal="True">
                                            <Windows>
                                                <telerik:RadWindow ID="windowTnA" runat="server" VisibleOnPageLoad="false" Width="1230px" Height="700px" Behaviors="Close,Maximize,Reload" 
                                                    VisibleStatusbar="false" Skin="Office2007"
                                                    NavigateUrl="~/Purchase/Update/StyleGroupDetails_Fabric/Default.aspx">
                                                </telerik:RadWindow>
                                            </Windows>
                                        </telerik:RadWindowManager>
                                        <telerik:RadWindowManager ID="RadWindowManager4" runat="server" Modal="True">
                                            <Windows>
                                                <telerik:RadWindow ID="RadWindow4" runat="server" VisibleOnPageLoad="false"  Behaviors="Close,Maximize,Reload" 
                                                    Width="500px" Height="400px" VisibleStatusbar="false" Skin="Office2007"
                                                    NavigateUrl="~/Purchase/Update/BreakupPage_Fabric/BreakupPage.aspx" Top="100px">
                                                </telerik:RadWindow>
                                            </Windows>
                                        </telerik:RadWindowManager>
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

                        </td>
                    </tr>
                </table>
    
    </center>
        </div>
    </form>
</body>
</html>

