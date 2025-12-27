<%@ Control Language="C#" AutoEventWireup="true" Inherits="Production_new_Entry_Received_CuttingEntry_Sizewise_ProductionEntry_SizeWiseUC" CodeFile="ProductionEntry_SizeWiseUC.ascx.cs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<link href="../../../../css/main.css" rel="stylesheet" />
<link href="../../../../windowfiles/dhtmlwindow.css" rel="stylesheet" />
<script src="../../../../windowfiles/dhtmlwindow.js"></script>


<link href="../../../Bootstrap/css/bootstrap.min.css" rel="stylesheet" />
<link href="../../../../Bootstrap/font-awesome/css/font-awesome.min.css" rel="stylesheet" type="text/css" />


<%--Validation--%>
<script type="text/javascript">
    function Validation(index, col) {
        var masterTable = $find("<%=gv_ProdHourEntry.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty = row[index].findElement("txt_CurrentQty" + col);
        var lbl_SBal = row[index].findElement("lbl_S" + col);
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


        var lbl_alreadyExtra = row[index].findElement("lbl_Extra");

        // alert(lbl_alreadyExtra.innerHTML);

        var extra = (((parseInt(txt_CurrentQty1.value) - parseInt(lbl_S1.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty1.value) - parseInt(lbl_S1.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty2.value) - parseInt(lbl_S2.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty2.value) - parseInt(lbl_S2.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty3.value) - parseInt(lbl_S3.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty3.value) - parseInt(lbl_S3.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty4.value) - parseInt(lbl_S4.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty4.value) - parseInt(lbl_S4.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty5.value) - parseInt(lbl_S5.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty5.value) - parseInt(lbl_S5.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty6.value) - parseInt(lbl_S6.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty6.value) - parseInt(lbl_S6.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty7.value) - parseInt(lbl_S7.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty7.value) - parseInt(lbl_S7.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty8.value) - parseInt(lbl_S8.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty8.value) - parseInt(lbl_S8.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty9.value) - parseInt(lbl_S9.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty9.value) - parseInt(lbl_S9.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty10.value) - parseInt(lbl_S10.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty10.value) - parseInt(lbl_S10.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty12.value) - parseInt(lbl_S12.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty12.value) - parseInt(lbl_S12.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty13.value) - parseInt(lbl_S13.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty13.value) - parseInt(lbl_S13.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty14.value) - parseInt(lbl_S14.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty14.value) - parseInt(lbl_S14.innerHTML)) : 0);
        extra = extra + (((parseInt(txt_CurrentQty15.value) - parseInt(lbl_S15.innerHTML)) > 0 && parseInt(lbl_S1.innerHTML) > 0) ? (parseInt(txt_CurrentQty15.value) - parseInt(lbl_S15.innerHTML)) : 0);



        //  alert(extra);




        if (parseInt(lbl_alreadyExtra.innerHTML) < parseInt(extra)) {
            alert("Current Qty should be less then or equal to Balance Qty.");
            txt_CurrentQty.value = lbl_SBal.innerHTML;
        }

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




        var st = 0;

        if (parseInt(lbl_S1.innerHTML) < 0) {
            txt_CurrentQty1.value = 0;
        }
        if (parseInt(lbl_S2.innerHTML) < 0) {
            txt_CurrentQty2.value = 0;
        }
        if (parseInt(lbl_S3.innerHTML) < 0) {
            txt_CurrentQty3.value = 0;
        }
        if (parseInt(lbl_S4.innerHTML) < 0) {
            txt_CurrentQty4.value = 0;
        }
        if (parseInt(lbl_S5.innerHTML) < 0) {
            txt_CurrentQty5.value = 0;
        }
        if (parseInt(lbl_S6.innerHTML) < 0) {
            txt_CurrentQty6.value = 0;
        }
        if (parseInt(lbl_S7.innerHTML) < 0) {
            txt_CurrentQty7.value = 0;
        }
        if (parseInt(lbl_S8.innerHTML) < 0) {
            txt_CurrentQty8.value = 0;
        }
        if (parseInt(lbl_S9.innerHTML) < 0) {
            txt_CurrentQty9.value = 0;
        }
        if (parseInt(lbl_S10.innerHTML) < 0) {
            txt_CurrentQty10.value = 0;
        }
        if (parseInt(lbl_S11.innerHTML) < 0) {
            txt_CurrentQty11.value = 0;
        }
        if (parseInt(lbl_S12.innerHTML) < 0) {
            txt_CurrentQty12.value = 0;
        }
        if (parseInt(lbl_S13.innerHTML) < 0) {
            txt_CurrentQty13.value = 0;
        }
        if (parseInt(lbl_S14.innerHTML) < 0) {
            txt_CurrentQty14.value = 0;
        }
        if (parseInt(lbl_S15.innerHTML) < 0) {
            txt_CurrentQty15.value = 0;
        }

        //if (parseInt(lbl_S1.innerHTML) < parseInt(txt_CurrentQty1.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S1.innerHTML);
        // //   txt_CurrentQty1.value = lbl_S1.innerHTML;
        //}
        //else if (parseInt(lbl_S2.innerHTML) < parseInt(txt_CurrentQty2.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S2.innerHTML);
        // //   txt_CurrentQty2.value = lbl_S2.innerHTML;
        //}
        //else if (parseInt(lbl_S3.innerHTML) < parseInt(txt_CurrentQty3.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S3.innerHTML);
        //   // txt_CurrentQty3.value = lbl_S3.innerHTML;
        //}
        //else if (parseInt(lbl_S4.innerHTML) < parseInt(txt_CurrentQty4.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S4.innerHTML);
        //   // txt_CurrentQty4.value = lbl_S4.innerHTML;
        //}
        //else if (parseInt(lbl_S5.innerHTML) < parseInt(txt_CurrentQty5.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S5.innerHTML);
        //  //  txt_CurrentQty5.value = lbl_S5.innerHTML;
        //}
        //else if (parseInt(lbl_S6.innerHTML) < parseInt(txt_CurrentQty6.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S6.innerHTML);
        //  //  txt_CurrentQty6.value = lbl_S6.innerHTML;
        //}
        //else if (parseInt(lbl_S7.innerHTML) < parseInt(txt_CurrentQty7.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S7.innerHTML);
        //   // txt_CurrentQty7.value = lbl_S7.innerHTML;
        //}
        //else if (parseInt(lbl_S8.innerHTML) < parseInt(txt_CurrentQty8.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S8.innerHTML);
        //  //  txt_CurrentQty8.value = lbl_S8.innerHTML;
        //}
        //else if (parseInt(lbl_S9.innerHTML) < parseInt(txt_CurrentQty9.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S9.innerHTML);
        //   // txt_CurrentQty9.value = lbl_S9.innerHTML;
        //}
        //else if (parseInt(lbl_S10.innerHTML) < parseInt(txt_CurrentQty10.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S10.innerHTML);
        //  //  txt_CurrentQty10.value = lbl_S10.innerHTML;
        //}
        //else if (parseInt(lbl_S11.innerHTML) < parseInt(txt_CurrentQty11.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S11.innerHTML);
        //   // txt_CurrentQty11.value = lbl_S11.innerHTML;
        //}
        //else if (parseInt(lbl_S12.innerHTML) < parseInt(txt_CurrentQty12.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S12.innerHTML);
        //   // txt_CurrentQty12.value = lbl_S12.innerHTML;
        //}
        //else if (parseInt(lbl_S13.innerHTML) < parseInt(txt_CurrentQty13.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S13.innerHTML);
        //  //  txt_CurrentQty13.value = lbl_S13.innerHTML;
        //}
        //else if (parseInt(lbl_S14.innerHTML) < parseInt(txt_CurrentQty14.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S14.innerHTML);
        //  //  txt_CurrentQty14.value = lbl_S14.innerHTML;
        //}
        //else if (parseInt(lbl_S15.innerHTML) < parseInt(txt_CurrentQty15.value)) {
        //    st = 1;
        //    alert("Qty should be more then " + lbl_S15.innerHTML);
        //   // txt_CurrentQty15.value = lbl_S15.innerHTML;
        //}




        if (st == 1) {
            //alert("Current Qty should be less then or equal to Balance Qty.");
            st = 0;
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

        //  lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);
        lbl_BalCurrent.innerHTML = parseInt(txt1) + parseInt(txt2) + parseInt(txt3) + parseInt(txt4) + parseInt(txt5) + parseInt(txt6) + parseInt(txt7) + parseInt(txt8) + parseInt(txt9) + parseInt(txt10) + parseInt(txt11) + parseInt(txt12) + parseInt(txt13) + parseInt(txt14) + parseInt(txt15);
        calculate();
    }
    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please Enter  Numeric Value.');
            control.value = "0";
            control.focus();
        }
    }
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
        printWindow.document.write('<html><head><title>DIV Contents</title>');
        printWindow.document.write('</head><body>');

        printWindow.document.write('</body></html>');
        printWindow.document.write(panel.innerHTML);
        printWindow.document.close();
        setTimeout(function () {
            printWindow.print();
        }, 500);
        setTimeout(function () {
            printWindow.close();
        }, 500);
        return false;
    }

