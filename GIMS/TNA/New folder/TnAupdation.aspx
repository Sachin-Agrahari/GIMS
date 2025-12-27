<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="TandAapproval_TnAupdation" Codebehind="TnAupdation.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="../lw/lightwindow.css" rel="stylesheet" type="text/css" />

<%--    <script src="../lw/prototype.js" type="text/javascript"></script>

    <script src="../lw/effects.js" type="text/javascript"></script>--%>
    <link href="css/NewStyle.css" rel="stylesheet" />
   <%-- <script src="../lw/lightwindow.js" type="text/javascript"></script>--%>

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
    </style>

    <telerik:RadCodeBlock ID="RadCodeBlock" runat="server">

        <script language="javascript" type="text/javascript">
            function ShowDatePopup(rowindex) {
                var masterTable = $find("<%= GV_TandA.ClientID %>").get_masterTableView();
                var txtQuantityE = masterTable.get_dataItems()[rowindex].findElement('DP_StatusDate');

                var lblKeyNo = masterTable.get_dataItems()[rowindex].findElement('lblKeyNo');
                var act_name = masterTable.get_dataItems()[rowindex].findElement('LblActivity');

                var HD_Fit_Lock = masterTable.get_dataItems()[rowindex].findElement('HD_Fit_Lock');

                if (txtQuantityE.value != null) {
                    masterTable.get_dataItems()[rowindex].findElement('DDL_Status').value = 1;
                    masterTable.get_dataItems()[rowindex].findElement('DDL_Status').disabled = true;
                    masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;
                    // var ex = prompt("Enter Production Avg");
                    //  var ss = document.getElementById("hhh").value = ex;
                    // var lbl = document.getElementById("lblgname");
                    //  lbl.innerHTML = ss;
                    // || act_name.innerHTML == 'PD FILE TRANSFER'
                    if (HD_Fit_Lock.value != 'Y') {
                        // if (act_name.innerHTML == '1ST FIT SAMPLE COMNTS/APRV' || act_name.innerHTML == 'REVISED FIT SAMPLE APPROVAL') {
                        if (act_name.innerHTML == 'PD FILE TRANSFER') {
                            window.open('../ExportOrder/UpDation/FabricCPLAvgUpdation/Default.aspx?keyNo=' + lblKeyNo.innerHTML, 'popup_windowPro', 'width=1125,height=670,left=150,top=50,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                        }

                    }

                    if (act_name.innerHTML == 'FIT CLOSURE AVG.') {
                        window.open('../ExportOrder/UpDation/FabricCPLAvgUpdation/Default.aspx?keyNo=' + lblKeyNo.innerHTML, 'popup_windowPro', 'width=1125,height=670,left=150,top=50,resizable=0,fullscreen=yes,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no');
                    }

                }
            }

            function ChkStatus(rowindex) {
                var masterTable = $find("<%= GV_TandA.ClientID %>").get_masterTableView();
                var txtQuantityE = masterTable.get_dataItems()[rowindex].findElement('DDL_Status');



                if (txtQuantityE.value == 1) {
                    txtQuantityE.value = 6;
                    alert('Enter Completion Date first');
                }
                else {
                    masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

                }
            }


            function Chk_Select(rowindex) {
                var masterTable = $find("<%= GV_TandA.ClientID %>").get_masterTableView();
                masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;

                //if (masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked == true) {
                //    masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = true;
                //}
                //else {
                //    masterTable.get_dataItems()[rowindex].findElement('CHK_Select').checked = false;
                //}
            }

            function openwindow(test) { alert(test); }

            function Popup(sender, args) {
                sender.Owner.showPopup();
            }

            function Popup(sender, args) {
                sender.Owner.showPopup();
            }

            function tabKeypress(e, textboxID, rowindex, allow) {
                var masterTable = $find("<%= GV_TandA.ClientID %>").get_masterTableView();
                var row = masterTable.get_dataItems();
                //  masterTable.get_dataItems()[rowindex].findElement("CHK_Select").checked = true;
                //                if(masterTable.get_dataItems()[rowindex].findElement("DP_StatusDate").Text == "")
                //                {
                //                    var today = new Date();
                //                    masterTable.get_dataItems()[rowindex].findElement("DP_StatusDate").Text = today.getDate(); 
                //                }

            }

            function CheckValidData(sender, args) {
                var count = 0;
                var tot = document.getElementById('<%=hdn12345.ClientID%>').value;
                //alert(tot);
                for (var i = 0; i < parseInt(tot) ; i++) {
                    var objChk = document.getElementById(arrChk[i]);
                    var objClosureRemark = document.getElementById(arrClosureRemark[i]);
                    var objStatusRemark = document.getElementById(arrStatusRemark[i]);
                    var objStatusDt = document.getElementById(arrStatusDt[i]);
                    var objTargetDt = document.getElementById(arrTargetDt[i]);
                    var objClosureDt = document.getElementById(arrClosureDt[i]);
                    var objStatus = document.getElementById(arrStatus[i]);
                    var objSelectedStatus = document.getElementById(arrSelectedStatus[i]);
                    var objCurrentDate = arrCurrentDate[i];
                    var objStatusDtAllowed = document.getElementById(arrStatusDtAllowed[i]);
                    var objExpCloserDt = document.getElementById(arrExpCloserDt[i]);

                    //alert(objStatusDtAllowed.innerHTML);
                    if (objChk.checked) {
                        ++count;
                        if ((objClosureDt.innerHTML != objTargetDt.value) && (objClosureRemark.value == "")) {
                            alert('Enter Closure Remark');
                            objClosureRemark.focus();
                            args.IsValid = false;
                            // CheckAllMandatory = "false";
                            break;
                        }
                        if ((hdnfilterType.value != "pending") && (objExpCloserDt.value == "")) {
                            alert('Enter Expected Date');
                            objExpCloserDt.focus();
                            args.IsValid = false;
                            // CheckAllMandatory = "false";
                            break;
                        }
                        else if ((objStatus.value != objSelectedStatus.options[objSelectedStatus.selectedIndex].text) && (objStatusRemark.value == "")) {

                            alert('Enter Status Remark');
                            objStatusRemark.focus();
                            args.IsValid = false;
                            // CheckAllMandatory = "false";
                            break;
                        }
                        else if (objStatusDt.value == "") {

                            alert('Enter Status Date');
                            objStatusDt.focus();
                            args.IsValid = false;
                            //CheckAllMandatory = "false";
                            break;
                        }
                        else if (objTargetDt.value == "") {
                            alert('Enter Closure Date');
                            objTargetDt.focus();
                            args.IsValid = false;
                            //CheckAllMandatory = "false";
                            break;
                        }
                        else if ((Date.parse(objStatusDt.value)) < (Date.parse(objStatusDtAllowed.innerHTML))) {
                            alert('Status Date must be greater than or equal to Allowed Date!!');
                            objStatusDt.focus();
                            args.IsValid = false;
                            // CheckAllMandatory = "false";
                            break;
                        }
                        else {

                            // CheckAllMandatory = "true";
                            args.IsValid = true;

                        }

                    }
                }
                //alert(count);
                if (count == 0) {
                    alert("Select Rows To Update");
                    //CheckAllMandatory = "false";
                    args.IsValid = false;
                }
            }
            function deactivateWindow() { myLightWindow.deactivate(); }
            function loadpage() { location.href = location.href;; }


            <%-- function show() {
                var pickerWrapper = $get("<%= DI_TargetDt1.ClientID %>_wrapper");
                 
                return false;
            }--%>

           
            

        </script>

    </telerik:RadCodeBlock>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <table>
        <tr>
            <td>
                <h2>Time Action Updation</h2>
            </td>
            <td class="blk-text" align="right">Select Shipped/Unshipped Status:
                        <asp:DropDownList ID="DDL_shipped" runat="server" AutoPostBack="true" CssClass="input-box-new"
                            OnSelectedIndexChanged="DDL_shipped_SelectedIndexChanged">
                            <asp:ListItem Text="Un Shipped" Value="Unshipped"></asp:ListItem>
                            <asp:ListItem Text="Shipped" Value="Shipped"></asp:ListItem>
                            <asp:ListItem Text="Both" Value="Both"></asp:ListItem>
                        </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <!-- content start -->
                <telerik:RadAjaxLoadingPanel ID="AjaxLoadingPanel" runat="server" Transparency="20"
                    HorizontalAlign="Center" ScrollBars="Auto" ZIndex="900">
                    <div class="loading">
                        <asp:Image ID="ImageLoading" runat="server" ImageUrl="images/loading.gif" />
                    </div>
                </telerik:RadAjaxLoadingPanel>
                <asp:HiddenField runat="server" ID="hdn12345" />
                <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" TargetControlID="hdn12345"
                    PopupControlID="Panel1" BackgroundCssClass="modalBackground">
                </asp:ModalPopupExtender>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="3" class="blk-text" Style="display:none;">
                <asp:Panel ID="Panel1" runat="server" Width="1000px" BackColor="White">
                    <table>
                        <tr>
                            <td class="style2" colspan="5">Challan
                            </td>
                        </tr>
                        <tr>
                            <td class="style3">&nbsp;
                            </td>
                            <td class="style5">Challan No.
                            </td>
                            <td style="text-align: left" class="style6">
                                <asp:TextBox ID="txtChallanNo" runat="server" Enabled="False" OnTextChanged="txtChallanNo_TextChanged"
                                    Style="font-size: 10pt; font-family: Arial, Helvetica, sans-serif"></asp:TextBox>
                            </td>
                            <td class="style6" style="text-align: left">
                                <asp:Button ID="BtnAddMore" runat="server" Text="Add More" Width="70px" />
                                <asp:Button ID="BtnOpen" runat="server" OnClick="BtnOpen_Click"
                                    Text="Previous Challan" Width="150px" />
                                <asp:Button ID="Btnsave" runat="server" OnClick="Btnsave_Click" Text="Save" Width="70px" />
                                <asp:Button ID="BtnPrint" runat="server" Text="Print" OnClick="BtnPrint_Click" Enabled="False"
                                    Width="70px" />
                                <asp:Button ID="BtnClose" runat="server" OnClick="BtnClose_Click" Text="Close" Width="70px" />
                            </td>
                            <td class="style7">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="5">
                                <table id="ChDetail" runat="server" style="width: 100%; border: 1px solid black; border-collapse: collapse;display:none;">
                                    <tr>
                                        <td class="style3">&nbsp;
                                        </td>
                                        <td class="style5">Challan Date
                                        </td>
                                        <td style="text-align: left" class="style6" colspan="2">
                                            <asp:TextBox ID="txtChallanDt" runat="server" Enabled="False" OnTextChanged="txtChallanDt_TextChanged"
                                                Style="font-size: 10pt; font-family: Arial, Helvetica, sans-serif"></asp:TextBox>
                                        </td>
                                        <td class="style7">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style3">&nbsp;
                                        </td>
                                        <td class="style5">Party Name
                                        </td>
                                        <td style="text-align: left" class="style6" colspan="2">
                                            <asp:DropDownList ID="ddlPartyName" runat="server" Style="text-align: left; font-size: 10pt; font-family: Arial, Helvetica, sans-serif;"
                                                Width="396px" OnSelectedIndexChanged="ddlPartyName_SelectedIndexChanged">
                                            </asp:DropDownList>
                                        </td>
                                        <td class="style7">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style3">&nbsp;
                                        </td>
                                        <td class="style5">Status
                                        </td>
                                        <td style="text-align: left" class="style6" colspan="2">
                                            <asp:DropDownList ID="ddlStatus" runat="server" Style="font-family: Arial, Helvetica, sans-serif; font-size: 10pt">
                                                <asp:ListItem>Returnable</asp:ListItem>
                                                <asp:ListItem>Non Returnable</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td class="style7">&nbsp;
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="style3" colspan="5">
                                            <telerik:RadGrid ID="RadGrid1" runat="server" Allo1wSorting="True" AllowAutomaticUpdates="True"
                                                AllowPaging="True" AutoGenerateColumns="False" EnableLinqExpressions="false "
                                                GridLines="None" GroupingSettings-CaseSensitive="false" OnItemDataBound="RadGrid1_ItemDataBound"
                                                OnSelectedIndexChanged="RadGrid1_SelectedIndexChanged" PagerStyle-Position="Top"
                                                Skin="Office2007" Style="margin-bottom: 0px" Width="900px">
                                                <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                                                    <CollapseAnimation Duration="200" Type="OutQuint" />
                                                </HeaderContextMenu>
                                                <PagerStyle Mode="NextPrevAndNumeric" />
                                                <MasterTableView AutoGenerateColumns="False">
                                                    <RowIndicatorColumn>
                                                        <HeaderStyle Width="20px" />
                                                    </RowIndicatorColumn>
                                                    <ExpandCollapseColumn>
                                                        <HeaderStyle Width="20px" />
                                                    </ExpandCollapseColumn>
                                                    <Columns>
                                                        <telerik:GridBoundColumn DataField="Name" HeaderText="Buyer">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="StyleNo" HeaderText="Style">
                                                        </telerik:GridBoundColumn>


                                                        <telerik:GridBoundColumn DataField="Key_number" HeaderText="Key No" UniqueName="KeyNo">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="Act_Name" HeaderText="Activity">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="User" HeaderText="Merchant">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn HeaderText="Qty">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtChallanQty" runat="server" CssClass="txtAlign" Text="" Width="50px" />
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Right" Width="50px" />
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridTemplateColumn HeaderText="UOM">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="ddlUOM" runat="server" Width="60px">
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="Description" HeaderText="Sample Desc." UniqueName="Description">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridTemplateColumn HeaderText="Remarks">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtChallanRemark" runat="server" Text="" />
                                                            </ItemTemplate>
                                                        </telerik:GridTemplateColumn>
                                                        <telerik:GridBoundColumn DataField="StyleID" Display="false" HeaderText="StyleID">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="BuyerID" Display="false" HeaderText="BuyerID">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="ActID" Display="false" HeaderText="ActID">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="MerchID" Display="false" HeaderText="MerchID">
                                                        </telerik:GridBoundColumn>
                                                        <telerik:GridBoundColumn DataField="ORderID" Display="false" HeaderText="OrderID">
                                                        </telerik:GridBoundColumn>
                                                    </Columns>
                                                </MasterTableView>
                                                <GroupingSettings CaseSensitive="False" />
                                                <FilterMenu EnableTheming="True" Skin="Office2007">
                                                    <CollapseAnimation Duration="200" Type="OutQuint" />
                                                </FilterMenu>
                                            </telerik:RadGrid>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="5">&nbsp;
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>
            </td>
        </tr>
        <tr>
            <td colspan="2" align="center">
                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GV_TandA" runat="server"
                    Skin="Office2007" GridLines="None" Width="1250PX" AutoGenerateColumns="False"
                    AllowSorting="True" PageSize="15" AllowAutomaticUpdates="True" PagerStyle-Position="Top"
                    EnableLinqExpressions="false " AllowPaging="True" AllowFilteringByColumn="True"
                    Style="margin-bottom: 0px" OnItemCreated="GV_TandA_ItemCreated" OnItemDataBound="GV_TandA_ItemDataBound"
                    OnNeedDataSource="GV_TandA_NeedDataSource" OnItemCommand="GV_TandA_ItemCommand">
                    <PagerStyle Mode="NextPrevAndNumeric" />
                    <HeaderContextMenu EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                    <MasterTableView AutoGenerateColumns="False" CommandItemDisplay="Top">
                        <CommandItemTemplate>
                            <table width="100%">
                                <tr valign="middle">
                                    <td align="left" style="width: 400px">

                                        <asp:Button ID="BTN_Save" runat="server" Text="Save" Width="78px" Font-Size="10px"
                                            OnClick="BTN_Save_click" ValidationGroup="ValidSave" />

                                        <asp:Button ID="BTN_ExpectedCloser" runat="server" Text="Clear Ex.Closer Dt." Width="100px" Font-Size="10px"
                                            OnClick="BTN_ExpectedCloser_click" ValidationGroup="ValidSave" />

                                        <asp:Button ID="BTN_Completion" runat="server" Text="Clear Completion Dt." Width="110px" Font-Size="10px"
                                            OnClick="BTN_Completion_click" ValidationGroup="ValidSave" />

                                        <%if (hdnSampleWise.Value == "Buyer")
                                          {%>
                                        <asp:Button ID="btn_ByOrder" runat="server" Text="●Buyer Order" Width="78px" Font-Size="10px"
                                            BorderStyle="Double" CssClass="ActiveRow_Office2007" OnClick="btn_ByOrder_Click" />
                                        <asp:Button ID="btnSampleOrer" runat="server" Text="Sample Order" Width="78px" Font-Size="10px"
                                            BorderStyle="Double" CssClass="GridRow_Office2007" OnClick="btnSampleOrer_Click" />
                                        <%}
                                          else
                                          {%>
                                        <asp:Button ID="Button14" runat="server" Text="Buyer Order" Width="78px" Font-Size="10px"
                                            BorderStyle="Double" CssClass="GridRow_Office2007" OnClick="btn_ByOrder_Click" />
                                        <asp:Button ID="Button15" runat="server" Text="●Sample Order" Width="78px" Font-Size="10px"
                                            BorderStyle="Double" CssClass="ActiveRow_Office2007" OnClick="btnSampleOrer_Click" />
                                        <%} %>
                                        
                                    </td>
                                    <td align="right"></td>
                                    <td align="center">
                                        <telerik:RadDatePicker ID="DP_HDate" runat="server" Visible="false" AutoPostBack="true"
                                            Skin="Office2007" Width="70px" Font-Size="10px" DatePopupButton-Visible="false"
                                            OnSelectedDateChanged="DP_HDate_SelectedDateChanged">
                                            <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DateInput1"
                                                runat="server" DisplayDateFormat="dd-MM-yyyy" />
                                        </telerik:RadDatePicker>
                                    </td>
                                    <td align="right">
                                        <asp:Button ID="BtnChallan" runat="server" Text="Generate Challan" BorderStyle="Double"
                                            CssClass="GridRow_Office2007" OnClick="BtnChallan_Click" Width="120px" />
                                        <%if (hdnfilterType.Value == "all")
                                          {%>
                                        <asp:Button ID="Button7" runat="server" Text="●All" BorderStyle="Double" CssClass="ActiveRow_Office2007"
                                            OnClick="All_Click" Width="100px" />
                                        <asp:Button ID="Button10" runat="server" Text="Completed" BorderStyle="Double" CssClass="GridRow_Office2007"
                                            OnClick="BtnComplete_Click" Width="100px" />
                                        <asp:Button ID="Button8" runat="server" Text="Due" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDue_Click" Width="100px" />
                                        <asp:Button ID="Button9" runat="server" Text="Delayed" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                                        <%}
                                          else if (hdnfilterType.Value == "completed")
                                          {%>
                                        <asp:Button ID="Button11" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                                            OnClick="All_Click" Width="100px" />
                                        <asp:Button ID="BtnComplete" runat="server" Text="●Completed" BorderStyle="Double"
                                            CssClass="ActiveRow_Office2007" OnClick="BtnComplete_Click" Width="100px" />
                                        <asp:Button ID="BtnDue" runat="server" Text="Due" CssClass="GridRow_Office2007" BorderStyle="Double"
                                            OnClick="BtnDue_Click" Width="100px" />
                                        <asp:Button ID="BtnDelayed" runat="server" Text="Delayed" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                                        <%}
                                          else if (hdnfilterType.Value == "due")
                                          { %>
                                        <asp:Button ID="Button12" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                                            OnClick="All_Click" Width="100px" />
                                        <asp:Button ID="Button1" runat="server" Text="Completed" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnComplete_Click" Width="100px" />
                                        <asp:Button ID="Button2" runat="server" Text="●Due" CssClass="ActiveRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDue_Click" Width="100px" />
                                        as on                                           
                                        <telerik:RadDatePicker ID="DP_CompairDt" runat="server" Skin="Office2007" Width="70px" SelectedDate='<%# DateTime.Now %>'
                                            Height="13px" Font-Size="10px" DatePopupButton-Visible="false" AutoPostBack="true" OnSelectedDateChanged="DP_CompairDt_SelectedDateChanged">
                                            <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MMM-yyyy" ID="DI_CompairDt"
                                                runat="server" DisplayDateFormat="dd-MMM-yyyy" />
                                        </telerik:RadDatePicker>
                                        <asp:Button ID="Button5" runat="server" Text="Delayed" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                                        <%}
                                          else
                                          { %>
                                        <asp:Button ID="Button13" runat="server" Text="All" BorderStyle="Double" CssClass="GridRow_Office2007"
                                            OnClick="All_Click" Width="100px" />
                                        <asp:Button ID="Button3" runat="server" Text="Completed" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnComplete_Click" Width="100px" />
                                        <asp:Button ID="Button4" runat="server" Text="Due" CssClass="GridRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDue_Click" Width="100px" />
                                        <asp:Button ID="Button6" runat="server" Text="●Delayed" CssClass="ActiveRow_Office2007"
                                            BorderStyle="Double" OnClick="BtnDelayed_Click" Width="100px" />
                                        <%} %>
                                    </td>
                                </tr>
                            </table>
                            <%-- <div align ="left">
             <asp:Button ID="BTN_Save" runat="server"  Text="Save" Width="78px" padding="6px 10px" Font-Size="10px" 
             OnClick="BTN_Save_click" ValidationGroup="ValidSave"  /></div>
            <div align ="center" >
             Target Date:
             <telerik:RadDatePicker ID="DP_HDate" runat="server" AutoPostBack="true" Skin="Office2007" Width="70px" Height="13px" Font-Size="10px" DatePopupButton-Visible="false" OnSelectedDateChanged="DP_HDate_SelectedDateChanged">
            <DateInput ReadOnly ="true"  ClientEvents-OnFocus="Popup"  DateFormat="dd-MM-yyyy" ID ="DI_HDt" runat="server" DisplayDateFormat="dd-MM-yyyy"  />
           </telerik:RadDatePicker>
               </div>--%>
                        </CommandItemTemplate>
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>
                        <Columns>
                            <telerik:GridTemplateColumn HeaderText="Select" SortExpression="Select" UniqueName="Select"
                                EditFormColumnIndex="1" AllowFiltering="false">
                                <ItemTemplate>
                                    <div style="display: none">
                                        <asp:Label runat="server" ID="lbl_ClosureDT" Text='<%# Eval("TargetDate") %>'></asp:Label>
                                        <asp:Label runat="server" ID="lbl_StatusDtAllowed" Text='<%# Eval("StatusDtAllowed") %>'></asp:Label>
                                    </div>
                                    <asp:CheckBox ID="CHK_Select" runat="server" />
                                    <telerik:GridCheckBoxColumnEditor ID="chk_Column" runat="server">
                                    </telerik:GridCheckBoxColumnEditor>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="" AllowFiltering="false">
                                <ItemStyle Wrap="false" />
                                <ItemTemplate>
                                    <a href="logDetails.aspx?logID=<%# Eval("ID") %>" style="z-index: 9999; left: 0;"
                                        class="lightwindow" title="" caption="" params="lightwindow_width=900,lightwindow_height=240,lightwindow_type=external">
                                        <img src="../TandAapproval/images/log.png" border="0" /></a> 
                                    
                                    <a href="DescriptiveRemarks.aspx?RemarkID=<%# Eval("ID") %>"
                                            style="z-index: 9999; left: 0;" class="lightwindow" title="" caption="" params="lightwindow_width=370,lightwindow_height=250,lightwindow_type=external">
                                            <img src="../TandAapproval/images/write_icon.gif" border="0" /></a>

                                    <a href="/TNA/TNAEntry.aspx?KeyNo=<%# Eval("KeyNo") %>"
                                             style="z-index: 9999; left: 0;"
                                        class="lightwindow" title="" caption="" params="lightwindow_width=900,lightwindow_height=240,lightwindow_type=external">
                                            <img src="../images/UpDateICon.png" border="0" title="Style Detail" /></a>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="ID" SortExpression="ID" UniqueName="ID" Visible="false"
                                EditFormColumnIndex="1">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbl_ID" Text='<%# Eval("ID") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="EDP_NUMBER" SortExpression="EDP_NUMBER" UniqueName="EDP_NUMBER"
                                Visible="false" EditFormColumnIndex="1">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbl_EDPNo" Text='<%# Eval("EDP_NUMBER") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="PO No OR Brand" SortExpression="PONO" UniqueName="PONO"
                                Visible="false" EditFormColumnIndex="1">
                                <ItemTemplate>
                                    <asp:Label runat="server" ID="lbl_PONO" Text='<%# Eval("PONo")!= System.DBNull.Value  ? Eval("PONo").ToString() :  Eval("Brand").ToString() %>'></asp:Label>
                                </ItemTemplate>

                            </telerik:GridTemplateColumn>

                            <%--       <telerik:GridBoundColumn UniqueName="PONo" HeaderText="PO No OR Brand" DataField="PONo" FilterControlWidth="45px"
                                AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="7%" />
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridBoundColumn UniqueName="Brand" HeaderText="Brand" DataField="Brand"
                                Visible="false" FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">

                                <ItemStyle Width="7%" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn UniqueName="UserName" HeaderText="Enter By" DataField="UserName"
                                FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="7%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="Name" HeaderText="Buyer" DataField="Name" FilterControlWidth="45px"
                                AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="12%" />
                            </telerik:GridBoundColumn>
                            <%-- <telerik:GridBoundColumn UniqueName="STYLENO" HeaderText="Style No" DataField="STYLENO"
                                FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="5%" />
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridTemplateColumn UniqueName="STYLENO" HeaderText="Style No" DataField="STYLENO"
                                FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkStyle" runat="server" Text='<%# Eval("STYLENO") %>' CommandName="style" CommandArgument='<%# Eval("EDP_NUMBER") %>' />
                                    <asp:Label ID="lblKeyNo" runat="server" Text='<%# Eval("KeyNo") %>' CssClass="Display" />
                                    <asp:HiddenField ID="HD_Fit_Lock" runat="server" Value='<%# Eval("Fit_Lock") %>' />
                                </ItemTemplate>
                                <ItemStyle Width="5%" />
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn UniqueName="quantity" HeaderText="Qty" DataField="quantity"
                                AllowFiltering="false">
                                <ItemStyle Width="4%" HorizontalAlign="Right" />
                            </telerik:GridBoundColumn>
                            <%--    <telerik:GridBoundColumn UniqueName="act_name" HeaderText="Activity" DataField="act_name" 
                                FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="16%" />
                            </telerik:GridBoundColumn>--%>
                            <telerik:GridTemplateColumn HeaderText="Activity" ItemStyle-Width="16%" DataField="act_name"
                                UniqueName="act_name" FilterControlWidth="65px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemTemplate>

                                    <asp:HiddenField ID="HDDTM" runat="server" Value='<%#Eval("DTTM") %>' />
                                    <asp:HiddenField ID="HTNAentry" runat="server" Value='<%#Eval("TNA_ENTRY_DATE") %>' />

                                    <asp:Label ID="LblActivity" runat="server" Text='<%#Eval("act_name") %>' Font-Underline="true"></asp:Label>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn UniqueName="Color" HeaderText="Print/Color" DataField="Color"
                                FilterControlWidth="45px" AutoPostBackOnFilter="true" CurrentFilterFunction="Contains">
                                <ItemStyle Width="16%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn HeaderText="Target Closure Dt" SortExpression="TargetDate"
                                UniqueName="TargetDate" EditFormColumnIndex="1" AllowFiltering="false">
                                <ItemStyle Width="6%" />

                                <ItemTemplate>

                                    <telerik:RadDatePicker ID="DP_TargetDate" runat="server" Skin="Office2007" Width="70px"
                                        Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("TargetDate").ToString()) != System.DateTime.MinValue ? Eval("TargetDate") : System.DBNull.Value %>'>
                                        <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DI_TargetDt2"
                                            runat="server" DisplayDateFormat="dd-MM-yyyy" DbSelectedDate='<%# DateTime.Parse(Eval("TargetDate").ToString()) != System.DateTime.MinValue ? Eval("TargetDate") : System.DBNull.Value %>' />
                                    </telerik:RadDatePicker>
                                   
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Expected Closure Dt." ItemStyle-Width="6%"
                                AllowFiltering="false">
                                <ItemTemplate>
                                    <%--  <a href="ExpectedCloserDate.aspx?ID=<%# Eval("ID") %>" style="z-index: 9999; left: 0;"
                                        class="lightwindow" title="" caption="" params="lightwindow_width=370,lightwindow_height=200,lightwindow_type=external">
                                        <img src="../Purchase/images/Calendar_icon.gif" border="0" width="23" height="23" />
                                    </a>--%>
                                    <telerik:RadDatePicker ID="DP_ExpCloserDt" runat="server" Skin="Office2007" Width="70px"
                                        Height="13px" Font-Size="10px" DatePopupButton-Visible="false" DbSelectedDate='<%# DateTime.Parse(Eval("Ex_Closure_dt").ToString()) != System.DateTime.MinValue ? Eval("Ex_Closure_dt") : System.DBNull.Value %>'>
                                        <DateInput ReadOnly="true" ClientEvents-OnFocus="Popup" DateFormat="dd-MM-yyyy" ID="DI_TargetDt"
                                            runat="server" DisplayDateFormat="dd-MM-yyyy" 
                                            DbSelectedDate='<%# DateTime.Parse(Eval("Ex_Closure_dt").ToString()) != System.DateTime.MinValue ? Eval("Ex_Closure_dt") : System.DBNull.Value %>' />
                                    </telerik:RadDatePicker>
                                     <asp:HiddenField ID="HDDependAct" runat="server" Value='<%# Eval("DependAct").ToString() %>' />
                                </ItemTemplate>

                                <ItemStyle Width="6%"></ItemStyle>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Current Status" SortExpression="Status" UniqueName="Status"
                                AllowFiltering="false">
                                <ItemStyle Width="7%" />
                                <ItemTemplate>
                                    <asp:DropDownList ID="DDL_Status" runat="server" DataTextField="STATUS_NAME" DataValueField="SID"
                                        Width="79px" Height="18px" Font-Size="11px" AutoPostBack="false">
                                    </asp:DropDownList>

                                    <asp:Label ID="lbl_Status" runat="server" Text='<%# Eval("Status") %>' Visible="false"></asp:Label>
                                    <asp:HiddenField ID="HD_Status" runat="server" />

                                    <asp:ModalPopupExtender ID="modelPopup_StatusDate" runat="server" TargetControlID="ds"
                                        PopupControlID="CalDAte" CancelControlID="btnCancel" BackgroundCssClass="modalBackground">
                                    </asp:ModalPopupExtender>
                                    <asp:Button ID="ds" runat="server" CssClass="Display" />
                                    <telerik:RadCalendar ID="CalDAte" runat="server" CssClass="Display" DisplayDateFormat="dd-MM-yyyy" AutoPostBack="true" OnSelectionChanged="RadCalendar1_SelectionChanged" Font-Names="Arial, Verdana, Tahoma" ForeColor="Black" Style="border-color: #ececec" Skin="Office2007"></telerik:RadCalendar>

                                    <asp:Panel ID="Panel_StatusDate" runat="server" Width="307px" Height="150px" Style="display: none">
                                        <div class='content'>
                                            <table width="290px" border="1" style="border-style: double; border-color: #FFCC00;">

                                                <tr align="center" id="calendarContainerOverride">
                                                    <td style="float: left; padding: 70px; font-weight: bold; font-size: small; color: black;">Select Completion Date
                                                   <br />
                                                        <asp:TextBox ID="txtStatusDate1" runat="server" Width="150px"></asp:TextBox>
                                                        <asp:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtStatusDate1" Format="dd-MMM-yyyy"></asp:CalendarExtender>

                                                        <asp:Button ID="btnOK" runat="server" Text="Ok" OnClick="btnOK_Click" ValidationGroup="req" />
                                                        <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" /></td>
                                                </tr>

                                            </table>
                                        </div>

                                        <%-- <telerik:RadDatePicker ID="DP_StatusDate1" runat="server" Skin="Office2007" Width="70px"
                                            Height="13px" Font-Size="10px" AutoPostBack="true" DatePopupButton-Visible="false"
                                            DbSelectedDate='<%# DateTime.Parse(Eval("statusDateRevised").ToString()) != System.DateTime.MinValue ? Eval("statusDateRevised") : System.DBNull.Value %>'  >
                                            <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_TargetDt1"
                                                runat="server" DisplayDateFormat="dd-MM-yyyy" AutoPostBack="true" DbSelectedDate='<%# DateTime.Parse(Eval("statusDateRevised").ToString()) != System.DateTime.MinValue ? Eval("statusDateRevised") : System.DBNull.Value %>' />

                                        </telerik:RadDatePicker>--%>
                                    </asp:Panel>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Status Remarks" SortExpression="Remarks"
                                UniqueName="Remarks" AllowFiltering="false">
                                <ItemStyle Width="6%" />
                                <ItemTemplate>
                                    <telerik:RadTextBox ToolTip='<%# Eval("Remarks") %>' ID="tbRemarks" runat="server"
                                        Text='<%# Eval("Remarks") %>' Skin="Office2007" Width="75px" Height="13px" Font-Size="11px" OnTextChanged="tbRemarks_TextChanged">
                                    </telerik:RadTextBox>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Completion Date" SortExpression="statusDateRevised"
                                UniqueName="statusDateRevised" DataField="statusDateRevised" EditFormColumnIndex="1"
                                AllowFiltering="false">
                                <ItemStyle Width="6%" />
                                <ItemTemplate>
                                    <telerik:RadDatePicker ID="DP_StatusDate" runat="server" Skin="Office2007" Width="70px"
                                        Height="13px" Font-Size="10px" AutoPostBack="false" DatePopupButton-Visible="false" Calendar-RangeMaxDate='<%# DateTime.Now  %>'
                                        DbSelectedDate='<%# DateTime.Parse(Eval("statusDateRevised").ToString()) != System.DateTime.MinValue ? Eval("statusDateRevised") : System.DBNull.Value %>' OnSelectedDateChanged="DP_StatusDate_SelectedDateChanged">
                                        <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_TargetDt1"
                                            runat="server" DisplayDateFormat="dd-MM-yyyy" AutoPostBack="false" DbSelectedDate='<%# DateTime.Parse(Eval("statusDateRevised").ToString()) != System.DateTime.MinValue ? Eval("statusDateRevised") : System.DBNull.Value %>' />

                                    </telerik:RadDatePicker>
                                    <%-- <asp:Calendar ID="CalDAte" runat="server"   OnSelectionChanged="CalDAte_SelectionChanged" Visible="false" CssClass ="calPosition"></asp:Calendar>--%>
                                    <asp:HiddenField ID="HD_Expon" runat="server" Value='<%# Eval("statusDateRevised") %>' />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn UniqueName="PCDString" HeaderText="PCD" DataField="PCDString"
                                AllowFiltering="false">
                                <ItemStyle Width="6%" />
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn HeaderText="Days Delayed" ItemStyle-Width="6%" AllowFiltering="false">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hdnDayDelayed" Value='<%#Eval("DaysDelayedStr") %>' runat="server" />
                                    <asp:Label ID="lblTextDayDelay" runat="server"></asp:Label>
                                </ItemTemplate>

                                <ItemStyle Width="6%"></ItemStyle>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Closure Remark" SortExpression="ClosureRemark"
                                UniqueName="ClosureRemark" AllowFiltering="false">
                                <ItemStyle Width="6%" />
                                <ItemTemplate>
                                    <telerik:RadTextBox ID="tbClosureRemark" runat="server" Text='<%# Eval("ClosureRemark") %>'
                                        Skin="Office2007" Width="75px" Height="13px" Font-Size="11px">
                                    </telerik:RadTextBox>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <%-- <telerik:GridBoundColumn UniqueName="daysDelayed" SortExpression="daysDelayed" HeaderText="Days Delayed" DataField="DaysDelayedStr" 
       DataType="System.String"   AllowFiltering="false" > 
            <ItemStyle Width ="6%" ForeColor="Red" />
       </telerik:GridBoundColumn>--%>
                        </Columns>
                        <EditFormSettings>
                            <EditColumn UniqueName="EditCommandColumn1">
                            </EditColumn>
                        </EditFormSettings>
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False"></GroupingSettings>
                    <ClientSettings>
                        <Selecting AllowRowSelect="True" />
                    </ClientSettings>
                    <FilterMenu EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="300"></CollapseAnimation>
                    </FilterMenu>
                </telerik:RadGrid>
            </td>
        </tr>
        <tr>
            <td>
                <asp:CustomValidator runat="server" ID="custValid" ClientValidationFunction="CheckValidData"
                    ValidationGroup="ValidSave" Display="None"></asp:CustomValidator>
            </td>
        </tr>
    </table>
    <asp:HiddenField ID="hdnfilterType" runat="server" />

    <asp:HiddenField ID="hdnSampleWise" runat="server" />
    <telerik:RadDatePicker ID="DP_StatusDate" runat="server" Skin="Office2007" Width="70px"
        Height="13px" Font-Size="10px" AutoPostBack="true" DatePopupButton-Visible="false"
        DbSelectedDate='<%# DateTime.Parse(Eval("statusDateRevised").ToString()) != System.DateTime.MinValue ? Eval("statusDateRevised") : System.DBNull.Value %>' OnSelectedDateChanged="DP_StatusDate_SelectedDateChanged" Style="display: none">
        <DateInput ReadOnly="true" DateFormat="dd-MM-yyyy" ClientEvents-OnFocus="Popup" ID="DI_TargetDt1"
            runat="server" DisplayDateFormat="dd-MM-yyyy" AutoPostBack="true" DbSelectedDate='<%# DateTime.Parse(Eval("statusDateRevised").ToString()) != System.DateTime.MinValue ? Eval("statusDateRevised") : System.DBNull.Value %>' />

    </telerik:RadDatePicker>


</asp:Content>
