<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_New_Production_Order_Production_Order_Style_Wise_Entry_ProductionOrderStyleWiseEntry" Codebehind="ProductionOrderStyleWiseEntry.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<link href="../../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
<script src="../../../../windowfiles/dhtmlwindow.js"></script>
<link href="../../../../css/main.css" type="text/css" rel="stylesheet" />

<%--Validation--%>
<script type="text/javascript">
    function Validation(index) {

        var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txt_CurrentQty1");
        var lbl_S1 = row[index].findElement("lbl_S1");

        var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
        var lbl_S2 = row[index].findElement("lbl_S2");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty4 = row[index].findElement("txt_CurrentQty4");
        var lbl_S4 = row[index].findElement("lbl_S4");

        var txt_CurrentQty5 = row[index].findElement("txt_CurrentQty5");
        var lbl_S5 = row[index].findElement("lbl_S5");

        var txt_CurrentQty6 = row[index].findElement("txt_CurrentQty6");
        var lbl_S6 = row[index].findElement("lbl_S6");

        var txt_CurrentQty7 = row[index].findElement("txt_CurrentQty7");
        var lbl_S7 = row[index].findElement("lbl_S7");

        var txt_CurrentQty8 = row[index].findElement("txt_CurrentQty8");
        var lbl_S8 = row[index].findElement("lbl_S8");

        var txt_CurrentQty9 = row[index].findElement("txt_CurrentQty9");
        var lbl_S9 = row[index].findElement("lbl_S9");

        var txt_CurrentQty10 = row[index].findElement("txt_CurrentQty10");
        var lbl_S10 = row[index].findElement("lbl_S10");

        var txt_CurrentQty11 = row[index].findElement("txt_CurrentQty11");
        var lbl_S11 = row[index].findElement("lbl_S11");

        var txt_CurrentQty12 = row[index].findElement("txt_CurrentQty12");
        var lbl_S12 = row[index].findElement("lbl_S12");

        var txt_CurrentQty13 = row[index].findElement("txt_CurrentQty13");
        var lbl_S13 = row[index].findElement("lbl_S13");

        var txt_CurrentQty14 = row[index].findElement("txt_CurrentQty14");
        var lbl_S14 = row[index].findElement("lbl_S14");

        var txt_CurrentQty15 = row[index].findElement("txt_CurrentQty15");
        var lbl_S15 = row[index].findElement("lbl_S15");
        var chkselect = row[index].findElement("chkselect");


        //if (txt_CurrentQty1.value != '0') {
        //    txt_CurrentQty1.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty1.className = "textbox";
        //}

        //if (txt_CurrentQty2.value != '0') {
        //    txt_CurrentQty2.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty2.className = "textbox";
        //}

        //if (txt_CurrentQty3.value != '0') {
        //    txt_CurrentQty3.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty3.className = "textbox";
        //}

        //if (txt_CurrentQty4.value != '0') {
        //    txt_CurrentQty4.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty4.className = "textbox";
        //}

        //if (txt_CurrentQty5.value != '0') {
        //    txt_CurrentQty5.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty5.className = "textbox";
        //}

        //if (txt_CurrentQty6.value != '0') {
        //    txt_CurrentQty6.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty6.className = "textbox";
        //}

        //if (txt_CurrentQty7.value != '0') {
        //    txt_CurrentQty7.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty7.className = "textbox";
        //}

        //if (txt_CurrentQty8.value != '0') {
        //    txt_CurrentQty8.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty8.className = "textbox";
        //}

        //if (txt_CurrentQty9.value != '0') {
        //    txt_CurrentQty9.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty9.className = "textbox";
        //}

        //if (txt_CurrentQty10.value != '0') {
        //    txt_CurrentQty10.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty10.className = "textbox";
        //}

        //if (txt_CurrentQty11.value != '0') {
        //    txt_CurrentQty11.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty11.className = "textbox";
        //}

        //if (txt_CurrentQty12.value != '0') {
        //    txt_CurrentQty12.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty12.className = "textbox";
        //}

        //if (txt_CurrentQty13.value != '0') {
        //    txt_CurrentQty13.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty13.className = "textbox";
        //}

        //if (txt_CurrentQty14.value != '0') {
        //    txt_CurrentQty14.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty14.className = "textbox";
        //}

        //if (txt_CurrentQty15.value != '0') {
        //    txt_CurrentQty15.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty15.className = "textbox";
        //}



        if (parseInt(lbl_S1.innerHTML) < parseInt(txt_CurrentQty1.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty1.value = lbl_S1.innerHTML;
        }
        else if (parseInt(lbl_S2.innerHTML) < parseInt(txt_CurrentQty2.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty2.value = lbl_S2.innerHTML;
        }
        else if (parseInt(lbl_S3.innerHTML) < parseInt(txt_CurrentQty3.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty3.value = lbl_S3.innerHTML;
        }
        else if (parseInt(lbl_S4.innerHTML) < parseInt(txt_CurrentQty4.value)) {
            alert("Current Qty should be less then or equal to Balance .");
            txt_CurrentQty4.value = lbl_S4.innerHTML;
        }
        else if (parseInt(lbl_S5.innerHTML) < parseInt(txt_CurrentQty5.value)) {
            alert("Current Qty should be less then or equal to Balance .");
            txt_CurrentQty5.value = lbl_S5.innerHTML;
        }
        else if (parseInt(lbl_S6.innerHTML) < parseInt(txt_CurrentQty6.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty6.value = lbl_S6.innerHTML;
        }
        else if (parseInt(lbl_S7.innerHTML) < parseInt(txt_CurrentQty7.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty7.value = lbl_S7.innerHTML;
        }
        else if (parseInt(lbl_S8.innerHTML) < parseInt(txt_CurrentQty8.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty8.value = lbl_S8.innerHTML;
        }
        else if (parseInt(lbl_S9.innerHTML) < parseInt(txt_CurrentQty9.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty9.value = lbl_S9.innerHTML;
        }
        else if (parseInt(lbl_S10.innerHTML) < parseInt(txt_CurrentQty10.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty10.value = lbl_S10.innerHTML;
        }
        else if (parseInt(lbl_S11.innerHTML) < parseInt(txt_CurrentQty11.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty11.value = lbl_S11.innerHTML;
        }
        else if (parseInt(lbl_S12.innerHTML) < parseInt(txt_CurrentQty12.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty12.value = lbl_S12.innerHTML;
        }
        else if (parseInt(lbl_S13.innerHTML) < parseInt(txt_CurrentQty13.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty13.value = lbl_S13.innerHTML;
        }
        else if (parseInt(lbl_S14.innerHTML) < parseInt(txt_CurrentQty14.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty14.value = lbl_S14.innerHTML;
        }
        else if (parseInt(lbl_S15.innerHTML) < parseInt(txt_CurrentQty15.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty15.value = lbl_S15.innerHTML;
        }

        var lbl_BalCurrent = row[index].findElement("lbl_BalCurrent");
        var txt1 = 0, txt2 = 0, txt3 = 0, txt4 = 0, txt5 = 0, txt6 = 0, txt7 = 0, txt8 = 0, txt9 = 0, txt10 = 0, txt11 = 0, txt12 = 0, txt13 = 0, txt14 = 0, txt15 = 0;
        if (txt_CurrentQty1.value.trim() == "")
            txt1 = 0;
        else txt1 = txt_CurrentQty1.value;
        if (txt_CurrentQty2.value.trim() == "")
            txt2 = 0;
        else txt2 = txt_CurrentQty2.value;
        if (txt_CurrentQty3.value.trim() == "")
            txt3 = 0;
        else txt3 = txt_CurrentQty3.value;
        if (txt_CurrentQty4.value.trim() == "")
            txt4 = 0;
        else txt4 = txt_CurrentQty4.value;
        if (txt_CurrentQty5.value.trim() == "")
            txt5 = 0;
        else txt5 = txt_CurrentQty5.value;
        if (txt_CurrentQty6.value.trim() == "")
            txt6 = 0;
        else txt6 = txt_CurrentQty6.value;
        if (txt_CurrentQty7.value.trim() == "")
            txt7 = 0;
        else txt7 = txt_CurrentQty7.value;
        if (txt_CurrentQty8.value.trim() == "")
            txt8 = 0;
        else txt8 = txt_CurrentQty8.value;
        if (txt_CurrentQty9.value.trim() == "")
            txt9 = 0;
        else txt9 = txt_CurrentQty9.value;
        if (txt_CurrentQty10.value.trim() == "")
            txt10 = 0;
        else txt10 = txt_CurrentQty10.value;
        if (txt_CurrentQty11.value.trim() == "")
            txt11 = 0;
        else txt11 = txt_CurrentQty11.value;
        if (txt_CurrentQty12.value.trim() == "")
            txt12 = 0;
        else txt12 = txt_CurrentQty12.value;
        if (txt_CurrentQty13.value.trim() == "")
            txt13 = 0;
        else txt13 = txt_CurrentQty13.value;
        if (txt_CurrentQty14.value.trim() == "")
            txt14 = 0;
        else txt14 = txt_CurrentQty14.value;
        if (txt_CurrentQty15.value.trim() == "")
            txt15 = 0;
        else txt15 = txt_CurrentQty15.value;
        lbl_BalCurrent.innerHTML = parseInt(txt1) + parseInt(txt2) + parseInt(txt3) + parseInt(txt4) + parseInt(txt5) + parseInt(txt6) + parseInt(txt7) + parseInt(txt8) + parseInt(txt9) + parseInt(txt10) + parseInt(txt11) + parseInt(txt12) + parseInt(txt13) + parseInt(txt14) + parseInt(txt15);
        calculate();
        //if (txt_CurrentQty1.value.trim() > "0" & txt_CurrentQty1.value.trim() != "")
        //{ chkselect.checked = true; }
        //else if (txt_CurrentQty2.value.trim() > "0" & txt_CurrentQty2.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty3.value.trim() > "0" & txt_CurrentQty3.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty4.value.trim() > "0" & txt_CurrentQty4.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty5.value.trim() > "0" & txt_CurrentQty5.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty6.value.trim() > "0" & txt_CurrentQty6.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty7.value.trim() > "0" & txt_CurrentQty7.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty8.value.trim() > "0" & txt_CurrentQty8.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty9.value.trim() > "0" & txt_CurrentQty9.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty10.value.trim() > "0" & txt_CurrentQty10.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty11.value.trim() > "0" & txt_CurrentQty11.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty12.value.trim() > "0" & txt_CurrentQty12.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty13.value.trim() > "0" & txt_CurrentQty13.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty14.value.trim() > "0" & txt_CurrentQty14.value.trim() != "") { chkselect.checked = true; }
        //else if (txt_CurrentQty15.value.trim() > "0" & txt_CurrentQty15.value.trim() != "") { chkselect.checked = true; }
        //else
        //{
        //    chkselect.checked = false;
        //}

    }
    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please Enter  Numeric Value.');
            control.value = "0";
            control.focus();
        }
    }
    function CloseAndRefresh() {
        opener.location.reload(true);
        self.close();
    }

    function checkJobber() {
        var id = document.getElementById("<%=ddlJobber.ClientID%>").value;

        if (id == "0") {
            alert('Please Select Jobber From List.');
            return false;
        }
        else {
            return true;
        }
    }

    function checkPrint() {
        var chjobber = document.getElementById("<%=ddlJobber.ClientID%>").value;
        var chOrderno = document.getElementById("<%=ddl_OrderNo.ClientID%>").value;
        if (chjobber == "0") {
            alert('Please Select Jobber.');
            return false;
        }
        else if (chOrderno == "0") {
            alert('Please Select Order Number.');
            return false;
        }
        else {
            return true;
        }
    }

</script>
<script type="text/javascript">
    function ValidationUpdate(index) {
        var masterTable = $find("<%=Gv_Update.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txt_CurrentQty1");
        var lbl_S1 = row[index].findElement("lbl_S1");

        var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
        var lbl_S2 = row[index].findElement("lbl_S2");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty4 = row[index].findElement("txt_CurrentQty4");
        var lbl_S4 = row[index].findElement("lbl_S4");

        var txt_CurrentQty5 = row[index].findElement("txt_CurrentQty5");
        var lbl_S5 = row[index].findElement("lbl_S5");

        var txt_CurrentQty6 = row[index].findElement("txt_CurrentQty6");
        var lbl_S6 = row[index].findElement("lbl_S6");

        var txt_CurrentQty7 = row[index].findElement("txt_CurrentQty7");
        var lbl_S7 = row[index].findElement("lbl_S7");

        var txt_CurrentQty8 = row[index].findElement("txt_CurrentQty8");
        var lbl_S8 = row[index].findElement("lbl_S8");

        var txt_CurrentQty9 = row[index].findElement("txt_CurrentQty9");
        var lbl_S9 = row[index].findElement("lbl_S9");

        var txt_CurrentQty10 = row[index].findElement("txt_CurrentQty10");
        var lbl_S10 = row[index].findElement("lbl_S10");

        var txt_CurrentQty11 = row[index].findElement("txt_CurrentQty11");
        var lbl_S11 = row[index].findElement("lbl_S11");

        var txt_CurrentQty12 = row[index].findElement("txt_CurrentQty12");
        var lbl_S12 = row[index].findElement("lbl_S12");

        var txt_CurrentQty13 = row[index].findElement("txt_CurrentQty13");
        var lbl_S13 = row[index].findElement("lbl_S13");

        var txt_CurrentQty14 = row[index].findElement("txt_CurrentQty14");
        var lbl_S14 = row[index].findElement("lbl_S14");

        var txt_CurrentQty15 = row[index].findElement("txt_CurrentQty15");
        var lbl_S15 = row[index].findElement("lbl_S15");

        //if (txt_CurrentQty1.value != '0') {
        //    txt_CurrentQty1.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty1.className = "textbox";
        //}

        //if (txt_CurrentQty2.value != '0') {
        //    txt_CurrentQty2.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty2.className = "textbox";
        //}

        //if (txt_CurrentQty3.value != '0') {
        //    txt_CurrentQty3.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty3.className = "textbox";
        //}

        //if (txt_CurrentQty4.value != '0') {
        //    txt_CurrentQty4.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty4.className = "textbox";
        //}

        //if (txt_CurrentQty5.value != '0') {
        //    txt_CurrentQty5.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty5.className = "textbox";
        //}

        //if (txt_CurrentQty6.value != '0') {
        //    txt_CurrentQty6.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty6.className = "textbox";
        //}

        //if (txt_CurrentQty7.value != '0') {
        //    txt_CurrentQty7.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty7.className = "textbox";
        //}

        //if (txt_CurrentQty8.value != '0') {
        //    txt_CurrentQty8.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty8.className = "textbox";
        //}

        //if (txt_CurrentQty9.value != '0') {
        //    txt_CurrentQty9.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty9.className = "textbox";
        //}

        //if (txt_CurrentQty10.value != '0') {
        //    txt_CurrentQty10.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty10.className = "textbox";
        //}

        //if (txt_CurrentQty11.value != '0') {
        //    txt_CurrentQty11.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty11.className = "textbox";
        //}

        //if (txt_CurrentQty12.value != '0') {
        //    txt_CurrentQty12.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty12.className = "textbox";
        //}

        //if (txt_CurrentQty13.value != '0') {
        //    txt_CurrentQty13.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty13.className = "textbox";
        //}

        //if (txt_CurrentQty14.value != '0') {
        //    txt_CurrentQty14.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty14.className = "textbox";
        //}

        //if (txt_CurrentQty15.value != '0') {
        //    txt_CurrentQty15.className = "textbox2";
        //}
        //else {
        //    txt_CurrentQty15.className = "textbox";
        //}



        if (parseInt(lbl_S1.innerHTML) < parseInt(txt_CurrentQty1.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty1.value = lbl_S1.innerHTML;
        }
        else if (parseInt(lbl_S2.innerHTML) < parseInt(txt_CurrentQty2.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty2.value = lbl_S2.innerHTML;
        }
        else if (parseInt(lbl_S3.innerHTML) < parseInt(txt_CurrentQty3.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty3.value = lbl_S3.innerHTML;
        }
        else if (parseInt(lbl_S4.innerHTML) < parseInt(txt_CurrentQty4.value)) {
            alert("Current Qty should be less then or equal to Balance .");
            txt_CurrentQty4.value = lbl_S4.innerHTML;
        }
        else if (parseInt(lbl_S5.innerHTML) < parseInt(txt_CurrentQty5.value)) {
            alert("Current Qty should be less then or equal to Balance .");
            txt_CurrentQty5.value = lbl_S5.innerHTML;
        }
        else if (parseInt(lbl_S6.innerHTML) < parseInt(txt_CurrentQty6.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty6.value = lbl_S6.innerHTML;
        }
        else if (parseInt(lbl_S7.innerHTML) < parseInt(txt_CurrentQty7.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty7.value = lbl_S7.innerHTML;
        }
        else if (parseInt(lbl_S8.innerHTML) < parseInt(txt_CurrentQty8.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty8.value = lbl_S8.innerHTML;
        }
        else if (parseInt(lbl_S9.innerHTML) < parseInt(txt_CurrentQty9.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty9.value = lbl_S9.innerHTML;
        }
        else if (parseInt(lbl_S10.innerHTML) < parseInt(txt_CurrentQty10.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty10.value = lbl_S10.innerHTML;
        }
        else if (parseInt(lbl_S11.innerHTML) < parseInt(txt_CurrentQty11.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty11.value = lbl_S11.innerHTML;
        }
        else if (parseInt(lbl_S12.innerHTML) < parseInt(txt_CurrentQty12.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty12.value = lbl_S12.innerHTML;
        }
        else if (parseInt(lbl_S13.innerHTML) < parseInt(txt_CurrentQty13.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty13.value = lbl_S13.innerHTML;
        }
        else if (parseInt(lbl_S14.innerHTML) < parseInt(txt_CurrentQty14.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty14.value = lbl_S14.innerHTML;
        }
        else if (parseInt(lbl_S15.innerHTML) < parseInt(txt_CurrentQty15.value)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty15.value = lbl_S15.innerHTML;
        }

        var lbl_BalCurrent = row[index].findElement("lbl_BalCurrent");
        var txt1 = 0, txt2 = 0, txt3 = 0, txt4 = 0, txt5 = 0, txt6 = 0, txt7 = 0, txt8 = 0, txt9 = 0, txt10 = 0, txt11 = 0, txt12 = 0, txt13 = 0, txt14 = 0, txt15 = 0;
        if (txt_CurrentQty1.value.trim() == "")
            txt1 = 0;
        else txt1 = txt_CurrentQty1.value;
        if (txt_CurrentQty2.value.trim() == "")
            txt2 = 0;
        else txt2 = txt_CurrentQty2.value;
        if (txt_CurrentQty3.value.trim() == "")
            txt3 = 0;
        else txt3 = txt_CurrentQty3.value;
        if (txt_CurrentQty4.value.trim() == "")
            txt4 = 0;
        else txt4 = txt_CurrentQty4.value;
        if (txt_CurrentQty5.value.trim() == "")
            txt5 = 0;
        else txt5 = txt_CurrentQty5.value;
        if (txt_CurrentQty6.value.trim() == "")
            txt6 = 0;
        else txt6 = txt_CurrentQty6.value;
        if (txt_CurrentQty7.value.trim() == "")
            txt7 = 0;
        else txt7 = txt_CurrentQty7.value;
        if (txt_CurrentQty8.value.trim() == "")
            txt8 = 0;
        else txt8 = txt_CurrentQty8.value;
        if (txt_CurrentQty9.value.trim() == "")
            txt9 = 0;
        else txt9 = txt_CurrentQty9.value;
        if (txt_CurrentQty10.value.trim() == "")
            txt10 = 0;
        else txt10 = txt_CurrentQty10.value;
        if (txt_CurrentQty11.value.trim() == "")
            txt11 = 0;
        else txt11 = txt_CurrentQty11.value;
        if (txt_CurrentQty12.value.trim() == "")
            txt12 = 0;
        else txt12 = txt_CurrentQty12.value;
        if (txt_CurrentQty13.value.trim() == "")
            txt13 = 0;
        else txt13 = txt_CurrentQty13.value;
        if (txt_CurrentQty14.value.trim() == "")
            txt14 = 0;
        else txt14 = txt_CurrentQty14.value;
        if (txt_CurrentQty15.value.trim() == "")
            txt15 = 0;
        else txt15 = txt_CurrentQty15.value;
        lbl_BalCurrent.innerHTML = parseInt(txt1) + parseInt(txt2) + parseInt(txt3) + parseInt(txt4) + parseInt(txt5) + parseInt(txt6) + parseInt(txt7) + parseInt(txt8) + parseInt(txt9) + parseInt(txt10) + parseInt(txt11) + parseInt(txt12) + parseInt(txt13) + parseInt(txt14) + parseInt(txt15);
        calculateUpdate();
    }
    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please Enter  Numeric Value.');
            control.value = "0";
            control.focus();
        }
    }

    function checkPrint() {
        var chjobber = document.getElementById("<%=ddlJobber.ClientID%>").value;
        var chOrderno = document.getElementById("<%=ddl_OrderNo.ClientID%>").value;
        if (chjobber == "0") {
            alert('Please Select Jobber.');
            return false;
        }
        else if (chOrderno == "- Select -") {
            alert('Please Select Order Number.');
            return false;
        }
        else {
            return true;
        }
    }

</script>

<%--CheckBox Check-Uncheck--%>
<script language="JavaScript" type="text/javascript">
    function check(index) {
        var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txt_CurrentQty1");
        var lbl_S1 = row[index].findElement("lbl_S1");

        var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
        var lbl_S2 = row[index].findElement("lbl_S2");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty4 = row[index].findElement("txt_CurrentQty4");
        var lbl_S4 = row[index].findElement("lbl_S4");

        var txt_CurrentQty5 = row[index].findElement("txt_CurrentQty5");
        var lbl_S5 = row[index].findElement("lbl_S5");

        var txt_CurrentQty6 = row[index].findElement("txt_CurrentQty6");
        var lbl_S6 = row[index].findElement("lbl_S6");

        var txt_CurrentQty7 = row[index].findElement("txt_CurrentQty7");
        var lbl_S7 = row[index].findElement("lbl_S7");

        var txt_CurrentQty8 = row[index].findElement("txt_CurrentQty8");
        var lbl_S8 = row[index].findElement("lbl_S8");

        var txt_CurrentQty9 = row[index].findElement("txt_CurrentQty9");
        var lbl_S9 = row[index].findElement("lbl_S9");

        var txt_CurrentQty10 = row[index].findElement("txt_CurrentQty10");
        var lbl_S10 = row[index].findElement("lbl_S10");

        var txt_CurrentQty11 = row[index].findElement("txt_CurrentQty11");
        var lbl_S11 = row[index].findElement("lbl_S11");

        var txt_CurrentQty12 = row[index].findElement("txt_CurrentQty12");
        var lbl_S12 = row[index].findElement("lbl_S12");

        var txt_CurrentQty13 = row[index].findElement("txt_CurrentQty13");
        var lbl_S13 = row[index].findElement("lbl_S13");

        var txt_CurrentQty14 = row[index].findElement("txt_CurrentQty14");
        var lbl_S14 = row[index].findElement("lbl_S14");

        var txt_CurrentQty15 = row[index].findElement("txt_CurrentQty15");
        var lbl_S15 = row[index].findElement("lbl_S15");
        var chkselect = row[index].findElement("chkselect");
        var lbl_BalCurrent = row[index].findElement("lbl_BalCurrent");

        var txt1 = 0, txt2 = 0, txt3 = 0, txt4 = 0, txt5 = 0, txt6 = 0, txt7 = 0, txt8 = 0, txt9 = 0, txt10 = 0, txt11 = 0, txt12 = 0, txt13 = 0, txt14 = 0, txt15 = 0;
        if (txt_CurrentQty1.value.trim() == "")
            txt1 = 0;
        else txt1 = txt_CurrentQty1.value;
        if (txt_CurrentQty2.value.trim() == "")
            txt2 = 0;
        else txt2 = txt_CurrentQty2.value;
        if (txt_CurrentQty3.value.trim() == "")
            txt3 = 0;
        else txt3 = txt_CurrentQty3.value;
        if (txt_CurrentQty4.value.trim() == "")
            txt4 = 0;
        else txt4 = txt_CurrentQty4.value;
        if (txt_CurrentQty5.value.trim() == "")
            txt5 = 0;
        else txt5 = txt_CurrentQty5.value;
        if (txt_CurrentQty6.value.trim() == "")
            txt6 = 0;
        else txt6 = txt_CurrentQty6.value;
        if (txt_CurrentQty7.value.trim() == "")
            txt7 = 0;
        else txt7 = txt_CurrentQty7.value;
        if (txt_CurrentQty8.value.trim() == "")
            txt8 = 0;
        else txt8 = txt_CurrentQty8.value;
        if (txt_CurrentQty9.value.trim() == "")
            txt9 = 0;
        else txt9 = txt_CurrentQty9.value;
        if (txt_CurrentQty10.value.trim() == "")
            txt10 = 0;
        else txt10 = txt_CurrentQty10.value;
        if (txt_CurrentQty11.value.trim() == "")
            txt11 = 0;
        else txt11 = txt_CurrentQty11.value;
        if (txt_CurrentQty12.value.trim() == "")
            txt12 = 0;
        else txt12 = txt_CurrentQty12.value;
        if (txt_CurrentQty13.value.trim() == "")
            txt13 = 0;
        else txt13 = txt_CurrentQty13.value;
        if (txt_CurrentQty14.value.trim() == "")
            txt14 = 0;
        else txt14 = txt_CurrentQty14.value;
        if (txt_CurrentQty15.value.trim() == "")
            txt15 = 0;
        else txt15 = txt_CurrentQty15.value;
        if (chkselect.checked == true) {
            txt_CurrentQty1.value = lbl_S1.innerHTML;
            txt_CurrentQty2.value = lbl_S2.innerHTML;
            txt_CurrentQty3.value = lbl_S3.innerHTML;
            txt_CurrentQty4.value = lbl_S4.innerHTML;
            txt_CurrentQty5.value = lbl_S5.innerHTML;
            txt_CurrentQty6.value = lbl_S6.innerHTML;
            txt_CurrentQty7.value = lbl_S7.innerHTML;
            txt_CurrentQty8.value = lbl_S8.innerHTML;
            txt_CurrentQty9.value = lbl_S9.innerHTML;
            txt_CurrentQty10.value = lbl_S10.innerHTML;
            txt_CurrentQty11.value = lbl_S11.innerHTML;
            txt_CurrentQty12.value = lbl_S12.innerHTML;
            txt_CurrentQty13.value = lbl_S13.innerHTML;
            txt_CurrentQty14.value = lbl_S14.innerHTML;
            txt_CurrentQty15.value = lbl_S15.innerHTML;
            calculate();
            lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);
        }
        else {
            txt_CurrentQty1.value = "0";
            txt_CurrentQty2.value = "0";
            txt_CurrentQty3.value = "0";
            txt_CurrentQty4.value = "0";
            txt_CurrentQty5.value = "0";
            txt_CurrentQty6.value = "0";
            txt_CurrentQty7.value = "0";
            txt_CurrentQty8.value = "0";
            txt_CurrentQty9.value = "0";
            txt_CurrentQty10.value = "0";
            txt_CurrentQty11.value = "0";
            txt_CurrentQty12.value = "0";
            txt_CurrentQty13.value = "0";
            txt_CurrentQty14.value = "0";
            txt_CurrentQty15.value = "0";
            calculate();
            lbl_BalCurrent.innerHTML = "0";
        }
    }

    function checkUpdate(index) {
        var masterTable = $find("<%=Gv_Update.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txt_CurrentQty1");
        var lbl_S1 = row[index].findElement("lbl_S1");

        var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
        var lbl_S2 = row[index].findElement("lbl_S2");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
        var lbl_S3 = row[index].findElement("lbl_S3");

        var txt_CurrentQty4 = row[index].findElement("txt_CurrentQty4");
        var lbl_S4 = row[index].findElement("lbl_S4");

        var txt_CurrentQty5 = row[index].findElement("txt_CurrentQty5");
        var lbl_S5 = row[index].findElement("lbl_S5");

        var txt_CurrentQty6 = row[index].findElement("txt_CurrentQty6");
        var lbl_S6 = row[index].findElement("lbl_S6");

        var txt_CurrentQty7 = row[index].findElement("txt_CurrentQty7");
        var lbl_S7 = row[index].findElement("lbl_S7");

        var txt_CurrentQty8 = row[index].findElement("txt_CurrentQty8");
        var lbl_S8 = row[index].findElement("lbl_S8");

        var txt_CurrentQty9 = row[index].findElement("txt_CurrentQty9");
        var lbl_S9 = row[index].findElement("lbl_S9");

        var txt_CurrentQty10 = row[index].findElement("txt_CurrentQty10");
        var lbl_S10 = row[index].findElement("lbl_S10");

        var txt_CurrentQty11 = row[index].findElement("txt_CurrentQty11");
        var lbl_S11 = row[index].findElement("lbl_S11");

        var txt_CurrentQty12 = row[index].findElement("txt_CurrentQty12");
        var lbl_S12 = row[index].findElement("lbl_S12");

        var txt_CurrentQty13 = row[index].findElement("txt_CurrentQty13");
        var lbl_S13 = row[index].findElement("lbl_S13");

        var txt_CurrentQty14 = row[index].findElement("txt_CurrentQty14");
        var lbl_S14 = row[index].findElement("lbl_S14");

        var txt_CurrentQty15 = row[index].findElement("txt_CurrentQty15");
        var lbl_S15 = row[index].findElement("lbl_S15");
        var chkselect = row[index].findElement("chkselectUpdate");
        var lbl_BalCurrent = row[index].findElement("lbl_BalCurrent");
        var txt1 = 0, txt2 = 0, txt3 = 0, txt4 = 0, txt5 = 0, txt6 = 0, txt7 = 0, txt8 = 0, txt9 = 0, txt10 = 0, txt11 = 0, txt12 = 0, txt13 = 0, txt14 = 0, txt15 = 0;
        if (txt_CurrentQty1.value.trim() == "")
            txt1 = 0;
        else txt1 = txt_CurrentQty1.value;
        if (txt_CurrentQty2.value.trim() == "")
            txt2 = 0;
        else txt2 = txt_CurrentQty2.value;
        if (txt_CurrentQty3.value.trim() == "")
            txt3 = 0;
        else txt3 = txt_CurrentQty3.value;
        if (txt_CurrentQty4.value.trim() == "")
            txt4 = 0;
        else txt4 = txt_CurrentQty4.value;
        if (txt_CurrentQty5.value.trim() == "")
            txt5 = 0;
        else txt5 = txt_CurrentQty5.value;
        if (txt_CurrentQty6.value.trim() == "")
            txt6 = 0;
        else txt6 = txt_CurrentQty6.value;
        if (txt_CurrentQty7.value.trim() == "")
            txt7 = 0;
        else txt7 = txt_CurrentQty7.value;
        if (txt_CurrentQty8.value.trim() == "")
            txt8 = 0;
        else txt8 = txt_CurrentQty8.value;
        if (txt_CurrentQty9.value.trim() == "")
            txt9 = 0;
        else txt9 = txt_CurrentQty9.value;
        if (txt_CurrentQty10.value.trim() == "")
            txt10 = 0;
        else txt10 = txt_CurrentQty10.value;
        if (txt_CurrentQty11.value.trim() == "")
            txt11 = 0;
        else txt11 = txt_CurrentQty11.value;
        if (txt_CurrentQty12.value.trim() == "")
            txt12 = 0;
        else txt12 = txt_CurrentQty12.value;
        if (txt_CurrentQty13.value.trim() == "")
            txt13 = 0;
        else txt13 = txt_CurrentQty13.value;
        if (txt_CurrentQty14.value.trim() == "")
            txt14 = 0;
        else txt14 = txt_CurrentQty14.value;
        if (txt_CurrentQty15.value.trim() == "")
            txt15 = 0;
        else txt15 = txt_CurrentQty15.value;
        if (chkselect.checked == true) {
            txt_CurrentQty1.value = lbl_S1.innerHTML;
            txt_CurrentQty2.value = lbl_S2.innerHTML;
            txt_CurrentQty3.value = lbl_S3.innerHTML;
            txt_CurrentQty4.value = lbl_S4.innerHTML;
            txt_CurrentQty5.value = lbl_S5.innerHTML;
            txt_CurrentQty6.value = lbl_S6.innerHTML;
            txt_CurrentQty7.value = lbl_S7.innerHTML;
            txt_CurrentQty8.value = lbl_S8.innerHTML;
            txt_CurrentQty9.value = lbl_S9.innerHTML;
            txt_CurrentQty10.value = lbl_S10.innerHTML;
            txt_CurrentQty11.value = lbl_S11.innerHTML;
            txt_CurrentQty12.value = lbl_S12.innerHTML;
            txt_CurrentQty13.value = lbl_S13.innerHTML;
            txt_CurrentQty14.value = lbl_S14.innerHTML;
            txt_CurrentQty15.value = lbl_S15.innerHTML;
            calculateUpdate();
            lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);
        }
        else {
            txt_CurrentQty1.value = "0";
            txt_CurrentQty2.value = "0";
            txt_CurrentQty3.value = "0";
            txt_CurrentQty4.value = "0";
            txt_CurrentQty5.value = "0";
            txt_CurrentQty6.value = "0";
            txt_CurrentQty7.value = "0";
            txt_CurrentQty8.value = "0";
            txt_CurrentQty9.value = "0";
            txt_CurrentQty10.value = "0";
            txt_CurrentQty11.value = "0";
            txt_CurrentQty12.value = "0";
            txt_CurrentQty13.value = "0";
            txt_CurrentQty14.value = "0";
            txt_CurrentQty15.value = "0";
            calculateUpdate();
            lbl_BalCurrent.innerHTML = "0";
        }
    }
</script>
<%--Calculate--%>
<script language="JavaScript" type="text/javascript">
    function calculate() {
        var masterTable = $find("<%=gv_ProdSizeEntry.ClientID%>").get_masterTableView();
        var count = masterTable.get_dataItems().length;
        var lbls1 = document.getElementById("<%=lblTot_S1.ClientID%>");
          var lbls2 = document.getElementById("<%=lblTot_S2.ClientID%>");
        var lbls3 = document.getElementById("<%=lblTot_S3.ClientID%>");
        var lbls4 = document.getElementById("<%=lblTot_S4.ClientID%>");
        var lbls5 = document.getElementById("<%=lblTot_S5.ClientID%>");
        var lbls6 = document.getElementById("<%=lblTot_S6.ClientID%>");
        var lbls7 = document.getElementById("<%=lblTot_S7.ClientID%>");
        var lbls8 = document.getElementById("<%=lblTot_S8.ClientID%>");
        var lbls9 = document.getElementById("<%=lblTot_S9.ClientID%>");
        var lbls10 = document.getElementById("<%=lblTot_S10.ClientID%>");
        var lbls11 = document.getElementById("<%=lblTot_S11.ClientID%>");
        var lbls12 = document.getElementById("<%=lblTot_S12.ClientID%>");
        var lbls13 = document.getElementById("<%=lblTot_S13.ClientID%>");
        var lbls14 = document.getElementById("<%=lblTot_S14.ClientID%>");
        var lbls15 = document.getElementById("<%=lblTot_S15.ClientID%>");
        var lblTot_Total = document.getElementById("<%=lblTot_Total.ClientID%>");
        var txt1 = 0, txt2 = 0, txt3 = 0, txt4 = 0, txt5 = 0, txt6 = 0, txt7 = 0, txt8 = 0, txt9 = 0, txt10 = 0, txt11 = 0, txt12 = 0, txt13 = 0, txt14 = 0, txt15 = 0;
        var tot1 = 0, tot2 = 0, tot3 = 0, tot4 = 0, tot5 = 0, tot6 = 0, tot7 = 0, tot8 = 0, tot9 = 0, tot10 = 0, tot11 = 0, tot12 = 0, tot13 = 0, tot14 = 0, tot15 = 0, result = 0;
        for (var i = 0; i < count; i++) {
            item = masterTable.get_dataItems()[i];
            txt_CurrentQty1 = item.findElement("txt_CurrentQty1");
            txt_CurrentQty2 = item.findElement("txt_CurrentQty2");
            txt_CurrentQty3 = item.findElement("txt_CurrentQty3");
            txt_CurrentQty4 = item.findElement("txt_CurrentQty4");
            txt_CurrentQty5 = item.findElement("txt_CurrentQty5");
            txt_CurrentQty6 = item.findElement("txt_CurrentQty6");
            txt_CurrentQty7 = item.findElement("txt_CurrentQty7");
            txt_CurrentQty8 = item.findElement("txt_CurrentQty8");
            txt_CurrentQty9 = item.findElement("txt_CurrentQty9");
            txt_CurrentQty10 = item.findElement("txt_CurrentQty10");
            txt_CurrentQty11 = item.findElement("txt_CurrentQty11");
            txt_CurrentQty12 = item.findElement("txt_CurrentQty12");
            txt_CurrentQty13 = item.findElement("txt_CurrentQty13");
            txt_CurrentQty14 = item.findElement("txt_CurrentQty14");
            txt_CurrentQty15 = item.findElement("txt_CurrentQty15");

            if (txt_CurrentQty1.value.trim() == "")
                txt1 = 0;
            else txt1 = txt_CurrentQty1.value;
            if (txt_CurrentQty2.value.trim() == "")
                txt2 = 0;
            else txt2 = txt_CurrentQty2.value;
            if (txt_CurrentQty3.value.trim() == "")
                txt3 = 0;
            else txt3 = txt_CurrentQty3.value;
            if (txt_CurrentQty4.value.trim() == "")
                txt4 = 0;
            else txt4 = txt_CurrentQty4.value;
            if (txt_CurrentQty5.value.trim() == "")
                txt5 = 0;
            else txt5 = txt_CurrentQty5.value;
            if (txt_CurrentQty6.value.trim() == "")
                txt6 = 0;
            else txt6 = txt_CurrentQty6.value;
            if (txt_CurrentQty7.value.trim() == "")
                txt7 = 0;
            else txt7 = txt_CurrentQty7.value;
            if (txt_CurrentQty8.value.trim() == "")
                txt8 = 0;
            else txt8 = txt_CurrentQty8.value;
            if (txt_CurrentQty9.value.trim() == "")
                txt9 = 0;
            else txt9 = txt_CurrentQty9.value;
            if (txt_CurrentQty10.value.trim() == "")
                txt10 = 0;
            else txt10 = txt_CurrentQty10.value;
            if (txt_CurrentQty11.value.trim() == "")
                txt11 = 0;
            else txt11 = txt_CurrentQty11.value;
            if (txt_CurrentQty12.value.trim() == "")
                txt12 = 0;
            else txt12 = txt_CurrentQty12.value;
            if (txt_CurrentQty13.value.trim() == "")
                txt13 = 0;
            else txt13 = txt_CurrentQty13.value;
            if (txt_CurrentQty14.value.trim() == "")
                txt14 = 0;
            else txt14 = txt_CurrentQty14.value;
            if (txt_CurrentQty15.value.trim() == "")
                txt15 = 0;
            else txt15 = txt_CurrentQty15.value;

            tot1 += parseInt(txt1);
            tot2 += parseInt(txt2);
            tot3 += parseInt(txt3);
            tot4 += parseInt(txt4);
            tot5 += parseInt(txt5);
            tot6 += parseInt(txt6);
            tot7 += parseInt(txt7);
            tot8 += parseInt(txt8);
            tot9 += parseInt(txt9);
            tot10 += parseInt(txt10);
            tot11 += parseInt(txt11);
            tot12 += parseInt(txt12);
            tot13 += parseInt(txt13);
            tot14 += parseInt(txt14);
            tot15 += parseInt(txt15);
        }
        result = tot1 + tot2 + tot3 + tot4 + tot5 + tot6 + tot7 + tot8 + tot9 + tot10 + tot11 + tot12 + tot13 + tot14 + tot15;
        lbls1.innerHTML = tot1;
        lbls2.innerHTML = tot2;
        lbls3.innerHTML = tot3;
        lbls4.innerHTML = tot4;
        lbls5.innerHTML = tot5;
        lbls6.innerHTML = tot6;
        lbls7.innerHTML = tot7;
        lbls8.innerHTML = tot8;
        lbls9.innerHTML = tot9;
        lbls10.innerHTML = tot10;
        lbls11.innerHTML = tot11;
        lbls12.innerHTML = tot12;
        lbls13.innerHTML = tot13;
        lbls14.innerHTML = tot14;
        lbls15.innerHTML = tot15;
        lblTot_Total.innerHTML = result;
    }
    function calculateUpdate() {
        var masterTable = $find("<%=Gv_Update.ClientID%>").get_masterTableView();
        var count = masterTable.get_dataItems().length;
        var lbls1 = document.getElementById("<%=lblTot_S1.ClientID%>");
          var lbls2 = document.getElementById("<%=lblTot_S2.ClientID%>");
        var lbls3 = document.getElementById("<%=lblTot_S3.ClientID%>");
        var lbls4 = document.getElementById("<%=lblTot_S4.ClientID%>");
        var lbls5 = document.getElementById("<%=lblTot_S5.ClientID%>");
        var lbls6 = document.getElementById("<%=lblTot_S6.ClientID%>");
        var lbls7 = document.getElementById("<%=lblTot_S7.ClientID%>");
        var lbls8 = document.getElementById("<%=lblTot_S8.ClientID%>");
        var lbls9 = document.getElementById("<%=lblTot_S9.ClientID%>");
        var lbls10 = document.getElementById("<%=lblTot_S10.ClientID%>");
        var lbls11 = document.getElementById("<%=lblTot_S11.ClientID%>");
        var lbls12 = document.getElementById("<%=lblTot_S12.ClientID%>");
        var lbls13 = document.getElementById("<%=lblTot_S13.ClientID%>");
        var lbls14 = document.getElementById("<%=lblTot_S14.ClientID%>");
        var lbls15 = document.getElementById("<%=lblTot_S15.ClientID%>");
        var lblTot_Total = document.getElementById("<%=lblTot_Total.ClientID%>");
        var txt1 = 0, txt2 = 0, txt3 = 0, txt4 = 0, txt5 = 0, txt6 = 0, txt7 = 0, txt8 = 0, txt9 = 0, txt10 = 0, txt11 = 0, txt12 = 0, txt13 = 0, txt14 = 0, txt15 = 0;
        var tot1 = 0, tot2 = 0, tot3 = 0, tot4 = 0, tot5 = 0, tot6 = 0, tot7 = 0, tot8 = 0, tot9 = 0, tot10 = 0, tot11 = 0, tot12 = 0, tot13 = 0, tot14 = 0, tot15 = 0, result = 0;
        for (var i = 0; i < count; i++) {
            item = masterTable.get_dataItems()[i];
            txt_CurrentQty1 = item.findElement("txt_CurrentQty1");
            txt_CurrentQty2 = item.findElement("txt_CurrentQty2");
            txt_CurrentQty3 = item.findElement("txt_CurrentQty3");
            txt_CurrentQty4 = item.findElement("txt_CurrentQty4");
            txt_CurrentQty5 = item.findElement("txt_CurrentQty5");
            txt_CurrentQty6 = item.findElement("txt_CurrentQty6");
            txt_CurrentQty7 = item.findElement("txt_CurrentQty7");
            txt_CurrentQty8 = item.findElement("txt_CurrentQty8");
            txt_CurrentQty9 = item.findElement("txt_CurrentQty9");
            txt_CurrentQty10 = item.findElement("txt_CurrentQty10");
            txt_CurrentQty11 = item.findElement("txt_CurrentQty11");
            txt_CurrentQty12 = item.findElement("txt_CurrentQty12");
            txt_CurrentQty13 = item.findElement("txt_CurrentQty13");
            txt_CurrentQty14 = item.findElement("txt_CurrentQty14");
            txt_CurrentQty15 = item.findElement("txt_CurrentQty15");

            if (txt_CurrentQty1.value.trim() == "")
                txt1 = 0;
            else txt1 = txt_CurrentQty1.value;
            if (txt_CurrentQty2.value.trim() == "")
                txt2 = 0;
            else txt2 = txt_CurrentQty2.value;
            if (txt_CurrentQty3.value.trim() == "")
                txt3 = 0;
            else txt3 = txt_CurrentQty3.value;
            if (txt_CurrentQty4.value.trim() == "")
                txt4 = 0;
            else txt4 = txt_CurrentQty4.value;
            if (txt_CurrentQty5.value.trim() == "")
                txt5 = 0;
            else txt5 = txt_CurrentQty5.value;
            if (txt_CurrentQty6.value.trim() == "")
                txt6 = 0;
            else txt6 = txt_CurrentQty6.value;
            if (txt_CurrentQty7.value.trim() == "")
                txt7 = 0;
            else txt7 = txt_CurrentQty7.value;
            if (txt_CurrentQty8.value.trim() == "")
                txt8 = 0;
            else txt8 = txt_CurrentQty8.value;
            if (txt_CurrentQty9.value.trim() == "")
                txt9 = 0;
            else txt9 = txt_CurrentQty9.value;
            if (txt_CurrentQty10.value.trim() == "")
                txt10 = 0;
            else txt10 = txt_CurrentQty10.value;
            if (txt_CurrentQty11.value.trim() == "")
                txt11 = 0;
            else txt11 = txt_CurrentQty11.value;
            if (txt_CurrentQty12.value.trim() == "")
                txt12 = 0;
            else txt12 = txt_CurrentQty12.value;
            if (txt_CurrentQty13.value.trim() == "")
                txt13 = 0;
            else txt13 = txt_CurrentQty13.value;
            if (txt_CurrentQty14.value.trim() == "")
                txt14 = 0;
            else txt14 = txt_CurrentQty14.value;
            if (txt_CurrentQty15.value.trim() == "")
                txt15 = 0;
            else txt15 = txt_CurrentQty15.value;

            tot1 += parseInt(txt1);
            tot2 += parseInt(txt2);
            tot3 += parseInt(txt3);
            tot4 += parseInt(txt4);
            tot5 += parseInt(txt5);
            tot6 += parseInt(txt6);
            tot7 += parseInt(txt7);
            tot8 += parseInt(txt8);
            tot9 += parseInt(txt9);
            tot10 += parseInt(txt10);
            tot11 += parseInt(txt11);
            tot12 += parseInt(txt12);
            tot13 += parseInt(txt13);
            tot14 += parseInt(txt14);
            tot15 += parseInt(txt15);
        }
        result = tot1 + tot2 + tot3 + tot4 + tot5 + tot6 + tot7 + tot8 + tot9 + tot10 + tot11 + tot12 + tot13 + tot14 + tot15;
        lbls1.innerHTML = tot1;
        lbls2.innerHTML = tot2;
        lbls3.innerHTML = tot3;
        lbls4.innerHTML = tot4;
        lbls5.innerHTML = tot5;
        lbls6.innerHTML = tot6;
        lbls7.innerHTML = tot7;
        lbls8.innerHTML = tot8;
        lbls9.innerHTML = tot9;
        lbls10.innerHTML = tot10;
        lbls11.innerHTML = tot11;
        lbls12.innerHTML = tot12;
        lbls13.innerHTML = tot13;
        lbls14.innerHTML = tot14;
        lbls15.innerHTML = tot15;
        lblTot_Total.innerHTML = result;
    }
</script>

<%--Check ALL--%>
<script language="JavaScript" type="text/javascript">
    function Check_All(id) {
        var masterTable = $find("<%= gv_ProdSizeEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        if (id.checked == true) {
            for (var i = 0; i < row.length; i++) {
                masterTable.get_dataItems()[i].findElement("chkselect").checked = true;
                var lbl_S1 = masterTable.get_dataItems()[i].findElement("lbl_S1");
                var lbl_S2 = masterTable.get_dataItems()[i].findElement("lbl_S2");
                var lbl_S3 = masterTable.get_dataItems()[i].findElement("lbl_S3");
                var lbl_S4 = masterTable.get_dataItems()[i].findElement("lbl_S4");
                var lbl_S5 = masterTable.get_dataItems()[i].findElement("lbl_S5");
                var lbl_S6 = masterTable.get_dataItems()[i].findElement("lbl_S6");
                var lbl_S7 = masterTable.get_dataItems()[i].findElement("lbl_S7");
                var lbl_S8 = masterTable.get_dataItems()[i].findElement("lbl_S8");
                var lbl_S9 = masterTable.get_dataItems()[i].findElement("lbl_S9");
                var lbl_S10 = masterTable.get_dataItems()[i].findElement("lbl_S10");
                var lbl_S11 = masterTable.get_dataItems()[i].findElement("lbl_S11");
                var lbl_S12 = masterTable.get_dataItems()[i].findElement("lbl_S12");
                var lbl_S13 = masterTable.get_dataItems()[i].findElement("lbl_S13");
                var lbl_S14 = masterTable.get_dataItems()[i].findElement("lbl_S14");
                var lbl_S15 = masterTable.get_dataItems()[i].findElement("lbl_S15");
                var lbl_BalCurrent = masterTable.get_dataItems()[i].findElement("lbl_BalCurrent");

                var txt_CurrentQty1 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty1");
                var txt_CurrentQty2 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty2");
                var txt_CurrentQty3 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty3");
                var txt_CurrentQty4 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty4");

                var txt_CurrentQty5 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty5");
                var txt_CurrentQty6 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty6");
                var txt_CurrentQty7 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty7");
                var txt_CurrentQty8 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty8");

                var txt_CurrentQty9 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty9");
                var txt_CurrentQty10 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty10");
                var txt_CurrentQty11 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty11");
                var txt_CurrentQty12 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty12");

                var txt_CurrentQty13 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty13");
                var txt_CurrentQty14 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty14");
                var txt_CurrentQty15 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty15");

                if (lbl_S1.innerHTML != "")
                    txt_CurrentQty1.value = lbl_S1.innerHTML;
                if (lbl_S2.innerHTML != "")
                    txt_CurrentQty2.value = lbl_S2.innerHTML;
                if (lbl_S3.innerHTML != "")
                    txt_CurrentQty3.value = lbl_S3.innerHTML;
                if (lbl_S4.innerHTML != "")
                    txt_CurrentQty4.value = lbl_S4.innerHTML;

                if (lbl_S5.innerHTML != "")
                    txt_CurrentQty5.value = lbl_S5.innerHTML;
                if (lbl_S6.innerHTML != "")
                    txt_CurrentQty6.value = lbl_S6.innerHTML;
                if (lbl_S7.innerHTML != "")
                    txt_CurrentQty7.value = lbl_S7.innerHTML;
                if (lbl_S8.innerHTML != "")
                    txt_CurrentQty8.value = lbl_S8.innerHTML;

                if (lbl_S9.innerHTML != "")
                    txt_CurrentQty9.value = lbl_S9.innerHTML;
                if (lbl_S10.innerHTML != "")
                    txt_CurrentQty10.value = lbl_S10.innerHTML;
                if (lbl_S11.innerHTML != "")
                    txt_CurrentQty11.value = lbl_S11.innerHTML;

                if (lbl_S12.innerHTML != "")
                    txt_CurrentQty12.value = lbl_S12.innerHTML;
                if (lbl_S13.innerHTML != "")
                    txt_CurrentQty13.value = lbl_S13.innerHTML;
                if (lbl_S14.innerHTML != "")
                    txt_CurrentQty14.value = lbl_S14.innerHTML;
                if (lbl_S15.innerHTML != "")
                    txt_CurrentQty15.value = lbl_S15.innerHTML;

                lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);
                calculate();
            }
        }
        else {
            for (var i = 0; i < row.length; i++) {
                masterTable.get_dataItems()[i].findElement("chkselect").checked = false;
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty1").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty2").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty3").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty4").value = "0";

                masterTable.get_dataItems()[i].findElement("txt_CurrentQty5").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty6").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty7").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty8").value = "0";

                masterTable.get_dataItems()[i].findElement("txt_CurrentQty9").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty10").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty11").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty12").value = "0";

                masterTable.get_dataItems()[i].findElement("txt_CurrentQty13").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty14").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty15").value = "0";
                masterTable.get_dataItems()[i].findElement("lbl_BalCurrent").innerHTML = "0";
                calculate();
            }
        }
    }


    function Check_AllUpdate(id) {
        var masterTable = $find("<%=Gv_Update.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        if (id.checked == true) {
            for (var i = 0; i < row.length; i++) {
                masterTable.get_dataItems()[i].findElement("chkselectUpdate").checked = true;
                var lbl_S1 = masterTable.get_dataItems()[i].findElement("lbl_S1");
                var lbl_S2 = masterTable.get_dataItems()[i].findElement("lbl_S2");
                var lbl_S3 = masterTable.get_dataItems()[i].findElement("lbl_S3");
                var lbl_S4 = masterTable.get_dataItems()[i].findElement("lbl_S4");
                var lbl_S5 = masterTable.get_dataItems()[i].findElement("lbl_S5");
                var lbl_S6 = masterTable.get_dataItems()[i].findElement("lbl_S6");
                var lbl_S7 = masterTable.get_dataItems()[i].findElement("lbl_S7");
                var lbl_S8 = masterTable.get_dataItems()[i].findElement("lbl_S8");
                var lbl_S9 = masterTable.get_dataItems()[i].findElement("lbl_S9");
                var lbl_S10 = masterTable.get_dataItems()[i].findElement("lbl_S10");
                var lbl_S11 = masterTable.get_dataItems()[i].findElement("lbl_S11");
                var lbl_S12 = masterTable.get_dataItems()[i].findElement("lbl_S12");
                var lbl_S13 = masterTable.get_dataItems()[i].findElement("lbl_S13");
                var lbl_S14 = masterTable.get_dataItems()[i].findElement("lbl_S14");
                var lbl_S15 = masterTable.get_dataItems()[i].findElement("lbl_S15");
                var lbl_BalCurrent = masterTable.get_dataItems()[i].findElement("lbl_BalCurrent");
                var txt_CurrentQty1 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty1");
                var txt_CurrentQty2 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty2");
                var txt_CurrentQty3 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty3");
                var txt_CurrentQty4 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty4");

                var txt_CurrentQty5 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty5");
                var txt_CurrentQty6 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty6");
                var txt_CurrentQty7 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty7");
                var txt_CurrentQty8 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty8");

                var txt_CurrentQty9 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty9");
                var txt_CurrentQty10 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty10");
                var txt_CurrentQty11 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty11");
                var txt_CurrentQty12 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty12");

                var txt_CurrentQty13 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty13");
                var txt_CurrentQty14 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty14");
                var txt_CurrentQty15 = masterTable.get_dataItems()[i].findElement("txt_CurrentQty15");

                if (lbl_S1.innerHTML != "")
                    txt_CurrentQty1.value = lbl_S1.innerHTML;
                if (lbl_S2.innerHTML != "")
                    txt_CurrentQty2.value = lbl_S2.innerHTML;
                if (lbl_S3.innerHTML != "")
                    txt_CurrentQty3.value = lbl_S3.innerHTML;
                if (lbl_S4.innerHTML != "")
                    txt_CurrentQty4.value = lbl_S4.innerHTML;

                if (lbl_S5.innerHTML != "")
                    txt_CurrentQty5.value = lbl_S5.innerHTML;
                if (lbl_S6.innerHTML != "")
                    txt_CurrentQty6.value = lbl_S6.innerHTML;
                if (lbl_S7.innerHTML != "")
                    txt_CurrentQty7.value = lbl_S7.innerHTML;
                if (lbl_S8.innerHTML != "")
                    txt_CurrentQty8.value = lbl_S8.innerHTML;

                if (lbl_S9.innerHTML != "")
                    txt_CurrentQty9.value = lbl_S9.innerHTML;
                if (lbl_S10.innerHTML != "")
                    txt_CurrentQty10.value = lbl_S10.innerHTML;
                if (lbl_S11.innerHTML != "")
                    txt_CurrentQty11.value = lbl_S11.innerHTML;

                if (lbl_S12.innerHTML != "")
                    txt_CurrentQty12.value = lbl_S12.innerHTML;
                if (lbl_S13.innerHTML != "")
                    txt_CurrentQty13.value = lbl_S13.innerHTML;
                if (lbl_S14.innerHTML != "")
                    txt_CurrentQty14.value = lbl_S14.innerHTML;
                if (lbl_S15.innerHTML != "")
                    txt_CurrentQty15.value = lbl_S15.innerHTML;

                lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);
                calculateUpdate();
            }
        }
        else {
            for (var i = 0; i < row.length; i++) {
                masterTable.get_dataItems()[i].findElement("chkselectUpdate").checked = false;
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty1").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty2").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty3").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty4").value = "0";

                masterTable.get_dataItems()[i].findElement("txt_CurrentQty5").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty6").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty7").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty8").value = "0";

                masterTable.get_dataItems()[i].findElement("txt_CurrentQty9").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty10").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty11").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty12").value = "0";

                masterTable.get_dataItems()[i].findElement("txt_CurrentQty13").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty14").value = "0";
                masterTable.get_dataItems()[i].findElement("txt_CurrentQty15").value = "0";
                masterTable.get_dataItems()[i].findElement("lbl_BalCurrent").innerHTML = "0";
                calculateUpdate();
            }
        }
    }

</script>



<script language="javaScript" type="text/javascript">
    <%-- function validatePP(index) {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID %>").get_masterTableView();
         var row = masterTable.get_dataItems();
         var txtwidth = row[index].findElement("lblWidth");
         var ddl_CutUom = row[0].findElement("ddl_CutUom");
         var txtPrdAvg = row[0].findElement("txtPrdAvg");
         if (txtwidth.value == "0")
         {
             alert('Please Enter Width');
             return false;
         }
        if (ddl_CutUom.value == "0") {
             alert('Please Select UOM');
             return false;
         }
        if (txtPrdAvg.value == "0")
         {
             alert('Please Enter Prod Avg.');
             return false;
      }
     
        
        

     }--%>
    function validatePP() {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID%>").get_masterTableView();
        var count = masterTable.get_dataItems().length;
        var txtPrdAvg;
        var ddl_CutUom;
        var lblWidth;
        var item;
        var Cutting_Avg;

        for (var i = 0; i < count; i++) {
            item = masterTable.get_dataItems()[i];

            ddl_CutUom = item.findElement("ddl_CutUom");
            lblWidth = item.findElement("lblWidth");
            txtPrdAvg = item.findElement("txtPrdAvg");
            Cutting_Avg = item.findElement("lblCutAvg");  //Cutting Avg.

            if (lblWidth.value == "0" || lblWidth.value.trim() == "") {
                alert('Please Enter Width');
                lblWidth.focus();
                return false;
            }

            if (ddl_CutUom.value == "0") {
                alert('Please Select Cut. UOM');
                ddl_CutUom.focus();
                return false;
            }

            if (txtPrdAvg.value == "0" || txtPrdAvg.value.trim() == "") {
                alert('Please Enter Production Avg.');
                txtPrdAvg.focus();
                return false;
            }

            //if (txtPrdAvg.value != "0" && txtPrdAvg.value.trim() != "") {
            //    var cut_avg = parseFloat(Cutting_Avg.innerHTML);
            //    var per = cut_avg - ((cut_avg * 25) / 100);
            //    var perGreater = cut_avg + ((cut_avg * 25) / 100);
            //    if (txtPrdAvg.value > per) {

            //    }
            //    else {
            //        alert('Prod Avg.(' + txtPrdAvg.value + ') Is Less Than 25% Of Cutting Avg.(' + cut_avg + ') ');
            //        txtPrdAvg.focus();
            //        return false;
            //    }
            //    if (txtPrdAvg.value < perGreater) {

            //    }
            //    else {
            //        alert('Prod Avg.(' + txtPrdAvg.value + ') Is Greater Than 25% Of Cutting Avg.(' + cut_avg + ') ');
            //        txtPrdAvg.focus();
            //        return false;
            //    }
            //}

        }
    }
</script>
<script language="JavaScript" type="text/javascript">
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
<style type="text/css">
    .td {
        font-size: 14px;
        font-family: Calibri;
        width: 120px;
    }

    .Pnl {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: none;
    }

    .Pnl_Show {
        border: 3px #becbcb solid;
        -webkit-border-radius: 10px;
        -moz-border-radius: 10px;
        border-radius: 10px;
        -moz-box-shadow: 0px -6px 11px 2px #888888;
        -webkit-box-shadow: 0px -6px 11px 2px #888888;
        box-shadow: 0px -6px 11px 2px #888888;
        display: normal;
    }

    .td1 {
        font-size: 14px;
        font-family: Calibri;
        width: 120px;
        font-weight: bold;
    }

    .tdsize {
        font-size: 15px;
        font-weight: bold;
        width: 150px;
    }

    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .textbox2 {
        background-image: url(images/bg.png);
        border: 1px solid #faab09;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .tdcomman {
        font-size: 14px;
        font-family: Calibri;
    }

    .ordername {
        font-size: 18px;
        font-family: Calibri;
        font-weight: bold;
    }

    .B_DropDown {
        height: 20px;
        font-size: 11px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
        border-radius: 3px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
        padding-bottom: 4px;
    }

    .tdButton {
        font-size: 13px;
        font-family: Verdana;
    }

    .tdmain {
        width: 400px;
    }

    .text {
        font-size: 11px;
        font-family: Calibri;
        text-align: left;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }



    .auto-style3 {
        width: 60px;
    }

    .auto-style4 {
        font-size: 14px;
        font-family: Calibri;
        width: 60px;
    }

    .display {
        display: normal;
    }

    .hide {
        display: none;
    }
</style>
<style type="text/css">
    .Label {
        font-size: 20px;
        font-family: Calibri;
        font-weight: bold;
        text-decoration: underline;
    }

    .lblTot {
        font-weight: bold;
        font-family: Calibri;
        font-size: 13px;
        width: 50px;
    }

    .B_DropDown {
        height: 20px;
        font-size: 11px;
        font-family: Calibri;
        text-align: left;
        padding-left: 1px;
        border-radius: 3px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
        padding-bottom: 4px;
    }

    .tdButton {
        font-size: 13px;
        font-family: Verdana;
    }

    .text {
        font-size: 11px;
        font-family: Calibri;
        text-align: right;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .text {
        font-size: 11px;
        font-family: Calibri;
        text-align: right;
        padding-left: 2px;
        height: 15px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }

    .textCost {
        font-size: 12px;
        font-family: Calibri;
        text-align: right;
        padding-left: 2px;
        height: 18px;
        width:50px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }
    .DropDownCost {
        font-size: 12px;
        font-family: Calibri;
        text-align:left;
        padding-left: 1px;
        height: 18px;
        width: 80px;
        border-radius: 4px;
        box-shadow: 1px 1px 5px #CCC;
        border: 1px solid #CCC;
    }
</style>
<style type="text/css">
    .modalBackGround {
        background-color: gray;
        filter: alpha(opacity=50);
        opacity: 0.7;
    }
    .BorderStyle {
        background-color: #FFFFFF;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }
    .auto-style5 {
        width: 570px;
        height: 19px;
    }
    .auto-style6 {
        font-weight: bold;
        font-family: Calibri;
        font-size: 13px;
        width: 50px;
        height: 19px;
    }
    .auto-style7 {
        width: 160px;
        height: 40px;
    }
    .auto-style8 {
        width: 240px;
        height: 40px;
    }
    .auto-style9 {
        height: 40px;
    }
</style>

<table style="width: 1267px">
    <tr>
        <td class="tdmain">
            <table>
                <tr>
                    <td style="width: 200px"></td>
                    <td style="font-family: Calibri; font-size: 20px; font-weight: bold; width: 200px">
                        <asp:Label ID="lblMode" runat="server" Text="Add Mode" ForeColor="white" BackColor="Gray"></asp:Label>
                    </td>
                </tr>
            </table>
        </td>
        <td class="tdmain">
            <table>
                <tr>
                    <td style="width: 200px"></td>

                    <td style="width: 200px">
                        <asp:Label ID="lblordername" runat="server" CssClass="ordername"></asp:Label></td>

                </tr>
            </table>

        </td>
        <td class="tdmain" align="right">
            <table border="1">
                <tr>
                    <td>
                        <asp:ImageButton ID="imgPrint" runat="server" Enabled="false" ToolTip="Print" ImageUrl="~/images/Print.jpg" Width="30px" Height="30px" OnClientClick="return checkPrint();" OnClick="imgPrint_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="imgAdd" runat="server" ToolTip="Add" ImageUrl="~/images/Add.jpg" Width="30px" Height="30px" OnClick="imgAdd_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="imgEdit" runat="server" ToolTip="Edit" ImageUrl="~/images/Update.gif" Width="30px" Height="30px" Enabled="false" OnClick="imgEdit_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="imgsave" runat="server" OnClick="imgsave_Click" OnClientClick=" return checkJobber();" ToolTip="Save"
                             Height="30px" ImageUrl="~/images/Save.png" Width="30px" />
                    </td>
                </tr>
            </table>
        </td>
    </tr>
</table>
<table style="width: 1267px">
    <tr>
        <td style="width: 150px; padding-left: 10px; font-weight: bold" class="tdcomman">Jobber/Alias Name</td>
        <td style="width: 300px">
            <asp:DropDownList ID="ddlJobber" runat="server" Width="200px" CssClass="B_DropDown" AutoPostBack="true" OnSelectedIndexChanged="ddlJobber_SelectedIndexChanged"></asp:DropDownList>
            <asp:Label ID="lblaliasname" Font-Size="9px" runat="server"></asp:Label>
        </td>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">
            <asp:Label ID="lblfromparty" runat="server" Visible="False">From Party</asp:Label>
        </td>
        <td style="width: 200px" class="tdcomman">
            <asp:DropDownList ID="ddlFromParty" runat="server" Width="200px" CssClass="B_DropDown" Visible="False"></asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman" id="tdordernolabel" runat="server" visible="false">Job Order No</td>
        <td style="width: 150px" id="tdordernodrop" runat="server" visible="false">
            <asp:DropDownList ID="ddl_OrderNo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_OrderNo_SelectedIndexChanged" CssClass="B_DropDown" Width="150px" Enabled="false"></asp:DropDownList>
        </td>

        <td style="width: 70px; padding-left: 10px; font-weight: bold" class="tdcomman" runat="server" id="tdOrderDate">Order Date</td>
        <td style="width: 60px">
            <asp:TextBox ID="lblDate" runat="server" Width="60px" Enabled="false" CssClass="text"></asp:TextBox><asp:CalendarExtender ID="cdate" runat="server" TargetControlID="lblDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
        </td>
        <td style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman">Delivery Date</td>
        <td class="auto-style3">
            <asp:TextBox ID="txtDeliveryDate" runat="server" Width="60px" CssClass="text" Enabled="false" BackColor="White"></asp:TextBox><asp:CalendarExtender ID="cdate2" runat="server" TargetControlID="txtDeliveryDate" Format="dd-MMM-yyyy"></asp:CalendarExtender>
        </td>

    </tr>
    <tr>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Buyer</td>
        <td style="width: 150px" class="tdcomman">
            <asp:Label ID="lblBuyer" runat="server"></asp:Label>
        </td>
        <td style="width: 70px; padding-left: 10px; font-weight: bold" class="tdcomman">Style</td>
        <td style="width: 60px;" class="tdcomman">
            <asp:Label ID="lblStyle" runat="server"></asp:Label>
        </td>

        <td style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman">Key Number</td>
        <td class="auto-style4">
            <asp:Label ID="lblKeyNo" runat="server"></asp:Label>
        </td>
    </tr>

    <tr id="tdboquantity" runat="server" visible="false">
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">BO Quantity</td>
        <td style="width: 150px" class="tdcomman">
            <asp:Label ID="lblBoQuantity" runat="server"></asp:Label>
        </td>
        <td style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman">BO Quantity with Extra %</td>
        <td style="width: 150px" class="tdcomman">
            <asp:Label ID="lblboWithExtra" runat="server"></asp:Label>
        </td>
        <td style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman">Total Quantity</td>
        <td style="width: 150px" class="tdcomman">
            <asp:Label ID="lblTotQuantity" runat="server"></asp:Label>
            <asp:Label ID="lblcheckdate" runat="server" Visible="false"></asp:Label>
        </td>

    </tr>
    <tr>
        <td id="tdcat" runat="server" class="tdcomman" style="padding-left: 10px; font-weight: bold; width: 180px" align="left" visible="false">Select Embroidery Category :</td>
        <td style="width: 80px" id="tddropcodes" runat="server" visible="false">
            <asp:DropDownList ID="drpCodes" runat="server" CssClass="B_DropDown" Visible="false">
                <asp:ListItem Text="-Select-" Value="0"> </asp:ListItem>
                <asp:ListItem Text="COMPUTER" Value="COMPUTER"></asp:ListItem>
                <asp:ListItem Text="CUTTING" Value="CUTTING"></asp:ListItem>
                <asp:ListItem Text="HAND" Value="HAND"></asp:ListItem>
                <asp:ListItem Text="MACHINE" Value="MACHINE"></asp:ListItem>
                <asp:ListItem Text="PINTUCK" Value="PINTUCK"></asp:ListItem>
                <asp:ListItem Text="PRINT" Value="PRINT"></asp:ListItem>
            </asp:DropDownList></td>
        <td style="text-align: right">
           
        </td>
        <td></td>
        <td></td>
        <td></td>
    </tr>
    <tr>
        <td style="font-family: Calibri; font-size: 14px; padding-left: 10px; font-weight: bold" class="auto-style7">Enter Remark</td>
        <td style="font-family: Calibri; font-size: 12px; " class="auto-style8">
            <asp:TextBox ID="txtremark" runat="server" Width="240px" TextMode="MultiLine"></asp:TextBox></td>
         <td class="auto-style9">  <asp:panel id="DivOrder" runat="server" Width="158px" >
            <asp:RadioButton ID="RdSampling" runat="server"  Text="Sampling" GroupName="a" />
            &nbsp;&nbsp;&nbsp;
            <asp:RadioButton ID="RdBulk" runat="server" Text="Bulk" GroupName="a"  />
                </asp:panel></td>
        <td class="auto-style9"></td>
        <td style="padding-left: 10px; font-weight: bold" class="auto-style9" >
            <asp:Label ID="lblGSTBillHead" runat="server"  Font-Size="Small" style="font-weight: 700"></asp:Label>
            <br />
            <asp:DropDownList ID="ddl_GSTBillHead" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_OrderNo_SelectedIndexChanged" CssClass="B_DropDown" Width="150px" Enabled="false"></asp:DropDownList>
        </td>
        <td class="auto-style9" >
            <asp:TextBox ID="txtBillHeadValue" runat="server" Width="100px" CssClass="text"  BackColor="White"></asp:TextBox>
            
        </td>
    </tr>
    <tr>
        <td align="left" class="td" style="font-weight: bold; padding-left: 10px" id="tdchallan" runat="server">Challan Number -</td>
        <td>
            <asp:Label ID="lblchallanno" runat="server"></asp:Label></td>
        <td></td>
        <td></td>
        <td style="padding-left: 10px; font-weight: bold" class="tdcomman">Approx Value</td>
        <td>
            <asp:TextBox ID="txtApproxValue" runat="server" Width="60px" CssClass="text"  BackColor="White"></asp:TextBox>
            
        </td>
    </tr>


</table>

<%-- Grid Section--%>
<table style="width: 1267px">
    <tr>
        <td>
            <table>
                <tr>
                    <td style="width: 570px; text-align: right; font-family: Calibri; font-size: 13px; font-weight: bold">Size
                    </td>
                    <td class="lblTot"></td>
                    <td class="lblTot" id="tds1" runat="server">
                        <asp:Label ID="s1" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds2" runat="server">
                        <asp:Label ID="s2" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds3" runat="server">
                        <asp:Label ID="s3" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds4" runat="server">
                        <asp:Label ID="s4" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds5" runat="server">
                        <asp:Label ID="s5" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds6" runat="server">
                        <asp:Label ID="s6" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds7" runat="server">
                        <asp:Label ID="s7" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds8" runat="server">
                        <asp:Label ID="s8" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds9" runat="server">
                        <asp:Label ID="s9" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds10" runat="server">
                        <asp:Label ID="s10" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds11" runat="server">
                        <asp:Label ID="s11" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds12" runat="server">
                        <asp:Label ID="s12" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds13" runat="server">
                        <asp:Label ID="s13" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds14" runat="server">
                        <asp:Label ID="s14" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tds15" runat="server">
                        <asp:Label ID="s15" runat="server"></asp:Label></td>
                    <td class="lblTot" id="tdTot" runat="server">
                        <asp:Label ID="lblTotal" runat="server" Text="Total"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td style="text-align: right; font-family: Calibri; font-size: 13px; font-weight: bold" class="auto-style5">Grand Total
                    </td>
                    <td class="auto-style6"></td>
                    <td class="auto-style6" id="tdvals1" runat="server">
                        <asp:Label ID="lblTot_S1" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals2" runat="server">
                        <asp:Label ID="lblTot_S2" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals3" runat="server">
                        <asp:Label ID="lblTot_S3" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals4" runat="server">
                        <asp:Label ID="lblTot_S4" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals5" runat="server">
                        <asp:Label ID="lblTot_S5" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals6" runat="server">
                        <asp:Label ID="lblTot_S6" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals7" runat="server">
                        <asp:Label ID="lblTot_S7" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals8" runat="server">
                        <asp:Label ID="lblTot_S8" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals9" runat="server">
                        <asp:Label ID="lblTot_S9" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals10" runat="server">
                        <asp:Label ID="lblTot_S10" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals11" runat="server">
                        <asp:Label ID="lblTot_S11" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals12" runat="server">
                        <asp:Label ID="lblTot_S12" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals13" runat="server">
                        <asp:Label ID="lblTot_S13" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals14" runat="server">
                        <asp:Label ID="lblTot_S14" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvals15" runat="server">
                        <asp:Label ID="lblTot_S15" runat="server" Text="0"></asp:Label></td>
                    <td class="auto-style6" id="tdvalTot" runat="server">
                        <asp:Label ID="lblTot_Total" runat="server" Text="0"></asp:Label></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td>
            <telerik:RadGrid ID="gv_ProdSizeEntry" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1267px" OnItemDataBound="gv_ProdSizeEntry_ItemDataBound" OnItemCreated="gv_ProdSizeEntry_ItemCreated">
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Select">
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkselectall" runat="server" onclick="Check_All(this);" />
                            </HeaderTemplate>
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="20px" />
                            <ItemStyle HorizontalAlign="Left" Width="20px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:CheckBox ID="chkselect" runat="server" />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Style" UniqueName="Style">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleName") %>' Visible="false"></asp:Label>
                                <asp:Label ID="lblItemDesc" runat="server" Text='<%#Eval("ItemDesc") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Color" UniqueName="Color">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("colorName") %>'></asp:Label>
                                <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("ColorID") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Print" UniqueName="Print">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PrintID") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Key Number" UniqueName="Key Number">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblkeyNo" runat="server" Text='<%#Eval("KeyNo") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="EDP Number <br/> Desc." UniqueName="EDP Number">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbledpnumber" runat="server" Text='<%#Eval("EDP_NUMBER") %>'></asp:Label>
                                <br />      <br />
                                     <asp:Label ID="LblDESCRIPTION" runat="server" Text='<%#Eval("ItemDesc") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="PO Number" UniqueName="EDP Number">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblpoNumber" runat="server" Text='<%#Eval("PONUMBER") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <%--<telerik:GridTemplateColumn HeaderText="Party" UniqueName="Party">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblparty" runat="server" Text='<%#Eval("PartyName") %>'></asp:Label>
                                <asp:Label ID="lblpartyid" runat="server" Text='<%#Eval("party") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>--%>
                        <telerik:GridTemplateColumn HeaderText="BO Order Qty">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblOrder" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Production Order Qty">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblReqQty" runat="server" Text='<%#Eval("RecQty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Ex Factory Date">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblexFactorydate" runat="server" Text='<%#Eval("New_Ex_Factory") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S1" UniqueName="h_S1">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S1" runat="server" Text='<%#Eval("s1") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty1" runat="server" Text="0" Width="30px" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty1"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S2" UniqueName="h_S2">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S2" runat="server" Text='<%#Eval("s2") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty2" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty2"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S3" UniqueName="h_S3">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S3" runat="server" Text='<%#Eval("s3") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty3" runat="server" Width="30px" MaxLength="10" Text="0" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty3"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S4" UniqueName="h_S4">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S4" runat="server" Text='<%#Eval("s4") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty4" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty4"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S5" UniqueName="h_S5">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S5" runat="server" Text='<%#Eval("s5") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty5" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty5"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S6" UniqueName="h_S6">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S6" runat="server" Text='<%#Eval("s6") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty6" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty6"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S7" UniqueName="h_S7">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S7" runat="server" Text='<%#Eval("s7") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty7" runat="server" Width="30px" MaxLength="10" Text="0" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty7"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S8" UniqueName="h_S8">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S8" runat="server" Text='<%#Eval("s8") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty8" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty8"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S9" UniqueName="h_S9">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S9" runat="server" Text='<%#Eval("s9") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty9" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty9"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S10" UniqueName="h_S10">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S10" runat="server" Text='<%#Eval("s10") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty10" runat="server" Width="30px" MaxLength="10" Text="0" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty10"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S11" UniqueName="h_S11">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S11" runat="server" Text='<%#Eval("s11") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty11" runat="server" Width="30px" MaxLength="10" Text="0" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty11"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S12" UniqueName="h_S12">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S12" runat="server" Text='<%#Eval("s12") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty12" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty12"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S13" UniqueName="h_S13">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S13" runat="server" Text='<%#Eval("s13") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty13" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty13"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S14" UniqueName="h_S14">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S14" runat="server" Text='<%#Eval("s14") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty14" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty14"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S15" UniqueName="h_S15">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S15" runat="server" Text='<%#Eval("s15") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty15" runat="server" Width="30px" Text="0" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty15"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Bal Qty">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_BalTotal" runat="server" Font-Size="14px" Text='<%#Eval("BalQty") %>'></asp:Label>
                                    <br />
                                    <br />
                                    <asp:Label ID="lbl_BalCurrent" runat="server" Font-Size="14px" ForeColor="#6297BC"></asp:Label>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </td>
    </tr>
</table>
<table style="width: 1267px">
    <tr>
        <td>
            <telerik:RadGrid ID="Gv_Update" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1267px" OnItemCreated="Gv_Update_ItemCreated" Visible="false">
                <MasterTableView>
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Select">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="20px" />
                            <ItemStyle HorizontalAlign="Left" Width="20px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkselectAllUpdate" runat="server" onclick="Check_AllUpdate(this);" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chkselectUpdate" runat="server" />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Style" UniqueName="Style">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="50px" />
                            <ItemStyle HorizontalAlign="Left" Width="50px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleName") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Item Desc." UniqueName="Item Desc">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblItemDesc" runat="server" Text='<%#Eval("ItemDesc") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Color" UniqueName="Color">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("colorName") %>'></asp:Label>
                                <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("ColorID") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Print" UniqueName="Print">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PrintID") %>' Visible="false"></asp:Label>

                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Key Number" UniqueName="Key Number">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblkeyNo" runat="server" Text='<%#Eval("KeyNo") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="EDP Number" UniqueName="EDP Number">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lbledpnumber" runat="server" Text='<%#Eval("EDP_NUMBER") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="PO Number" UniqueName="EDP Number">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblpoNumber" runat="server" Text='<%#Eval("PONUMBER") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <%--<telerik:GridTemplateColumn HeaderText="Party" UniqueName="Party">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblparty" runat="server" Text='<%#Eval("PartyName") %>'></asp:Label>
                                <asp:Label ID="lblpartyid" runat="server" Text='<%#Eval("party") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>--%>
                        <telerik:GridTemplateColumn HeaderText="BO Order Qty.">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblBoQty" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="PO Order Qty.">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblReqQty" runat="server" Text='<%#Eval("RecQty") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Bal Qty">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_BalTotal" runat="server" Font-Size="14px" Text='<%#Eval("BalQty") %>'></asp:Label>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Ex Factory Date">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                            <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblexFactorydateedit" runat="server" Text='<%#Eval("New_Ex_Factory") %>'></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S1" UniqueName="h_S1">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S1" runat="server" Text='<%#Eval("s1") %>' Font-Size="14px"></asp:Label>
                                    <br />

                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty1" runat="server" Text='<%#Eval("C_s1") %>' Width="30px" MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty1"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S2" UniqueName="h_S2">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S2" runat="server" Text='<%#Eval("s2") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty2" runat="server" Width="30px" Text='<%#Eval("C_s2") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty2"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S3" UniqueName="h_S3">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S3" runat="server" Text='<%#Eval("s3") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty3" runat="server" Width="30px" MaxLength="10" Text='<%#Eval("C_s3") %>' CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty3"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S4" UniqueName="h_S4">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S4" runat="server" Text='<%#Eval("s4") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty4" runat="server" Width="30px" Text='<%#Eval("C_s4") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty4"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S5" UniqueName="h_S5">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S5" runat="server" Text='<%#Eval("s5") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty5" runat="server" Width="30px" Text='<%#Eval("C_s5") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty5"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S6" UniqueName="h_S6">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S6" runat="server" Text='<%#Eval("s6") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty6" runat="server" Width="30px" Text='<%#Eval("C_s6") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty6"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S7" UniqueName="h_S7">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S7" runat="server" Text='<%#Eval("s7") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty7" runat="server" Width="30px" MaxLength="10" Text='<%#Eval("C_s7") %>' CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty7"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S8" UniqueName="h_S8">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S8" runat="server" Text='<%#Eval("s8") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty8" runat="server" Width="30px" Text='<%#Eval("C_s8") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty8"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S9" UniqueName="h_S9">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S9" runat="server" Text='<%#Eval("s9") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty9" runat="server" Width="30px" Text='<%#Eval("C_s9") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty9"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S10" UniqueName="h_S10">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S10" runat="server" Text='<%#Eval("s10") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty10" runat="server" Width="30px" MaxLength="10" Text='<%#Eval("C_s10") %>' CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty10"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S11" UniqueName="h_S11">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S11" runat="server" Text='<%#Eval("s11") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty11" runat="server" Width="30px" MaxLength="10" Text='<%#Eval("C_s11") %>' CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty11"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S12" UniqueName="h_S12">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S12" runat="server" Text='<%#Eval("s12") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty12" runat="server" Width="30px" Text='<%#Eval("C_s12") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty12"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S13" UniqueName="h_S13">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S13" runat="server" Text='<%#Eval("s13") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty13" runat="server" Width="30px" Text='<%#Eval("C_s13") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty13"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S14" UniqueName="h_S14">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S14" runat="server" Text='<%#Eval("s14") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty14" runat="server" Width="30px" Text='<%#Eval("C_s14") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty14"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="S15" UniqueName="h_S15">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lbl_S15" runat="server" Text='<%#Eval("s15") %>' Font-Size="14px"></asp:Label>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_CurrentQty15" runat="server" Width="30px" Text='<%#Eval("C_s15") %>' MaxLength="10" CssClass="textbox" onKeyup="checkNumeric(this);"></asp:TextBox>
                                    <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty15"></asp:FilteredTextBoxExtender>--%>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                        <telerik:GridTemplateColumn HeaderText="Total Qty">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                            <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <span style="text-align: center">
                                    <asp:Label ID="lblTotalQty" runat="server" Font-Size="14px" Text='<%#Eval("TotalQty") %>'></asp:Label>
                                    <br />
                                    <br />
                                    <asp:Label ID="lbl_BalCurrent" runat="server" Font-Size="14px" ForeColor="#6297BC" Text='<%#Eval("C_RecQty") %>'></asp:Label>
                                </span>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </td>
    </tr>
</table>
<%--<telerik:GridTemplateColumn HeaderText="Party" UniqueName="Party">
                            <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                            <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                            <ItemTemplate>
                                <asp:Label ID="lblparty" runat="server" Text='<%#Eval("PartyName") %>'></asp:Label>
                                <asp:Label ID="lblpartyid" runat="server" Text='<%#Eval("party") %>' Visible="false"></asp:Label>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>--%><%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty1"></asp:FilteredTextBoxExtender>--%>
<table>
    <tr>
        <td>
            <asp:Button ID="TargetButton" runat="server" Style="display: none" />
            <asp:ModalPopupExtender ID="ShowUserInfoModalPopUp" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUserInfoModalPopUp" DropShadow="true" TargetControlID="TargetButton" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25">
            </asp:ModalPopupExtender>
            <asp:Panel ID="pnlmain" runat="server" Style="display: none" BackColor="WhiteSmoke">
                <asp:Panel ID="UserInfoPanel" runat="server" ScrollBars="Auto" Height="600px" CssClass="BorderStyle">
                    <%--  <asp:UpdatePanel ID="UserInfoUpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>--%>
                    <%--<uc1:Production_Avg runat="server" ID="Production_Avg" Visible="false" />--%>
                    <table >
                        <tr>
                            <td class="Label">Production Avg. (After PP)
                            </td>
                        </tr>
                          <tr>
                        <td style="text-align: right">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnFinalSave" runat="server" CssClass="tdButton" Text="Save & Exit" OnClientClick=" return validatePP()" OnClick="btnFinalSave_Click" /></td>
                                    <td><%--<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" /> --%>    <a href="#" id="Cancel" onclick="$find('ShowUserInfoModalPopUp').hide(); return false;">Cancel</a></td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                        <tr>
                            <td>
                                <asp:Label ID="lbltimecheck" runat="server" Visible="false"></asp:Label>
                                <telerik:RadGrid ID="grd_ProductionAvg" runat="server" Skin="Office2007" AutoGenerateColumns="false" OnItemDataBound="grd_ProductionAvg_ItemDataBound">
                                    <MasterTableView>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="Fabric">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblkeyNoPP" runat="server" Visible="false" Text='<%#Eval("Key_number") %>'></asp:Label>
                                                    <asp:Label ID="lblFabric" runat="server" Text='<%#Eval("fabricName") %>'></asp:Label>
                                                    <asp:Label ID="lblfabid" runat="server" Text='<%#Eval("Fabric") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyleId" runat="server" Text='<%#Eval("Style_Fab_ID") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblMatType" runat="server" Text='<%#Eval("Type") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblSizeID" runat="server" Text='<%#Eval("SizeId") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Print">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrint" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                                    <asp:Label ID="lblprintid" runat="server" Text='<%#Eval("Print") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Colour">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcolour" runat="server" Text='<%#Eval("ColourName") %>'></asp:Label>
                                                    <asp:Label ID="lblcolourid" runat="server" Text='<%#Eval("Colour") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Quality">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblQuality" runat="server" Text='<%#Eval("qualityName") %>'></asp:Label>
                                                    <asp:Label ID="lblqualityId" runat="server" Text='<%#Eval("QUALITY") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cuttable Width">
                                                <HeaderStyle Width="20px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcwidth" runat="server" Text='<%#Eval("width") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Fabric Type">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFtype" runat="server" Text='<%#Eval("Fabric_type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Processed Fabric">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProcessFabric" runat="server" Text='<%#Eval("Fab_Acc_Process") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Type">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseType" runat="server" Text='<%#Eval("PurchaseName") %>'></asp:Label>
                                                    <asp:Label ID="lblpid" runat="server" Text='<%#Eval("Purchase_type") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cons Unit">
                                                <HeaderStyle Width="50px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblconsUnit" runat="server" Text='<%#Eval("iunit") %>' CssClass="hide"></asp:Label>
                                                    <asp:Label ID="lblIunitName" runat="server" Text='<%#Eval("UNITS") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Unit">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseUnit" runat="server" Text='<%#Eval("Punit") %>' CssClass="hide" ></asp:Label>
                                                    <asp:Label ID="lblPunit" runat="server" Text='<%#Eval("DESCRIPTION") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Width">
                                                <HeaderStyle Width="40px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:TextBox ID="lblWidth" runat="server" Text='<%#Eval("PP_Width") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="3"></asp:TextBox>
                                                    <asp:Label ID="lblcutuom" runat="server" Text='<%#Eval("Final_UOM") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cut. UOM">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_CutUom" runat="server" CssClass="B_DropDown">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="KGS" Value="5"></asp:ListItem>
                                                        <asp:ListItem Text="MTR" Value="2"></asp:ListItem>
                                                        <asp:ListItem Text="YRD" Value="14"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Prod. Avg. (After PP)">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtPrdAvg" runat="server" Text='<%#Eval("revised_cutting_avg") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7"></asp:TextBox>
                                                    <asp:Label ID="lblprdAvg" runat="server" Text='<%#Eval("revised_cutting_avg") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblCutAvg" runat="server" Text='<%#Eval("Cutting_Avg") %>' CssClass="hide"></asp:Label>
                                                    <asp:HiddenField ID="hdCplReq" runat="server" Value ='<%#Eval("CplReq") %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Layer Wastage">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtLayerWastage" runat="server" Text='<%#Eval("PP_Cut_wastage") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7"></asp:TextBox>                                                    
                                                    <asp:HiddenField ID="HdLayer" runat="server" Value='<%#Eval("PP_Cut_wastage") %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="CPL %">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCplPer" runat="server" Text='<%#Eval("PP_CPL_Wastage") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="7"></asp:TextBox>                                                    
                                                    <asp:HiddenField ID="HdCplPer" runat="server" Value='<%#Eval("PP_CPL_Wastage") %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>

                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                    <%--                </ContentTemplate>
            </asp:UpdatePanel>     --%>
                </asp:Panel>
                
            </asp:Panel>
        </td>
    </tr>
</table>
<asp:Button ID="Button2" runat="server" Style="display: none" />
<asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="Panel2" BehaviorID="ModalPopupExtender1" DropShadow="true" TargetControlID="Button2" RepositionMode="RepositionOnWindowResizeAndScroll" Y="250" CancelControlID="BtbnCancel" >
</asp:ModalPopupExtender>
<asp:Panel ID="Panel2" runat="server" Style="display: none" BackColor="WhiteSmoke">
    <asp:Panel ID="Panel3" runat="server" ScrollBars="Auto" Height="200px" Width="250px" CssClass="BorderStyle">
        <table style="width: 100%">
            <tr>
                <td></td>
                <td style="text-align: right">
                    <asp:Button ID="BtbnCancel" runat="server" Text="X" />
                </td>
            </tr>
             <tr>
                <td style="font-family: Calibri; font-weight:bold; font-size: 12px; text-underline-position:below" colspan="2"><u>Sewing Job Work Cost</u></td>
                
            </tr>
            <tr><td ></td><td ></td></tr>
                        <tr><td ></td><td ></td></tr>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 11px">Work Type</td>
                <td>
                    <asp:DropDownList ID="DDLWorkType" runat="server" CssClass="DropDownCost">
                        <asp:ListItem Text="Job Work" Value="Job Work"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 11px">Cost Type</td>
                <td>
                    <asp:DropDownList ID="DDLCostType" runat="server" CssClass="DropDownCost">
                        <asp:ListItem Text="Approx" Value="Approx"></asp:ListItem>
                        <asp:ListItem Text="Fixed" Value="Fixed"></asp:ListItem>
                        <asp:ListItem Text="No Billing" Value="No Billing"></asp:ListItem>
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td style="font-family: Calibri; font-weight: bold; font-size: 11px">Job Work Cost</td>
                <td>
                    <asp:TextBox ID="TxtCost" runat="server" Text="0" CssClass="textCost" onKeyup="checkNumeric(this);"></asp:TextBox>
                </td>
            </tr>
            <tr>
                <td></td>
                <td></td>
            </tr>
            <tr>
                <td></td>
                <td style="text-align: right; padding-right: 20px">
                    <asp:Button ID="BtnsaveAppRate" runat="server" Text="Save" OnClick="BtnsaveAppRate_Click" />
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Panel>
