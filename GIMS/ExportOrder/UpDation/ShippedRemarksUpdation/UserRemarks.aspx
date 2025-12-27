<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="ExportOrder_Updation_ShippedReportUpdation_UserRemark" Codebehind="UserRemarks.aspx.cs" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">


    <link href="../Entry/Approval/Approval.css" rel="stylesheet" />
    <style type="text/css">
        .textBox {
            font-family: Calibri;
            font-size: 11px;
            resize: none;
            height: 30px;
            width: 80px;
            text-transform: uppercase;
        }

        .DropDown {
            font-family: Calibri;
            font-size: 11px;
            resize: none;
            height: 25px;
            width: 80px;
        }


        .btn {
            font-family: Arial;
            font-weight: bold;
            color: #FFFFFF;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }

        .btnExecute {
            font-family: Arial;
            font-weight: bold;
            font-size: 12px;
            color: #ff0000;
            text-align: center;
            width: 120px;
            height: 30px;
            cursor: pointer;
            background: url(../../../images/btn1.png) 0px 0px no-repeat;
        }

        .BtnTab {
            /*border-radius: 10px 10px 10px 10px;*/
            /*-moz-border-radius: 23px 19px 18px 18px;
            -webkit-border-radius: 23px 19px 18px 18px;*/
            border: 1px solid #800000;
            height: 25px;
            width: 80px;
            font-family: Arial;
            font-weight: bold;
            font-size: 12px;
        }

        .BtnTabAll {
            border: 0px solid;
            height: 25px;
            width: 80px;
            font-family: Arial;
            font-weight: bold;
            font-size: 12px;
        }

        .auto-style3 {
            width: 100px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }
    </style>

    <style type="text/css">
        .rgview table {
            border-collapse: collapse;
            background: #FFFFFF;
        }

        .rgview th, .rgview td {
            padding: 10px 8px;
        }

        .rgview th {
            height: 10px;
            /*background-color: #808080;
	        color: #fff;
	        border: 1px solid #ccc;*/
        }

            .rgview th a {
                color: #fff;
                text-decoration: none;
            }

        .rgview tr:hover {
            background: #d8e4bc;
        }

        .rgview td {
            border: 1px solid #ccc;
            font-size: 12px;
        }

        .rgview pager {
            padding-left: 95%;
            text-align: right;
        }

        .dataTables_paginate {
            margin-top: 15px;
            position: absolute;
            text-align: right !important;
            left: 50%;
            color: red !important;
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

        .fileUpload {
            position: relative;
            overflow: hidden;
            font-family: Calibri;
            font-weight: normal;
            font-size: 10px;
            width: 50px;
            text-align: left;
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


        <%--   function AlertOnShowButton(sender, args) {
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
        }--%>

        function Chk_Select(rowindex, typ) {
            var masterTable = $find("<%= GrdMasterSearch.ClientID %>").get_masterTableView();
            masterTable.get_dataItems()[rowindex].findElement('CheckSelect').checked = true;
            masterTable.get_dataItems()[rowindex].findElement('CheckSelect').checked = true;
            if (typ = 'p')
                masterTable.get_dataItems()[rowindex].findElement('LnkProdRemarks').value = "Edit";
            else
                masterTable.get_dataItems()[rowindex].findElement('LnkFabricRemarks').value = "Edit";

        }

        function alphanumeric_only(e) {
            //var keycode;

            //if (window.event) keycode = window.event.keyCode;
            //else if (event) keycode = event.keyCode;

            //else if (e) keycode = e.which;
            //else return true; if ((keycode >= 47 && keycode <= 57) || (keycode >= 65 && keycode <= 90) || (keycode >= 97 && keycode <= 122)) {
            //    return true;

            //}

            //else {
            //    return false;

            //}
            //return true;

            alert(e);
        }

        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            if (myfield.value == "" && code == 46) { this.blur(); return false; }

            // if user pressed esc... remove focus from field...
            if (code == 27 || code == 36 || code == 37 || code == 38 || code == 40) { this.blur(); return false; }

            // ignore if the user presses other keys
            // strange because code: 39 is the down key AND ' key...
            // and DEL also equals .
            if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
                if (character.match(restrictionType)) {
                    if (checkdot == "checkdot") {
                        return !isNaN(myfield.value.toString() + character);
                    } else {
                        return true;
                    }
                } else {
                    return false;
                }
            }
        }


    </script>

    <script type="text/javascript">
        //var validFilesTypes = ["bmp", "gif", "png", "jpg", "jpeg",
        //"doc", "docx", "xls", "xlsx", "rar", "zip", "txt", "pdf"];

        var validFilesTypes = ["pdf"];


        function CheckExtension(file) {
            /*global document: false */
            var filePath = file.value;
            var ext = filePath.substring(filePath.lastIndexOf('.') + 1).toLowerCase();
            var isValidFile = false;

            for (var i = 0; i < validFilesTypes.length; i++) {
                if (ext == validFilesTypes[i]) {
                    isValidFile = true;
                    break;
                }
            }

            if (!isValidFile) {
                file.value = null;
                alert("Invalid File. Valid extensions are:\n\n" + validFilesTypes.join(", "));
            }

            return isValidFile;
        }
    </script>

    <script type="text/javascript">
        function CheckFile(file, rowindex) {

            var masterTable = $find("<%= GrdMasterSearch.ClientID %>").get_masterTableView();


            var isValidFile = CheckExtension(file);

            if (isValidFile)
                isValidFile = CheckFileSize(file);

            masterTable.get_dataItems()[rowindex].findElement('CheckSelect').checked = true;
            //  masterTable.get_dataItems()[rowindex].findElement('LnkBrowse').style.display = "inline";      
            // masterTable.get_dataItems()[rowindex].findElement('FileUpload1').style.display = "none";            
            // masterTable.get_dataItems()[rowindex].findElement('LnkBrowse').value = "Edit";

            return isValidFile;
        }
    </script>

    <script type="text/javascript">
        var validFileSize = 15 * 1024 * 1024;

        function CheckFileSize(file) {
            /*global document: false */
            var fileSize = file.files[0].size;
            var isValidFile = false;
            if (fileSize !== 0 && fileSize <= validFileSize) {
                isValidFile = true;
            }
            else {
                file.value = null;
                alert("File Size Should be Greater than 0 and less than 15 MB.");
            }
            return isValidFile;
        }
        function showUpload(rowindex) {

            var masterTable = $find("<%= GrdMasterSearch.ClientID %>").get_masterTableView();
            masterTable.get_dataItems()[rowindex].findElement('FileUpload1').click();
            var fILEuPLOAD1 = masterTable.get_dataItems()[rowindex].findElement('FileUpload1');
            var linkbtn = masterTable.get_dataItems()[rowindex].findElement('LnkBrowse');
            linkbtn.value = fILEuPLOAD1.value;
            //fILEuPLOAD1.Attributes.Add("onchange", "return CheckFile(this,'" + rowindex + "');");
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <%--<asp:UpdateProgress ID="UpdateProgress1"
        runat="server" AssociatedUpdatePanelID="Updatepanel1">
        <ProgressTemplate>
            <div class="divWaiting">
                <asp:Image ID="imgWait" runat="server"
                    ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
            </div>
        </ProgressTemplate>
    </asp:UpdateProgress>
        <asp:UpdatePanel ID="Updatepanel1" runat="server">
        <Triggers>
            <asp:PostBackTrigger ControlID="RCB_Premisis" />
        </Triggers>
        <Triggers>
            <asp:PostBackTrigger ControlID="BtnPending" />
        </Triggers>
        <Triggers>
         
      <asp:PostBackTrigger ControlID="BtnAll" />
        </Triggers>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_Execute" />
        </Triggers>

        <ContentTemplate>--%>



    <asp:Panel ID="Panel" runat="server" BorderWidth="1" BorderColor="#00CCFF" Width="1260px" Height="125px">

        <center>
            <table width="100%">
                <tr>

                    <td colspan="10" align="left">
                        <span style="font-family: Calibri; font-weight: bold">
                            <asp:Label ID="LblHeader" runat="server" Text="SHIPPED REMARKS"></asp:Label>
                        </span>

                    </td>
                </tr>

                <tr>

                    <td align="left" style="font-family: Calibri">Premises

                    </td>

                    <td align="left" style="font-family: Calibri">Status</td>
                    <td align="left" style="font-family: Calibri" id="td_RadioBTN_Date" runat="server" class="auto-style3" colspan="4">Shipped Date


                    </td>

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

                </tr>
                <tr>
                    <td align="left" style="width: 12%; font-family: Calibri">

                        <telerik:RadComboBox ID="RCB_Premisis" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
                            AllowCustomText="true" Width="100px" SkinID="ChooseClientPart"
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
                        <telerik:RadComboBox ID="RCB_ShippedStatus" runat="server" Width="80px" Skin="Office2007" AllowCustomText="false" Enabled="false"
                            AutoPostBack="true" AppendDataBoundItems="True" Filter="StartsWith" OnSelectedIndexChanged="RCB_ShippedStatus_SelectedIndexChanged">
                            <Items>
                                <telerik:RadComboBoxItem Text="UnShipped" Value="0" runat="server" />
                                <telerik:RadComboBoxItem Text="Shipped" Value="1" runat="server" Selected="true" />
                            </Items>
                        </telerik:RadComboBox>

                    </td>



                    <td class="auto-style3" align="center">From</td>

                    <td align="center" class="auto-style3">
                        <asp:TextBox ID="txt_DateFrom" runat="server" AutoPostBack="True" BorderColor="#99CCFF" BorderStyle="Groove" Font-Names="Calibri" Font-Size="Small" OnTextChanged="txt_DateFrom_TextChanged" SkinID="Office2007" Width="80px"></asp:TextBox>
                        <asp:CalendarExtender ID="Cal_DateForm" runat="server" Format="dd-MMM-yyyy" TargetControlID="txt_DateFrom">
                        </asp:CalendarExtender>
                    </td>
                    <td align="center" class="auto-style3">To</td>
                    <td align="center" class="auto-style3">
                        <asp:TextBox ID="txt_DateTo" runat="server" AutoPostBack="True" BorderColor="#99CCFF" BorderStyle="Groove" Font-Names="Calibri" Font-Size="Small" OnTextChanged="txt_DateTo_TextChanged" SkinID="Office2007" Width="80px"></asp:TextBox>
                        <asp:CalendarExtender ID="Cal_DateTo" runat="server" Format="dd-MMM-yyyy" TargetControlID="txt_DateTo">
                        </asp:CalendarExtender>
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

                        <telerik:RadComboBox ID="RCB_Style" runat="server" Width="80px" Skin="Office2007" AppendDataBoundItems="true" AllowCustomText="true"
                            AutoPostBack="true" Filter="StartsWith" OnTextChanged="RCB_Style_TextChanged" ZIndex="8000">
                            <Items>
                                <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                            </Items>
                        </telerik:RadComboBox>

                    </td>
                    <td align="left" style="width: 12%">

                        <telerik:RadComboBox ID="RCB_KeyNumber" runat="server" Width="120px" AutoPostBack="true" Skin="Office2007" Filter="StartsWith"
                            AppendDataBoundItems="true" AllowCustomText="true" DropDownWidth="150px" OnTextChanged="RCB_KeyNumber_TextChanged" ZIndex="8000">
                            <Items>
                                <telerik:RadComboBoxItem Text="- Select -" Value="0" />
                            </Items>
                        </telerik:RadComboBox>

                    </td>


                </tr>

                <tr id="tr_LinkButtons" runat="server">
                    <td colspan="10" align="right" style="font-family: Calibri; color: #0099CC; font-size: 14px;" class="auto-style1">
                        <table>
                            <tr id="BID" runat="server">
                                <td style="text-align: left;">
                                    <asp:Button ID="BtnPending" runat="server" Text="Pending" CssClass="BtnTab" OnClick="BtnPending_Click" />

                                </td>


                                <td style="text-align: left;">
                                    <asp:Button ID="BtnComplete" runat="server" Text="Complete" CssClass="BtnTabAll" OnClick="BtnComplete_Click" />

                                </td>
                                <td style="text-align: left;">
                                    <asp:Button ID="BtnAll" runat="server" Text="All" CssClass="BtnTabAll" OnClick="BtnAll_Click" />

                                </td>
                                <td style="text-align: left; width: 400px"></td>
                                <td style="text-align: left; width: 200px"></td>
                                <td style="text-align: left; width: 200px"></td>


                                <td style="text-align: right; width: 300px; padding-right: 2px">
                                    <asp:Button ID="BtUpdate" runat="server" Text="Save" OnClick="BtUpdate_Click" CssClass="btn" />

                                    <asp:Button ID="btn_Execute" runat="server" OnClick="btn_Execute_Click" Text="Execute" CssClass="btn" />


                                </td>


                            </tr>
                        </table>
                    </td>
                </tr>

            </table>
        </center>
    </asp:Panel>
    <asp:HiddenField ID="HLoginId" runat="server" />
     <asp:HiddenField ID="HCompcode" runat="server" />
    <asp:HiddenField ID="Usercheck" runat="server" />
    <telerik:RadGrid ID="GrdMasterSearch" runat="server" Skin="Office2007" Width="1260px" Height="500px" AutoGenerateColumns="False" GridLines="Horizontal"
        ClientSettings-EnablePostBackOnRowClick="true" OnNeedDataSource="GrdMasterSearch_NeedDataSource" ClientSettings-Scrolling-AllowScroll="true"
        OnItemCreated="GrdMasterSearch_ItemCreated" CssClass="rgview" OnItemCommand="GrdMasterSearch_ItemCommand" OnItemDataBound="GrdMasterSearch_ItemDataBound">
        <ClientSettings EnablePostBackOnRowClick="false">
            <Selecting AllowRowSelect="True" />

        </ClientSettings>

        <MasterTableView>
            <NoRecordsTemplate>
                <table border="0">
                    <tr>
                        <td>No Records Found
                        </td>
                    </tr>
                </table>
            </NoRecordsTemplate>
            <Columns>

                <telerik:GridTemplateColumn HeaderText="Key Number</br></br>P.Premises" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                    UniqueName="Key" ItemStyle-Width="40px">
                    <ItemTemplate>
                        <asp:Label ID="LblKey_Number" runat="server" Text='<%#Eval("KEY_NUMBER") %>'></asp:Label>
                        <asp:HiddenField ID="HColorID" runat="server" Value='<%#Eval("ColorId") %>' />
                        <asp:HiddenField ID="HPrintID" runat="server" Value='<%#Eval("PrintID") %>' />

                        <asp:HiddenField ID="HFabricUserId" runat="server" Value='<%#Eval("FabricUserId") %>' />
                        <asp:HiddenField ID="HAccessoryUserId" runat="server" Value='<%#Eval("AccessoryUserId") %>' />
                        <asp:HiddenField ID="HProdUserId" runat="server" Value='<%#Eval("ProdUserId") %>' />

                        <br />
                        <br />
                        <asp:Label ID="LblProdpremises" runat="server" Text='<%#Eval("ProdPremises") %>'></asp:Label>

                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Buyer" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="Buyer" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <telerik:GridTemplateColumn HeaderText="Style No</br></br> Desc" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                    UniqueName="StyleNo" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:Label ID="LblStyleNo" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="LblDesc" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Shipped Date" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="ShippedDate" ItemStyle-Width="72px">
                    <ItemTemplate>
                        <asp:Label ID="LblShipDate" runat="server" Text='<%#Eval("ShippedDate") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Merchant</br></br>Prod Merchant" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left"
                    UniqueName="Merchant" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:Label ID="LblMerchant" runat="server" Text='<%#Eval("Merchant") %>'></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="LblProdMerchant" runat="server" Text='<%#Eval("ProdMerchant") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Po Type" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="POType" ItemStyle-Width="50px">
                    <ItemTemplate>
                        <asp:Label ID="LblpoType" runat="server" Text='<%#Eval("PO_TYPE") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>


                <telerik:GridTemplateColumn HeaderText="Color" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="Color" ItemStyle-Width="50px">
                    <ItemTemplate>
                        <asp:Label ID="LblColour" runat="server" Text='<%#Eval("Colour") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="BOQty<br/>Cut Dock" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="right" UniqueName="BOQty" ItemStyle-Width="70px">

                    <ItemTemplate>
                        <asp:Label ID="LblBOQty" runat="server" Text='<%#Eval("BOQty") %>'></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="LblCutDoc" runat="server" Text='<%#Eval("CutDoc") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <%--  <telerik:GridTemplateColumn HeaderText="Cut Dock." HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="right" UniqueName="CutDoc" ItemStyle-Width="40px">
                    <ItemTemplate>
                        <asp:Label ID="LblCutDoc" runat="server" Text='<%#Eval("CutDoc") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>--%>

                <telerik:GridTemplateColumn HeaderText="Cut Qty <br/>Shipped Qty" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="right" UniqueName="CutQty" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:Label ID="LblCutQty" runat="server" Text='<%#Eval("CutQty") %>'></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="LblShippedQty" runat="server" Text='<%#Eval("ShippedQty") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>


                <%--  <telerik:GridTemplateColumn HeaderText="Shipped Qty" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="right" UniqueName="ShippedQty"
                    ItemStyle-Width="35px">
                    <ItemTemplate>
                        <asp:Label ID="LblShippedQty" runat="server" Text='<%#Eval("ShippedQty") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>--%>

                <telerik:GridTemplateColumn HeaderText="BO to Shipped %" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="right" UniqueName="BoShipPer" ItemStyle-Width="40px">
                    <ItemTemplate>
                        <asp:Label ID="LblBoShipPer" runat="server" Text='<%#Eval("BoShipPer") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Cut to Shipped %" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="right" UniqueName="CutToShipPer" ItemStyle-Width="40px">
                    <ItemTemplate>
                        <asp:Label ID="LblCutToShipPer" runat="server" Text='<%#Eval("CutToShipPer") %>'></asp:Label>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Fabric Remarks" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" UniqueName="Fabric_UserRemarks" ItemStyle-Width="7px" Display="false">
                    <ItemTemplate>

                        <asp:LinkButton ID="LnkFabric_UserRemarks" runat="server" Text='<%# Eval("Fabric_UserRemarks").ToString() == "" ? "Add" : "Edit" %>' ToolTip='<%# Eval("Fabric_UserRemarks").ToString() %>'></asp:LinkButton>

                        <asp:Button ID="BtnFabric_UserRemarks" runat="server" Style="display: none" />
                        <asp:ModalPopupExtender ID="ModalPopFabric_UserRemarks" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlFabric_UserRemarks"
                            DropShadow="true" TargetControlID="LnkFabric_UserRemarks" CancelControlID="BtnOkFabric_UserRemarks"
                            RepositionMode="RepositionOnWindowResizeAndScroll" Y="200">
                            <Animations>
                            <OnShown><Fadein Duration="0.50" /></OnShown>
                            <OnHiding><Fadeout Duration="0.75" /></OnHiding>
                                
                            </Animations>
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="pnlFabric_UserRemarks" runat="server" Style="display: none" BackColor="Gray">
                            <table width="100%">
                                <tr>
                                    <td align="right">
                                        <asp:LinkButton ID="lnkBtnCancelFabric_UserRemarks" runat="server" Text="X" Visible="false"></asp:LinkButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="font-family: Calibri; font-size: 14px; font-weight: bold">Fabric Remarks
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="UserInfoPanelFabric_UserRemarks" runat="server" ScrollBars="Auto" Height="210px" Width="400px" BackColor="Gray">
                                <table>
                                    <tr>
                                        <td align="right"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:TextBox ID="TxtFabric_UserRemarks" runat="server" Style="height: 150px; width: 380px; resize: none" TextMode="MultiLine"
                                                Text='<%#Eval("Fabric_UserRemarks") %>'></asp:TextBox>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="BtnOkFabric_UserRemarks" runat="server" Text="Ok" CssClass="btn" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <%--   Accessory remraks--%>
                <telerik:GridTemplateColumn HeaderText="Accessory Remarks" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" UniqueName="AccRemarks" ItemStyle-Width="7px">
                    <ItemTemplate>

                        <asp:LinkButton ID="LnkAccRemarks" runat="server" Text='<%# Eval("Accessory_UserRemarks").ToString() == "" ? "Add" : "Edit" %>' ToolTip='<%# Eval("SpeclRemarks").ToString() %>'></asp:LinkButton>


                        <asp:ModalPopupExtender ID="ModalPopUpextenderAcc" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmainAcc"
                            DropShadow="true" TargetControlID="LnkAccRemarks" CancelControlID="BtnAccOk"
                            RepositionMode="RepositionOnWindowResizeAndScroll" Y="200">
                            <Animations>
                            <OnShown><Fadein Duration="0.50" /></OnShown>
                            <OnHiding><Fadeout Duration="0.75" /></OnHiding>
                                
                            </Animations>
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="pnlmainAcc" runat="server" Style="display: none" BackColor="Gray">
                            <table width="100%">

                                <tr>
                                    <td align="center" style="font-family: Calibri; font-size: 14px; font-weight: bold">Accessory Remarks
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="UserInfoPanelAcc" runat="server" ScrollBars="Auto" Height="210px" Width="400px" BackColor="Gray">
                                <table>
                                    <tr>
                                        <td align="right"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:TextBox ID="TxtAccRemarks" runat="server" Style="height: 150px; width: 380px; resize: none" TextMode="MultiLine"
                                                Text='<%#Eval("Accessory_UserRemarks") %>'></asp:TextBox>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="BtnAccOk" runat="server" Text="Ok" CssClass="btn" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="Prod. Remarks" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" UniqueName="ProdRemarks" ItemStyle-Width="7px">
                    <ItemTemplate>
                        <asp:LinkButton ID="LnkProdRemarks" runat="server" Text='<%# Eval("ProdRemark").ToString().Trim() == "" ? "Add" : "Edit" %>' ToolTip='<%# Eval("ProdRemark").ToString() %>' CommandName="LnkProd"></asp:LinkButton>

                        <asp:ModalPopupExtender ID="ModalPopUpextender" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain"
                            DropShadow="true" TargetControlID="LnkProdRemarks" CancelControlID="BtnOk" RepositionMode="RepositionOnWindowResizeAndScroll" Y="230">
                            <Animations>
                                <OnShown><Fadein Duration="0.50" /></OnShown>
                                <OnHiding><Fadeout Duration="0.75" /></OnHiding>
                            </Animations>
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="pnlmain" runat="server" Style="display: none" BackColor="Gray">
                            <table width="100%">
                                <tr>
                                    <td align="right">
                                        <asp:LinkButton ID="lnkBtnCancel" runat="server" Text="X" Visible="false"></asp:LinkButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="font-family: Calibri; font-size: 14px; font-weight: bold">Production Remarks
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="UserInfoPanel" runat="server" ScrollBars="Auto" Height="210px" Width="400px">
                                <table>
                                    <tr>
                                        <td align="right"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:TextBox ID="TxtProDremarks" runat="server" Style="height: 150px; width: 380px; resize: none" TextMode="MultiLine" Text='<%#Eval("ProdRemark") %>'></asp:TextBox>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="BtnOk" runat="server" Text="Ok" CssClass="btn" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>


                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="OCR Fabric Remarks" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" UniqueName="FabRemarks" ItemStyle-Width="7px">
                    <ItemTemplate>

                        <asp:LinkButton ID="LnkFabricRemarks" runat="server" Text='<%# Eval("FabricRemark").ToString() == "" ? "Add" : "Edit" %>' ToolTip='<%# Eval("FabricRemark").ToString() %>'></asp:LinkButton>

                        <asp:Button ID="BtnFabric" runat="server" Style="display: none" />
                        <asp:ModalPopupExtender ID="ModalPopUpextender1" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain1"
                            DropShadow="true" TargetControlID="LnkFabricRemarks" CancelControlID="BtnOk1"
                            RepositionMode="RepositionOnWindowResizeAndScroll" Y="200">
                            <Animations>
                            <OnShown><Fadein Duration="0.50" /></OnShown>
                            <OnHiding><Fadeout Duration="0.75" /></OnHiding>
                                
                            </Animations>
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="pnlmain1" runat="server" Style="display: none" BackColor="Gray">
                            <table width="100%">
                                <tr>
                                    <td align="right">
                                        <asp:LinkButton ID="lnkBtnCancel1" runat="server" Text="X" Visible="false"></asp:LinkButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="font-family: Calibri; font-size: 14px; font-weight: bold">Fabric Remarks
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="UserInfoPanel1" runat="server" ScrollBars="Auto" Height="210px" Width="400px" BackColor="Gray">
                                <table>
                                    <tr>
                                        <td align="right"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:TextBox ID="TxtFabricDremarks" runat="server" Style="height: 150px; width: 380px; resize: none" TextMode="MultiLine"
                                                Text='<%#Eval("FabricRemark") %>'></asp:TextBox>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="BtnOk1" runat="server" Text="Ok" CssClass="btn" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
                <%--   Dilip remraks And lOck--%>
                <telerik:GridTemplateColumn HeaderText="Final Remarks" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" UniqueName="FabRemarksD" ItemStyle-Width="7px" Display="false">
                    <ItemTemplate>

                        <asp:LinkButton ID="LnkFabricRemarksD" runat="server" Text='<%# Eval("SpeclRemarks").ToString() == "" ? "Add" : "Edit" %>' ToolTip='<%# Eval("SpeclRemarks").ToString() %>'></asp:LinkButton>

                        <asp:Button ID="BtnFabricD" runat="server" Style="display: none" />

                        <asp:ModalPopupExtender ID="ModalPopUpextender1D" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmainD"
                            DropShadow="true" TargetControlID="LnkFabricRemarksD" CancelControlID="BtnOkD"
                            RepositionMode="RepositionOnWindowResizeAndScroll" Y="200">
                            <Animations>
                            <OnShown><Fadein Duration="0.50" /></OnShown>
                            <OnHiding><Fadeout Duration="0.75" /></OnHiding>
                                
                            </Animations>
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="pnlmainD" runat="server" Style="display: none" BackColor="Gray">
                            <table width="100%">
                                <tr>
                                    <td align="right">
                                        <asp:LinkButton ID="lnkBtnCancelD" runat="server" Text="X" Visible="false"></asp:LinkButton>
                                    </td>
                                </tr>
                                <tr>
                                    <td align="center" style="font-family: Calibri; font-size: 14px; font-weight: bold">Fabric Remarks
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="UserInfoPanelD" runat="server" ScrollBars="Auto" Height="210px" Width="400px" BackColor="Gray">
                                <table>
                                    <tr>
                                        <td align="right"></td>
                                    </tr>
                                    <tr>
                                        <td align="right">
                                            <asp:TextBox ID="TxtFabricremarksD" runat="server" Style="height: 150px; width: 380px; resize: none" TextMode="MultiLine"
                                                Text='<%#Eval("SpeclRemarks") %>'></asp:TextBox>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center">
                                            <asp:Button ID="BtnOkD" runat="server" Text="Ok" CssClass="btn" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>


                <telerik:GridTemplateColumn HeaderText="Lock" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="LockRemarksD" Display="false"
                    ItemStyle-Width="3px">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckLockD" runat="server" Checked='<%#Eval("SpeclLock").ToString() == "0" ? false:true  %>' ToolTip="Locked final Remarks" />

                    </ItemTemplate>
                </telerik:GridTemplateColumn>


                <%--  Closed Accessory remraks--%>

                <%--   Dilip remraks And lOck--%>
                <telerik:GridTemplateColumn HeaderText="Lock" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="LockRemarks"
                    ItemStyle-Width="3px">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckLock" runat="server" Checked='<%#Eval("LockRemark").ToString() == "0" ? false:true  %>' ToolTip="Locked final Remarks" />
                        <asp:CheckBox ID="CheckSelect" runat="server" Style="display: none" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="User Fabric Lock" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="UserFabLock"
                    ItemStyle-Width="3px">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckUserFabLock" runat="server" Checked='<%#Eval("LockFabric_UserRemarks").ToString() == "0" ? false:true  %>' ToolTip="Locked final Remarks" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="User Acc. Lock" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="UserAccLock"
                    ItemStyle-Width="3px">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckUserAccLock" runat="server" Checked='<%#Eval("LockAccessory_UserRemarks").ToString() == "0" ? false:true  %>' ToolTip="Locked final Remarks" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

                <telerik:GridTemplateColumn HeaderText="User Prod. Lock" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="UserProdLock"
                    ItemStyle-Width="3px">
                    <ItemTemplate>
                        <asp:CheckBox ID="CheckUserProdLock" runat="server" Checked='<%#Eval("LockProd_UserRemarks").ToString() == "0" ? false:true  %>' ToolTip="Locked final Remarks" />
                    </ItemTemplate>
                </telerik:GridTemplateColumn>


                <telerik:GridTemplateColumn HeaderText="Attach" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="Attach"
                    ItemStyle-Width="55px">
                    <ItemTemplate>
                        <asp:HiddenField ID="HFilePath" runat="server" Value='<%#Eval("FilePath") %>' />

                        <asp:Button ID="BtnShow" runat="server" Text="Show" CssClass="fileUpload" Visible='<%# Eval("File1").ToString().Trim() == "" ? false : true %>' ToolTip='<%# Eval("File1").ToString() %>' OnClick="BtnShow_Click" />

                        <asp:FileUpload ID="FileUpload1" runat="server" CssClass="fileUpload" />

                    </ItemTemplate>
                </telerik:GridTemplateColumn>


                <telerik:GridTemplateColumn HeaderText="Task To" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Center" UniqueName="AssignTask" ItemStyle-Width="7px" Display="false">
                    <ItemTemplate>

                        <asp:ImageButton ID="ImgButtonAssignTask" runat="server"  ImageUrl="~/images/Task.jpg" Height="25px" Width="25px"/>
                     <%--   <asp:LinkButton ID="LnkAssignTask" runat="server" Text='<%# Eval("SpeclRemarks").ToString() == "" ? "Assign" : "Remove" %>' ToolTip='<%# Eval("SpeclRemarks").ToString() %>'></asp:LinkButton>--%>


                        <asp:ModalPopupExtender ID="ModalPopUpextenderAssignTask" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmainTaskAssign"
                            DropShadow="true" TargetControlID="ImgButtonAssignTask" CancelControlID="BtnAssignTask"
                            RepositionMode="RepositionOnWindowResizeAndScroll" Y="200">
                            <Animations>
                            <OnShown><Fadein Duration="0.50" /></OnShown>
                            <OnHiding><Fadeout Duration="0.75" /></OnHiding>
                                
                            </Animations>
                        </asp:ModalPopupExtender>
                        <asp:Panel ID="pnlmainTaskAssign" runat="server" Style="display: none" BackColor="Gray">
                            <table width="100%">

                                <tr>
                                    <td align="center" style="font-family: Calibri; font-size: 14px; font-weight: bold">Task Assign 
                                    </td>
                                </tr>
                            </table>

                            <asp:Panel ID="UserInfoPanelTAsk" runat="server" ScrollBars="Auto" Height="200px" Width="300px" BackColor="Gray">
                                <table style="height: 200px; width: 300px">
                                    <tr>
                                        <td align="left"></td>
                                    </tr>
                                    <tr>
                                        <td align="left">Fabric Remarks
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="DDLFabuserList" runat="server" CssClass="DropDown">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="left">Accessory Remarks
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="DDLAccuserList" runat="server" CssClass="DropDown">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="left">Production Remarks
                                        </td>
                                        <td align="left">
                                            <asp:DropDownList ID="DDLProduserList" runat="server" CssClass="DropDown">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center" colspan="2">
                                            <asp:Button ID="BtnAssignTask" runat="server" Text="Ok" CssClass="btn" />
                                        </td>
                                    </tr>
                                </table>
                            </asp:Panel>
                        </asp:Panel>
                    </ItemTemplate>
                </telerik:GridTemplateColumn>

            </Columns>
        </MasterTableView>
    </telerik:RadGrid>

        <asp:GridView ID="DataGrid2" runat="server" AutoGenerateColumns="true" Visible="false">
    </asp:GridView>

</asp:Content>

