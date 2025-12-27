<%@ Control Language="C#" AutoEventWireup="true" Inherits="StyleFabric_AccSummaryStatus" EnableViewState="true" Codebehind="StyleFabric_AccSummaryStatus.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>




<link href="../ExportOrder/Report/LeftOverMarking/windowfiles/dhtmlwindow.css" rel="stylesheet" />
<script src="../ExportOrder/Report/LeftOverMarking/windowfiles/dhtmlwindow.js"></script>

<style type="text/css">
    .hidden {
        display: none;
    }

    .modalBackground {
        background-color: Gray;
        filter: alpha(opacity=70);
        opacity: 0.7;
    }

    .Show {
        display: none;
    }


    .modalPopup {
        background-color: #FFFFFF;
        width: 570px;
        height: 800px;
        border-bottom: 3px solid #0DA9D0;
        border-top: 3px solid #0DA9D0;
        border-radius: 15px;
        padding: 0;
    }

    .RadToolTip {
        background-color: #FFFFFF;
        width: 180px;
        height: 100px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }

    .modalPopup .yes, .modalPopup .no {
        height: 25px;
        color: White;
        line-height: 23px;
        text-align: center;
        font-weight: bold;
        cursor: pointer;
        border-radius: 4px;
    }

    .modalPopup .yes {
        background-color: #2FBDF1;
        border: 1px solid #0DA9D0;
    }

    .modalPopup .no {
        background-color: #9F9F9F;
        border: 1px solid #5C5C5C;
    }

    .auto-style1 {
    }

    .dis {
        display: normal;
    }

    .Hide {
        display: none;
    }

    .auto-style2 {
    }

    .input-box-new {
    }

    .auto-style3 {
        width: 165px;
    }

    .text {
        width: 40px;
        font-size: 12px;
        font-family: Calibri;
        text-align: right;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .B_DropDown {
        width: 120px;
        height: 20px;
        font-size: 12px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
        border-radius: 3px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
        padding-bottom: 4px;
    }

    .NumberType {
        text-align: right;
        font-size: 12px;
        font-family: Calibri;
    }

    .GridBorderRounded {
        border-radius: 8px;
    }

    .textRate {
        width: 25px;
        text-align: right;
        font-family: Calibri;
        border-radius: 4px;
        border: 1px solid #CCC;
    }

    .Button {
        width: 82px;
        font-size: 13px;
        font-family: Calibri;
        text-align: right;
        padding-left: 2px;
        height: 30px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }
</style>


<style type="text/css">
    @media screen {
        .myButtons {
            visibility: visible;
        }
    }

    @media print {
        .myButtons {
            visibility: hidden;
        }
    }
</style>

<script language="javascript" type="text/javascript">

    <%--function AvgPopUp(rowindex) {

        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var KeyNo= masterTable.get_dataItems()[rowindex].findElement('HKey_Number').value;
        var Style_Fab_ID = masterTable.get_dataItems()[rowindex].findElement('hd_BuyerID').value;
        

        
        var url = "/ExportOrder/UpDation/Avg_Updation/AvgUpdation.aspx?KeyNo=" + KeyNo + "&Style_Fab_ID=" + Style_Fab_ID + "";
        var $dialog = $('<div id="ifrmaAddMode" ></div>')
               .html('<iframe id="ifrmaAddMode" style="border: 0px; " src="' + url + '" width="100%" height="100%"></iframe>')
               .dialog({
                   autoOpen: false,
                   modal: true,
                   height: 500,
                   width: 560,
                   title: '<label id="LblAddEdit" style="Padding-left:10px">View Sktch / Garments Pic</label>',
                   id: "ifrmaAddMode",
               });
        $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    }--%>
 

   <%-- function ShowStyles(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var txtReuseable = masterTable.get_dataItems()[rowindex].findElement('txtReuseable');
        var imgbtn_OpenPopup = masterTable.get_dataItems()[rowindex].findElement('imgbtn_OpenPopup');


        if (txtReuseable.value > 0) {
            imgbtn_OpenPopup.hide();
        }
        else {
            imgbtn_OpenPopup.show();
        }
    }--%>

    function ShowReuseable(rowindex) {

        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var Div_Reu = masterTable.get_dataItems()[rowindex].findElement("Div_Reu");
        var TxtQtyWithPO = masterTable.get_dataItems()[rowindex].findElement('TxtQtyWithPO');
        if (TxtQtyWithPO.value != "") {
            Div_Reu.className = "dis";
        }

    }


    function ShowFreshQty(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var Div_FreshQty = masterTable.get_dataItems()[rowindex].findElement("Div_FreshQty");
        var txtIssueQty = masterTable.get_dataItems()[rowindex].findElement('txtIssueQty');


        if (txtIssueQty.value != "") {
            Div_FreshQty.className = "dis";
        }
        else {
            Div_FreshQty.className = "Hide";
        }

    }

    function SelectheaderCheckboxes(headerchk) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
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
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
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

    function SelectCheckboxes(index) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var chk = masterTable.get_dataItems()[index].findElement("chk_Row");
        chk.checked = true;


    }

    function validateMaxprodIssue(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var LblStockAmount = masterTable.get_dataItems()[rowindex].findElement('LblBalQty').innerHTML;
        //  var TxtProdQty = (masterTable.get_dataItems()[rowindex].findElement('txtProdIssueQty')).value;
        var txtIssueQty = (masterTable.get_dataItems()[rowindex].findElement('txtIssueQty'));
        var txtDeadLock = (masterTable.get_dataItems()[rowindex].findElement('txtDeadLock'));
        var TxtQtyWithPO = (masterTable.get_dataItems()[rowindex].findElement('TxtQtyWithPO'));
        var Total = 0;

        if (txtIssueQty.value != '') {
            Total = txtIssueQty.value;
        }

        if (txtDeadLock.value != '') {
            Total = eval(Total) + eval(txtDeadLock.value);
        }

        if (TxtQtyWithPO.value != '') {
            Total = eval(Total) + eval(TxtQtyWithPO.value);
        }


        //if (parseFloat(LblStockAmount) < (parseFloat(txtIssueQty.value = "" ? "0" : txtIssueQty.value) + parseFloat(txtDeadLock.value = "" ? "0" : txtDeadLock.value) + parseFloat(txtReuseable.value = "" ? "0" : txtReuseable.value))) {
        if (parseFloat(LblStockAmount) < parseFloat(Total)) {
            alert("Maximum Qty overflow  production Existing Qty is " + LblStockAmount);
            txtIssueQty.value = '';
            txtDeadLock.value = '';
            TxtQtyWithPO.value = '';
            TxtProdQty.value = '';

        }
    }

    function validateMaxprodFree(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var LblStockAmount = masterTable.get_dataItems()[rowindex].findElement('LblBalQty').innerHTML;
        var TxtProdQty = masterTable.get_dataItems()[rowindex].findElement('txtIssueQty');

        if (parseFloat(LblStockAmount) < parseFloat(TxtProdQty.value)) {
            alert("Maximum Qty overflow  production Existing Qty is " + LblStockAmount);
            TxtProdQty.value = 0;
            Div_Reu.className = "Hide";
        }
    }

    function validateMaxprodDead(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var LblStockAmount = masterTable.get_dataItems()[rowindex].findElement('LblBalQty').innerHTML;
        var TxtProdQty = masterTable.get_dataItems()[rowindex].findElement('txtDeadLock');

        if (parseFloat(LblStockAmount) < parseFloat(TxtProdQty.value)) {
            alert("Maximum Qty overflow  production Existing Qty is " + LblStockAmount);
            TxtProdQty.value = 0;
            Div_Reu.className = "Hide";
        }
    }


    function validateMaxprodReuse(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var LblStockAmount = masterTable.get_dataItems()[rowindex].findElement('LblBalQty').innerHTML;
        var TxtProdQty = masterTable.get_dataItems()[rowindex].findElement('TxtQtyWithPO');

        if (parseFloat(LblStockAmount) < parseFloat(TxtProdQty.value)) {
            alert("Maximum Qty overflow  production Existing Qty is " + LblStockAmount);
            TxtProdQty.value = 0;
            Div_Reu.className = "Hide";
        }
    }


    function display(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var Div_Reu = masterTable.get_dataItems()[rowindex].findElement("Div_Reu");
        var TxtQtyWithPO = masterTable.get_dataItems()[rowindex].findElement('TxtQtyWithPO');

        if (TxtQtyWithPO.value != "") {
            Div_Reu.className = "dis";
        }
        else {
            Div_Reu.className = "Hide";
        }
    }
    function displayGRN(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var DivGRN = masterTable.get_dataItems()[rowindex].findElement("DivGRN");
        var TxtTrfGRN = masterTable.get_dataItems()[rowindex].findElement('TxtTrfGRN');

        if (TxtTrfGRN.value != "") {
            DivGRN.className = "dis";
        }
        else {
            DivGRN.className = "Hide";
        }
    }
    function displayWithoutPO(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var DivWithoutPO = masterTable.get_dataItems()[rowindex].findElement("DivWithoutPO");
        var TxtQtyWithoutPO = masterTable.get_dataItems()[rowindex].findElement('TxtQtyWithoutPO');

        if (TxtQtyWithoutPO.value != "") {
            DivWithoutPO.className = "dis";
        }
        else {
            DivWithoutPO.className = "Hide";
        }
    }


    function validateMaxGRNQty(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        var lblGrnQty = masterTable.get_dataItems()[rowindex].findElement('lblGrnQty').innerHTML;
        var TxtGRNQty = masterTable.get_dataItems()[rowindex].findElement('TxtTrfGRN');

        if (parseFloat(lblGrnQty) < parseFloat(TxtGRNQty.value)) {
            alert("Maximum GRN Qty overflow ,Existing Qty is " + lblGrnQty);
            TxtGRNQty.value = 0;
        }
    }


    function TotalReusableTransfer(rowindex, obj) {
        // var index = rowindex.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode.sectionRowIndex;
        // var index = rowindex.parentNode.parentNode.sectionRowIndex;

        ///   var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();

        //   for (var i = 0; i < masterTable.get_dataItems().length; i++) {

        //    var DivGRN = masterTable.get_dataItems()[i].findElement('DivGRN');
        //    var GVReuTransferOther = masterTable.get_dataItems()[i].findElement('GVReuTransferOther');
        //

        //   alert(GVReuTransferOther);
        //for (var j = 0; j < GVReuTransferOther.get_dataItems().length; j++) {
        //  var TxtReusableQty = GVReuTransferOther.get_dataItems()[j].findElement("TxtReusableQty");
        //  alert(j);
        //  }

        //var item = masterTable.get_dataItems()[i];

        //   var rgNode = obj.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode.parentNode;
        //var markup = rgNode.getElementsByTagName("TxtReusableQty")[0].innerHTML;
        //  alert(rgNode);

    }

    var digitsOnly = /[1234567890]/g;
    var integerOnly = /[0-9\.]/g;
    var alphaOnly = /[A-Za-z]/g;
    var usernameOnly = /[0-9A-Za-z\._-]/g;

    function restrictInput(myfield, e, restrictionType, checkdot) {
        if (!e) var e = window.event
        if (e.keyCode) code = e.keyCode;
        else if (e.which) code = e.which;
        var character = String.fromCharCode(code);

        // if user pressed esc... remove focus from field...
        if (code == 27) { this.blur(); return false; }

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

<script>
    function button() {
        alert('hi')
    }
    function FileUpload() {
        button();
    }
</script>
<script src="//ajax.googleapis.com/ajax/libs/jquery/1.7.2/jquery.min.js" type="text/javascript"></script>
<script>
    function CallServer(rowindex) {
        var masterTable = $find("<%= gvStyleFabric_Acc.ClientID %>").get_masterTableView();
        masterTable.get_dataItems()[rowindex].findElement('BtnSaveImage').style.display = "inline";
        masterTable.get_dataItems()[rowindex].findElement('FileUpload1').style.display = "none";

    }
</script>
<asp:HiddenField ID="hd_Style" runat="server" />
<asp:HiddenField ID="HFinalRateUpdationPer" runat="server" />

<telerik:RadToolTipManager runat="server" ID="RadTooTip_FOC" Position="MiddleRight"
    AutoTooltipify="false" Animation="FlyIn" Width="200px" Height="100px" HideEvent="LeaveTargetAndToolTip"
    AutoCloseDelay="5000" Skin="Default" RenderInPageRoot="true"
    RelativeTo="Element" ManualClose="True" OnAjaxUpdate="RadTooTip_FOC_AjaxUpdate" CssClass="">
</telerik:RadToolTipManager>
<telerik:RadToolTipManager runat="server" ID="RadToolTipRec_Rate" Position="MiddleRight"
    AutoTooltipify="false" Animation="FlyIn" Width="200px" Height="100px" HideEvent="LeaveTargetAndToolTip"
    AutoCloseDelay="5000" Skin="Default" RenderInPageRoot="true"
    RelativeTo="Element" ManualClose="True" OnAjaxUpdate="RadTooTip_Rec_Rate" CssClass="">
</telerik:RadToolTipManager>

<table>
    <tr>
        <td>

            <asp:DataList ID="DataList1" runat="server" RepeatDirection="Horizontal" CssClass="myButtons">
                <ItemTemplate>
                    <asp:LinkButton ID="LnkKey_Number" runat="server" Text='<%#Eval("Item") %>' CommandName="Item" CssClass="myButtons"></asp:LinkButton>|
                </ItemTemplate>
            </asp:DataList>

        </td>
    </tr>
</table>
<table width="1200px">
    <tr>
        <td align="left">

            <span style="float: left; font-weight: 700; padding-left: 0px; font-size: smaller; color: Gray">
                <asp:Label ID="Label1" runat="server" Text="Key Number :"></asp:Label>
                <asp:Label ID="lblKeyNum" runat="server"></asp:Label>
            </span>

            <span style="float: left; font-weight: 700; padding-left: 5px; font-size: smaller; color: Gray">
                <asp:Label ID="LblStyleName" runat="server" Text=" Style :"></asp:Label>

                <asp:Label ID="lbl_Style" runat="server"></asp:Label>
            </span>
            <span style="float: left; font-weight: 700; padding-left: 5px; font-size: smaller; color: Gray">
                <asp:Label ID="LblBo" runat="server" Text=" Bo Qty :"></asp:Label>

                <asp:Label ID="LblBoQty" runat="server"></asp:Label>
            </span>

        </td>

        <td style="text-align: right">
            <asp:ImageButton ID="ImageButton1" runat="server" ImageUrl="../images/printerImage.jpg"
                Height="25px" Width="25px" ToolTip="Print" OnClientClick="javascript:window.print();" CssClass="myButtons" />
            &nbsp;
            <asp:ImageButton ID="ImageButton2" runat="server" ImageUrl="~/images/excel_icon.jpg"
                Height="22px" Width="22px" CssClass="myButtons" OnClick="ImageButton2_Click" Visible="true" />
            &nbsp;
              <asp:ImageButton ID="ImageButton3" runat="server" ImageUrl="~/images/btnimage.png"
                  Height="22px" Width="22px" OnClick="btn_All_Click" Visible="false" CssClass="myButtons" />
        </td>

    </tr>
</table>

<table>
    <tr id="RfshSpace" runat="server">
        <td>
            <table id="tbl_Filter" runat="server" visible="false" style="padding-left: 15px; font-family: Calibri; font-size: medium">
                <tr>
                    <td>
                        <asp:LinkButton ID="lnkbtn_Fabric" runat="server" OnClick="lnkbtn_Fabric_Click" Text="Fabric" ForeColor="Red" CssClass="myButtons"></asp:LinkButton>&nbsp;&nbsp;<asp:Label ID="LblSlas" runat="server" Text="|" CssClass="myButtons"></asp:Label>&nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:LinkButton ID="lnkbtn_Accessory" runat="server" OnClick="lnkbtn_Accessory_Click" Text="Accessory" ForeColor="Violet" CssClass="myButtons"></asp:LinkButton>&nbsp;&nbsp;<asp:Label ID="Label3" runat="server" Text="|" CssClass="myButtons"></asp:Label>&nbsp;&nbsp;
                    </td>
                    <td>
                        <asp:LinkButton ID="lnkbtn_Both" runat="server" OnClick="lnkbtn_Both_Click" Text="Both" ForeColor="Violet" CssClass="myButtons"></asp:LinkButton>
                    </td>
                </tr>
            </table>
        </td>
        <td style="text-align: right">            

            <asp:DropDownList ID="DDLItemType" runat="server" AutoPostBack="true" Width="120px" OnSelectedIndexChanged="DDLItemType_SelectedIndexChanged">
                <asp:ListItem Value="0" Text="All" Selected="True"></asp:ListItem>
                <asp:ListItem Value="1" Text="Pending"></asp:ListItem>
                <asp:ListItem Value="2" Text="Stock Transferred"></asp:ListItem>
                <asp:ListItem Value="3" Text="Dead  Stock"></asp:ListItem>
            </asp:DropDownList>

            <asp:ImageButton ID="ImgRefresh" runat="server" ToolTip="Refresh Data" Height="50px" ImageUrl="~/images/Refresh.jpg" OnClick="ImgRefresh_Click" Width="53px" CssClass="myButtons" />

            <asp:ImageButton ID="ImgConfirm" runat="server" ToolTip="Confirm OCR" Height="50px" ImageUrl="~/images/Deactive.jpg" OnClick="ImgConfirm_Click" Width="50px" CssClass="myButtons" />
            <asp:ConfirmButtonExtender ID="ConfirmButtonExtender1" TargetControlID="ImgConfirm" ConfirmText="Do You want Confirm OCR Status" runat="server"></asp:ConfirmButtonExtender>
        </td>
    </tr>
    <tr>
        <td colspan="2">
            <div>
                <%--Width="1325px" --%>
                <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="gvStyleFabric_Acc" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
                    Skin="Vista" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" PageSize="10"
                    ShowFooter="true" AllowAutomaticUpdates="True" Style="margin-bottom: 0px; margin-left: 0px"
                    AllowAutomaticInserts="True" OnItemDataBound="gvStyleFabric_Acc_ItemDataBound" AllowFilteringByColumn="true"
                    OnNeedDataSource="gvStyleFabric_Acc_NeedDataSource" OnItemCreated="gvStyleFabric_Acc_ItemCreated" OnItemCommand="gvStyleFabric_Acc_ItemCommand">



                    <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric"
                        PagerStyle-Position="Bottom" AllowMultiColumnSorting="true">
                        <RowIndicatorColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </RowIndicatorColumn>
                        <ExpandCollapseColumn>
                            <HeaderStyle Width="20px"></HeaderStyle>
                        </ExpandCollapseColumn>

                        <FooterStyle BackColor="#666666" ForeColor="White" />
                        <CommandItemTemplate>
                            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" ValidationGroup="ReqField" CssClass="Show" />
                            <asp:CustomValidator ID="CustomValidator1" runat="server" ErrorMessage="Please select at least one record." ValidationGroup="ReqField" Text="*"
                                ClientValidationFunction="AlertOnSaveButton" ForeColor="Red"></asp:CustomValidator>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="true" ValidationGroup="ReqField" ShowSummary="false" />
                            <span style="float: right">
                                <asp:Table ID="tbl_CmdTemplate" runat="server" ForeColor="White">
                                    <asp:TableRow>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_FabLeftProcess" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_FabDeadProcess" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_FabIssueProcess" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_FabLeftNonProcess" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_FabDeadNonProcess" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_FabIssueNonProcess" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_AccLeft" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_AccDead" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                        <asp:TableCell>
                                            <asp:LinkButton ID="lnbtn_AccIssue" runat="server"></asp:LinkButton>
                                        </asp:TableCell>
                                    </asp:TableRow>
                                </asp:Table>
                            </span>
                        </CommandItemTemplate>
                        <Columns>
                            <telerik:GridTemplateColumn Visible="false" Display="false">
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" BorderColor="Gray"></ItemStyle>
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chk_Header" runat="server" onclick="SelectheaderCheckboxes(this);"></asp:CheckBox>All
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk_Row" runat="server" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <%--            <telerik:GridBoundColumn UniqueName="FabAcc" HeaderText="Fabric/Accessory" DataField="Item"
                            FilterControlWidth="100px"
                            ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                            HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                            FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray"
                            AutoPostBackOnFilter="true" CurrentFilterFunction="StartsWith" AllowSorting="true" FooterText="Total :">
                            <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" HorizontalAlign="Left"></FooterStyle>
                            <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                            <ItemStyle HorizontalAlign="Left" Width="150px"></ItemStyle>
                        </telerik:GridBoundColumn>--%>


                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderTemplate>
                                    Fabric/Accessory
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnInFabric" runat="server" Text='<%#Eval("Item") %>' OnClick="lnkbtnInFabric_Click" Visible="true"> </asp:LinkButton>
                                </ItemTemplate>
                                <FooterTemplate>
                                    Total :
                                </FooterTemplate>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="40px" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></ItemStyle>
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>
                            </telerik:GridTemplateColumn>



                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderTemplate>
                                    Process
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%#Eval("StyleNo") %>
                                    <%#Eval("Process") %>
                                    <%#Eval("with_Fab") %>
                                </ItemTemplate>
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Left" Width="40px" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></ItemStyle>
                            </telerik:GridTemplateColumn>
                            <telerik:GridBoundColumn UniqueName="orderQty" HeaderText="Order Qty" DataField="Order_Qty" AllowFiltering="false"
                                ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Right" ItemStyle-BorderStyle="Solid" ItemStyle-BorderWidth="1px" ItemStyle-BorderColor="Gray"
                                HeaderStyle-BorderStyle="Solid" HeaderStyle-BorderWidth="1px" HeaderStyle-BorderColor="Gray"
                                FooterStyle-BorderStyle="Solid" FooterStyle-BorderWidth="1px" FooterStyle-BorderColor="Gray">
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="30px"></ItemStyle>
                            </telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderTemplate>
                                    <table style="width: 60px">

                                        <tr>
                                            <td style="width: 30px; text-align: left; padding-left: 3px">Avg. Con.<br />

                                                (UOM)</td>

                                            <td style="width: 30px; text-align: left; float: right; padding-left: 5px">Req- uired Qty<br />
                                                (UOM)</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 30px; text-align: right; float: left">
                                        <asp:Label ID="lblAvg" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Consumption").ToString(),3) %>'></asp:Label>

                                        <br />
                                        <asp:Label ID="lblConUOM" runat="server" Text='<%#Eval("ConUOM") %>'></asp:Label>

                                    </div>
                                    <div style="width: 30px; text-align: right; float: right; padding-right: 5px">
                                        <asp:Label ID="lblReqQTY" runat="server" Text='<%#Eval("Req_Qty") %>'></asp:Label>
                                        <br />
                                        <asp:Label ID="lblPURUOM2" runat="server" Text='<%#Eval("Pur_UOM") %>'></asp:Label>
                                        <asp:HiddenField ID="hdOlID" runat="server" Value='<%#Eval("ID") %>' />
                                        <asp:HiddenField ID="hdMaterialID" runat="server" Value='<%#Eval("MaterialID") %>' />
                                        <asp:HiddenField ID="hdMType" runat="server" Value='<%#Eval("MaterialType") %>' />
                                        <asp:HiddenField ID="hdColorID" runat="server" Value='<%#Eval("ColorID") %>' />
                                        <asp:HiddenField ID="hdPrintID" runat="server" Value='<%#Eval("PrintID") %>' />
                                        <asp:HiddenField ID="hdSize" runat="server" Value='<%#Eval("Size") %>' />
                                        <asp:HiddenField ID="hdProcess" runat="server" Value='<%#Eval("Process") %>' />
                                        <asp:HiddenField ID="hdImport" runat="server" Value='<%#Eval("Import") %>' />
                                        <asp:HiddenField ID="hdComapnyID" runat="server" Value="0" />
                                        <asp:HiddenField ID="hdAccType" runat="server" Value='<%#Eval("AccType") %>' />
                                        <asp:HiddenField ID="hdQuaityID" runat="server" Value='<%#Eval("QualityID") %>' />
                                        <asp:HiddenField ID="hdstyle" runat="server" Value='<%#Eval("Style") %>' />
                                        <asp:HiddenField ID="hd_Index" runat="server" Value="<%# Container.ItemIndex %>" />
                                        <asp:HiddenField ID="hd_BuyerID" runat="server" Value='<%#Eval("BuyerID") %>' />
                                        <asp:HiddenField ID="HKey_Number" runat="server" Value='<%#Eval("key_number") %>' />
                                        <asp:HiddenField ID="HImgID" runat="server" Value='<%#Eval("ImgID") %>' />
                                        <asp:HiddenField ID="HUnitID" runat="server" Value='<%#Eval("UnitID") %>' />


                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 30px; text-align: right; float: left">
                                    </div>
                                    <div style="width: 30px; text-align: right; float: right; padding-right: 0px">
                                        <asp:Label ID="lblTotalReqQTY" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderTemplate>
                                    <table style="width: 110px">
                                        <tr>
                                            <td style="width: 35px; padding-left: 4px">Reqsn. Raised</td>
                                            <td style="width: 35px; padding-left: 5px">MOQ</td>
                                            <td style="width: 40px; padding-left: 5px; float: right">Reorder Qty</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 35px; float: left; text-align: right; padding-right: 0px">
                                        <asp:Label ID="lblReqRaiesed" runat="server" Text='<%#Eval("Req_Raised") %>' Visible="false"></asp:Label>
                                        <asp:LinkButton ID="lnkbtn_ReqRaiesed" runat="server" Text='<%#Eval("Req_Raised") %>' CommandName="ReqRaised"></asp:LinkButton>
                                    </div>
                                    <div style="width: 35px; float: left; padding-left: 10px">
                                        <asp:Label ID="lblMoq" runat="server" Text='<%#Eval("moq") %>'></asp:Label>
                                    </div>
                                    <div style="width: 40px; float: left; padding-right: 0px">
                                        <asp:LinkButton ID="Label2" runat="server" Text='<%#Eval("Reorder_Qty") %>' CommandName="ReqRaisedReorder"></asp:LinkButton>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 35px; float: left">
                                        <asp:Label ID="lblTotalReq_Raiesed" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 35px; float: left">
                                        <asp:Label ID="lblTotal_Moq" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 40px; float: left; padding-right: 0px">
                                        <asp:Label ID="lblTotalReorder_Qty" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderTemplate>
                                    <div style="text-align: center">
                                        PO Qty
                                <br />

                                        (UOM)  

                                    </div>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:LinkButton ID="lblPOQTY" runat="server" Text='<%#Eval("Po_Qty") %>' CommandName="POQty"></asp:LinkButton>
                                    <%--  <asp:Label ID="lblPOQTY" runat="server" Text='<%#Eval("Po_Qty") %>' Visible="false"></asp:Label>--%>
                                    <br />

                                    <asp:Label ID="lblPURUOM" runat="server" Text='<%#Eval("Pur_UOM") %>'></asp:Label>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 30px; float: left; padding-right: 0px">
                                        <asp:Label ID="lblTotal_POQTY" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 30px; float: right">
                                    </div>
                                </FooterTemplate>
                                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="30px" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="30px" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="30px" />
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-Width="290px" HeaderStyle-Width="300px">
                                <HeaderTemplate>
                                    <table style="width: 290px">
                                        <tr>
                                            <td colspan="6" style="text-align: center">Received</td>
                                        </tr>
                                        <tr>
                                            <td colspan="6"></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 30px; text-align: center">Qty
                                                /<br />
                                                Stock Transfer
                                            <td>
                                                <td style="width: 30px; text-align: left; padding-left: 10px">FOC/ Others</td>
                                                <td style="width: 40px; text-align: center; padding-left: 5px">Net Qty/RP</td>
                                                <td style="width: 50px; text-align: left; padding-left: 8px">Rate (Rs.)</td>
                                                <td style="width: 50px; text-align: left; padding-left: 5px">Handling Charges/<br />
                                                    Other Taxes</td>
                                                <td style="width: 40px; text-align: right; padding-left: 0px">Amt</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 30px; text-align: right; float: left; padding-left: 5px">
                                        <asp:LinkButton ID="lblRecQty" runat="server" Text='<%#Eval("Rec_Qty") %>' CommandName="lblRecQty" Width="30px" Visible="false"></asp:LinkButton>

                                        <asp:LinkButton ID="LinkButton1" runat="server" Text='<%#Eval("Grn_Fresh_Qty") %>' CommandName="lblRecQty" Width="30px"></asp:LinkButton>

                                        <br />
                                        <br />
                                        <asp:LinkButton ID="LnkStockTransfer" runat="server" CommandName="lblRecQty" Width="30px" Text='<%#Eval("Grn_Stock_Qty") %>'></asp:LinkButton>
                                    </div>
                                    <div style="width: 30px; text-align: right; float: left; padding-left: 10px">

                                        <asp:Label ID="lblHandlingCharges" runat="server" Text='<%#Eval("HandlingCharges") %>' Visible="false" Width="30px"></asp:Label>

                                        <asp:LinkButton ID="lnkbtn_FOC" runat="server" Text='<%#Eval("HandlingCharges") %>' OnClick="lnkbtn_FOC_Click" Width="30px"> </asp:LinkButton>
                                    </div>
                                    <div style="width: 40px; text-align: right; float: left; padding-left: 10px">
                                        <asp:Label ID="lblNet" runat="server" Width="40px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:Label ID="lblRpGrn" runat="server" Width="40px" Text='<%#  GBmethod.ConvertToFloat(Eval("grn_RP_Qty").ToString(),0) %>'></asp:Label>
                                    </div>
                                    <div style="width: 40px; text-align: right; float: left; padding-left: 8px">
                                        <asp:Label ID="lblRate" runat="server" Text='<%# GBmethod.ConvertToFloat((Eval("Rate").ToString()),1) %>' Font-Underline="true" Width="50px"></asp:Label>


                                    </div>
                                    <div style="width: 50px; text-align: right; float: left; padding-left: 5px">

                                        <asp:Label ID="Label1" runat="server" Text='<%#Eval("HandlingCharges_OtherTaxes") %>' Width="50px"></asp:Label>
                                    </div>
                                    <div style="width: 40px; text-align: right; float: right; padding-right: 8px">
                                        <asp:Label ID="lblRecAmount" runat="server" Text='<%#Eval("ActualValueAmt") %>' Width="50px"></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 30px; text-align: right; float: left; padding-left: 5px">
                                        <asp:Label ID="lblTotal_RecQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 30px; text-align: right; float: left; padding-left: 10px">
                                        <asp:Label ID="lblTotal_HandlingCharges" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 40px; text-align: right; float: left; padding-left: 8px">
                                        <asp:Label ID="lblTotalNet" runat="server"></asp:Label>

                                    </div>
                                    <div style="width: 40px; text-align: right; float: left; padding-left: 8px">
                                        <span style="color: gray">-</span>
                                    </div>
                                    <div style="width: 50px; text-align: right; float: left; padding-left: 5px">
                                        <span style="color: gray">-</span>
                                    </div>
                                    <div style="width: 40px; text-align: right; float: right; padding-left: 10px">
                                        <asp:Label ID="lblRecTotalAmount" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></ItemStyle>
                                <HeaderTemplate>
                                    Bal. Qty to be Rec.
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:Label ID="lblBal_Qty_Rec" runat="server" Text='<%#Eval("Bal_Qty_Rec") %>'></asp:Label>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <asp:Label ID="lblTotal_Bal_Qty_Rec" runat="server"></asp:Label>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderStyle Width="65px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemStyle Width="65px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderTemplate>
                                    <table style="width: 65px">
                                        <tr>
                                            <td colspan="2" style="text-align: center"><b>Extra Rec Against Required</b></td>
                                        </tr>
                                        <tr>
                                            <td colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 30px; text-align: left; padding-left: 10px">Qty</td>
                                            <td style="width: 35px; text-align: right; float: right; padding-left: 0px">%</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 30px; text-align: right; float: left">
                                        <asp:Label ID="lblRecAgReqQty" runat="server" Text='<%#Eval("ExtraQtyvalue") %>'></asp:Label>
                                        <asp:Label ID="lblGrnQty" runat="server" Text='<%#Eval("Grn_Qty") %>' Style="display: none"></asp:Label>
                                    </div>
                                    <div style="width: 35px; text-align: right; float: right; padding-right: 4px">
                                        <asp:Label ID="lblRecAgReqQtyPer" runat="server" Text='<%#Eval("ExtraQtyPer") %>'></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 30px; text-align: right; float: left">
                                        <asp:Label ID="lblTotal_RecAgReqQty" runat="server"></asp:Label>
                                        <asp:Label ID="lblTotalGrnQty" runat="server" Visible="false"></asp:Label>
                                    </div>
                                    <div style="width: 35px; text-align: right; float: right; padding-left: 0px">
                                        <asp:Label ID="lblTotal_RecAgReqQtyPer" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-Width="100px" HeaderStyle-Width="100px">
                                <HeaderTemplate>
                                    <table style="width: 100px">
                                        <tr>
                                            <td colspan="2" style="text-align: center"><b>Consumed</b></td>
                                        </tr>
                                        <tr>
                                            <td colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; text-align: left; padding-left: 8px">Qty/RP</td>
                                            <td style="width: 40px; text-align: right; padding-left: 2px">Amt</td>

                                        </tr>
                                    </table>

                                </HeaderTemplate>
                                <ItemTemplate>

                                    <div style="width: 40px; text-align: right; float: left">
                                        <asp:LinkButton ID="lblIssueQty" runat="server" Text='<%#Eval("Issue_Qty") %>' CommandName="lblIssueQty"></asp:LinkButton>
                                        <br />
                                        <br />
                                        <asp:Label ID="lblRpIssue" runat="server" Text='<%# GBmethod.ConvertToFloat(Eval("Iss_RP_Qty").ToString(),0) %>'></asp:Label>

                                    </div>
                                    <div style="width: 40px; text-align: right; float: right; padding-right: 4px">
                                        <asp:Label ID="lblConAmount" runat="server" Text='<%#Eval("ConsumedAmount") %>'></asp:Label>
                                    </div>

                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 40px; text-align: right; float: left;">
                                        <asp:Label ID="lblTotal_Con_Qty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 40px; text-align: right; float: right; padding-right: 4px">
                                        <asp:Label ID="lblConTotalAmount" runat="server"></asp:Label>
                                    </div>

                                </FooterTemplate>
                                <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <HeaderTemplate>
                                    <table style="width: 80px">
                                        <tr>
                                            <td colspan="2" style="text-align: center"><b>Stock Transfered</b></td>
                                        </tr>
                                        <tr>
                                            <td colspan="2"></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; text-align: right; padding-right: 8px">Dead</td>
                                            <td style="width: 40px; text-align: right; padding-left: 2px">Reusable</td>

                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                      <div style="width: 40px; text-align: right; float: left; padding-right: 0px">
                                   
                                        <asp:LinkButton ID="lnkDead_Stock_Qty" runat="server" Text='<%#Eval("Dead_Stock_Qty") %>' OnClick="lnkbtnInStockTransferQty" Visible="true"> </asp:LinkButton>
                                    </div>

                                        <div style="width: 40px; text-align: right; float: right; padding-right: 0px">
                                   
                                        <asp:LinkButton ID="LinkButton2" runat="server" Text='<%#Eval("Reuse_Stock_Qty") %>' OnClick="lnkbtnInStockTransferQty" Visible="true"> </asp:LinkButton>
                                    </div>

                                  <%--  <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                                        <asp:Label ID="lblTransferQty" runat="server" Text='<%#Eval("Transfer_Qty") %>' Visible="false" ></asp:Label>
                                        <asp:LinkButton ID="lnkbtnInStockTransferQty" runat="server" Text='<%#Eval("Transfer_Qty") %>' OnClick="lnkbtnInStockTransferQty" Visible="true"> </asp:LinkButton>
                                    </div>--%>
                                    <%--  <div style="width: 30px; text-align: right; float: right; padding-right: 2px">
                                        <asp:Label ID="lblTransferAmt" runat="server" Text='<%#Eval("GRN_Stock_QTY") %>'></asp:Label>
                                    </div>--%>
                                </ItemTemplate>
                                <FooterTemplate>

                                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                                        <asp:Label ID="lblTotal_TransferQty" runat="server"></asp:Label>
                                    </div>
                                    <%-- <div style="width: 30px; text-align: right; float: right; padding-right: 2px">
                                        <asp:Label ID="lblTotal_TransferAmt" runat="server"></asp:Label>
                                    </div>--%>
                                </FooterTemplate>
                                <ItemStyle HorizontalAlign="Right" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn AllowFiltering="false" ShowSortIcon="true" DataField="Qty_In_Stock" UniqueName="Qty_In_Stock">
                                <HeaderTemplate>
                                    <table style="width: 120px">
                                        <tr>
                                            <td colspan="3" style="text-align: center"><b>Left Over</b></td>
                                        </tr>
                                        <tr>
                                            <td colspan="3"></td>
                                        </tr>
                                        <tr>
                                            <td style="width: 40px; padding-left: 10px">
                                                <table>
                                                    <tr>
                                                        <td>Qty</td>
                                                        <td>
                                                            <asp:ImageButton ID="imgbtn_Sort" runat="server" Width="8px" Height="8px"
                                                                CommandName="Sort" ImageUrl="~/images/SortAsc.png" OnClick="imgbtn_Sort_Click"></asp:ImageButton>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </td>
                                            <td style="width: 30px; padding-left: 5px">%</td>
                                            <td style="width: 50px; float: right">Amt</td>
                                        </tr>
                                    </table>
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <div style="width: 30px; text-align: right; float: left;">
                                        <asp:Label ID="lblInStockQty" runat="server" Text='<%#Eval("Qty_In_Stock") %>' Visible="false"></asp:Label>
                                        <asp:LinkButton ID="lnkbtnInStockQty" runat="server" Text='<%#Eval("Qty_In_Stock") %>' OnClick="lnkbtnInStockQty_Click" Visible="true"> </asp:LinkButton>
                                    </div>
                                    <div style="width: 30px; text-align: right; float: left; padding-right: 0px">
                                        <asp:Label ID="LablblInStockQtyPerel1" runat="server" Text='<%#Eval("Qty_In_StockPer") %>'></asp:Label>
                                    </div>
                                    <div style="width: 30px; text-align: right; float: right; padding-right: 0px">
                                        <asp:Label ID="lblInStockAmount" runat="server" Text='<%#Eval("InStockAmt") %>'></asp:Label>

                                    </div>
                                </ItemTemplate>
                                <FooterTemplate>
                                    <div style="width: 30px; text-align: right; float: left;">
                                        <asp:Label ID="LblLeftOverQty" runat="server"></asp:Label>
                                    </div>
                                    <div style="width: 30px; text-align: right; float: left;">
                                    </div>
                                    <div style="width: 30px; text-align: right; float: right; padding-right: 0px">
                                        <asp:Label ID="lblInStockTotalAmount" runat="server"></asp:Label>
                                    </div>
                                </FooterTemplate>
                                <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            </telerik:GridTemplateColumn>


                            <%--                            <telerik:GridTemplateColumn HeaderText="Attach" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" UniqueName="Attach" ItemStyle-Width="55px">
                                <ItemTemplate>
                                    <asp:HiddenField ID="HFilePath" runat="server" Value='<%#Eval("FilePath") %>' />
                                    <asp:Button ID="BtnShow" runat="server" Text="Show" CssClass="fileUpload" Visible='<%# Eval("File1").ToString().Trim() == "" ? false : true %>' ToolTip='<%# Eval("File1").ToString() %>' OnClick="BtnShow_Click" />
                                    <asp:FileUpload ID="FileUpload1" runat="server" CssClass="fileUpload" />
                                </ItemTemplate>
                            </telerik:G-ridTemplateColumn>--%>


                            <%--   <telerik:GridTemplateColumn HeaderText="Dead Stock" AllowFiltering="false" Visible="false">
                                        <ItemTemplate></ItemTemplate>
                                        <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                        <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                        <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                    </telerik:GridTemplateColumn>--%>

                            <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="25px"></ItemStyle>
                          
                                <ItemTemplate>
                                                                 
                                    
                                       <a href="#" class="hrefbtnCss" style="width: 600px; text-decoration: none;" onfocus="return CheckInput();"
                                        onclick="ajaxwin=dhtmlwindow.open('ajaxbox1', 'iframe', '/ExportOrder/UpDation/Avg_Updation/AvgUpdation.aspx?KeyNo=<%#Eval("KEY_NUMBER") %>&Accessory=<%#Eval("MaterialID") %>&Colour=<%#Eval("ColorID") %>&SizeID=<%#Eval("Size") %>&AccType=<%#Eval("AccType") %>&Process=<%#Eval("Process") %>&P_Unit=<%#Eval("UnitID") %>',
                                                     'Fabrication Avg', 'width=500px,height=500px,left=250px,top=10px,resize=0,scrolling=1'); return false"
                                        title="Left"><%# (Eval("RequiredAvg").ToString().Trim()  == "Y" ? "Sewing Avg." : "" )%> </a> 
                                           
                                   
                                           
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="25px"></ItemStyle>
                                <HeaderTemplate>
                                    Final Rate
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:TextBox ID="txtFinalRate" runat="server" Text='<%#Eval("FinalRate") %>' CssClass="textRate" onkeypress="return restrictInput(this, event, integerOnly);" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                        


                            <telerik:GridTemplateColumn AllowFiltering="false" Visible="false">
                                <HeaderTemplate>
                                    Reuseable
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <%# Eval("FinalRate")== "0" ?Eval("Rate"):Eval("FinalRate")  %>
                                    <a href="#" class="hrefbtnCss" style="width: 600px; text-decoration: none;" onfocus="return CheckInput();"
                                        onclick="ajaxwin=dhtmlwindow.open('ajaxbox1', 'iframe', '../ExportOrder/Report/LeftOverMarking/DefaultPopup.aspx?Key_Number=<%#Eval("KEY_NUMBER") %>&MatId=<%#Eval("MaterialID")
                                                    %>&Colorid=<%#Eval("ColorID") %>&Print=<%#Eval("PrintID") %>&Size=<%#Eval("Size") %>&AccType=<%#Eval("AccType") 
                                    %>&Type=<%#Eval("MaterialType") %>&Quality=<%#Eval("QualityID") %>&Process=<%#Eval("Process") %>&Import=<%#Eval("Import")
                                    %>&Units=<%#Eval("Pur_UOM") %>&DataID=<%#Eval("ID") %>&Rate=<%#Eval("FRate")  %>',
                                                     'Left Over Transfer', 'width=650px,height=700px,left=250px,top=10px,resize=0,scrolling=1'); return false"
                                        title="Left">
                                        <asp:ImageButton ID="ImgLeft" runat="server" ImageUrl="~/images/AddImange.jpg" Width="20px" Height="20px" /></a>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="50px" />
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="50px" HorizontalAlign="Center" />
                                <FooterStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" Width="50px" />
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn AllowFiltering="false">
                                <FooterStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></FooterStyle>
                                <HeaderStyle BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="35px"></HeaderStyle>
                                <ItemStyle HorizontalAlign="Right" BorderColor="Gray" BorderWidth="1px" BorderStyle="Solid" Width="25px"></ItemStyle>
                                <HeaderTemplate>
                                    Attached Image
                                </HeaderTemplate>
                                <ItemTemplate>

                                    <asp:FileUpload ID="FileUpload1" runat="server" Width="70px" />
                                    <asp:Button ID="BtnSaveImage" runat="server" Text="Save" Style="display: none; width: 70px" OnClick="BtnSaveImage_Click" />
                                    <br />
                                  <asp:LinkButton runat="server" ID="Lnbtn" OnClick="Lnbtn_Click1" >View</asp:LinkButton>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                        </Columns>
                        <PagerStyle Mode="NextPrevAndNumeric"></PagerStyle>
                        <HeaderStyle Font-Bold="true" VerticalAlign="Middle" HorizontalAlign="Left" />
                        <ItemStyle VerticalAlign="Middle" HorizontalAlign="Right" />
                    </MasterTableView>
                    <GroupingSettings CaseSensitive="False" />
                    <ClientSettings>
                        <Selecting AllowRowSelect="false" />
                    </ClientSettings>
                    <FilterMenu EnableTheming="True" Skin="Telerik">
                        <CollapseAnimation Duration="200" Type="OutQuint" />
                    </FilterMenu>
                    <HeaderContextMenu Skin="Office2007" EnableTheming="True">
                        <CollapseAnimation Type="OutQuint" Duration="200"></CollapseAnimation>
                    </HeaderContextMenu>
                </telerik:RadGrid>
            </div>
        </td>
    </tr>
    <tr>
        <td colspan="2" style="text-align: right">
            <asp:Button ID="BtnSave" runat="server" OnClick="BtnSave_Click" Text="Update Rate" Visible="False" CssClass="Button" />
        </td>
    </tr>
</table>

<asp:HiddenField ID="HStFabAccSumary" runat="server" />
<asp:HiddenField ID="HMaterialInventory" runat="server" />


