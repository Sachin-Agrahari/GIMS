<%@ Control Language="C#" AutoEventWireup="true" Inherits="ExportOrder_Report_LeftOverMarking_LeftOverEntry_UC" EnableViewState="true" CodeBehind="LeftOverEntry_UC.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<script src="../../../JS/CommnUserControl/jquery-1.7.2.js"></script>

<style type="text/css">
    .dis {
        display: normal;
        background-color: #e8dfdf;
    }

    .Hide {
        display: none;
    }

    .NumericFields {
        text-align: right;
        font-family: Calibri;
        font-size: 12px;
    }

    .DropDown {
        font-family: Calibri;
        font-size: 12px;
    }

    .Button {
        background-color: #2FBDF1;
        border: 1px solid #0DA9D0;
    }

    .FieldHeading {
        font-family: Calibri;
        font-size: 12px;
        font-weight: bold;
    }

    .GridBorderRounded {
        border-radius: 8px;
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

    .auto-style1 {
        font-family: Calibri;
        font-size: 12px;
        font-weight: bold;
        height: 24px;
    }
</style>


<script language="javascript" type="text/javascript">





    function validateMaxprodIssue() {

        var LblStockAmount = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

        var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>');
        var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>');
        var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>');
        var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>');
        var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>');
        var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>');
        var HcheckMaxQty = document.getElementById('<%=HcheckMaxQty.ClientID%>');
        var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>');

        var DivReusableGRN = document.getElementById('<%=DivReusableGRN.ClientID%>');
        var DivReusableGRNHead = document.getElementById('<%=DivReusableGRNHead.ClientID%>');

        var DivHeadWithoutPO = document.getElementById('<%=DivHeadWithoutPO.ClientID%>');
        var DivGRIDWithoutPO = document.getElementById('<%=DivGRIDWithoutPO.ClientID%>');

        var Divrequision = document.getElementById('<%=Divrequision.ClientID%>');
        var Div_WithPO = document.getElementById('<%=Div_WithPO.ClientID%>');
        var Div_FreshQty = document.getElementById('<%=Div_FreshQty.ClientID%>');

        var Total = 0;

        if (txtIssueQty.value != '') {
            Total = txtIssueQty.value;
        }

        if (TxtQtyWithPO.value != '') {
            Total = eval(Total) + eval(TxtQtyWithPO.value);
        }

        if (TxtReqBreakQty.value != '') {
            Total = eval(Total) + eval(TxtReqBreakQty.value);
        }
        if (TxtQtyWithoutPO.value != '') {
            Total = eval(Total) + eval(TxtQtyWithoutPO.value);
        }

        if (TxtTrfGRN.value != '') {
            Total = eval(Total) + eval(TxtTrfGRN.value);
        }

        if (TxtTransferReusable.value != '') {
            Total = eval(Total) + eval(TxtTransferReusable.value);
        }
        if (txtDeadLock.value != '') {
            Total = eval(Total) + eval(txtDeadLock.value);
        }

        if (parseFloat(LblStockAmount) < parseFloat(Total)) {
            alert("Maximum Qty overflow  production Existing Qty is " + LblStockAmount);
            HcheckMaxQty.value = 1;
            txtIssueQty.value = '';
            TxtQtyWithPO.value = '';
            TxtQtyWithoutPO.value = '';
            TxtTrfGRN.value = '';
            TxtTransferReusable.value = '';
            txtDeadLock.value = '';
            TxtReqBreakQty.value = '';
            DivReusableGRN.className = "Hide";
            DivReusableGRNHead.className = "Hide";
            DivHeadWithoutPO.className = "Hide";
            DivGRIDWithoutPO.className = "Hide";
            Divrequision.className = "Hide";
            Div_WithPO.className = "Hide";
            Div_FreshQty.className = "Hide";

            <%--  var tot2 = document.getElementById('<%=HcountGrid2.ClientID%>').value;
        for (var j = 0; j < parseInt(tot2) ; j++) {
            var arrTxtEnteredQty = document.getElementById(arrTxtEnteredQty[j]);
            arrTxtEnteredQty.value = "";
        }--%>

   <%--     var tot1 = document.getElementById('<%=HcountGrid.ClientID%>').value;
        for (var i = 0; i < parseInt(tot1) ; i++) {
            var objReusableQty = document.getElementById(arrTxtReusableQty[i]);
            objReusableQty.value = "";

        }--%>

        }
        else {
            HcheckMaxQty.value = 0;
        }
    }

    function displayFreshIssue() {
        var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>');
        var Div_FreshQty = document.getElementById('<%=Div_FreshQty.ClientID%>');
        var LblBalQty = document.getElementById('<%=LblBalQty.ClientID%>');


        if (txtIssueQty.value != "") {
            Div_FreshQty.className = "dis";
        }
        else {
            Div_FreshQty.className = "Hide";
        }

    }

    function displayWithPO() {
        var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>');
        var Div_WithPO = document.getElementById('<%=Div_WithPO.ClientID%>');
        if (TxtQtyWithPO.value != "") {
            Div_WithPO.className = "dis";
        }
        else {
            Div_WithPO.className = "Hide";
        }
    }

    function displayRequision() {
        var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>');
        var Divrequision = document.getElementById('<%=Divrequision.ClientID%>');
        if (TxtReqBreakQty.value != "") {
            Divrequision.className = "dis";
        }
        else {
            Divrequision.className = "Hide";
        }
    }



    function displayWithoutPO() {
        var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>');
        var DivHeadWithoutPO = document.getElementById('<%=DivHeadWithoutPO.ClientID%>');
        var DivGRIDWithoutPO = document.getElementById('<%=DivGRIDWithoutPO.ClientID%>');
        var HBalQty2 = document.getElementById('<%=HBalQty2.ClientID%>');

        if (parseFloat(TxtQtyWithoutPO.value) <= parseFloat(HBalQty2.value) || parseFloat(HBalQty2.value) == 0) {

            if (TxtQtyWithoutPO.value != "") {
                DivHeadWithoutPO.className = "dis";
                DivGRIDWithoutPO.className = "dis";
            }
            else {
                DivHeadWithoutPO.className = "Hide";
                DivGRIDWithoutPO.className = "Hide";
            }
        }

        else {
            alert("Total transfer can not be more than Entered reusable transfer");
        }
    }


    function displayReusable() {
        var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>');
        var DivReusableGRN = document.getElementById('<%=DivReusableGRN.ClientID%>');
        var DivReusableGRNHead = document.getElementById('<%=DivReusableGRNHead.ClientID%>');
        var HBalQty = document.getElementById('<%=HBalQty.ClientID%>');

        if (parseFloat(TxtTrfGRN.value) <= parseFloat(HBalQty.value) || parseFloat(HBalQty.value) == 0) {

            if (TxtTrfGRN.value != "") {
                DivReusableGRN.className = "dis";
                DivReusableGRNHead.className = "dis";

            }
            else {
                DivReusableGRN.className = "Hide";
                DivReusableGRNHead.className = "Hide";
            }
        }
        else {
            alert("Total transfer can not be more than Entered reusable transfer");
        }
    }

    function disable(el) {
        window.close();
        if (window.opener && !window.opener.closed) {
            window.opener.location.reload();
        }
        var BtnSave = document.getElementById('<%=BtnSave.ClientID%>');
        BtnSave.hidden = true;
        //window.opener.parent.location.reload();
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


    function displayAssorted() {
        var TxtAssortedQty = document.getElementById('<%=TxtAssortedQty.ClientID%>');
        var DivAssortedContent = document.getElementById('<%=DivAssortedContent.ClientID%>');

        if (TxtAssortedQty.value != "") {
            DivAssortedContent.className = "dis";
        }
        else {
            DivAssortedContent.className = "Hide";
        }
    }


</script>

<telerik:RadCodeBlock ID="RadCodeBlock" runat="server">

    <script language="javascript" type="text/javascript">


        function CheckValidData(sender, args) {
            var tot = document.getElementById('<%=HcountGrid.ClientID%>').value;
            var HBalQty = document.getElementById('<%=HBalQty.ClientID%>');

            var Total = 0;
            for (var i = 0; i < parseInt(tot); i++) {
                var objReusableQty = document.getElementById(arrTxtReusableQty[i]);
                if (objReusableQty.value != "") {
                    Total = Total + parseFloat(objReusableQty.value);
                }
            }

            var BalQty = document.getElementById(arrLblBalanceQty[sender]).innerHTML;
            var EnterdQty = document.getElementById(arrTxtReusableQty[sender]);
            if (parseFloat(BalQty) < parseFloat(EnterdQty.value)) {
                alert("Can not enter more than bal Qty");
                EnterdQty.value = "";
                return;
            }

            var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>');
            TxtTrfGRN.value = Total;
            HBalQty.value = Total;
            // alert(Total);
            validateMaxprodIssue();
            var HcheckMaxQty = document.getElementById('<%=HcheckMaxQty.ClientID%>');
            if (HcheckMaxQty.value == 1) {
                for (var i = 0; i < parseInt(tot); i++) {
                    var objReusableQty = document.getElementById(arrTxtReusableQty[i]);
                    objReusableQty.value = "";
                }

                for (var i = 0; i < parseInt(tot); i++) {
                    var objSecondGridQty = document.getElementById(arrTxtEnteredQty[i]);
                    objSecondGridQty.value = "";

                }
            }

        }



        function CheckValidData2(sender, args) {
            var tot = document.getElementById('<%=HcountGrid2.ClientID%>').value;
            var HBalQty2 = document.getElementById('<%=HBalQty2.ClientID%>');

            var GetCurrKeyNumber = document.getElementById(arrKeyNumber[sender]);
            var CurrTxtQty = document.getElementById(arrTxtEnteredQty[sender]);
            if (GetCurrKeyNumber.value.trim().toUpperCase() == "-SELECT-") {
                alert("Please select key Number");
                CurrTxtQty.value = "";
                return;
            }



            var Total = 0;
            for (var i = 0; i < parseInt(tot); i++) {
                var objSecondGridQty = document.getElementById(arrTxtEnteredQty[i]);
                if (objSecondGridQty.value != "") {
                    Total = Total + parseFloat(objSecondGridQty.value);
                }
            }

            var SelEnterdQty = document.getElementById(arrTxtEnteredQty[sender]);
            var SelBalQty = document.getElementById(arrLblWPOBalQty[sender]).innerHTML;
            var SelQty = document.getElementById(arrLblQty[sender]).innerHTML;

            if (parseFloat(SelBalQty) > parseFloat(SelQty)) {

                if (parseFloat(SelEnterdQty.value) > parseFloat(SelQty)) {
                    alert("Can not enter more than bal Qty");
                    SelEnterdQty.value = "";
                    return;
                }

            }
            else {
                if (parseFloat(SelEnterdQty.value) > parseFloat(SelBalQty)) {
                    alert("Can not enter more than bal Qty");
                    SelEnterdQty.value = "";
                    return;
                }
            }

            var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>');
            TxtQtyWithoutPO.value = Total;
            HBalQty2.value = Total;
            // alert(Total);
            validateMaxprodIssue();

            var HcheckMaxQty = document.getElementById('<%=HcheckMaxQty.ClientID%>');
            if (HcheckMaxQty.value == 1) {
                for (var i = 0; i < parseInt(tot); i++) {
                    var objReusableQty = document.getElementById(arrTxtReusableQty[i]);
                    objReusableQty.value = "";
                }

                for (var i = 0; i < parseInt(tot); i++) {
                    var objSecondGridQty = document.getElementById(arrTxtEnteredQty[i]);
                    objSecondGridQty.value = "";

                }
            }
        }

        var UpdatePanel1 = '<%=UpdateStyle.ClientID%>';


        function FocusFress() {

            var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;

            if (txtIssueQty != "0" && txtIssueQty != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;
                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;
                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;
                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;
                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;
                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=txtIssueQty.ClientID%>').value = bal;
            }
        }

        function FocusAllocateToOther() {

            var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;

            if (TxtQtyWithPO != "0" && TxtQtyWithPO != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;

                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;
                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;
                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;
                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;
                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=TxtQtyWithPO.ClientID%>').value = bal;
            }

        }
        function FocusReqBreakQty() {

            var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;

            if (TxtReqBreakQty != "0" && TxtReqBreakQty != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;
                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;

                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;
                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;
                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;
                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=TxtReqBreakQty.ClientID%>').value = bal;
            }

        }
        function FocusQtyWithoutPO() {

            var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;

            if (TxtQtyWithoutPO != "0" && TxtQtyWithoutPO != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;
                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;
                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;

                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;
                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;
                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value = bal;
            }

        }
        function FocusTrfGRN() {

            var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;

            if (TxtTrfGRN != "0" && TxtTrfGRN != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;
                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;
                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;
                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;

                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;
                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=TxtTrfGRN.ClientID%>').value = bal;
            }
        }
        function FocusTransferReusable() {

            var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;

            if (TxtTransferReusable != "0" && TxtTransferReusable != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;
                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;
                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;
                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;
                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;

                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=TxtTransferReusable.ClientID%>').value = bal;
            }
        }
        function FocusSurplus() {

            var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;
            if (txtSurplus != "0" && txtSurplus != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;
                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;
                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;
                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;
                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;
                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;

                var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=txtSurplus.ClientID%>').value = bal;
            }
        }
        function FocusDedStock() {

            var txtDeadLock = document.getElementById('<%=txtDeadLock.ClientID%>').value;
            if (txtDeadLock != "0" && txtDeadLock != "") {
                return
            }
            else {
                var MainQty = document.getElementById('<%=LblBalQty.ClientID%>').innerHTML;

                var txtIssueQty = document.getElementById('<%=txtIssueQty.ClientID%>').value;
                var TxtQtyWithPO = document.getElementById('<%=TxtQtyWithPO.ClientID%>').value;
                var TxtReqBreakQty = document.getElementById('<%=TxtReqBreakQty.ClientID%>').value;
                var TxtQtyWithoutPO = document.getElementById('<%=TxtQtyWithoutPO.ClientID%>').value;
                var TxtTrfGRN = document.getElementById('<%=TxtTrfGRN.ClientID%>').value;
                var TxtTransferReusable = document.getElementById('<%=TxtTransferReusable.ClientID%>').value;
                var txtSurplus = document.getElementById('<%=txtSurplus.ClientID%>').value;

                var bal = parseFloat(MainQty) - (parseFloat(txtIssueQty == "" ? "0" : txtIssueQty)
                    + parseFloat(TxtQtyWithPO == "" ? "0" : TxtQtyWithPO) + parseFloat(TxtReqBreakQty == "" ? "0" : TxtReqBreakQty)
                    + parseFloat(TxtQtyWithoutPO == "" ? "0" : TxtQtyWithoutPO) + parseFloat(TxtTrfGRN == "" ? "0" : TxtTrfGRN)
                    + parseFloat(TxtTransferReusable == "" ? "0" : TxtTransferReusable) + parseFloat(txtSurplus == "" ? "0" : txtSurplus)
                    + parseFloat(txtDeadLock == "" ? "0" : txtDeadLock));
                document.getElementById('<%=txtDeadLock.ClientID%>').value = bal;
            }
        }


        function CheckAlreadyselect(sender) {
            if (UpdatePanel1 != null) {
                __doPostBack(UpdatePanel1, '');


                var tot = document.getElementById('<%=HcountGrid2.ClientID%>').value;

                var GetSelctedKey = document.getElementById(arrKeyNumber[sender]);
                var GetBAlQty = document.getElementById(arrLblWPOBalQty[sender]);

                for (var i = 0; i < parseInt(tot); i++) {
                    for (var j = 0; j < parseInt(tot); j++) {
                        if (j != sender) {
                            var objKeyNumber = document.getElementById(arrKeyNumber[j]);
                            if ((GetSelctedKey.value == objKeyNumber.value && i != 0) && objKeyNumber.value.trim().toUpperCase() != "-SELECT-") {
                                alert("This Key Number already selected please select another one");
                                GetBAlQty.innerText = 0;
                                return;
                            }

                        }
                    }
                }
            }

        }


    </script>

</telerik:RadCodeBlock>

<%--<asp:UpdateProgress ID="UpdateProgress1" DisplayAfter="10"
    runat="server" AssociatedUpdatePanelID="update1">
    <ProgressTemplate>
        <div class="divWaiting">
            <asp:Image ID="imgWait" runat="server"
                ImageAlign="Middle" ImageUrl="~/TandAapproval/images/loading123.gif" />
        </div>
    </ProgressTemplate>
</asp:UpdateProgress>--%>
<asp:UpdatePanel ID="update1" runat="server">
    <%--  <Triggers>
        <asp:AsyncPostBackTrigger ControlID="BtnSave" />
        
    </Triggers>--%>
    <ContentTemplate>

        <asp:HiddenField ID="HcheckMaxQty" runat="server" />
        <asp:HiddenField ID="HcountGrid" runat="server" />
        <asp:HiddenField ID="HcountGrid2" runat="server" />
        <asp:HiddenField ID="HBalQty2" runat="server" Value="0" />
        <asp:HiddenField ID="HBalQty" runat="server" Value="0" />
        <asp:HiddenField ID="Hkey_Number" runat="server" />
        <asp:HiddenField ID="HMatid" runat="server" />
        <asp:HiddenField ID="HPrintID" runat="server" />
        <asp:HiddenField ID="HcolourID" runat="server" />
        <asp:HiddenField ID="HQualityID" runat="server" />
        <asp:HiddenField ID="Hunit" runat="server" />
        <asp:HiddenField ID="Himport" runat="server" />
        <asp:HiddenField ID="HType" runat="server" />
        <asp:HiddenField ID="HSize" runat="server" />
        <asp:HiddenField ID="HProcess" runat="server" />
        <asp:HiddenField ID="HMatType" runat="server" />
        <asp:HiddenField ID="HDataID" runat="server" />

        <table style="width: 620px">
            <tr>
                <td class="FieldHeading">Material : 
            <asp:Label ID="LblItem" runat="server"></asp:Label>
                    <br />
                    Process:
            <asp:Label ID="LblProcess" runat="server"></asp:Label>
                </td>
                <td class="FieldHeading" style="vertical-align: top">
                    <asp:Label ID="LblWithFab" runat="server"></asp:Label>


                    Required :   
            <asp:Label ID="LblReq_Raised" runat="server"></asp:Label>
                    <br />
                    <br />
                    Issue :
            <asp:Label ID="LblAct_Iss_Qty" runat="server"></asp:Label>
                    <br />
                    <div id="DvWidth" runat="server">
                        Width:
                        <asp:DropDownList runat="server" ID="DDLWidth"></asp:DropDownList><br />
                    </div>
                </td>
                <td style="vertical-align: top" class="FieldHeading">Received :
            <asp:Label ID="LblAct_Grn_Qty" runat="server"></asp:Label>
                    <br />
                    <br />
                    Bal :
                                    <asp:Label ID="LblBalQty" runat="server" Text='<%#Eval("Act_LeftOver") %>'>  </asp:Label>

                </td>
                <td style="text-align: right"></td>
            </tr>
            <tr>
                <td class="FieldHeading">Premises
                    <asp:DropDownList ID="DDLStockPremises" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DDLStockPremises_SelectedIndexChanged" OnTextChanged="DDlKeyStyle_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td class="FieldHeading" style="vertical-align: top">Style
                    <asp:DropDownList ID="DDlKeyStyle" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DDlKeyStyle_SelectedIndexChanged" OnTextChanged="DDlKeyStyle_SelectedIndexChanged">
                    </asp:DropDownList>
                </td>
                <td class="FieldHeading" style="vertical-align: top">
                    <asp:Button ID="BtnFabricDetail" runat="server" Text="Fabric Detail" CssClass="Button" Visible="false" OnClick="BtnFabricDetail_Click" />
                </td>
                <td style="text-align: right">&nbsp;</td>
            </tr>
            <tr>
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>
            <%--<tr id="TRFreshIssueHead" runat="server" visible="false">
                <td class="FieldHeading">Fresh Issue in same Style :                                       
           
                                            
                </td>
                <td style="text-align: left" colspan="3">
                    <asp:TextBox ID="txtIssueQty" runat="server" Width="40px" CssClass="NumericFields" onfocus="FocusFress()"  OnClientClick="ShowStyles(1);"   onkeyUp="displayFreshIssue();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                    &nbsp;</td>
            </tr>--%>
            <tr id="TRFreshIssueData" runat="server" visible="true">

                <td colspan="4">
                    <div id="Div_FreshQty" runat="server">
                        <table>
                            <tr id="TR4" runat="server" >
                                <td class="FieldHeading" colspan="2">Fresh Issue in same Style :                                       
           
                                            
                                </td>
                            </tr>
                            <tr>
                                <td class="FieldHeading" style="width:150px;" >Party Name : </td>
                                <td>
                                    <asp:DropDownList ID="ddPartyName" runat="server" Width="400px" CssClass="DropDown">
                                        <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </td> 
                            </tr>
                            <tr id="TRFreshIssueHead" runat="server" visible="false">
                                <td class="FieldHeading">Qty :                                       
           
                                            
                                </td>
                                <td style="text-align: left">
                                    <asp:TextBox ID="txtIssueQty" runat="server" Width="40px" CssClass="NumericFields" onfocus="FocusFress()" OnClientClick="ShowStyles(1);" onkeyUp="displayFreshIssue();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                                    &nbsp;</td>
                            </tr>
                            <tr id="TR3" runat="server">
                                <td class="FieldHeading">Remark :
                                </td>
                                <td>
                                    <asp:TextBox ID="txtRemark" runat="server" Width="200px" TextMode="MultiLine" Height="60px" Style="resize: none"></asp:TextBox>
                                </td>
                            </tr>
                        </table>
                    </div>


                </td>
            </tr>
            <tr id="TRFreshHR" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>
            <tr id="TRGRNWITHPOHead" runat="server" visible="false">

                <td class="FieldHeading">Allocate to other style
                                    <br />
                    (By Split GRN + PO): 
                    <%--(GRN with PO): --%>
              

                </td>
                <td>

                    <asp:TextBox ID="TxtQtyWithPO" runat="server" Width="40px" onfocus="FocusAllocateToOther()" CssClass="NumericFields" onkeyUp="displayWithPO();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                </td>
                <td class="auto-style1" colspan="2">&nbsp;<div id="Div_WithPO" runat="server" class="Hide">

                    <table>
                        <tr>
                            <td class="FieldHeading">Buyer&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; :
                                                            <br />

                                Style&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; :
                                                            <br />


                                Key Number&nbsp; : </td>
                            <td>


                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>

                                        <asp:DropDownList ID="ddBuyer" runat="server" Width="160px" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="ddBuyer_SelectedIndexChanged">
                                            <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>

                                        <br />

                                        <asp:DropDownList ID="ddStyle" runat="server" Width="160px" CssClass="DropDown" AutoPostBack="true" OnSelectedIndexChanged="ddStyle_SelectedIndexChanged">
                                            <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                        <br />

                                        <asp:DropDownList ID="ddKeyNumber" runat="server" Width="160px" CssClass="DropDown">
                                            <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                        </asp:DropDownList>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </td>
                        </tr>
                    </table>
                </div>

                </td>

            </tr>
            <tr id="TRGRnBreakLine" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>

            <tr>
                <td class="FieldHeading" id="TRGRnBreak" runat="server" visible="false">Transfer Qty to other Style 
                                    <br />
                    <asp:RadioButtonList ID="RdBtnList" runat="server" RepeatDirection="Horizontal" AutoPostBack="true" OnSelectedIndexChanged="RdBtnList_SelectedIndexChanged">
                        <asp:ListItem Text="(Req + PO + GRN)" Value="1" Selected="True"> </asp:ListItem>
                        <asp:ListItem Text="(PO + GRN)" Value="2"> </asp:ListItem>
                    </asp:RadioButtonList>

                </td>
                <td>
                    <asp:TextBox ID="TxtReqBreakQty" runat="server" Width="40px" onfocus="FocusReqBreakQty()" CssClass="NumericFields" onkeyUp="displayRequision();" Style="resize: none" onkeypress="return restrictInput(this, event, integerOnly);" Visible="false"></asp:TextBox>
                </td>
                <td></td>
            </tr>

            <tr>
                <td colspan="3">

                    <div id="Divrequision" runat="server" class="Hide">
                        <%--class="Hide">--%>

                        <table>
                            <tr>
                                <td class="FieldHeading">Buyer
                                </td>
                                <td class="FieldHeading">Style
                                </td>
                                <td class="FieldHeading">Key Number
                                </td>
                                <td class="FieldHeading">Fabric</td>
                                <td class="FieldHeading">Print</td>
                                <td class="FieldHeading">Color</td>
                                <td class="FieldHeading">Quality</td>
                                <td class="FieldHeading">Process</td>
                                <td class="FieldHeading">
                                    <asp:Label ID="LblAllowedText" runat="server" Text="AllowedQty"></asp:Label>
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="DDLReqBuyer" />
                                        </Triggers>
                                        <ContentTemplate>

                                            <asp:DropDownList ID="DDLReqBuyer" runat="server" AutoPostBack="true" CssClass="DropDown" OnSelectedIndexChanged="DDLReqBuyer_SelectedIndexChanged" Width="80px">
                                                <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                            </asp:DropDownList>

                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="DDLReqStyle" />
                                        </Triggers>
                                        <ContentTemplate>
                                            <asp:DropDownList ID="DDLReqStyle" runat="server" AutoPostBack="true" CssClass="DropDown" OnSelectedIndexChanged="DDLReqStyle_SelectedIndexChanged" Width="80px">
                                                <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                                        <Triggers>
                                            <asp:PostBackTrigger ControlID="DDLReqKey_No" />
                                        </Triggers>
                                        <ContentTemplate>
                                            <asp:DropDownList ID="DDLReqKey_No" runat="server" AutoPostBack="true" CssClass="DropDown" OnSelectedIndexChanged="DDLReqKey_No_SelectedIndexChanged" Width="80px">
                                                <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">

                                        <ContentTemplate>
                                            <asp:DropDownList ID="DDLFabric" runat="server" AutoPostBack="true" CssClass="DropDown" Width="60px" OnSelectedIndexChanged="DDLFabric_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>

                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel6" runat="server">

                                        <ContentTemplate>
                                            <asp:DropDownList ID="DDLPrint" runat="server" AutoPostBack="true" CssClass="DropDown" Width="60px" OnSelectedIndexChanged="DDLPrint_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:UpdatePanel ID="UpdatePanel7" runat="server">
                                        <ContentTemplate>
                                            <asp:DropDownList ID="DDLColor" runat="server" AutoPostBack="true" CssClass="DropDown" Width="60px" OnSelectedIndexChanged="DDLColor_SelectedIndexChanged">
                                                <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                            </asp:DropDownList>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </td>
                                <td>
                                    <asp:DropDownList ID="DDLQuality" runat="server" CssClass="DropDown" Width="60px" AutoPostBack="True" OnSelectedIndexChanged="DDLQuality_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td>
                                    <asp:DropDownList ID="DDLProcess" runat="server" CssClass="DropDown" Width="60px" AutoPostBack="True" OnSelectedIndexChanged="DDLProcess_SelectedIndexChanged">
                                        <asp:ListItem Selected="True" Text="- Select -" Value="0"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td style="text-align: right">
                                    <asp:Label ID="LblallowedValue" runat="server" Style="font-family: Calibri; font-size: 11px; color: red"></asp:Label>
                                </td>
                            </tr>



                        </table>
                    </div>


                    </div>
                </td>
            </tr>

            <tr id="TRGRNWITHPOHR" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>
            <tr id="TRGRNWITHOUTPOHead" runat="server" visible="false">

                <td class="FieldHeading">Allocate to Other style (Only GRN Break)                             
                </td>
                <td class="auto-style1">

                    <asp:TextBox ID="TxtQtyWithoutPO" runat="server" onfocus="FocusQtyWithoutPO()" Width="40px" CssClass="NumericFields" onKeyUp="displayWithoutPO();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>

                </td>

                <td class="FieldHeading" colspan="2"></td>

            </tr>
            <tr id="TRGRNWITHOUTPOHead1" runat="server" visible="false">
                <td class="FieldHeading" colspan="4">
                    <div id="DivHeadWithoutPO" runat="server" class="Hide" style="text-align: center">
                        Allocate to Other style                            
               
                    </div>
                </td>

            </tr>
            <tr id="TRGRNWITHOUTPOData" runat="server" visible="false">


                <td colspan="4">
                    <center>
                        <div id="DivGRIDWithoutPO" runat="server" class="Hide">
                            <asp:UpdatePanel ID="UpdateStyle" runat="server">
                                <ContentTemplate>

                                    <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="RDWithoutPO" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
                                        Skin="Office2007" Width="600px" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" ClientSettings-Scrolling-AllowScroll="true"
                                        ShowFooter="False" AllowAutomaticUpdates="True" AllowFilteringByColumn="False" OnItemCreated="RDWithoutPO_ItemCreated" OnItemDataBound="RDWithoutPO_ItemDataBound" CssClass="GridBorderRounded">

                                        <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric"
                                            PagerStyle-Position="Bottom" AllowMultiColumnSorting="true">
                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px"></HeaderStyle>
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Vendor" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="220px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblVendor" runat="server" Text='<%#Eval("VendorName") %>'></asp:Label>
                                                        <asp:HiddenField ID="HVendor" runat="server" Value='<%#Eval("Vendor") %>' />
                                                        <asp:HiddenField ID="HTableID" runat="server" Value='<%#Eval("id") %>' />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>


                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="GRN No" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblGRNNo" runat="server" Text='<%#Eval("Grn_No") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Qty" ItemStyle-HorizontalAlign="right" ItemStyle-Width="50px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblQty" runat="server" Text='<%#Eval("Qty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Buyer" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="80px">
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="DDLBuyer" runat="server" Width="80px" CssClass="DropDown"></asp:DropDownList>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Style" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100px">
                                                    <ItemTemplate>

                                                        <asp:DropDownList ID="DDLStyle" runat="server" Width="100px" CssClass="DropDown" AutoPostBack="true" OnTextChanged="DDLStyle_TextChanged"></asp:DropDownList>

                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="KeyNumber" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="70px">
                                                    <ItemTemplate>

                                                        <asp:DropDownList ID="DDLKey_Number" runat="server" Width="70px" CssClass="DropDown" AutoPostBack="true" OnTextChanged="DDLKey_Number_TextChanged"></asp:DropDownList>

                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Req. Qty" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="30px">
                                                    <ItemTemplate>
                                                        <asp:Label ID="LblWPOBalQty" runat="server"></asp:Label>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="30px">
                                                    <ItemTemplate>
                                                        <asp:TextBox ID="TxtEnteredQty" runat="server" Width="25px" CssClass="NumericFields" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                                    </ItemTemplate>
                                                    <ItemStyle HorizontalAlign="Right" />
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
                                </ContentTemplate>

                            </asp:UpdatePanel>
                        </div>
                    </center>
                </td>

            </tr>


            <tr id="TRGRNWITHOUTPOHR" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>
            <tr id="TRReusableHead" runat="server" visible="false">

                <td class="auto-style1">Reusable Transfer to other style </td>
                <td class="auto-style1">

                    <asp:TextBox ID="TxtTrfGRN" runat="server" Width="40px" onfocus="FocusTrfGRN()" CssClass="NumericFields" onkeyup="displayReusable();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>

                </td>
                <td class="auto-style1" colspan="2"></td>
            </tr>
            <tr id="TRReusableHead1" runat="server" visible="false">
                <td class="FieldHeading" colspan="4">
                    <div id="DivReusableGRNHead" runat="server" class="Hide" style="text-align: center">
                        Total Transfer Quantity       
                
                    </div>
                </td>
            </tr>
            <tr id="TRReusableData" runat="server" visible="false">
                <td colspan="4">
                    <center>
                        <div id="DivReusableGRN" runat="server" class="Hide">
                            <telerik:RadGrid GroupingSettings-CaseSensitive="false" ID="GVReuTransferOther" runat="server" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray"
                                Skin="Office2007" Width="400px" Height="300px" GridLines="None" AutoGenerateColumns="False" AllowSorting="false" AllowPaging="false" ClientSettings-Scrolling-AllowScroll="true"
                                ShowFooter="False" AllowAutomaticUpdates="True" AllowFilteringByColumn="False" OnItemCreated="GVReuTransferOther_ItemCreated" CssClass="GridBorderRounded">

                                <MasterTableView CommandItemDisplay="None" AutoGenerateColumns="False" GroupLoadMode="Server" PagerStyle-Mode="NextPrevAndNumeric"
                                    PagerStyle-Position="Bottom" AllowMultiColumnSorting="true">
                                    <RowIndicatorColumn>
                                        <HeaderStyle Width="20px"></HeaderStyle>
                                    </RowIndicatorColumn>
                                    <ExpandCollapseColumn>
                                        <HeaderStyle Width="20px"></HeaderStyle>
                                    </ExpandCollapseColumn>
                                    <Columns>
                                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Req No." ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblReq_no" runat="server" Text='<%#Eval("Req_no") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Buyer" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBuyer" runat="server" Text='<%#Eval("Buyer") %>'></asp:Label>
                                                <asp:HiddenField ID="HBuyerId" runat="server" Value='<%#Eval("BuyerID") %>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Style" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="150px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblStyle" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                                <asp:HiddenField ID="HStyleId" runat="server" Value='<%#Eval("StyleID") %>' />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Key Number" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="30px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblKey_Number" runat="server" Text='<%#Eval("Key_Number") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>


                                        <telerik:GridTemplateColumn AllowFiltering="false" HeaderText="Balance" ItemStyle-HorizontalAlign="Right" ItemStyle-Width="40px">
                                            <ItemTemplate>
                                                <asp:Label ID="LblBalanceQty" runat="server" Text='<%#Eval("BalanceQty") %>'></asp:Label>
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>


                                        <telerik:GridTemplateColumn AllowFiltering="false" ItemStyle-Width="30px" HeaderText="Reus. Qty">
                                            <ItemTemplate>
                                                <asp:TextBox ID="TxtReusableQty" runat="server" Width="25px" CssClass="NumericFields" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                                <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers, Custom" ValidChars="." TargetControlID="TxtReusableQty"></asp:FilteredTextBoxExtender>

                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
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
                    </center>
                </td>

            </tr>
            <tr id="TRreusableHR" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>
            <tr id="TRTransferReusableHead" runat="server" visible="false">

                <td class="FieldHeading">Transfer To Re-usable Only : </td>
                <td class="FieldHeading" colspan="3">
                    <table>
                        <tr>
                            <td>
                                <asp:TextBox ID="TxtTransferReusable" runat="server" Width="40px" onfocus="FocusTransferReusable()" CssClass="NumericFields" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                            </td>
                            <td>Remark :</td>
                            <td>
                                <asp:TextBox ID="txtRemarkReusable" runat="server" Width="180px" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>

            <tr id="TRTransferReusableHR" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>


            <tr id="TRIssueToAssortedHead" runat="server" visible="false">
                <td class="FieldHeading">Issue to Assorted :                                       
           
                                            
                </td>
                <td style="text-align: left" colspan="3">
                    <asp:TextBox ID="TxtAssortedQty" runat="server" Width="40px" onfocus="FocusAssortedQty()" CssClass="NumericFields" onkeyUp="displayAssorted();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                    &nbsp;</td>
            </tr>
            <tr id="TRIssueToAssortedContent" runat="server" visible="false">
                <td></td>
                <td colspan="3">
                    <div id="DivAssortedContent" runat="server" class="Hide">
                        <table>
                            <tr>
                                <td class="FieldHeading">Party Name : </td>
                                <td>
                                    <asp:DropDownList ID="DDLAssortedParty" runat="server" Width="130px" CssClass="DropDown">
                                        <asp:ListItem Text="- Select -" Value="0" Selected="True"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td class="FieldHeading">Remark :
                                </td>
                                <td>
                                    <asp:TextBox ID="TxtAssortedRemarks" runat="server" Width="100px" TextMode="MultiLine" Height="60px" Style="resize: none"></asp:TextBox>
                                </td>

                            </tr>

                        </table>
                    </div>


                </td>
            </tr>


            <tr id="TRIssueToAssorted" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>

            </tr>
            <tr id="TR2" runat="server" visible="false">

                <td class="auto-style1">Issue to Surplus </td>
                <td class="auto-style1">

                    <table>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtSurplus" runat="server" Width="40px" CssClass="NumericFields" onfocus="FocusSurplus()" onkeyup="displayReusable();" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                            </td>
                            <td class="FieldHeading">Remark :</td>
                            <td>
                                <asp:TextBox ID="TxtSurPlusRemarks" runat="server" Width="180px" Style="resize: none" /></td>
                        </tr>
                    </table>
                </td>
                <td class="auto-style1"></td>
                <td class="auto-style1"></td>
            </tr>

            <tr id="TR1" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>



            <tr id="TRDeadStockData" runat="server" visible="false">
                <td class="FieldHeading">Transfer to Dead stock : </td>
                <td class="auto-style1">
                    <table>
                        <tr>
                            <td>
                                <asp:TextBox ID="txtDeadLock" runat="server" Width="40px" CssClass="NumericFields" onfocus="FocusDedStock()" onkeypress="return restrictInput(this, event, integerOnly);" onchange="validateMaxprodIssue();"></asp:TextBox>
                            </td>
                            <td class="FieldHeading">Remark :</td>
                            <td>
                                <asp:TextBox ID="txtRemarkDead" runat="server" Width="180px" Style="resize: none" /></td>
                        </tr>
                    </table>

                </td>
                <td>&nbsp;</td>
                <td>&nbsp;</td>
            </tr>
            <tr id="TRDeadStockHR" runat="server" visible="false">
                <td class="auto-style2" colspan="4">
                    <hr />
                </td>
            </tr>
            <tr>
                <td colspan="4" style="text-align: center">
                    <%--<asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="Button" OnClick="BtnSave_Click" OnClientClick="parent.ajaxwin.close();" />--%>
                    <%--  <asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="Button" OnClick="BtnSave_Click" OnClientClick="disable();"  />--%>

                    <%--    <a href="#" class="hrefbtnCss" style="width: 200px; text-decoration: none;" onfocus="return CheckInput();"
                                            onunload="ajaxwinLeft=dhtmlwindow.open('ajaxbox<%#Eval("Srno") %>', 'iframe', '../../../TandAapproval/FabricDetails.aspx?UserControlID=1&KeyNumber=<%#Eval("KEY_NUMBER") %>&PrintID=&ColorID=&MaterialID=&Type=3',
                                                     'Left Over', 'width=1350px,height=800px,left=30px,top=30px,resize=0,scrolling=1'); return false"
                                            title="Left Over">--%>
                    <%--</a>--%>
                   

                </td>
            </tr>
        </table>
    </ContentTemplate>
</asp:UpdatePanel>
<%--OnClientClick="disable(this.parentNode);" --%>
<asp:Button ID="BtnSave" runat="server" Text="Save" CssClass="Button" OnClick="BtnSave_Click" />

