<%@ Control Language="C#" AutoEventWireup="True" Inherits="ShippedOrder_Report_POReport_TNA_FillterWebControl_UC" Codebehind="FillterWebControl.ascx.cs" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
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

    .OffBack {
        background: none #99defd;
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



    function onCheckBoxClick(chk, Val) {
        var combo;
        if (Val == 1) {
            var combo = $find("<%= RCB_Premisis.ClientID %>");
            var Header_cbxItem = document.getElementById('<%=(RCB_Premisis.Header.FindControl("Header_cbxItem") as CheckBox).ClientID %>');
        }
        else {
            var combo = $find("<%= RCB_Buyer.ClientID %>");
            var Header_cbxItem = document.getElementById('<%=(RCB_Buyer.Header.FindControl("Header_cbxItem") as CheckBox).ClientID %>');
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
            else {
                Header_cbxItem.checked = false;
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

    function HeaderUnchecked(chk_Header, Val) {
        var Header_cbxItem = document.getElementById('<%=(RCB_Buyer.Header.FindControl("Header_cbxItem") as CheckBox).ClientID %>');
        Header_cbxItem.checked = false;
    }

    function onItemclick(Selitem, Val) {


        if (Val == 1) {
            var combo = $find("<%= RCB_Premisis.ClientID %>");
        }
        else {
            var combo = $find("<%= RCB_Buyer.ClientID %>");
        }


        var items = combo.get_items();
        var text1 = "";
        var values = "";
        var chk1;
        var selComp;
        var selecteditemtext = combo.get_text();

        for (var i = 0; i < items.get_count() ; i++) {
            var item = items.getItem(i);
            if (item.get_text() == selecteditemtext) {
                var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                chk1.checked = true;


            }

        }




        if (IsPostBack) {
            var combo2 = $find("<%= RCB_Premisis.ClientID %>");
            var items2 = combo.get_items();

            for (var i = 0; i < items2.get_count() ; i++) {
                var item2 = items.getItem(i);
                var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                if (chk1.checked == true) {
                    text1 += item2.get_text() + ",";
                    values += item2.get_value() + ",";
                }
            }

            text1 = removeLastComma(text);
            values = removeLastComma(values);
            if (text1.length > 0) {
                //set the text of the combobox
                combo2.set_text(text);
            }


        }
    }


    function Reset() {

        var r = confirm("Are you sure ? Do you  want to Reset!");
        if (r == true) {


            var combo = $find("<%= RCB_Buyer.ClientID %>");
            var RCB_KeyNumber = $find("<%= RCB_KeyNumber.ClientID %>");
            var RCBVendor = $find("<%= RCBVendor.ClientID %>");
            var RCB_Style = $find("<%= RCB_Style.ClientID %>");
            var RCB_Brand = $find("<%= RCB_Brand.ClientID %>");

            var items = combo.get_items();
            var text1 = "";
            var values = "";
            var chk1;
            var selComp;
            var selecteditemtext = combo.get_text();

            for (var i = 0; i < items.get_count() ; i++) {
                var item = items.getItem(i);
                //if (item.get_text() == selecteditemtext) {
                var chk1 = $get(combo.get_id() + "_i" + i + "_cbxItem");
                chk1.checked = false;


                //}

            }
            combo.set_text("");
            RCB_KeyNumber.set_text("");
            RCBVendor.set_text("");
            RCB_Style.set_text("");
            RCB_Brand.set_text("");
        }

    }


</script>


<table style="width: 100%">
    <tr>
        <td style="text-align: left; font-family: Calibri">Premises</td>
        <td style="text-align: left; font-family: Calibri">Status</td>
        <td align="left" style="font-family: Calibri" id="td_RadioBTN_Date" runat="server">
            <asp:RadioButtonList ID="RadioBtn_Dates" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="RadioBtn_Dates_SelectedIndexChanged" AutoPostBack="true">
            </asp:RadioButtonList>
        </td>
        <td style="text-align: left; font-family: Calibri">
            <asp:RadioButtonList ID="RadioBtn_Buyer" runat="server" RepeatDirection="Horizontal" OnSelectedIndexChanged="RadioBtn_Buyer_SelectedIndexChanged" AutoPostBack="True" onclick="HeaderUnchecked(this,2)">
                <asp:ListItem Selected="True" Value="0" Text="Buyer"></asp:ListItem>
                <asp:ListItem Value="1" Text="Merchant"></asp:ListItem>
            </asp:RadioButtonList></td>
        <td style="text-align: left; font-family: Calibri">Brand</td>
        <td style="text-align: left; font-family: Calibri">Style 
        </td>
        <td style="text-align: left; font-family: Calibri">Key Number
        </td>
        <td style="text-align: left; font-family: Calibri">&nbsp;</td>
        <td style="text-align: left; font-family: Calibri">Vendor</td>
    </tr>
    <tr>
        <td style="text-align: left; font-family: Calibri; width: 12%;">

            <telerik:RadComboBox ID="RCB_Premisis" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
                AllowCustomText="true" Width="120px" SkinID="ChooseClientPart"
                Skin="Office2007" OnTextChanged="RCB_Premisis_TextChanged" onchange="onItemclick(this,1)">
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
            <telerik:RadComboBox ID="RCB_ShippedStatus" runat="server" Width="80px" Skin="Office2007"
                AutoPostBack="true" OnSelectedIndexChanged="RCB_ShippedStatus_SelectedIndexChanged">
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
        <td style="text-align: left">
            <table>
                <tr>
                    <span id="span_DateFrom" runat="server" visible="false" style="font-family: Calibri">
                        <td>From </td>
                        <td>
                            <asp:TextBox ID="txt_DateFrom" runat="server" Width="80px" SkinID="Office2007" BorderColor="#99CCFF" Font-Names="Calibri" Font-Size="Small" AutoPostBack="True" OnTextChanged="txt_DateFrom_TextChanged" BorderStyle="Ridge"></asp:TextBox>

                            <asp:CalendarExtender ID="Cal_DateForm" runat="server" TargetControlID="txt_DateFrom" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                        </td>
                        <td>To  </td>
                    </span>
                    <td>
                        <asp:TextBox ID="txt_DateTo" runat="server" Width="80px" SkinID="Office2007" BorderColor="#99CCFF" Font-Names="Calibri" Font-Size="Small" AutoPostBack="True" OnTextChanged="txt_DateTo_TextChanged" BorderStyle="Ridge"></asp:TextBox>
                        <asp:CalendarExtender ID="Cal_DateTo" runat="server" TargetControlID="txt_DateTo" Format="dd-MMM-yyyy"></asp:CalendarExtender>
                    </td>
                </tr>
            </table>
        </td>
        <td style="text-align: left; width: 15%">

            <telerik:RadComboBox ID="RCB_Buyer" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true" AllowCustomText="true"
                Width="120px" MaxHeight="500px" SkinID="ChooseClientPart" Skin="Office2007" OnSelectedIndexChanged="RCB_Buyer_SelectedIndexChanged" ZIndex="8000" onchange="onItemclick(this,2)">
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
        <td style="text-align: left; width: 12%">

            <telerik:RadComboBox ID="RCB_Brand" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true" MaxHeight="500px"
                OnSelectedIndexChanged="RCB_Brand_SelectedIndexChanged"
                AutoPostBack="true" Filter="StartsWith" ZIndex="8000">
                <Items>
                    <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                </Items>
            </telerik:RadComboBox>
        </td>
        <td style="text-align: left; width: 12%">


            <telerik:RadComboBox ID="RCB_Style" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true"
                AutoPostBack="true" Filter="StartsWith" OnTextChanged="RCB_Style_TextChanged" ZIndex="8000" MaxHeight="500px">
                <Items>
                    <telerik:RadComboBoxItem Text="- Select -" Value="0" Selected="true" />
                </Items>
            </telerik:RadComboBox>

        </td>
        <td style="text-align: left; width: 12%">

            <telerik:RadComboBox ID="RCB_KeyNumber" runat="server" Width="120px" AutoPostBack="true" Skin="Office2007" Filter="StartsWith"
                AppendDataBoundItems="true" AllowCustomText="true" DropDownWidth="150px" OnTextChanged="RCB_KeyNumber_TextChanged" ZIndex="8000">
                <Items>
                    <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                </Items>
            </telerik:RadComboBox>

        </td>
        <td style="text-align: left; width: 12%">

            <telerik:RadComboBox ID="RCBVendor" runat="server" Width="120px" Skin="Office2007" Filter="StartsWith"
                AppendDataBoundItems="true" AllowCustomText="true" DropDownWidth="150px" ZIndex="8000">
                <Items>
                    <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                </Items>
            </telerik:RadComboBox>

        </td>
        <td style="text-align: left; width: 2%">
            <asp:Button ID="btn_Execute" runat="server" Text="Execute" OnClick="btn_Execute_Click1" BorderStyle="Ridge" />

        </td>
        <td>
            <input type="button" value="Reset" onclick="Reset();" />
            <%--    <asp:Button ID="BtnReset" runat="server" Text="Reset" OnClientClick="Reset();" BorderStyle="Ridge" />--%>
        </td>


    </tr>


</table>