</script>
<%--LineWiseValidation--%>
<script type="text/javascript">
    function ValidationLine(index) {
        var masterTable = $find("<%=gvGridLineWise.ClientID %>").get_masterTableView();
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


        //if (parseInt(lbl_S1.innerHTML) < parseInt(txt_CurrentQty1.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty1.value = lbl_S1.innerHTML;
        //}
        //else if (parseInt(lbl_S2.innerHTML) < parseInt(txt_CurrentQty2.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty2.value = lbl_S2.innerHTML;
        //}
        //else if (parseInt(lbl_S3.innerHTML) < parseInt(txt_CurrentQty3.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty3.value = lbl_S3.innerHTML;
        //}
        //else if (parseInt(lbl_S4.innerHTML) < parseInt(txt_CurrentQty4.value)) {
        //    alert("Current Qty should be less then or equal to Balance .");
        //    txt_CurrentQty4.value = lbl_S4.innerHTML;
        //}
        //else if (parseInt(lbl_S5.innerHTML) < parseInt(txt_CurrentQty5.value)) {
        //    alert("Current Qty should be less then or equal to Balance .");
        //    txt_CurrentQty5.value = lbl_S5.innerHTML;
        //}
        //else if (parseInt(lbl_S6.innerHTML) < parseInt(txt_CurrentQty6.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty6.value = lbl_S6.innerHTML;
        //}
        //else if (parseInt(lbl_S7.innerHTML) < parseInt(txt_CurrentQty7.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty7.value = lbl_S7.innerHTML;
        //}
        //else if (parseInt(lbl_S8.innerHTML) < parseInt(txt_CurrentQty8.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty8.value = lbl_S8.innerHTML;
        //}
        //else if (parseInt(lbl_S9.innerHTML) < parseInt(txt_CurrentQty9.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty9.value = lbl_S9.innerHTML;
        //}
        //else if (parseInt(lbl_S10.innerHTML) < parseInt(txt_CurrentQty10.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty10.value = lbl_S10.innerHTML;
        //}
        //else if (parseInt(lbl_S11.innerHTML) < parseInt(txt_CurrentQty11.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty11.value = lbl_S11.innerHTML;
        //}
        //else if (parseInt(lbl_S12.innerHTML) < parseInt(txt_CurrentQty12.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty12.value = lbl_S12.innerHTML;
        //}
        //else if (parseInt(lbl_S13.innerHTML) < parseInt(txt_CurrentQty13.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty13.value = lbl_S13.innerHTML;
        //}
        //else if (parseInt(lbl_S14.innerHTML) < parseInt(txt_CurrentQty14.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty14.value = lbl_S14.innerHTML;
        //}
        //else if (parseInt(lbl_S15.innerHTML) < parseInt(txt_CurrentQty15.value)) {
        //    alert("Current Qty should be less then or equal to Balance Qty.");
        //    txt_CurrentQty15.value = lbl_S15.innerHTML;
        //}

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

        //  lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);
        lbl_BalCurrent.innerHTML = parseInt(txt1) + parseInt(txt2) + parseInt(txt3) + parseInt(txt4) + parseInt(txt5) + parseInt(txt6) + parseInt(txt7) + parseInt(txt8) + parseInt(txt9) + parseInt(txt10) + parseInt(txt11) + parseInt(txt12) + parseInt(txt13) + parseInt(txt14) + parseInt(txt15);
        calculateLine();
    }
    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please Enter  Numeric Value.');
            control.value = "0";
            control.focus();
        }
    }
    function PrintPanel() {
        var panel = document.getElementById("<%=Panel1.ClientID %>");
        var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
        printWindow.document.write('<html><head><title>DIV Contents</title>');
        printWindow.document.write('</head><body>');

        printWindow.document.write('</body></html>');
        printWindow.document.write(panel.innerHTML);
        printWindow.document.close();
        setTimeout(function () {
            printWindow.print();
        }, 500);
        setTimeout(function () {
            printWindow.close();
        }, 500);
        return false;
    }

</script>

<script language="javaScript" type="text/javascript">
    function checkFinalAvg(index) {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txtFinalAvg");
        var lbl_S1 = row[index].findElement("lblCutAvg");
        var cut_avg = parseFloat(lbl_S1.innerHTML);
        var final_avg = parseFloat(txt_CurrentQty1.value);


        var per = cut_avg - ((cut_avg * 10) / 100);
        var hidvalue = row[index].findElement("lblhidvalue");
        var perGreater = cut_avg + ((cut_avg * 10) / 100);
        if (final_avg < per) {
            var confirm1 = confirm('Final Avg. Is Less Than Cutting Avg.Do You Want To Continue(Y/N)?');
            if (confirm1) {
                hidvalue.innerHTML = "Yes";
            } else {
                hidvalue.innerHTML = "No";
            }
            //alert( confirm('Final Avg. Is Less Than 10%.Do You Want To Continue(Y/N)?'));
            // return false;
        }
        else if (final_avg > perGreater) {
            var confirm1 = confirm('Final Avg. Is Greater Cutting Avg.Do You Want To Continue(Y/N)?');
            if (confirm1) {
                hidvalue.innerHTML = "Yes";
            } else {
                hidvalue.innerHTML = "No";
            }
        }
    }

    function CheckCPLLayerZero(index) {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID %>").get_masterTableView();
        var row = masterTable.get_dataItems();
        var txt_CurrentQty1 = row[index].findElement("txtFinalAvg");

        var lbl_CPLWastage = row[index].findElement("lbl_CPLWastage");
        var lbl_wastage = row[index].findElement("lbl_wastage");
        var txtWastage = row[index].findElement("txtWastage");
        var txt_cplWastage = row[index].findElement("txt_cplWastage");
        //if (lbl_CPLWastage.innerHTML != 0 && txt_cplWastage.value == "0") {
        //    alert("CPL Wastage not allowed 0");
        //    txt_cplWastage.focus();
        //    return;
        //}

        //if (lbl_wastage.innerHTML != 0 && txtWastage.value == "0") {
        //    alert("Layer Wastage not allowed 0");
        //    txt_cplWastage.focus();
        //    return;
        //}
    }

