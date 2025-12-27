<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" MaintainScrollPositionOnPostback="true" Inherits="TandAapproval_DefaultTNA" Codebehind="DefaultTNA.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/TandAapproval/BudgetingSummary.ascx" TagPrefix="uc1" TagName="BudgetingSummary" %>

<%@ Register src="TNAGraph.ascx" tagname="TNAGraph" tagprefix="uc2" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style type="text/css">
        .select {
            padding: 1px;
            margin: 0;
            background: #f8f8f8;
            color: #888;
            border-style: ridge;
            outline: none;
            display: inline-block;
            background-image: url("Images/downarrow.png");
            appearance: none;
            cursor: pointer;
            width: 100px;
            height: 22px;
        }

        .Text {
            padding: 1px;
            margin: 0;
            background: #f8f8f8;
            color: #888;
            border-style: ridge;
            outline: none;
            display: inline-block;
            background-image: url("Images/downarrow.png");
            appearance: none;
            cursor: pointer;
            width: 80px;
            height: 15px;
        }

        .text_box-small {
            width: 130px;
            height: 22px;
            border: 1px solid #5a5a5a;
            font-family: Arial, Helvetica, sans-serif;
            color: #000000;
            font-size: 12px;
        }

        .dropdown {
            width: 268px;
            height: 25px;
            vertical-align: middle;
            padding: 2px 0 0 0;
            border: 1px solid #5a5a5a;
            font-family: Arial, Helvetica, sans-serif;
            color: #000000;
            font-size: 12px;
        }


        .BorderStyle {
            background-color: #FFFFFF;
            width: 750px;
            height: 400px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .BorderStyle2 {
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
            opacity: 0.7;
        }

        .None {
            display: none;
        }
    </style>
    <script language="javascript" type="text/javascript">
        function WaterMark(txtName, event) {
            var defaultText = "Enter Username Here";
            // Condition to check textbox length and event type
            if (txtName.value.length == 0 & event.type == "blur") {
                //if condition true then setting text color and default text in textbox
                txtName.style.color = "Gray";
                txtName.value = defaultText;
            }
            // Condition to check textbox value and event type
            if (txtName.value == defaultText & event.type == "focus") {
                txtName.style.color = "black";
                txtName.value = "";
            }
        }

        function SelectheaderCheckboxes(headerchk, Val) {
            var masterTable;
            if (Val == 1) {
                masterTable = $find("<%= RadGrid_Settings.ClientID %>").get_masterTableView();
            }
            else {
                masterTable = $find("<%= RadGrid_GraphSetting.ClientID %>").get_masterTableView();
            }




            var row = masterTable.get_dataItems();
            if (headerchk.checked == true) {
                for (var i = 0; i < row.length; i++) {
                    var chk = masterTable.get_dataItems()[i].findElement("chk_Row");
                    chk.checked = true;
                }
            }
            else {
                for (var i = 0; i < row.length; i++) {
                    var chk = masterTable.get_dataItems()[i].findElement("chk_Row");
                    chk.checked = false;
                }
            }
        }

        function AlertOnSaveButton(sender, args) {
            var masterTable = $find("<%= RadGrid_Settings.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            for (var i = 0; i < row.length; i++) {
                var chk = masterTable.get_dataItems()[i].findElement("chk_Row");
                if (chk.checked == true) {
                    args.isValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }


        /* <![CDATA[ */
        var cancelDropDownClosing = false;
        function StopPropagation(e) {
            //cancel bubbling
            e.cancelBubble = true;
            if (e.stopPropagation) {
                e.stopPropagation();
            }
        }
       <%-- function onDropDownClosing() {
            //alert("PostBack");
            cancelDropDownClosing = false;
            window["<%= RCB_Premisis.ClientID %>"].AjaxRequest("<%= this.UniqueID %>", "");
        }--%>
        function onCheckBoxClick(chk, Val) {
            var combo;
            if (Val == 1) {
                var combo = $find("<%= RCB_Premisis.ClientID %>");
            }
            else {
                var combo = $find("<%= RCB_Buyer.ClientID %>");
            }
            //prevent second combo from closing
            cancelDropDownClosing = true;
            //holds the text of all checked items
            var text = "";
            //holds the values of all checked items
            var values = "";
            //get the collection of all items
            var items = combo.get_items();
            //enumerate all items
            for (var i = 0; i < items.get_count() ; i++) {
                var item = items.getItem(i);
                //get the checkbox element of the current item
                var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                if (chk1.checked) {
                    text += item.get_text() + ",";
                    values += item.get_value() + ",";
                }
            }
            //remove the last comma from the string
            text = removeLastComma(text);
            values = removeLastComma(values);
            if (text.length > 0) {
                //set the text of the combobox
                combo.set_text(text);
            }
            else {
                //all checkboxes are unchecked
                //so reset the controls
                combo.set_text("");
            }

            //var RCB_Buyer = document.getElementById("<%= RCB_Buyer %>");
            //RCB_Buyer.focus();

        }
        //this method removes the ending comma from a string
        function removeLastComma(str) {
            return str.replace(/,$/, "");
        }
        function OnClientDropDownClosingHandler(sender, e) {
            //do not close the second combo if
            //a checkbox from the first is clicked
            e.set_cancel(cancelDropDownClosing);
        }

        function onHeaderCheckBoxClick(chk_Header, Val) {
            var combo;
            if (Val == 1) {
                var combo = $find("<%= RCB_Premisis.ClientID %>");
            }
            else {
                var combo = $find("<%= RCB_Buyer.ClientID %>");
            }
            //prevent second combo from closing
            cancelDropDownClosing = true;
            //holds the text of all checked items
            var text = "";
            //holds the values of all checked items
            var values = "";
            //get the collection of all items
            var items = combo.get_items();
            //enumerate all items
            if (chk_Header.checked) {
                for (var i = 0; i < items.get_count() ; i++) {
                    var item = items.getItem(i);
                    //get the checkbox element of the current item
                    var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                    chk1.checked = true;
                    text += item.get_text() + ",";
                    values += item.get_value() + ",";

                }
            }
            else {
                for (var i = 0; i < items.get_count() ; i++) {
                    var item = items.getItem(i);
                    //get the checkbox element of the current item
                    var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                    chk1.checked = false;
                    text = "";
                    values = "";

                }
            }
            //remove the last comma from the string
            text = removeLastComma(text);
            values = removeLastComma(values);
            if (text.length > 0) {
                //set the text of the combobox
                combo.set_text(text);
            }
            else {
                //all checkboxes are unchecked
                //so reset the controls
                combo.set_text("");
            }
        }
        /* ]]> */


        function AlertOnShowButton(sender, args) {
            var masterTable = $find("<%= RadGrid_Popup.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            for (var i = 0; i < row.length; i++) {
                var chk = masterTable.get_dataItems()[i].findElement("cb_Row");
                if (chk.checked == true) {
                    args.isValid = true;
                    return;
                }
            }
            args.IsValid = false;
        }
    </script>

</asp:Content>
<asp:Content ID="Content4" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%# Eval("PREMISES") %>

    <asp:Panel ID="Panel" runat="server" BorderWidth="1" BorderColor="#00CCFF">
        <table width="100%">
            <tr>
                <td colspan="9" align="left">
                    &nbsp;</td>
            </tr>

            <tr>
                <td align="left" style="width: 15%"></td>

                <td align="left" style="font-family: Calibri">Premises</td>
                <%-- <td align="left" style="font-family: Calibri">Activity</td>--%>
                <td align="left" style="font-family: Calibri">Status</td>
                <td align="left" style="font-family: Calibri" id="td_RadioBTN_Date" runat="server">

                    <asp:RadioButtonList ID="RadioBtn_Dates" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="RadioBtn_Dates_SelectedIndexChanged" AutoPostBack="true">
                    </asp:RadioButtonList></td>

                <td align="left" style="font-family: Calibri">
                    <asp:RadioButtonList ID="RadioBtn_Buyer" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="RadioBtn_Buyer_SelectedIndexChanged" AutoPostBack="True">
                        <asp:ListItem Selected="True" Value="0" Text="Buyer"></asp:ListItem>
                        <asp:ListItem Value="1" Text="Merchant"></asp:ListItem>
                    </asp:RadioButtonList></td>
                <td align="left" style="font-family: Calibri">Brand</td>
                <td align="left" style="font-family: Calibri">Style 
                </td>
                <td align="left" style="font-family: Calibri">Key Number
                </td>
                <td align="left" style="width: 10%"></td>
            </tr>
            <tr>
                <td align="left" style="width: 15%"></td>
                <td align="left" style="width: 12%; font-family: Calibri">

                    <telerik:RadComboBox ID="RCB_Premisis" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
                        AllowCustomText="true" Width="120px" SkinID="ChooseClientPart"
                        Skin="Office2007" OnTextChanged="RCB_Premisis_TextChanged">
                        <HeaderTemplate>
                            <div onclick="StopPropagation(event)" class="combo-item-template">
                                <asp:CheckBox runat="server" ID="Header_cbxItem" Checked="false" onclick="onHeaderCheckBoxClick(this,1)" />
                                <asp:Label runat="server" ID="lbl" AssociatedControlID="Header_cbxItem"> 
          Select All
                                </asp:Label>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div onclick="StopPropagation(event)" class="combo-item-template">
                                <asp:CheckBox runat="server" ID="cbxItem" Checked="false" onclick="onCheckBoxClick(this,1)" />
                                <asp:Label runat="server" ID="lblItem" AssociatedControlID="cbxItem"> 
             <%# Eval("PREMISES") %> 
                                </asp:Label>
                            </div>
                        </ItemTemplate>
                        <CollapseAnimation Duration="200" Type="OutQuint" />
                    </telerik:RadComboBox>

                </td>
                <td align="left" style="width: 12%">
                    <telerik:RadComboBox ID="RCB_ShippedStatus" runat="server" Width="80px" Skin="Office2007" AllowCustomText="false"
                        AutoPostBack="true" AppendDataBoundItems="True" Filter="StartsWith" OnSelectedIndexChanged="RCB_ShippedStatus_SelectedIndexChanged">
                        <Items>
                            <telerik:RadComboBoxItem Text="UnShipped" Value="0" runat="server" />
                            <telerik:RadComboBoxItem Text="Shipped" Value="1" runat="server" />
                        </Items>
                    </telerik:RadComboBox>

                </td>

                <td align="left" style="width: 12%" id="TDRCBTNASTATUS" runat="server" visible="false">
                    <telerik:RadComboBox ID="RCBTNAStatus" runat="server" Width="80px" Skin="Office2007" AllowCustomText="false" AutoPostBack="true" AppendDataBoundItems="True" Filter="StartsWith" OnSelectedIndexChanged="RCB_ShippedStatus_SelectedIndexChanged">
                        <Items>
                            <telerik:RadComboBoxItem Text="Complete" Value="0" runat="server" Selected="true" />
                            <telerik:RadComboBoxItem Text="Critical" Value="1" runat="server" />
                            <telerik:RadComboBoxItem Text="Due" Value="2" runat="server" />
                        </Items>
                    </telerik:RadComboBox>

                </td>

                <%-- <td align="left" style="width: 9%">
                    <telerik:RadComboBox ID="RCB_Status" runat="server" Width="80px" Skin="Office2007" AllowCustomText="true" AppendDataBoundItems="True" Filter="StartsWith">
                        <Items>
                            <telerik:RadComboBoxItem Text="All" Value="0" runat="server" />

                            <telerik:RadComboBoxItem Text="Completed" Value="1" runat="server" Selected="true" />

                            <telerik:RadComboBoxItem Text="Delayed" Value="2" runat="server" />

                            <telerik:RadComboBoxItem Text="Due" Value="3" runat="server" />
                        </Items>
                    </telerik:RadComboBox>


                </td>--%>
                <td align="left" style="">
                    <table>
                        <tr>
                            <span id="span_DateFrom" runat="server" visible="false" style="font-family: Calibri">
                                <td>From </td>
                                <td>
                                    <asp:TextBox ID="txt_DateFrom" runat="server" Width="80px" SkinID="Office2007" BorderColor="#99CCFF" Font-Names="Calibri" Font-Size="Small" AutoPostBack="True" OnTextChanged="txt_DateFrom_TextChanged"></asp:TextBox>

                                    <asp:CalendarExtender ID="Cal_DateForm" runat="server" TargetControlID="txt_DateFrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                                </td>
                                <td>To  </td>
                            </span>
                            <td>
                                <asp:TextBox ID="txt_DateTo" runat="server" Width="80px" SkinID="Office2007" BorderColor="#99CCFF" Font-Names="Calibri" Font-Size="Small" AutoPostBack="True" OnTextChanged="txt_DateTo_TextChanged"></asp:TextBox>
                                <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txt_DateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                            </td>
                        </tr>
                    </table>
                </td>
                <td align="left" style="width: 15%">

                    <telerik:RadComboBox ID="RCB_Buyer" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true" AllowCustomText="true"
                        Width="120px" SkinID="ChooseClientPart" Skin="Office2007" OnSelectedIndexChanged="RCB_Buyer_SelectedIndexChanged" ZIndex="8000">
                        <HeaderTemplate>
                            <div onclick="StopPropagation(event)" class="combo-item-template">
                                <asp:CheckBox runat="server" ID="Header_cbxItem" Checked="false" onclick="onHeaderCheckBoxClick(this,2)" />
                                <asp:Label runat="server" ID="lbl" AssociatedControlID="Header_cbxItem"> 
          Select All
                                </asp:Label>
                            </div>
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div onclick="StopPropagation(event)" class="combo-item-template">
                                <asp:CheckBox runat="server" ID="cbxItem" Checked="false" onclick="onCheckBoxClick(this,2)" />
                                <asp:Label runat="server" ID="lblItem" AssociatedControlID="cbxItem"> 
             <%# Eval("Buyer") %> 
                                </asp:Label>
                            </div>
                        </ItemTemplate>
                    </telerik:RadComboBox>

                </td>
                <td align="left" style="width: 12%">

                    <telerik:RadComboBox ID="RCB_Brand" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true"
                        OnSelectedIndexChanged="RCB_Brand_SelectedIndexChanged"
                        AutoPostBack="true" Filter="StartsWith" ZIndex="8000">
                        <Items>
                            <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                        </Items>
                    </telerik:RadComboBox>
                </td>
                <td align="left" style="width: 12%">
                    <%-- <asp:Panel ID="Panal_Style" runat="server" DefaultButton="imgbtn_Style">

                        <table>
                            <tr>
                                <td>--%>

                    <telerik:RadComboBox ID="RCB_Style" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true"
                        AutoPostBack="true" Filter="StartsWith" OnTextChanged="RCB_Style_TextChanged" ZIndex="8000">
                        <Items>
                            <telerik:RadComboBoxItem Text="- Select -" Value="0" Selected="true" />
                        </Items>
                    </telerik:RadComboBox>
                    <%--        </td>
                                <td>

                                    <asp:ImageButton ID="imgbtn_Style" runat="server" OnClick="btn_Style_Click" Visible="false" ImageUrl="~/TandAapproval/images/GO_ICON.jpg" Width="15px" Height="20px" />
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>--%>
                </td>
                <td align="left" style="width: 12%">
                    <%-- <asp:Panel ID="Panel1" runat="server" DefaultButton="imgbtn_Key">
                        <table>
                            <tr>
                                <td>--%>
                    <telerik:RadComboBox ID="RCB_KeyNumber" runat="server" Width="120px" AutoPostBack="true" Skin="Office2007" Filter="StartsWith"
                        AppendDataBoundItems="true" AllowCustomText="true" DropDownWidth="150px" OnTextChanged="RCB_KeyNumber_TextChanged" ZIndex="8000">
                        <Items>
                            <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                        </Items>
                    </telerik:RadComboBox>
                    <%-- </td>
                                <td>
                                    <asp:ImageButton ID="imgbtn_Key" runat="server" OnClick="btn_Key_Click" Visible="false" ImageUrl="~/TandAapproval/images/GO_ICON.jpg" Width="15px" Height="20px" />
                                </td>

                            </tr>
                        </table>
                    </asp:Panel>--%>
                </td>
                <td align="left" style="width: 10%"></td>

            </tr>
            <tr id="tr_LinkButtons" runat="server" visible="false">
                <td align="left" style="width: 15%"></td>
                <td align="left" style=""></td>
                <td align="left" style="font-family: Calibri"></td>
                <td align="right" style="font-family: Calibri">
                    <asp:Button ID="btn_Execute" runat="server" Text="Execute" OnClick="btn_Execute_Click1" /></td>
                <td align="left" style="font-family: Calibri">
                    <asp:Button ID="btn_Execute0" runat="server" OnClick="btn_Execute_Click1" Text="Execute" CssClass="None" />
                </td>
                <td colspan="4" align="left" style="font-family: Calibri; color: #0099CC; font-size: 14px;">
                    <table>
                        <tr id="BID" runat="server">
                            <td style="padding-left: 5px; visibility: hidden">
                                <asp:LinkButton ID="lbl_ViewCosting" runat="server" Text="Costing Summary" ForeColor="#0099CC" Font-Underline="True" OnClick="lbl_ViewCosting_Click"></asp:LinkButton>
                            </td>
                            <td style="padding-left: 5px; visibility: hidden">
                                <asp:LinkButton ID="lbl_ViewSketch" runat="server" Text="View Sketch" ForeColor="#0099CC" Font-Underline="True" OnClick="lbl_ViewSketch_Click"></asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="LnkPrintOCR" runat="server" Text="View OCR" ForeColor="#0099CC" Font-Underline="True" OnClick="LnkPrintOCR_Click"></asp:LinkButton>
                            </td>
                            <td style="padding-left: 5px">
                                <asp:LinkButton ID="lbl_AllActivity" runat="server" Text="TNA Activities" ForeColor="#0099CC" Font-Underline="True" OnClick="lbl_AllActivity_Click"></asp:LinkButton>
                            </td>
                            <%-- <td style="padding-left: 10px">
                                <asp:LinkButton ID="lbl_ViewCostingGraph" runat="server" Text="View Costing Graph" ForeColor="#0099CC" Font-Underline="True" OnClick="lbl_ViewCostingGraph_Click"></asp:LinkButton>
                            </td>--%>

                            <td style="padding-left: 5px">
                                <asp:LinkButton ID="lbl_ViewCostingSummary" runat="server" Text="Order Summary" ForeColor="#0099CC" Font-Underline="True" OnClick="lbl_ViewCostingSummary_Click"></asp:LinkButton>
                            </td>

                            <%-- <td style="padding-left: 5px">
                                <asp:LinkButton ID="lbl_StyleDetail" runat="server" Font-Underline="True" ForeColor="#0099CC" OnClick="lbl_StyleDetail_Click" Text="Style Detail"></asp:LinkButton>
                            </td>--%>
                        </tr>
                    </table>
                </td>

            </tr>
            <tr>
                <td align="left" style="width: 10%"></td>
                <td align="left" style=""></td>
                <td align="left" style="font-family: Calibri"></td>
                <td align="left" style="font-family: Calibri"></td>
                <td align="left" style="font-family: Calibri"></td>
                <td align="left" style="font-family: Calibri; color: #0099CC;"></td>
                <td align="left" style="font-family: Calibri; color: #0099CC;"></td>

                <td align="left" style="font-family: Calibri; color: #0099CC;"></td>
                <td align="left" style="font-family: Calibri; color: #0099CC;"></td>

            </tr>
        </table>
    </asp:Panel>

    <%--    </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="RCB_ShippedStatus" />
            <asp:PostBackTrigger ControlID="RadioBtn_Buyer" />
            <asp:PostBackTrigger ControlID="RCB_Buyer" />
            <asp:PostBackTrigger ControlID="RCB_Brand" />
            <asp:PostBackTrigger ControlID="RCB_Style" />
            <asp:PostBackTrigger ControlID="RadioBtn_Dates" />
            <asp:PostBackTrigger ControlID="ChkPremises" />
            <asp:PostBackTrigger ControlID="lbl_AllActivity" />
            <asp:PostBackTrigger ControlID="lbl_ViewCostingGraph" />
            <asp:PostBackTrigger ControlID="lbl_ViewCosting" />
            <asp:PostBackTrigger ControlID="lbl_ViewSketch" />
            <asp:PostBackTrigger ControlID="lbl_ViewCostingSummary" />
            <asp:PostBackTrigger ControlID="RCB_KeyNumber" />
            <asp:PostBackTrigger ControlID="imgbtn_Key" />
            <asp:PostBackTrigger ControlID="imgbtn_Style" />
            <asp:PostBackTrigger ControlID="txt_DateTo" />
            <asp:PostBackTrigger ControlID="txt_DateFrom" />
            <asp:PostBackTrigger ControlID="RCB_Premisis" />
        </Triggers>
    </asp:UpdatePanel>--%>
    <br />
    <uc2:TNAGraph ID="TNAGraph1" runat="server" />
    <asp:HiddenField ID="hd_KeyNumbers" runat="server" />
    <asp:Panel ID="Panel_PlaceHolder" runat="server" Width="100%">
        <center>
            <asp:PlaceHolder ID="PlaceHolder_UC" runat="server"></asp:PlaceHolder>
        </center>
    </asp:Panel>
    <asp:Button ID="Button1" runat="server" Text="Ok" Style="display: none;" />
    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackground"
        PopupControlID="PanelPopup" TargetControlID="Button1">
    </asp:ModalPopupExtender>

    <asp:Panel ID="PanelPopup" runat="server" CssClass="BorderStyle" Style="display: none;">

        <span style="padding-right: 15px; float: right">
            <asp:ImageButton ID="imgbtn_ClosePopup" runat="server" Width="15px" Height="20px" ImageUrl="~/TandAapproval/images/ClosebuttonImage.jpg" OnClick="image_CloseSettings_Click" /></span>
        <br />
        <%-- <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>--%>
        <table>
            <tr>
                <td style="float: left">
                    <asp:Panel ID="defultButton" runat="server" DefaultButton="btn_Search">
                        <span style="font-size: small; font-family: Calibri">Style No.  : </span>
                        <asp:TextBox ID="txt_Style" runat="server"></asp:TextBox>

                        <asp:Button ID="btn_Search" runat="server" Text="Search" CssClass="button" OnClick="btn_Search_Click" OnClientClick="return validate()" />

                        <script>
                            function validate() {


                                if (document.getElementById("<%=txt_Style.ClientID%>").value.trim() == "") {
                                    alert("Please Enter Style Number.");
                                    document.getElementById("<%=txt_Style.ClientID%>").focus();
                                    return false;
                                }
                            }
                        </script>


                    </asp:Panel>
                </td>
                <td style="float: right">
                    <asp:Button ID="btn_Show" runat="server" Text="Show" CssClass="button" OnClick="btn_Show_Click" />
                    <asp:CustomValidator ID="CustomValidator2" runat="server" ErrorMessage="Please select Either Shipped or Unshipped Data." ValidationGroup="ValidSave2" Text="*"
                        ClientValidationFunction="AlertOnShowButton" ForeColor="Red"></asp:CustomValidator>
                    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowMessageBox="true" ValidationGroup="ValidSave2" ShowSummary="false" />

                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <asp:Panel ID="Panel2" runat="server" ScrollBars="Auto" Height="340px" Width="712px">
                        <telerik:RadGrid ID="RadGrid_Popup" runat="server" Skin="Office2007" Width="725px" AutoGenerateColumns="false" OnSelectedIndexChanged="RadGrid_Popup_SelectedIndexChanged" OnItemDataBound="RadGrid_Popup_ItemDataBound">
                            <MasterTableView>
                                <Columns>
                                    <telerik:GridTemplateColumn>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="cb_Row" runat="server" />
                                            <asp:Label ID="lbl_is_Checked" runat="server" Text='<%#Eval("is_Checked") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="Premises" DataField="Premises"></telerik:GridBoundColumn>
                                    <telerik:GridTemplateColumn HeaderText="Key Number">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_KEyNumber" runat="server" Text='<%#Eval("Key_NUmber") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderText="Style" DataField="StyleNO"></telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="BUYER/Marchent" DataField="BuyerName"></telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Brand" DataField="BrandName"></telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Order Date" DataField="ORDER_DATE"></telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Order Qty" DataField="OrderQty"></telerik:GridBoundColumn>
                                    <telerik:GridBoundColumn HeaderText="Shipped Qty" DataField="ShippedQty"></telerik:GridBoundColumn>
                                    <%--<telerik:GridBoundColumn HeaderText="Shipped Status" DataField="ShippedStatus"></telerik:GridBoundColumn>--%>
                                    <telerik:GridTemplateColumn HeaderText="Shipped Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_ShippedStaus" runat="server" Text='<%#Eval("ShippedStatus") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>

                            </MasterTableView>
                            <ClientSettings EnablePostBackOnRowClick="true">
                                <Selecting AllowRowSelect="true" />
                            </ClientSettings>
                        </telerik:RadGrid>
                    </asp:Panel>
                </td>
            </tr>
        </table>
        <%-- </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="RadGrid_Popup" />
            </Triggers>
        </asp:UpdatePanel>--%>
    </asp:Panel>
    <br />
    <br />

    <asp:Panel ID="Panel_Settings" runat="server" CssClass="BorderStyle2" ScrollBars="Auto" Height="600px" Style="display: none;">
        <%--Style="display: none;"--%>
        <span style="padding-right: 15px; float: right">
            <asp:ImageButton ID="image_CloseSettings" runat="server" Width="15px" Height="20px" ImageUrl="~/TandAapproval/images/ClosebuttonImage.jpg" /></span>
        <br />
        <asp:UpdatePanel ID="UpdatePanel12" runat="server">
            <ContentTemplate>
                <table width="97%">
                    <tr>
                        <td style="font-family: Calibri; background-color: #888; color: #FFFFFF; border: 1px; padding-left: 3px">Status Settings</td>
                    </tr>
                    <tr>
                        <td></td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri">Shipped Days :&nbsp; 
                            <asp:TextBox ID="txt_ShippedDays" runat="server" MaxLength="3" Width="50px" CssClass="Text"></asp:TextBox>
                            &nbsp;&nbsp; Unshipped Days :&nbsp;&nbsp; 
                            <asp:DropDownList ID="dd_Unshipped" runat="server" Width="50px" CssClass="select">
                                <asp:ListItem Text="+" Value="1" Selected="True"></asp:ListItem>
                                <asp:ListItem Text="-" Value="0"></asp:ListItem>
                            </asp:DropDownList>

                            &nbsp;

                            <asp:TextBox ID="txt_UnshippedDays" runat="server" MaxLength="3" Width="50px" CssClass="Text"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>.</td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; background-color: #888; color: #FFFFFF; border: 1px; padding-left: 3px; border-width: thin">Buyer Settings</td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="Panel1" runat="server" ScrollBars="Auto" Height="185px">
                                <telerik:RadGrid ID="RadGrid_Settings" runat="server" Skin="Office2007" Width="700px" AutoGenerateColumns="false">
                                    <MasterTableView CommandItemDisplay="None">

                                        <RowIndicatorColumn>
                                            <HeaderStyle Width="20px" />
                                        </RowIndicatorColumn>
                                        <ExpandCollapseColumn>
                                            <HeaderStyle Width="20px" />
                                        </ExpandCollapseColumn>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Header">
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chk_Header" runat="server" onclick="SelectheaderCheckboxes(this,1);"></asp:CheckBox>Select All
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_Row" runat="server" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="Buyer">
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl_Header" runat="server" Text="Buyer"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("id") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lbl_BuyerMarchant" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Selecting AllowRowSelect="true" />
                                    </ClientSettings>
                                    <FilterMenu EnableTheming="True" Skin="Office2007">
                                        <CollapseAnimation Duration="200" Type="OutQuint" />
                                    </FilterMenu>
                                    <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                                        <CollapseAnimation Duration="200" Type="OutQuint" />
                                    </HeaderContextMenu>
                                </telerik:RadGrid>
                            </asp:Panel>
                        </td>
                    </tr>
                    <tr>
                        <td>.</td>
                    </tr>
                    <tr>
                        <td style="font-family: Calibri; background-color: #888; color: #FFFFFF; border: 1px; padding-left: 3px; border-width: thin">Graph Buyer Settings 
                           <span style="float: right">
                               <asp:DropDownList ID="ddl_PermisesForGraph" runat="server" Visible="false" OnSelectedIndexChanged="ddl_PermisesForGraph_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList></span>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Panel ID="Pnl_GraphSetting" runat="server" ScrollBars="Auto" Height="185px">
                                <telerik:RadGrid ID="RadGrid_GraphSetting" runat="server" Skin="Office2007" Width="700px" AutoGenerateColumns="false">
                                    <MasterTableView CommandItemDisplay="None">

                                        <RowIndicatorColumn>
                                            <HeaderStyle Width="20px" />
                                        </RowIndicatorColumn>
                                        <ExpandCollapseColumn>
                                            <HeaderStyle Width="20px" />
                                        </ExpandCollapseColumn>
                                        <Columns>
                                            <telerik:GridTemplateColumn UniqueName="Header">
                                                <HeaderTemplate>
                                                    <asp:CheckBox ID="chk_Header" runat="server" onclick="SelectheaderCheckboxes(this,2);"></asp:CheckBox>Select All
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:CheckBox ID="chk_Row" runat="server" />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="Buyer">
                                                <HeaderTemplate>
                                                    <asp:Label ID="lbl_Header" runat="server" Text="Buyer"></asp:Label>
                                                </HeaderTemplate>
                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_ID" runat="server" Text='<%#Eval("id") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lbl_BuyerMarchant" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
                                        <Selecting AllowRowSelect="true" />
                                    </ClientSettings>
                                    <FilterMenu EnableTheming="True" Skin="Office2007">
                                        <CollapseAnimation Duration="200" Type="OutQuint" />
                                    </FilterMenu>
                                    <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                                        <CollapseAnimation Duration="200" Type="OutQuint" />
                                    </HeaderContextMenu>
                                </telerik:RadGrid>
                            </asp:Panel>
                        </td>
                    </tr>
                </table>
                <span style="float: right; padding-right: 10px">
                    <br />
                    <asp:Button ID="btnSavet_DefaultBuyer" runat="server" Text="Save" OnClick="btnSavet_DefaultBuyer_Click" ValidationGroup="ValidSave" CssClass="button" />
                    <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Please select at least one record." ValidationGroup="ValidSave" Text="*"
                        ClientValidationFunction="AlertOnSaveButton" ForeColor="Red"></asp:CustomValidator>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ValidationGroup="ValidSave" ShowSummary="false" />
                </span>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="RadGrid_Popup" />
            </Triggers>
        </asp:UpdatePanel>
        <br />
        <br />




    </asp:Panel>
</asp:Content>