</script>
<script language="javaScript" type="text/javascript">
    function checkNumeric(control) {
        if (isNaN(control.value)) {
            alert('Please Enter  Numeric Value.');
            control.value = "0";
            control.focus();
        }
    }
    function validatePP() {
        var masterTable = $find("<%=grd_ProductionAvg.ClientID%>").get_masterTableView();
        var count = masterTable.get_dataItems().length;
        var txtPrdAvg;
        var ddl_CutUom;
        var lblWidth;
        var txtWastage;
        var item;
        var ddl_Palla;
        var Cutting_Avg;
        var txtCplWastage;
        var lblPurchaseUnit;
        var ddl_Remark;
        var lbl_CPLReq;
        var lbl_PP_CPL_Wastage;
        var lbl_CPL_Per;
        var lblFinal_Sample_avg;

        var lbl_Requierd;
        //var cut_avg = parseFloat(lbl_S1.innerHTML);
        //var final_avg = parseFloat(txt_CurrentQty1.value);
        for (var i = 0; i <= count; i++) {
            item = masterTable.get_dataItems()[i];

            ddl_CutUom = item.findElement("ddl_CutUom");
            lblWidth = item.findElement("lblWidth");
            txtPrdAvg = item.findElement("txtFinalAvg");
            txtWastage = item.findElement("txtWastage");
            ddl_Palla = item.findElement("ddl_Palla");
            txtCplWastage = item.findElement("txt_cplWastage");

            //'END PALLA''ddl_Palla

            //alert(ddl_Palla.value);            

            var PrdAvg = 0;
            if (txtPrdAvg.value != "")
                PrdAvg = parseFloat(txtPrdAvg.value);

            if (ddl_Palla.value == 0 && (txtPrdAvg.value == ".0001" || txtPrdAvg.value == "0.0001" || txtPrdAvg.value == "0.001" || txtPrdAvg.value == ".001")) {
                //if (ddl_Palla.value == 0 && (PrdAvg == 0.0001 || PrdAvg == 0.0001 || PrdAvg == 0.001 || PrdAvg == 0.001)) {
                alert("Enter Avg.");
                return false;
            }

            lbl_CPLReq = item.findElement("lbl_CPLReq");
            lbl_CPL_Per = item.findElement("lbl_CPL_Per");
            lbl_PP_CPL_Wastage = item.findElement("lbl_PP_CPL_Wastage");
            ddl_Remark = item.findElement("ddl_Remark");
            lbl_Requierd = item.findElement("lbl_Requierd");
            Cutting_Avg = item.findElement("lbl_RevisedCutAvg");  //Cutting Avg.
            lblPurchaseUnit = item.findElement("lblPurchaseUnit");   //Purchase Unit
            lblFinal_Sample_avg = item.findElement("lblFinal_Sample_avg");


            if (lblPurchaseUnit.innerHTML == "KGS") {

            }
            else {
                if (parseFloat(lblWidth.value) == 0 || lblWidth.value.trim() == "") {
                    alert('Please Enter Width');
                    lblWidth.focus();
                    return false;
                }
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

            // As Discuss By Ajay Sir
            if (txtPrdAvg.value.trim() != "" & ddl_Palla.value == "0") {
                var cut_avg = parseFloat(Cutting_Avg.innerHTML);
                var per = cut_avg - ((cut_avg * 10) / 100);
                var perGreater = cut_avg + ((cut_avg * 10) / 100);

                if (txtPrdAvg.value > per) {
                }
                else {
                    alert('Final Avg.(' + txtPrdAvg.value + ') Is Less Than 10% Of Cutting Avg.(' + cut_avg + ') ');
                    txtPrdAvg.focus();
                    return false;
                }

                if (txtPrdAvg.value < perGreater) {
                }
                else {
                    alert('Final Avg.(' + txtPrdAvg.value + ') Is Greater Than 10% Of Cutting Avg.(' + cut_avg + ') ');
                    txtPrdAvg.focus();
                    return false;
                }
            }

            //if (txtWastage.value.trim() == "0" || txtWastage.value.trim() == "") {
            //    alert('Please Enter Layer Wastage Upto 20%');
            //    txtWastage.focus();
            //    return false;
            //}

            if (txtWastage.value.trim() > 23) {
                alert(' Layer Wastage Can Not Be Greater Than 23 %.');
                txtWastage.value = "0";
                txtWastage.focus();
                return false;
            }
            //if (txtCplWastage.value.trim() =="0" || txtCplWastage.value.trim() =="")
            //{
            //    alert("Please Enter CPL Wastage Upto 20%");
            //    txtCplWastage.focus();
            //    return false;
            //}
            if (txtCplWastage.value.trim() < 0) {
                alert("CPL Wastage Can Be Less Than Zero");
                txtCplWastage.focus();
                return false;
            }
            if (txtCplWastage.value.trim() > 23) {
                alert("CPL Wastage Can Not Be Greater Than 20% .");
                txtCplWastage.value = "0";
                txtCplWastage.focus();
                return false;
            }

            var Main = parseFloat(lblFinal_Sample_avg.innerHTML);

            var CalAvg = parseFloat(txtPrdAvg.value) + ((parseFloat(txtPrdAvg.value) * parseFloat(txtWastage.value)) / 100) + ((parseFloat(txtPrdAvg.value) * parseFloat(txtCplWastage.value)) / 100);

            var Diff = Math.abs(Main - CalAvg);
            var diffPer = (Diff * 100) / Main;

            if (diffPer > 15) {
                var r = confirm("Sample Avg.(" + Main.toFixed(3) + ") and Receiving Avg.(" + CalAvg.toFixed(3) + ") difference " + Diff.toFixed(3) + " . Are you want Continue.. ");
                if (r == true) {

                } else {
                    return false;
                }
            }

            // alert(lbl_CPLReq.innerHTML);
            if (lbl_Requierd.innerHTML.toString().toUpperCase() == "YES") {

                var selectedText = ddl_Remark.options[ddl_Remark.selectedIndex].text;
                // alert(selectedText);
                // alert(parseInt(txtCplWastage.value.trim()))

                if (txtCplWastage.value.trim() == '')
                    txtCplWastage.value = "0";



                if ((parseInt(txtCplWastage.value.trim()) == 0) && parseInt(lbl_CPL_Per.innerHTML.trim()) > 3) {
                    alert("CPL%(" + lbl_CPL_Per.innerHTML.trim() + ") found in Requisition. Enter CPL Wastage ");
                    txtCplWastage.focus();
                    return false;
                }

                //if (parseInt(txtCplWastage.value.trim()) <= 0 && lbl_CPLReq.innerHTML.toString().toUpperCase() == "YES" ) {
                //    alert("Enter CPL Wastage");
                //    txtCplWastage.focus();
                //    return false;
                //}

                if (parseInt(txtCplWastage.value.trim()) == 0 && selectedText == '') {
                    alert("Select Remark");
                    txtCplWastage.focus();
                    return false;
                }

                //if ( parseInt(txtCplWastage.value.trim()) == 0) {
                //    alert("CPL Wastage Can Not Be Zero");
                //    txtCplWastage.focus();
                //    return false;
                //}

                // As per Discuss Dillip Diff. Check Remove Dated 08-Dec-17
                //if ((parseFloat(lbl_PP_CPL_Wastage.innerHTML) + (parseFloat(lbl_PP_CPL_Wastage.innerHTML) * 20 / 100)) < parseFloat(txtCplWastage.value)) {
                //    alert("CPL Wastage Can Not Be Greater than docket 20% .");
                //    txtCplWastage.focus();
                //    return false;
                //}

                //if ((parseFloat(lbl_PP_CPL_Wastage.innerHTML) - (parseFloat(lbl_PP_CPL_Wastage.innerHTML) * 20 / 100)) > parseFloat(txtCplWastage.value)) {
                //    alert("CPL Wastage Can Not Be less than docket 20% .");
                //    txtCplWastage.focus();
                //    return false;
                //}

            }


        }
    }
    function checkJobber() {
        var id = document.getElementById("<%=ddlJobber.ClientID%>").value;
        var mode = document.getElementById("<%=lblMode.ClientID%>").innerHTML;
        if (id == "0" && mode == "Edit Mode") {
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

    function CheckRow(index) {
        var RowNo = parseInt(index) + parseInt(2);
        var CheckChalln = "ProductionEntry_SizeWiseUC_GVFabricReceiveapproval_ctl0" + parseInt(RowNo) + "_ChkSelect";
        CheckChalln = document.getElementById(CheckChalln);
        CheckChalln.checked = true;
    }

</script>
<style type="text/css">
    .GridHeader {
        padding: 4px 2px;
        color: #808080;
        border: solid 1px #525252;
        font-size: 0.9em;
    }

        .GridHeader hover {
            padding: 4px 2px;
            color: #525252;
            border: solid 1px #525252;
            font-size: 0.9em;
        }

    .TextNumeric {
        text-align: right;
        width: 40px;
        border: 1px solid;
        font-size: 12px;
    }

    .Button {
        background-color: #2FBDF1;
        border: 1px solid #0DA9D0;
        color-rendering: optimizeQuality;
    }

    .HeaderStyleCenter {
        text-align: center;
    }

    .HeaderStyleLeft {
        text-align: left;
        padding-left: 5px;
    }

    .pager a {
        border: 1px solid #EDF5FF;
        color: #0067A5;
        text-decoration: underline;
        padding: 2px 5px;
    }

    .pager span {
        background-color: #0067A5;
        border: 1px solid #DBEAFF;
        color: #FFFFFF;
        padding: 2px 5px;
    }


    .pager a:hover {
        color: #1E90FF;
    }

    .header {
        color: #FFFFFF;
        width: 221px;
        height: 60px;
        background-color: #808080;
        text-align: right;
        font-weight: 600;
        font-family: Calibri;
    }

    .headerLleft {
        color: #FFFFFF;
        width: 221px;
        height: 60px;
        background-color: #808080;
        text-align: left;
        font-weight: 600;
        font-family: Calibri;
    }


    .headerLCenter {
        color: #FFFFFF;
        width: 221px;
        height: 60px;
        background-color: #808080;
        text-align: center;
        font-weight: 600;
        font-family: Calibri;
    }

    .header Th:hover {
        color: #ff0000 !important;
        width: 221px;
        height: 60px;
        background-color: #808080 !important;
        text-align: center;
    }
</style>

<style>
    .textbox {
        background-image: url(images/bg.png);
        border: 1px solid #6297BC;
        width: 30px;
        text-align: center;
        tab-size: 4px;
        color: #6297BC;
        height: 13px;
    }

    .lblTot {
        font-weight: bold;
        font-family: Calibri;
        font-size: 13px;
        width: 50px;
    }

    .ordername {
        font-size: 18px;
        font-family: Calibri;
        font-weight: bold;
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

    .td {
        font-size: 14px;
        font-family: Calibri;
        width: 120px;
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


    .LineNo {
        font-size: 13px;
        font-family: Verdana;
        font-weight: bold;
    }

    .tdButton {
        font-size: 13px;
        font-family: Verdana;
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

    .Label {
        font-size: 20px;
        font-family: Calibri;
        font-weight: bold;
        text-decoration: underline;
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

    .TrStyle {
        border-bottom-style: solid;
        border-width: thin;
        border-bottom-color: #D08AD9;
    }

    .tdcomman {
        font-size: 14px;
        font-family: Calibri;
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

    .GridLabel {
        font-size: 12px;
        font-family: Calibri;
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
</style>
<%--Check -Uncheck --%>
<script language="JavaScript" type="text/javascript">
    function check(index) {
        var masterTable = $find("<%=gv_ProdHourEntry.ClientID %>").get_masterTableView();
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
</script>
<%--CheckLine--%>
<script language="JavaScript" type="text/javascript">
    function checkLine(index) {
        var masterTable = $find("<%=gvGridLineWise.ClientID %>").get_masterTableView();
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
            calculateLine();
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
            calculateLine();
            lbl_BalCurrent.innerHTML = "0";
        }

    }
</script>
<%--Check All--%>
<script language="JavaScript" type="text/javascript">
    function Check_All(id) {
        var masterTable = $find("<%=gv_ProdHourEntry.ClientID %>").get_masterTableView();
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


</script>
<%--CheckAllLine--%>
<script language="JavaScript" type="text/javascript">
    function Check_AllLine(id) {
        var masterTable = $find("<%=gvGridLineWise.ClientID %>").get_masterTableView();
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
                calculateLine();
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
                calculateLine();
            }
        }
    }


</script>
<%--Calculate--%>
<script language="JavaScript" type="text/javascript">
    function calculate() {
        var masterTable = $find("<%=gv_ProdHourEntry.ClientID%>").get_masterTableView();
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
<%--CalculateLine--%>
<script language="JavaScript" type="text/javascript">
    function calculateLine() {
        var masterTable = $find("<%=gvGridLineWise.ClientID%>").get_masterTableView();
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

                        <asp:ImageButton ID="imgPrint" runat="server" Visible="false" Enabled="false" ToolTip="Print" ImageUrl="~/images/Print.jpg" Width="30px" Height="30px" OnClientClick="return checkPrint();" OnClick="imgPrint_Click" />

                        <asp:ImageButton ID="imgConfirmData" runat="server" ToolTip="Print" ImageUrl="~/images/Print.jpg" Width="30px" Height="30px" OnClientClick="return checkPrint();" OnClick="imgConfirmData_Click" />
                    </td>

                    <td>
                        <asp:ImageButton ID="imgAdd" runat="server" ToolTip="Add" ImageUrl="~/images/Add.jpg" Width="30px" Height="30px" OnClick="imgAdd_Click" />

                    </td>
                    <td>
                        <asp:ImageButton ID="imgEdit" runat="server" ToolTip="Edit" ImageUrl="~/images/Update.gif" Enabled="false" Width="30px" Height="30px" OnClick="imgEdit_Click" />
                    </td>
                    <td>
                        <asp:ImageButton ID="imgsave" runat="server" OnClick="imgsave_Click" OnClientClick=" return checkJobber();" ToolTip="Save" Height="30px" ImageUrl="~/images/Save.png" Width="30px" /></td>
                    <asp:HiddenField ID="HPartyChk" runat="server" />
                </tr>
            </table>
        </td>
    </tr>
</table>
<table style="width: 1267px">
    <tr>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Jobber</td>
        <td style="width: 300px">
            <asp:DropDownList ID="ddlJobber" runat="server" Width="300px" CssClass="B_DropDown" AutoPostBack="true" OnSelectedIndexChanged="ddlJobber_SelectedIndexChanged"></asp:DropDownList>
        </td>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Alias Name</td>
        <td style="width: 200px" class="tdcomman">
            <asp:Label ID="lblaliasname" runat="server"></asp:Label>
        </td>
    </tr>
    <tr>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman" id="tdorderlabel" runat="server" visible="false">Job Order No</td>
        <td style="width: 150px" id="tdorderdrop" runat="server" visible="false">
            <asp:DropDownList ID="ddl_OrderNo" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddl_OrderNo_SelectedIndexChanged" CssClass="B_DropDown" Width="150px" Enabled="false"></asp:DropDownList>
        </td>
         <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">
                <asp:Label ID="lblCompany" runat="server" Text="Company"></asp:Label>
        </td>
        <td>
            <asp:DropDownList ID="DDLCompany" runat="server" Width="300px" CssClass="B_DropDown" ></asp:DropDownList>
        </td>

    </tr>
    <tr>
        <td style="width: 70px; padding-left: 10px; font-weight: bold" class="tdcomman" runat="server" id="tdOrderDate">Date</td>
        <td style="width: 60px">
            <asp:TextBox ID="lbl_Date" runat="server" Width="60px" CssClass="text" OnTextChanged="lbl_Date_TextChanged" AutoPostBack="true" Enabled="false"></asp:TextBox>
            <asp:CalendarExtender ID="cdate" runat="server" TargetControlID="lbl_Date" Format="dd-MMM-yyyy"></asp:CalendarExtender>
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
        <td style="width: 10px"></td>
        <td style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman" id="key" runat="server">Key Number</td>
        <td class="auto-style4">
            <asp:Label ID="lblkeyNo" runat="server"></asp:Label>
        </td>

    </tr>
    <tr>
        <td style="width: 70px; padding-left: 10px; font-weight: bold" class="tdcomman">Premises</td>
        <td style="width: 60px;" class="tdcomman">
            <asp:Label ID="lbl_Permises" runat="server"></asp:Label>
        </td>
        <td style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman" id="td_lineno" runat="server">Line Number</td>
        <td style="width: 60px;" class="tdcomman">
            <asp:Label ID="lblLine" runat="server"></asp:Label>
        </td>
        <td style="width: 10px"></td>
        <td style="width: 70px; padding-left: 10px; font-weight: bold" class="tdcomman" id="tdhour" runat="server">Hour</td>
        <td style="width: 60px;" class="tdcomman">
            <asp:Label ID="lbl_Hourno" runat="server"></asp:Label>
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
    </tr>
    <tr>
        <td style="font-family: Calibri; font-size: 14px; width: 160px; font-weight: bold; padding-left: 10px">Enter Remark</td>
        <td style="font-family: Calibri; font-size: 12px; width: 240px">
            <asp:TextBox ID="txtremark" runat="server" Width="240px" TextMode="MultiLine"></asp:TextBox></td>
        <td style="font-family: Calibri; font-size: 14px; width: 160px; font-weight: bold; padding-left: 10px">Floor</td>
         <td style="width: 80px" id="td1" runat="server" >
            <asp:DropDownList ID="DDLFloor" runat="server" CssClass="B_DropDown" Width="100px" >       
            </asp:DropDownList></td>
    </tr>
    <tr>
        <td align="left" class="td" style="font-weight: bold; padding-left: 10px" id="tdchallan" runat="server">Challan Number -</td>
        <td>
            <asp:Label ID="lblchallanno" CssClass="td" runat="server"></asp:Label></td>
    </tr>
</table>
<%--Grid Section--%>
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
                    <td style="width: 570px; text-align: right; font-family: Calibri; font-size: 13px; font-weight: bold">Grand Total
                    </td>
                    <td class="lblTot"></td>
                    <td class="lblTot" id="tdvals1" runat="server">
                        <asp:Label ID="lblTot_S1" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals2" runat="server">
                        <asp:Label ID="lblTot_S2" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals3" runat="server">
                        <asp:Label ID="lblTot_S3" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals4" runat="server">
                        <asp:Label ID="lblTot_S4" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals5" runat="server">
                        <asp:Label ID="lblTot_S5" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals6" runat="server">
                        <asp:Label ID="lblTot_S6" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals7" runat="server">
                        <asp:Label ID="lblTot_S7" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals8" runat="server">
                        <asp:Label ID="lblTot_S8" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals9" runat="server">
                        <asp:Label ID="lblTot_S9" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals10" runat="server">
                        <asp:Label ID="lblTot_S10" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals11" runat="server">
                        <asp:Label ID="lblTot_S11" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals12" runat="server">
                        <asp:Label ID="lblTot_S12" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals13" runat="server">
                        <asp:Label ID="lblTot_S13" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals14" runat="server">
                        <asp:Label ID="lblTot_S14" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvals15" runat="server">
                        <asp:Label ID="lblTot_S15" runat="server" Text="0"></asp:Label></td>
                    <td class="lblTot" id="tdvalTot" runat="server">
                        <asp:Label ID="lblTot_Total" runat="server" Text="0"></asp:Label></td>
                </tr>
            </table>
        </td>
    </tr>
    <tr>
        <td>
            <asp:Panel ID="Panel1" runat="server">
                <telerik:RadGrid ID="gv_ProdHourEntry" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1267px" OnItemDataBound="gv_ProdHourEntry_ItemDataBound" OnItemCreated="gv_ProdHourEntry_ItemCreated">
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
                            <telerik:GridTemplateColumn HeaderText="Order No">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="160px" />
                                <ItemStyle HorizontalAlign="Left" Width="160px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderNo" runat="server" Text='<%#Eval("ORderNO") %>'></asp:Label>
                                    <%--  <asp:HiddenField ID="hiddenSizeType" runat="server" Value='<%#Eval("SIZE_TYPE") %>' />--%>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="EDP Number">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="160px" />
                                <ItemStyle HorizontalAlign="Left" Width="160px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbledpno" runat="server" Text='<%#Eval("edpNo") %>'></asp:Label><br />
                                    <asp:Label ID="lblDesc" runat="server" Text='<%#Eval("DESCRIPTION") %>'></asp:Label>
                                    <%--  <asp:HiddenField ID="hiddenSizeType" runat="server" Value='<%#Eval("SIZE_TYPE") %>' />--%>
                                    <asp:Label ID="lblkeyNo" runat="server" Text='<%#Eval("keyNo") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="PONUMBER">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="160px" />
                                <ItemStyle HorizontalAlign="Left" Width="160px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lblpoNUmber" runat="server" Text='<%#Eval("PONUMBER") %>'></asp:Label>
                                    <%--  <asp:HiddenField ID="hiddenSizeType" runat="server" Value='<%#Eval("SIZE_TYPE") %>' />--%>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Style" UniqueName="Style">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="120px" />
                                <ItemStyle HorizontalAlign="Left" Width="120px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Color/Print" UniqueName="Color">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("ColorName") %>'></asp:Label>
                                    <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("COLOUR") %>' Visible="false"></asp:Label>
                                    <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                    <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PRINT") %>' Visible="false"></asp:Label>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Country" UniqueName="COUNTRY">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_COUNTRY" runat="server" Text='<%#Eval("COUNTRY") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Order Qty">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lblOrder" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Ex Factory Date">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lblexdate" runat="server" Text='<%#Eval("New_Ex_Factory") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="50px" />
                                <ItemStyle HorizontalAlign="Center" Width="50px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center; font-weight: bold">Balance  
                                       <br />
                                        <br />
                                        Current  
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S1" UniqueName="h_S1">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S1" runat="server" Text='<%#Eval("BAlQTy_s1") %>' ToolTip='<%# Eval("Show1") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty1" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s1") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty1"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S2" UniqueName="h_S2">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S2" runat="server" Text='<%#Eval("BAlQTy_s2") %>' ToolTip='<%# Eval("Show2") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty2" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s2") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty2"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S3" UniqueName="h_S3">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S3" runat="server" Text='<%#Eval("BAlQTy_s3") %>' ToolTip='<%# Eval("Show3") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty3" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s3") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty3"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S4" UniqueName="h_S4">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S4" runat="server" Text='<%#Eval("BAlQTy_s4") %>' ToolTip='<%# Eval("Show4") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty4" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s4") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty4"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S5" UniqueName="h_S5">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S5" runat="server" Text='<%#Eval("BAlQTy_s5") %>' ToolTip='<%# Eval("Show5") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty5" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s5") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty5"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S6" UniqueName="h_S6">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S6" runat="server" Text='<%#Eval("BAlQTy_s6") %>' ToolTip='<%# Eval("Show6") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty6" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s6") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty6"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S7" UniqueName="h_S7">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S7" runat="server" Text='<%#Eval("BAlQTy_s7") %>' ToolTip='<%# Eval("Show7") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty7" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s7") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty7"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S8" UniqueName="h_S8">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S8" runat="server" Text='<%#Eval("BAlQTy_s8") %>' ToolTip='<%# Eval("Show8") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty8" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s8") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty8"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S9" UniqueName="h_S9">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S9" runat="server" Text='<%#Eval("BAlQTy_s9") %>' ToolTip='<%# Eval("Show9") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty9" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s9") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty9"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S10" UniqueName="h_S10">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S10" runat="server" Text='<%#Eval("BAlQTy_s10") %>' ToolTip='<%# Eval("Show10") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty10" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s10") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty10"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S11" UniqueName="h_S11">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S11" runat="server" Text='<%#Eval("BAlQTy_s11") %>' ToolTip='<%# Eval("Show11") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty11" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s11") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty11"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S12" UniqueName="h_S12">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S12" runat="server" Text='<%#Eval("BAlQTy_s12") %>' ToolTip='<%# Eval("Show12") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty12" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s12") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty12"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S13" UniqueName="h_S13">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S13" runat="server" Text='<%#Eval("BAlQTy_s13") %>' ToolTip='<%# Eval("Show13") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty13" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s13") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty13"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S14" UniqueName="h_S14">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S14" runat="server" Text='<%#Eval("BAlQTy_s14") %>' ToolTip='<%# Eval("Show14") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty14" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s14") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty14"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S15" UniqueName="h_S15">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S15" runat="server" Text='<%#Eval("BAlQTy_s15") %>' ToolTip='<%# Eval("Show15") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty15" runat="server" Width="30px" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s15") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty15"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Total">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_BalTotal" runat="server" Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:Label ID="lbl_BalCurrent" runat="server" Font-Size="14px" ForeColor="#6297BC"></asp:Label>

                                        <asp:Label ID="lbl_Extra" runat="server" Text='<%#Eval("ExtraBal") %>' Font-Size="14px" CssClass="hide"></asp:Label>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </asp:Panel>
        </td>

    </tr>
    <tr>
        <td>
            <asp:Panel ID="Panel2" runat="server" CssClass="hide">
                <telerik:RadGrid ID="gvGridLineWise" runat="server" Skin="Office2007" AutoGenerateColumns="false" OnItemDataBound="gvGridLineWise_ItemDataBound" OnItemCreated="gvGridLineWise_ItemCreated">
                    <MasterTableView>
                        <Columns>
                            <telerik:GridTemplateColumn HeaderText="Select">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkselectall" runat="server" onclick="Check_AllLine(this);" />
                                </HeaderTemplate>
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="20px" />
                                <ItemStyle HorizontalAlign="Left" Width="20px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkselect" runat="server" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order No">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="160px" />
                                <ItemStyle HorizontalAlign="Left" Width="160px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_OrderNo" runat="server" Text='<%#Eval("ORderNO") %>'></asp:Label>
                                    <%--  <asp:HiddenField ID="hiddenSizeType" runat="server" Value='<%#Eval("SIZE_TYPE") %>' />--%>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="Style" UniqueName="Style">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="120px" />
                                <ItemStyle HorizontalAlign="Left" Width="120px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("STYLENO") %>'></asp:Label>
                                    <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Color" UniqueName="Color">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("ColorName") %>'></asp:Label>
                                    <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("COLOUR") %>' Visible="false"></asp:Label>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Print" UniqueName="Print">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Left" Width="70px" />
                                <ItemStyle HorizontalAlign="Left" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                    <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PRINT") %>' Visible="false"></asp:Label>

                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Order Qty">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Right" Width="70px" />
                                <ItemStyle HorizontalAlign="Right" Width="70px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <asp:Label ID="lblOrder" runat="server" Text='<%#Eval("OrderQty") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="50px" />
                                <ItemStyle HorizontalAlign="Center" Width="50px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center; font-weight: bold">Balance  
                                       <br />
                                        <br />
                                        Current  
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S1" UniqueName="h_S1">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S1" runat="server" Text='<%#Eval("BAlQTy_s1") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty1" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s1") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty1"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S2" UniqueName="h_S2">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S2" runat="server" Text='<%#Eval("BAlQTy_s2") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty2" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s2") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty2"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S3" UniqueName="h_S3">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S3" runat="server" Text='<%#Eval("BAlQTy_s3") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty3" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s3") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender3" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty3"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S4" UniqueName="h_S4">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S4" runat="server" Text='<%#Eval("BAlQTy_s4") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty4" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s4") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty4"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S5" UniqueName="h_S5">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S5" runat="server" Text='<%#Eval("BAlQTy_s5") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty5" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s5") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender5" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty5"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S6" UniqueName="h_S6">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S6" runat="server" Text='<%#Eval("BAlQTy_s6") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty6" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s6") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender6" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty6"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S7" UniqueName="h_S7">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S7" runat="server" Text='<%#Eval("BAlQTy_s7") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty7" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s7") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender7" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty7"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S8" UniqueName="h_S8">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S8" runat="server" Text='<%#Eval("BAlQTy_s8") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty8" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s8") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender8" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty8"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S9" UniqueName="h_S9">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S9" runat="server" Text='<%#Eval("BAlQTy_s9") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty9" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s9") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender9" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty9"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S10" UniqueName="h_S10">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S10" runat="server" Text='<%#Eval("BAlQTy_s10") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty10" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s10") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender10" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty10"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S11" UniqueName="h_S11">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S11" runat="server" Text='<%#Eval("BAlQTy_s11") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty11" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s11") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--   <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender11" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty11"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S12" UniqueName="h_S12">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S12" runat="server" Text='<%#Eval("BAlQTy_s12") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty12" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s12") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender12" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty12"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S13" UniqueName="h_S13">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S13" runat="server" Text='<%#Eval("BAlQTy_s13") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty13" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s13") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender13" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty13"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S14" UniqueName="h_S14">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S14" runat="server" Text='<%#Eval("BAlQTy_s14") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty14" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s14") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%--  <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender14" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty14"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="S15" UniqueName="h_S15">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_S15" runat="server" Text='<%#Eval("BAlQTy_s15") %>' Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:TextBox ID="txt_CurrentQty15" runat="server" MaxLength="10" CssClass="textbox" Text='<%#Eval("CurrentQty_s15") %>' onKeyup="checkNumeric(this);"></asp:TextBox>
                                        <%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender15" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty15"></asp:FilteredTextBoxExtender>--%>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn HeaderText="Total">
                                <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" HorizontalAlign="Center" Width="40px" />
                                <ItemStyle HorizontalAlign="Center" Width="40px" BorderStyle="Solid" BorderWidth="1px" BorderColor="Gray" />
                                <ItemTemplate>
                                    <span style="text-align: center">
                                        <asp:Label ID="lbl_BalTotal" runat="server" Font-Size="14px"></asp:Label>
                                        <br />
                                        <br />
                                        <asp:Label ID="lbl_BalCurrent" runat="server" Font-Size="14px" ForeColor="#6297BC"></asp:Label>
                                    </span>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </asp:Panel>
        </td>
    </tr>
</table>

<%--  <asp:HiddenField ID="hiddenSizeType" runat="server" Value='<%#Eval("SIZE_TYPE") %>' />--%>
<table>
    <tr>
        <td>
            <asp:Button ID="TargetButton" runat="server" Style="display: none" />
            <asp:ModalPopupExtender ID="ShowUserInfoModalPopUp" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain" BehaviorID="ShowUserInfoModalPopUp" DropShadow="true" TargetControlID="TargetButton" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25">
            </asp:ModalPopupExtender>
            <asp:Panel ID="pnlmain" runat="server" Style="display: none;" BackColor="WhiteSmoke">
                <asp:Panel ID="UserInfoPanel" runat="server" ScrollBars="Auto" Height="600px" CssClass="BorderStyle">
                    <%--  <asp:UpdatePanel ID="UserInfoUpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>--%>
                    <%--<uc1:Production_Avg runat="server" ID="Production_Avg" Visible="false" />--%>
                    <table>
                        <tr>
                            <td align="right">
                                <table>
                                    <tr>
                                        <td>
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:Button ID="btnFinalSave" runat="server" CssClass="tdButton" Text="Save & Exit" OnClientClick=" return validatePP()" OnClick="btnFinalSave_Click" /></td>
                                                    <td><%--<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" /> --%>    <a href="#" id="Cancel" onclick="$find('ShowUserInfoModalPopUp').hide(); return false;">Cancel</a></td>
                                                </tr>
                                            </table>

                                        </td>

                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>


                            <td>


                                <table style="width: 1000px">
                                    <tr>
                                        <td style="width: 333px" class="Label">Final Avg. (After Cutting)

                                        </td>
                                        <td style="width: 333px"></td>
                                        <td style="width: 334px; font-family: Calibri; font-size: 13px; color: red;">Don't Include Wastage In Cut Avg.</td>
                                    </tr>
                                </table>
                            </td>
                            <%--<td class="Label">Final Avg. (After Cutting)
                            </td>
                             <td   style="font-family:Calibri; font-size:11px; color:red; ">Don't Include Wastage In Cut Avg.</td>--%>
                        </tr>
                        <tr>
                            <td>
                                <asp:ListBox ID="lstStyle_fabId_y" runat="server" Visible="false"></asp:ListBox>
                                <asp:ListBox ID="lstStyle_fabId_N" runat="server" Visible="false"></asp:ListBox>
                                <asp:Label ID="lbltimecheck" runat="server" Visible="false"></asp:Label>

                                <telerik:RadGrid ID="grd_ProductionAvg" runat="server" Skin="Office2007" Height="600px" AutoGenerateColumns="false"
                                    OnItemDataBound="grd_ProductionAvg_ItemDataBound" OnItemCreated="grd_ProductionAvg_ItemCreated">
                                    <MasterTableView>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="Fabric">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblkeyNoFF" runat="server" Visible="false" Text='<%#Eval("Key_number") %>'></asp:Label>
                                                    <asp:Label ID="lblFabric" runat="server" Text='<%#Eval("fabricName") %>'></asp:Label>
                                                    <asp:Label ID="lblfabid" runat="server" Text='<%#Eval("Fabric") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyleId" runat="server" Text='<%#Eval("StyleID") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblStyle_Fab_ID" runat="server" Text='<%#Eval("Style_Fab_ID") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblSizeID" runat="server" Text='<%#Eval("SizeId") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblType" runat="server" Text='<%#Eval("Type") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lblFinal_Sample_avg" runat="server" Text='<%#Eval("Final_Sample_avg") %>' CssClass="hide"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Print">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPrint" runat="server" Text='<%#Eval("printName") %>'></asp:Label>
                                                    <asp:Label ID="lblprintid" runat="server" Text='<%#Eval("print") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Colour">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcolour" runat="server" Text='<%#Eval("colourName") %>'></asp:Label>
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
                                                    <asp:Label ID="lblPurchaseType" runat="server" Text='<%#Eval("purchase_TypeName") %>'></asp:Label>
                                                    <asp:Label ID="lblpid" runat="server" Text='<%#Eval("Purchase_type") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cons Unit">
                                                <HeaderStyle Width="50px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblconsUnit" runat="server" Text='<%#Eval("iunitName") %>'></asp:Label>
                                                    <asp:Label ID="lblunitId" runat="server" Text='<%#Eval("iunit") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Purchase Unit">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPurchaseUnit" runat="server" Text='<%#Eval("punitName") %>'></asp:Label>
                                                    <asp:Label ID="lblpunitid" runat="server" Text='<%#Eval("Punit") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Width">
                                                <HeaderStyle Width="40px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblPP_Width" runat="server" Text='<%#Eval("PP_Width") %>' Visible="false"></asp:Label>
                                                    <asp:TextBox ID="lblWidth" runat="server" Text='<%#Eval("FA_Width") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="4"></asp:TextBox>
                                                    <asp:Label ID="lblcutuom" runat="server" Text='<%#Eval("Final_UOM") %>' Visible="false"></asp:Label>
                                                    <asp:Label ID="lbluom" runat="server" Text='<%#Eval("UOM") %>' Visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Cut Start Time">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtCutStartTime" runat="server" CssClass="CutStarttime">
                                                    </asp:TextBox>
                                                    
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
                                                        <asp:ListItem Text="PCS" Value="6"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cut Type">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_Palla" runat="server" CssClass="B_DropDown">

                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                        <asp:ListItem Text="END PALLA" Value="1"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Label ID="lblEndPalla" runat="server" Visible="false" Text='<%#Eval("Cut_Type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Final Avg.">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />

                                                <ItemTemplate>
                                                    <asp:Label ID="lbl_RevisedCutAvg" runat="server" Text='<%#Eval("revised_cutting_avg") %>' CssClass="hide"></asp:Label>
                                                    <asp:Label ID="lblCutAvg" runat="server" Text='<%#Eval("Cutting_Avg") %>' CssClass="hide"></asp:Label>
                                                    <asp:Label ID="lblFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>' Visible="false"></asp:Label>
                                                    <asp:TextBox ID="txtFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);" MaxLength="6"></asp:TextBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText=" Layer Wastage (In %)" HeaderStyle-Width="70px">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblhidvalue" runat="server" CssClass="hide" />
                                                    <asp:Label ID="lbl_wastage" runat="server" Text='<%#Eval("cut_wastage") %>' Style="display: none"></asp:Label>
                                                    <asp:TextBox ID="txtWastage" MaxLength="6" runat="server" Text='<%#Eval("cut_wastage") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText=" CPL Wastage (In %)" HeaderStyle-Width="70px">
                                                <HeaderStyle Font-Bold="true" />
                                                <ItemStyle HorizontalAlign="Right" />
                                                <ItemTemplate>

                                                    <asp:Label ID="lbl_CPL_Per" runat="server" Text='<%#Eval("CPL_Per") %>' Style="display: none"></asp:Label>
                                                    <asp:Label ID="lbl_PP_CPL_Wastage" runat="server" Text='<%#Eval("PP_CPL_Wastage") %>' Style="display: none"></asp:Label>

                                                    <asp:Label ID="lbl_CPLWastage" runat="server" Text='<%#Eval("CPL_wastage") %>' Style="display: none"></asp:Label>
                                                    <asp:TextBox ID="txt_cplWastage" MaxLength="6" runat="server" Text='<%#Eval("CPL_wastage") %>' CssClass="text" Width="40px" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Remark">
                                                <HeaderStyle Width="60px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddl_Remark" runat="server" CssClass="B_DropDown" Width="100px">
                                                        <asp:ListItem Text="--Select--" Value="0"></asp:ListItem>
                                                    </asp:DropDownList>
                                                    <asp:Label ID="CPL_Loss" runat="server" Text='<%#Eval("CPL_Loss") %>' Style="display: none"></asp:Label>
                                                    <asp:Label ID="lbl_CPLReq" runat="server" Text='<%#Eval("CplReq") %>' Style="display: none"></asp:Label>
                                                    <asp:Label ID="lbl_Requierd" runat="server" Text='<%#Eval("Requierd") %>' Style="display: none"></asp:Label>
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

<%-- <asp:FilteredTextBoxExtender ID="FilteredTextBoxExtender4" runat="server" FilterType="Numbers" TargetControlID="txt_CurrentQty4"></asp:FilteredTextBoxExtender>--%>

<table>
    <tr>
        <td>
            <asp:Button ID="Button1" runat="server" Style="display: none" />
            <asp:ModalPopupExtender ID="ShowUserInfoModalPopUp2" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="pnlmain2" BehaviorID="ShowUserInfoModalPopUp2" DropShadow="true" TargetControlID="Button1" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25">
            </asp:ModalPopupExtender>
            <asp:Panel ID="pnlmain2" runat="server" Style="display: none" BackColor="WhiteSmoke">
                <asp:Panel ID="UserInfoPanel2" runat="server" ScrollBars="Auto" Height="300px" CssClass="BorderStyle">
                    <%--  <asp:UpdatePanel ID="UserInfoUpdatePanel" runat="server" UpdateMode="Conditional">
                <ContentTemplate>--%>
                    <%--<uc1:Production_Avg runat="server" ID="Production_Avg" Visible="false" />--%>
                    <table>
                        <tr>
                            <td class="Label">Fabric Issue Detail
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="grd_FabricIssue" runat="server" Skin="Office2007" AutoGenerateColumns="false" OnItemDataBound="grd_FabricIssue_ItemDataBound" OnNeedDataSource="grd_FabricIssue_NeedDataSource">
                                    <MasterTableView>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="Item">
                                                <HeaderStyle Width="150px" Font-Bold="true" />
                                                <ItemStyle Width="150px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFabric" runat="server" Text='<%#Eval("Item") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Process">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProcess" runat="server" Text='<%#Eval("Fab_Acc_Process") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="UOM">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblUOM" runat="server" Text='<%#Eval("UOM_name") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cutting Docket Qty">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCuttingQty" runat="server" Text='<%#Eval("Edp_Qty") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Final Cutting Avg.">
                                                <HeaderStyle Width="20px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFinalCuttingAvg" runat="server" Text='<%#Eval("Final_Avg") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Total Fabric To Be Issued As Per Docket">
                                                <HeaderStyle Width="100px" Font-Bold="true" />
                                                <ItemStyle Width="100px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblTFIssuePerdocket" runat="server" Text='<%#Eval("Qty_To_Be_Issue") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Fabric Already Issued">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFabAIssued" runat="server" Text='<%#Eval("Issue_Qty") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Cut Qty Including Current">
                                                <HeaderStyle Width="30px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblCutQtyInAvg" runat="server" Text='<%#Eval("Prod_Qty") %>'></asp:Label>

                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Final Cut Avg.">
                                                <HeaderStyle Width="50px" Font-Bold="true" />
                                                <ItemStyle Width="30px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFinalAvg" runat="server" Text='<%#Eval("Final_Avg") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Fabric To Be Issue As Per Cut Qty">
                                                <HeaderStyle Width="100px" Font-Bold="true" />
                                                <ItemStyle Width="100px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblFabricToBeIsuse" runat="server" Text='<%#Eval("Fab_Iss_Per_Cut") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Balance Fabric To Be Issued">
                                                <HeaderStyle Width="40px" Font-Bold="true" />
                                                <ItemStyle Width="20px" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblBalFabric" runat="server" Text='<%#Eval("Bal_to_Issue") %>'></asp:Label>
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
                <table>
                    <tr>
                        <td style="height: 150px"></td>
                    </tr>
                    <tr>
                        <td align="right">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Button ID="btnQuit" runat="server" CssClass="tdButton" Text="Quit" Width="300px" OnClick="btnQuit_Click" /></td>
                                    <td></td>
                                </tr>
                            </table>
                            <asp:Label ID="lblcurdate" runat="server" Visible="false"></asp:Label>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
        </td>
    </tr>
</table>

<asp:Button ID="Button2" runat="server" Style="display: none" />
<asp:ModalPopupExtender ID="ModalPopUpFabReceive" runat="server" BackgroundCssClass="modalBackGround" PopupControlID="Panel3" BehaviorID="ModalPopUpFabReceive" DropShadow="true" TargetControlID="Button2" RepositionMode="RepositionOnWindowResizeAndScroll" Y="25" CancelControlID="BtnCancelFabRec">
</asp:ModalPopupExtender>
<asp:Panel ID="Panel3" runat="server" Style="display: none" BackColor="WhiteSmoke">
    <asp:Panel ID="Panel4" runat="server" ScrollBars="Vertical" Height="600px" Width="100%" CssClass="BorderStyle">
        <table>
            <tr>

                <td colspan="2" style="text-align: right">
                    <asp:Button ID="BtnCancelFabRec" runat="server" Text="X" />
                </td>
            </tr>
            <tr>
                <td style="text-align: left; font-weight: bold; font-size: large; font-family: Calibri">Fabric Receiving Approval</td>
                <td style="text-align: right">
                    <asp:Button ID="BtnApprove" runat="server" Text="Approve" class="btn btn-default active" OnClick="BtnApprove_Click" />
                </td>
            </tr>
            <tr>
                <td>
                    <br />
                </td>
            </tr>
            <tr>
                <td colspan="2">

                    <asp:HiddenField ID="HCompcode" runat="server" />

                    <asp:GridView ID="GVFabricReceiveapproval" runat="server" AutoGenerateColumns="false" Width="1000px" CssClass="table table-bordered table-hover active"
                        AllowPaging="false" PageSize="8" PagerSettings-FirstPageText="First" PagerSettings-LastPageText="Last" OnPageIndexChanging="GVFabricReceiveapproval_PageIndexChanging" OnRowCreated="GVFabricReceiveapproval_RowCreated">
                        <PagerStyle CssClass="pager active"></PagerStyle>

                        <Columns>
                            <%--      <asp:TemplateField HeaderStyle-Width="20px" HeaderStyle-CssClass="headerLCenter">
                                <ItemTemplate>
                                    <asp:CheckBox ID="ChkSelect" Style="padding-left: 5px" runat="server" />
                                </ItemTemplate>
                            </asp:TemplateField>--%>

                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="Challan No <br/> Challan Date" HeaderStyle-CssClass="headerLleft">
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />
                                <ItemTemplate>
                                    <asp:Label ID="LblChallanNo" Style="padding-left: 5px" runat="server" Text='<%#Eval("Challanno") %>' CssClass="GridLabel"></asp:Label>
                                    <asp:HiddenField ID="HStyleID" runat="server" Value='<%#Eval("StyleID") %>' />
                                    <asp:HiddenField ID="HFabID" runat="server" Value='<%#Eval("FabId") %>' />
                                    <asp:HiddenField ID="HPrintID" runat="server" Value='<%#Eval("PrintId") %>' />
                                    <asp:HiddenField ID="HColorId" runat="server" Value='<%#Eval("ColorID") %>' />
                                    <asp:HiddenField ID="HQualityID" runat="server" Value='<%#Eval("QualityID") %>' />
                                    <br />
                                    <asp:Label ID="LblChallanDate" Style="padding-left: 5px" runat="server" Text='<%#Eval("ChallanDt") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="140px" HeaderText="Docket No" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />

                                <ItemTemplate>
                                    <asp:Label ID="LblDocketNo" Style="padding-left: 5px" runat="server" Text='<%#Eval("Po_No") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>


                            <asp:TemplateField HeaderStyle-Width="140px" HeaderText="Buyer" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />

                                <ItemTemplate>
                                    <asp:Label ID="LblBuyer" Style="padding-left: 5px" runat="server" Text='<%#Eval("Buyer") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="100px" HeaderText="Style <br/> Key Number" HeaderStyle-CssClass="headerLleft">
                                <ItemStyle HorizontalAlign="Left" VerticalAlign="Middle" />

                                <ItemTemplate>
                                    <asp:Label ID="LblStyle" Style="padding-left: 5px" runat="server" Text='<%#Eval("Style") %>' CssClass="GridLabel"></asp:Label>
                                    <br />
                                    <asp:Label ID="Lbl_Key_Number" Style="padding-left: 5px" runat="server" Text='<%#Eval("Key_Number") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="340px" HeaderText="Item " HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle VerticalAlign="Middle" CssClass="HeaderStyleLeft" />

                                <ItemTemplate>
                                    <asp:Label ID="LblItem" runat="server" Text='<%#Eval("item") %>' CssClass="GridLabel"></asp:Label>
                                    <br />
                                    <asp:Label ID="LblProcess" Style="padding-left: 5px" runat="server" Text='<%#Eval("Process") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="20px" HeaderText="UOM" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />

                                <ItemTemplate>
                                    <asp:Label ID="LblUOM" runat="server" Text='<%#Eval("UOM") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="40px" HeaderText="Issue Qty" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                <ItemTemplate>
                                    <asp:Label ID="LblQty_Issue" Style="padding-right: 5px" runat="server" Text='<%#Eval("Qty_issue") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="40px" HeaderText="L-Size" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                <ItemTemplate>
                                    <asp:Label ID="Lbl_Lsize" runat="server" Style="padding-right: 5px" Text='<%#Eval("L_size") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="40px" HeaderText="Confirm Qty" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                <ItemTemplate>
                                    <asp:Label ID="Lbl_ConFirmQty" runat="server" Style="padding-right: 5px" Text='<%#Eval("App_Qty") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="40px" HeaderText="Bal. Qty" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="right" VerticalAlign="Middle" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <asp:Label ID="LblBalQty" runat="server" Text='<%#Eval("BalQty") %>' CssClass="GridLabel"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="40px" HeaderText="Rec. Qty" HeaderStyle-CssClass="headerLCenter">
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <HeaderStyle HorizontalAlign="Center" />

                                <ItemTemplate>
                                    <asp:TextBox ID="TxtApp_Qty" runat="server" Text="0" CssClass="TextNumeric" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                    <asp:Label ID="LblApp_Qty" runat="server" Text='<%#Eval("App_Qty") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                            <asp:TemplateField HeaderStyle-Width="40px" HeaderText="Rec. LQty" HeaderStyle-CssClass="headerLCenter" Visible="false">
                                <ItemStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemTemplate>
                                    <asp:TextBox ID="TxtApp_LQty" runat="server" Text='<%#Eval("App_LQty") %>' CssClass="TextNumeric" onkeypress="return restrictInput(this, event, integerOnly);"></asp:TextBox>
                                    <asp:Label ID="LblApp_LQty" runat="server" Text='<%#Eval("App_LQty") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>

                        </Columns>
                    </asp:GridView>

                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Panel>
