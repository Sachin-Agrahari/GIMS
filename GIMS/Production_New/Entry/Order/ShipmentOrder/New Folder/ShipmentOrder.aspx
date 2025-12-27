<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" Inherits="Production_New_Entry_Order_Production_Order_Style_Wise_Entry_ShipmentOrder" Codebehind="ShipmentOrder.aspx.cs" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">



    <link href="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="../../../../JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="../../../../JS/CommnUserControl/jquery-1.7.2.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="../../../../JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>

    <script language="javascript" type="text/javascript">
        var URL = "ShipmentOrder.aspx";

        $(document).ready(function () {

            $("#ctl00_ContentPlaceHolder1_LnkMore").click(function () {
                var POProcessType = $("#HTMlPOprocesssType").val();
                if (POProcessType == 490)
                    $("#LblpopTitle").text("Import Shipment Challan");
                else
                    $("#LblpopTitle").text("Search Challan");

                $("#TxtChallanno").val('');
                BindParty();               

            
                var ChallanDate = $("#HTMlrdDate").val();
                var Compcode = $("#HTMlCompcode").val();
                $("#HTMLPopupType").val('0');
                BindSearchBoxGrid('', '', Compcode, POProcessType, ChallanDate);
            });

            $("#ctl00_ContentPlaceHolder1_ImgMerchantSearch").click(function () {
                var POProcessType = $("#HTMlPOprocesssType").val();
                if (POProcessType == 31)
                    $("#LblpopTitle").text("Import Shipment Challan");
                else
                $("#LblpopTitle").text("Search Challan");
                    

          
                $("#TxtChallanno").val('');
                BindParty();

             
                var ChallanDate = $("#HTMlrdDate").val();
                var Compcode = $("#HTMlCompcode").val();
                $("#HTMLPopupType").val('1');
                BindSearchBoxGrid('', '', Compcode, POProcessType, ChallanDate);
            });
            $("#DDLParty").change(function () {

                $("#TxtParty").val($(this).find("option:selected").text());
                //  $("#TxtParty").tooltip($(this).find("option:selected").text());
                BindChallan();

            });

            $("#DDLChallanno").change(function () {
                $("#TxtChallanno").val($(this).find("option:selected").text());

            });

            $("#BtnGetChallanOnServer").click(function () {
                var Challanno = $("#TxtChallanno").val();
                //   var Challanno = $('#DDLChallanno').find("option:selected").val();
                var PartyId = $('#DDLParty').find("option:selected").val();
                var Compcode = $("#HTMlCompcode").val();
                var POProcessType = $("#HTMlPOprocesssType").val();
                var ChallanDate = $("#HTMlrdDate").val();

                BindSearchBoxGrid(Challanno, PartyId, Compcode, POProcessType, ChallanDate);

            });
        });
        function OnLoadCallEditMethod(Compcode, Poprocesstype, Orderdate) {

            $("#HTMlCompcode").val(Compcode);
            $("#HTMlPOprocesssType").val(Poprocesstype);
            $("#HTMlrdDate").val(Orderdate);
        }

        function BindParty() {
            $('#DDLParty').find('option').remove();
            var Compcode = $("#HTMlCompcode").val();
            var POProcessType = $("#HTMlPOprocesssType").val();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindParty",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(Compcode) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        $('#DDLParty').append($("<option></option>").attr("value", this.Id).text(this.Name));



                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function BindChallan() {
            $('#DDLChallanno').find('option').remove();
            var PartyId = $('#DDLParty').find("option:selected").val();
            var Compcode = $("#HTMlCompcode").val();
            var POProcessType = $("#HTMlPOprocesssType").val();


            $.ajax(
            {
                type: "GET",
                url: URL + "/BindChallanNo",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(Compcode), PartyId: JSON.stringify(PartyId), PoProcessType: JSON.stringify(POProcessType) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        $('#DDLChallanno').append($("<option></option>").attr("value", this.ChordNo).text(this.ChordNo));



                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }



        function EdiTChallan() {

            var CRow = jQuery('#GrdSearchChallan').jqGrid('getGridParam', 'selrow');

            var Ch_Ord_No = $('#GrdSearchChallan').jqGrid("getCell", CRow, 'Ch_Ord_No');



            $.ajax(
            {
                type: "GET",
                url: URL + "/BindEditChallan",
                contentType: "application/json; charset=utf-8",
                data: { Ch_OrdNo: JSON.stringify(Ch_Ord_No) },
                dataType: "json",
                async: false,
                success: function (response) {
                    alert("asdasf");
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }



        function BindSearchBoxGrid(Challanno, PartyId, Compcode, POProcessType, ChallanDate) {

            var PopType = $("#HTMLPopupType").val();

            $('#GrdSearchChallan').jqGrid('GridUnload');

            $("#GrdSearchChallan").jqGrid({
                url: URL + "/BindJquerySearchGrid",
                mtype: 'POST',
                datatype: 'json',
                loadonce: true,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Ch_ordNo: Challanno.trim(), CompCode: Compcode, POProcessType: POProcessType, PartyId: PartyId, Ch_ordDate: ChallanDate, PopupType: PopType },
                colNames: ['Party Name', 'Challan No', 'Key Number', 'STYLE NO'],
                colModel: [
                      { name: 'PartyName', index: 'PartyName', width: 80, align: 'left', editable: false, search: true },
                      { name: 'Ch_Ord_No', index: 'Ch_Ord_No', width: 60, align: 'left', editable: false, search: true },
                      { name: 'keyNo', index: 'keyNo', width: 50, align: 'left', editable: false, search: true },
                      { name: 'STYLENO', index: 'STYLENO', width: 50, align: 'left', editable: false, search: true },

                ],
                viewrecords: true,
                height: 250,
                pager: '#GrdSearchChallanPagging',
                width: 600,
                rowNum: 200,
                rowList: [200, 400],
                sortorder: 'desc',
                viewrecords: true,
                multiSearch: true,
                gridview: true,
                ignoreCase: true,
                multiselect: true,
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,

                },
                onSelectRow: function (rowId, status, e) {
                    var Ch_Ord_No = $('#GrdSearchChallan').jqGrid("getCell", rowId, 'Ch_Ord_No');
                    document.getElementById('<%=HSelectedChalan.ClientID %>').value = Ch_Ord_No;

                    if (rowId == lastSel) {
                        $(this).jqGrid("resetSelection");
                        lastSel = undefined;
                        status = false;
                    } else {
                        lastSel = rowId;
                    }
                },

                beforeSelectRow: function (rowid, e) {
                    jQuery("#GrdSearchChallan").jqGrid('resetSelection');
                    return (true);
                }
            });
            jQuery("#GrdSearchChallan").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
        }




    </script>

    <script language="javascript" type="text/javascript">

        function ConfirmFinalSave() {

            var r = confirm("Are you sure ? Do you  want to save!");
            if (r == true) {
                return true;
            } else {
                return false;
            }
        }

        function checkNumeric(control) {
            if (isNaN(control.value)) {
                alert('Please Enter  Numeric Value.');
                control.value = "0";
                control.focus();
            }
        }
        var CalVal1 = 0;
        var CalVal2 = 0;
        var CalVal3 = 0;
        var CalVal4 = 0;
        var CalVal5 = 0;
        var CalVal6 = 0;
        var CalVal7 = 0;
        var CalVal8 = 0;
        var CalVal9 = 0;
        var CalVal10 = 0;
        var CalVal11 = 0;
        var CalVal12 = 0;
        var CalVal13 = 0;
        var CalVal14 = 0;
        var CalVal15 = 0;
        var sameKeyNo = "";

        function RebindOnLoad() {
        

            var count = 0;
            var tot = document.getElementById('<%=HCountGrdProd.ClientID%>').value;

            var RowInc = 0;
            var CurRow1 = 0;
            var CurRow2 = 0;

            var CurRow3 = 0;
            var CurRow4 = 0;
            var CurRow5 = 0;
            var CurRow6 = 0;
            var CurRow7 = 0;
            var CurRow8 = 0;
            var CurRow9 = 0;
            var CurRow10 = 0;
            var CurRow11 = 0;
            var CurRow12 = 0;
            var CurRow13 = 0;
            var CurRow14 = 0;
            var CurRow15 = 0;



            var rowindex = 0;
            if (parseInt(tot) > 0) {
                var sameRow = ArrKeyNo[0];
                var Rowno = 4;
                for (var j = 0; j < parseInt(tot) ; j++) {


                    if (sameRow != ArrKeyNo[j]) {

                        for (var i = rowindex; i < j ; i++) {

                            if (Rowno < 10)
                                Rowno = "0" + Rowno;
                            else
                                Rowno = Rowno;

                            if (sameRow == ArrKeyNo[i]) {
                                CalVal1 = parseInt(ArrBal1[i]) - parseInt(CurRow1);
                                CalVal2 = parseInt(ArrBal2[i]) - parseInt(CurRow2);

                                CalVal3 = parseInt(ArrBal3[i]) - parseInt(CurRow3);
                                CalVal4 = parseInt(ArrBal4[i]) - parseInt(CurRow4);
                                CalVal5 = parseInt(ArrBal5[i]) - parseInt(CurRow5);
                                CalVal6 = parseInt(ArrBal6[i]) - parseInt(CurRow6);
                                CalVal7 = parseInt(ArrBal7[i]) - parseInt(CurRow7);
                                CalVal8 = parseInt(ArrBal8[i]) - parseInt(CurRow8);
                                CalVal9 = parseInt(ArrBal9[i]) - parseInt(CurRow9);
                                CalVal10 = parseInt(ArrBal10[i]) - parseInt(CurRow10);
                                CalVal11 = parseInt(ArrBal11[i]) - parseInt(CurRow11);
                                CalVal12 = parseInt(ArrBal12[i]) - parseInt(CurRow12);
                                CalVal13 = parseInt(ArrBal13[i]) - parseInt(CurRow13);
                                CalVal14 = parseInt(ArrBal14[i]) - parseInt(CurRow14);
                                CalVal15 = parseInt(ArrBal15[i]) - parseInt(CurRow15);


                                var ctlName = "ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl" + Rowno;

                                var ctl1 = ctlName + "_lbl_Bal1";
                                var ctl2 = ctlName + "_lbl_Bal2";

                                var ctl3 = ctlName + "_lbl_Bal3";
                                var ctl4 = ctlName + "_lbl_Bal4";
                                var ctl5 = ctlName + "_lbl_Bal5";
                                var ctl6 = ctlName + "_lbl_Bal6";
                                var ctl7 = ctlName + "_lbl_Bal7";
                                var ctl8 = ctlName + "_lbl_Bal8";
                                var ctl9 = ctlName + "_lbl_Bal9";
                                var ctl10 = ctlName + "_lbl_Bal10";
                                var ctl11 = ctlName + "_lbl_Bal11";
                                var ctl12 = ctlName + "_lbl_Bal12";
                                var ctl13 = ctlName + "_lbl_Bal13";
                                var ctl14 = ctlName + "_lbl_Bal14";
                                var ctl15 = ctlName + "_lbl_Bal15";


                                document.getElementById(ctl1).innerHTML = CalVal1;
                                document.getElementById(ctl2).innerHTML = CalVal2;
                                document.getElementById(ctl3).innerHTML = CalVal3;
                                document.getElementById(ctl4).innerHTML = CalVal4;
                                document.getElementById(ctl5).innerHTML = CalVal5;
                                document.getElementById(ctl6).innerHTML = CalVal6;
                                document.getElementById(ctl7).innerHTML = CalVal7;
                                document.getElementById(ctl8).innerHTML = CalVal8;
                                document.getElementById(ctl9).innerHTML = CalVal9;
                                document.getElementById(ctl10).innerHTML = CalVal10;
                                document.getElementById(ctl11).innerHTML = CalVal11;
                                document.getElementById(ctl12).innerHTML = CalVal12;
                                document.getElementById(ctl13).innerHTML = CalVal13;
                                document.getElementById(ctl14).innerHTML = CalVal14;
                                document.getElementById(ctl15).innerHTML = CalVal15;
                              


                            }
                            //RowInc += 2;
                            Rowno = parseInt(Rowno) + 2;
                        }

                        CurRow1 = 0;
                        CurRow2 = 0;
                        CurRow3 = 0;
                        CurRow4 = 0;
                        CurRow5 = 0;
                        CurRow6 = 0;
                        CurRow7 = 0;
                        CurRow8 = 0;
                        CurRow9 = 0;
                        CurRow10 = 0;
                        CurRow11 = 0;
                        CurRow12 = 0;
                        CurRow13 = 0;
                        CurRow14 = 0;
                        CurRow15 = 0;


                        rowindex = j;
                        sameRow = ArrKeyNo[j];
                    }
                    CurRow1 = parseInt(CurRow1) + parseInt(ArrCurrValue1[j]);
                    CurRow2 = parseInt(CurRow2) + parseInt(ArrCurrValue2[j]);
                    CurRow3 = parseInt(CurRow3) + parseInt(ArrCurrValue3[j]);
                    CurRow4 = parseInt(CurRow4) + parseInt(ArrCurrValue4[j]);
                    CurRow5 = parseInt(CurRow5) + parseInt(ArrCurrValue5[j]);
                    CurRow6 = parseInt(CurRow6) + parseInt(ArrCurrValue6[j]);
                    CurRow7 = parseInt(CurRow7) + parseInt(ArrCurrValue7[j]);
                    CurRow8 = parseInt(CurRow8) + parseInt(ArrCurrValue8[j]);
                    CurRow9 = parseInt(CurRow9) + parseInt(ArrCurrValue9[j]);
                    CurRow10 = parseInt(CurRow10) + parseInt(ArrCurrValue10[j]);
                    CurRow11 = parseInt(CurRow11) + parseInt(ArrCurrValue11[j]);
                    CurRow12 = parseInt(CurRow12) + parseInt(ArrCurrValue12[j]);
                    CurRow13 = parseInt(CurRow13) + parseInt(ArrCurrValue13[j]);
                    CurRow14 = parseInt(CurRow14) + parseInt(ArrCurrValue14[j]);
                    CurRow15 = parseInt(CurRow15) + parseInt(ArrCurrValue15[j]);


                }

                for (var i = rowindex; i < parseInt(tot) ; i++) {
                    // Rowno = RowInc + 4;
                    if (Rowno < 10)
                        Rowno = "0" + Rowno;
                    else
                        Rowno = Rowno;

                    if (sameRow == ArrKeyNo[i]) {
                        CalVal1 = parseInt(ArrBal1[i]) - parseInt(CurRow1);
                        CalVal2 = parseInt(ArrBal2[i]) - parseInt(CurRow2);

                        CalVal3 = parseInt(ArrBal3[i]) - parseInt(CurRow3);
                        CalVal4 = parseInt(ArrBal4[i]) - parseInt(CurRow4);
                        CalVal5 = parseInt(ArrBal5[i]) - parseInt(CurRow5);
                        CalVal6 = parseInt(ArrBal6[i]) - parseInt(CurRow6);
                        CalVal7 = parseInt(ArrBal7[i]) - parseInt(CurRow7);
                        CalVal8 = parseInt(ArrBal8[i]) - parseInt(CurRow8);
                        CalVal9 = parseInt(ArrBal9[i]) - parseInt(CurRow9);
                        CalVal10 = parseInt(ArrBal10[i]) - parseInt(CurRow10);
                        CalVal11 = parseInt(ArrBal11[i]) - parseInt(CurRow11);
                        CalVal12 = parseInt(ArrBal12[i]) - parseInt(CurRow12);
                        CalVal13 = parseInt(ArrBal13[i]) - parseInt(CurRow13);
                        CalVal14 = parseInt(ArrBal14[i]) - parseInt(CurRow14);
                        CalVal15 = parseInt(ArrBal15[i]) - parseInt(CurRow15);

                        var controlName = "ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl" + Rowno;

                        var ctl1 = controlName + "_lbl_Bal1";
                        var ctl2 = controlName + "_lbl_Bal2";
                        var ctl3 = controlName + "_lbl_Bal3";
                        var ctl4 = controlName + "_lbl_Bal4";
                        var ctl5 = controlName + "_lbl_Bal5";
                        var ctl6 = controlName + "_lbl_Bal6";
                        var ctl7 = controlName + "_lbl_Bal7";
                        var ctl8 = controlName + "_lbl_Bal8";
                        var ctl9 = controlName + "_lbl_Bal9";
                        var ctl10 = controlName + "_lbl_Bal10";
                        var ctl11 = controlName + "_lbl_Bal11";
                        var ctl12 = controlName + "_lbl_Bal12";
                        var ctl13 = controlName + "_lbl_Bal13";
                        var ctl14 = controlName + "_lbl_Bal14";
                        var ctl15 = controlName + "_lbl_Bal15";


                        document.getElementById(ctl1).innerHTML = CalVal1;
                        document.getElementById(ctl2).innerHTML = CalVal2;

                        document.getElementById(ctl3).innerHTML = CalVal3;
                        document.getElementById(ctl4).innerHTML = CalVal4;
                        document.getElementById(ctl5).innerHTML = CalVal5;
                        document.getElementById(ctl6).innerHTML = CalVal6;
                        document.getElementById(ctl7).innerHTML = CalVal7;
                        document.getElementById(ctl8).innerHTML = CalVal8;
                        document.getElementById(ctl9).innerHTML = CalVal9;
                        document.getElementById(ctl10).innerHTML = CalVal10;
                        document.getElementById(ctl11).innerHTML = CalVal11;
                        document.getElementById(ctl12).innerHTML = CalVal12;
                        document.getElementById(ctl13).innerHTML = CalVal13;
                        document.getElementById(ctl14).innerHTML = CalVal14;
                        document.getElementById(ctl15).innerHTML = CalVal15;
                    }
                    //RowInc += 2;
                    Rowno = parseInt(Rowno) + 2;

                }
            }
            CalculateallfieldOFgrid(1);
        }




        function ChangeQtyCheckBoxCheck(index, Cols) {

            if (Validation(index, Cols) == false)
                return;

            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var chkselect = row[index].findElement("chkselect");
            var lbl_BalCurrent = row[index].findElement("lbl_BalCurrent");
            chkselect.checked = true;


            var Heade1 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S1");
            var Heade2 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S2");
            var Heade3 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S3");
            var Heade4 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S4");
            var Heade5 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S5");
            var Heade6 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S6");
            var Heade7 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S7");
            var Heade8 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S8");
            var Heade9 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S9");
            var Heade10 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S10");
            var Heade11 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S11");
            var Heade12 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S12");
            var Heade13 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S13");
            var Heade14 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S14");
            var Heade15 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S15");

            var lbl_S1 = row[index].findElement("H_Size1");
            var lbl_S2 = row[index].findElement("H_Size2");
            var lbl_S3 = row[index].findElement("H_Size3");
            var lbl_S4 = row[index].findElement("H_Size4");
            var lbl_S5 = row[index].findElement("H_Size5");
            var lbl_S6 = row[index].findElement("H_Size6");
            var lbl_S7 = row[index].findElement("H_Size7");
            var lbl_S8 = row[index].findElement("H_Size8");
            var lbl_S9 = row[index].findElement("H_Size9");
            var lbl_S10 = row[index].findElement("H_Size10");
            var lbl_S11 = row[index].findElement("H_Size11");
            var lbl_S12 = row[index].findElement("H_Size12");
            var lbl_S13 = row[index].findElement("H_Size13");
            var lbl_S14 = row[index].findElement("H_Size14");
            var lbl_S15 = row[index].findElement("H_Size15");

            var txt_CurrentQty1 = row[index].findElement("txt_CurrentQty1");
            var txt_CurrentQty2 = row[index].findElement("txt_CurrentQty2");
            var txt_CurrentQty3 = row[index].findElement("txt_CurrentQty3");
            var txt_CurrentQty4 = row[index].findElement("txt_CurrentQty4");
            var txt_CurrentQty5 = row[index].findElement("txt_CurrentQty5");
            var txt_CurrentQty6 = row[index].findElement("txt_CurrentQty6");
            var txt_CurrentQty7 = row[index].findElement("txt_CurrentQty7");
            var txt_CurrentQty8 = row[index].findElement("txt_CurrentQty8");
            var txt_CurrentQty9 = row[index].findElement("txt_CurrentQty9");
            var txt_CurrentQty10 = row[index].findElement("txt_CurrentQty10");
            var txt_CurrentQty11 = row[index].findElement("txt_CurrentQty11");
            var txt_CurrentQty12 = row[index].findElement("txt_CurrentQty12");
            var txt_CurrentQty13 = row[index].findElement("txt_CurrentQty13");
            var txt_CurrentQty14 = row[index].findElement("txt_CurrentQty14");
            var txt_CurrentQty15 = row[index].findElement("txt_CurrentQty15");

            var ClblkeyNo = row[index].findElement("lblkeyNo");
            var Clbl_StyleID = row[index].findElement("lbl_StyleID");
            var Clbl_ColorID = row[index].findElement("lbl_ColorID");
            var Clbl_PrintID = row[index].findElement("lbl_PrintID");
            var CHRow = row[index].findElement("HRow");


            var GNBalQty1 = 0;
            var GNBalQty2 = 0;
            var GNBalQty3 = 0;
            var GNBalQty4 = 0;
            var GNBalQty5 = 0;
            var GNBalQty6 = 0;
            var GNBalQty7 = 0;
            var GNBalQty8 = 0;
            var GNBalQty9 = 0;
            var GNBalQty10 = 0;
            var GNBalQty11 = 0;
            var GNBalQty12 = 0;
            var GNBalQty13 = 0;
            var GNBalQty14 = 0;
            var GNBalQty15 = 0;

            var lbl_Bal1 = row[index].findElement("lbl_Bal1");
            var lbl_Bal2 = row[index].findElement("lbl_Bal2");
            var lbl_Bal3 = row[index].findElement("lbl_Bal3");
            var lbl_Bal4 = row[index].findElement("lbl_Bal4");
            var lbl_Bal5 = row[index].findElement("lbl_Bal5");
            var lbl_Bal6 = row[index].findElement("lbl_Bal6");
            var lbl_Bal7 = row[index].findElement("lbl_Bal7");
            var lbl_Bal8 = row[index].findElement("lbl_Bal8");
            var lbl_Bal9 = row[index].findElement("lbl_Bal9");
            var lbl_Bal10 = row[index].findElement("lbl_Bal10");
            var lbl_Bal11 = row[index].findElement("lbl_Bal11");
            var lbl_Bal12 = row[index].findElement("lbl_Bal12");
            var lbl_Bal13 = row[index].findElement("lbl_Bal13");
            var lbl_Bal14 = row[index].findElement("lbl_Bal14");
            var lbl_Bal15 = row[index].findElement("lbl_Bal15");


            for (var i = 0; i < row.length; i++) {

                //    if (index != i) {

                var Gtxt_CurrentQty1 = row[i].findElement("txt_CurrentQty1");
                var Gtxt_CurrentQty2 = row[i].findElement("txt_CurrentQty2");
                var Gtxt_CurrentQty3 = row[i].findElement("txt_CurrentQty3");
                var Gtxt_CurrentQty4 = row[i].findElement("txt_CurrentQty4");
                var Gtxt_CurrentQty5 = row[i].findElement("txt_CurrentQty5");
                var Gtxt_CurrentQty6 = row[i].findElement("txt_CurrentQty6");
                var Gtxt_CurrentQty7 = row[i].findElement("txt_CurrentQty7");
                var Gtxt_CurrentQty8 = row[i].findElement("txt_CurrentQty8");
                var Gtxt_CurrentQty9 = row[i].findElement("txt_CurrentQty9");
                var Gtxt_CurrentQty10 = row[i].findElement("txt_CurrentQty10");
                var Gtxt_CurrentQty11 = row[i].findElement("txt_CurrentQty11");
                var Gtxt_CurrentQty12 = row[i].findElement("txt_CurrentQty12");
                var Gtxt_CurrentQty13 = row[i].findElement("txt_CurrentQty13");
                var Gtxt_CurrentQty14 = row[i].findElement("txt_CurrentQty14");
                var Gtxt_CurrentQty15 = row[i].findElement("txt_CurrentQty15");
                var GHRow = row[i].findElement("HRow");
                // alert(lbl_Bal2.title);


                var GlblkeyNo = row[i].findElement("lblkeyNo");
                var Glbl_StyleID = row[i].findElement("lbl_StyleID");
                var Glbl_ColorID = row[i].findElement("lbl_ColorID");
                var Glbl_PrintID = row[i].findElement("lbl_PrintID");


                //  if (GlblkeyNo.innerHTML.trim() == ClblkeyNo.innerHTML.trim() && Glbl_StyleID.innerHTML.trim() == Clbl_StyleID.innerHTML.trim() && Glbl_ColorID.innerHTML.trim() == Clbl_ColorID.innerHTML.trim() && Glbl_PrintID.innerHTML.trim() == Clbl_PrintID.innerHTML.trim()) {

                if (CHRow.value == GHRow.value) {
                    GNBalQty1 += parseFloat((Gtxt_CurrentQty1.value == "" ? "0" : Gtxt_CurrentQty1.value));
                    GNBalQty2 += parseFloat((Gtxt_CurrentQty2.value == "" ? "0" : Gtxt_CurrentQty2.value));
                    GNBalQty3 += parseFloat((Gtxt_CurrentQty3.value == "" ? "0" : Gtxt_CurrentQty3.value));
                    GNBalQty4 += parseFloat((Gtxt_CurrentQty4.value == "" ? "0" : Gtxt_CurrentQty4.value));
                    GNBalQty5 += parseFloat((Gtxt_CurrentQty5.value == "" ? "0" : Gtxt_CurrentQty5.value));
                    GNBalQty6 += parseFloat((Gtxt_CurrentQty6.value == "" ? "0" : Gtxt_CurrentQty6.value));
                    GNBalQty7 += parseFloat((Gtxt_CurrentQty7.value == "" ? "0" : Gtxt_CurrentQty7.value));
                    GNBalQty8 += parseFloat((Gtxt_CurrentQty8.value == "" ? "0" : Gtxt_CurrentQty8.value));
                    GNBalQty9 += parseFloat((Gtxt_CurrentQty9.value == "" ? "0" : Gtxt_CurrentQty9.value));
                    GNBalQty10 += parseFloat((Gtxt_CurrentQty10.value == "" ? "0" : Gtxt_CurrentQty10.value));
                    GNBalQty11 += parseFloat((Gtxt_CurrentQty11.value == "" ? "0" : Gtxt_CurrentQty11.value));
                    GNBalQty12 += parseFloat((Gtxt_CurrentQty12.value == "" ? "0" : Gtxt_CurrentQty12.value));
                    GNBalQty13 += parseFloat((Gtxt_CurrentQty13.value == "" ? "0" : Gtxt_CurrentQty13.value));
                    GNBalQty14 += parseFloat((Gtxt_CurrentQty14.value == "" ? "0" : Gtxt_CurrentQty14.value));
                    GNBalQty15 += parseFloat((Gtxt_CurrentQty15.value == "" ? "0" : Gtxt_CurrentQty15.value));

                    // alert(lblkeyNo.innerHTML);
                }
                // }
            }


            for (var j = 0; j < row.length; j++) {

                var lbl_Bal1 = row[j].findElement("lbl_Bal1");
                var lbl_Bal2 = row[j].findElement("lbl_Bal2");
                var lbl_Bal3 = row[j].findElement("lbl_Bal3");
                var lbl_Bal4 = row[j].findElement("lbl_Bal4");
                var lbl_Bal5 = row[j].findElement("lbl_Bal5");
                var lbl_Bal6 = row[j].findElement("lbl_Bal6");
                var lbl_Bal7 = row[j].findElement("lbl_Bal7");
                var lbl_Bal8 = row[j].findElement("lbl_Bal8");
                var lbl_Bal9 = row[j].findElement("lbl_Bal9");
                var lbl_Bal10 = row[j].findElement("lbl_Bal10");
                var lbl_Bal11 = row[j].findElement("lbl_Bal11");
                var lbl_Bal12 = row[j].findElement("lbl_Bal12");
                var lbl_Bal13 = row[j].findElement("lbl_Bal13");
                var lbl_Bal14 = row[j].findElement("lbl_Bal14");
                var lbl_Bal15 = row[j].findElement("lbl_Bal15");


                var GlblkeyNo = row[j].findElement("lblkeyNo");
                var Glbl_StyleID = row[j].findElement("lbl_StyleID");
                var Glbl_ColorID = row[j].findElement("lbl_ColorID");
                var Glbl_PrintID = row[j].findElement("lbl_PrintID");

                var Gtxt_CurrentQty1 = row[j].findElement("txt_CurrentQty1");
                var Gtxt_CurrentQty2 = row[j].findElement("txt_CurrentQty2");
                var Gtxt_CurrentQty3 = row[j].findElement("txt_CurrentQty3");
                var Gtxt_CurrentQty4 = row[j].findElement("txt_CurrentQty4");
                var Gtxt_CurrentQty5 = row[j].findElement("txt_CurrentQty5");
                var Gtxt_CurrentQty6 = row[j].findElement("txt_CurrentQty6");
                var Gtxt_CurrentQty7 = row[j].findElement("txt_CurrentQty7");
                var Gtxt_CurrentQty8 = row[j].findElement("txt_CurrentQty8");
                var Gtxt_CurrentQty9 = row[j].findElement("txt_CurrentQty9");
                var Gtxt_CurrentQty10 = row[j].findElement("txt_CurrentQty10");
                var Gtxt_CurrentQty11 = row[j].findElement("txt_CurrentQty11");
                var Gtxt_CurrentQty12 = row[j].findElement("txt_CurrentQty12");
                var Gtxt_CurrentQty13 = row[j].findElement("txt_CurrentQty13");
                var Gtxt_CurrentQty14 = row[j].findElement("txt_CurrentQty14");
                var Gtxt_CurrentQty15 = row[j].findElement("txt_CurrentQty15");
                var GHRow = row[j].findElement("HRow");

                // if (GlblkeyNo.innerHTML.trim() == ClblkeyNo.innerHTML.trim() && Glbl_StyleID.innerHTML.trim() == Clbl_StyleID.innerHTML.trim() && Glbl_ColorID.innerHTML.trim() == Clbl_ColorID.innerHTML.trim() && Glbl_PrintID.innerHTML.trim() == Clbl_PrintID.innerHTML.trim()) {
                if (CHRow.value == GHRow.value) {
                    lbl_Bal1.innerHTML = lbl_Bal1.title - GNBalQty1;
                    lbl_Bal2.innerHTML = lbl_Bal2.title - GNBalQty2;
                    lbl_Bal3.innerHTML = lbl_Bal3.title - GNBalQty3;
                    lbl_Bal4.innerHTML = lbl_Bal4.title - GNBalQty4;
                    lbl_Bal5.innerHTML = lbl_Bal5.title - GNBalQty5;
                    lbl_Bal6.innerHTML = lbl_Bal6.title - GNBalQty6;
                    lbl_Bal7.innerHTML = lbl_Bal7.title - GNBalQty7;
                    lbl_Bal8.innerHTML = lbl_Bal8.title - GNBalQty8;
                    lbl_Bal9.innerHTML = lbl_Bal9.title - GNBalQty9;
                    lbl_Bal10.innerHTML = lbl_Bal10.title - GNBalQty10;
                    lbl_Bal11.innerHTML = lbl_Bal11.title - GNBalQty11;
                    lbl_Bal12.innerHTML = lbl_Bal12.title - GNBalQty12;
                    lbl_Bal13.innerHTML = lbl_Bal13.title - GNBalQty13;
                    lbl_Bal14.innerHTML = lbl_Bal14.title - GNBalQty14;
                    lbl_Bal15.innerHTML = lbl_Bal15.title - GNBalQty15;

                    var LbltotBalQty = row[j].findElement("LbltotBalQty");
                    LbltotBalQty.innerHTML = parseInt(lbl_Bal1.innerHTML) + parseInt(lbl_Bal2.innerHTML) + parseInt(lbl_Bal3.innerHTML) + parseInt(lbl_Bal4.innerHTML)
                                    + parseInt(lbl_Bal5.innerHTML) + parseInt(lbl_Bal6.innerHTML)
                                    + parseInt(lbl_Bal7.innerHTML) + parseInt(lbl_Bal8.innerHTML) + parseInt(lbl_Bal9.innerHTML) + parseInt(lbl_Bal10.innerHTML)
                                    + parseInt(lbl_Bal11.innerHTML) + parseInt(lbl_Bal12.innerHTML) + parseInt(lbl_Bal13.innerHTML)
                                    + parseInt(lbl_Bal14.innerHTML) + parseInt(lbl_Bal15.innerHTML);

                }
            }

            Heade1.innerHTML = lbl_S1.value;
            Heade2.innerHTML = lbl_S2.value;
            Heade3.innerHTML = lbl_S3.value;
            Heade4.innerHTML = lbl_S4.value;
            Heade5.innerHTML = lbl_S5.value;
            Heade6.innerHTML = lbl_S6.value;
            Heade7.innerHTML = lbl_S7.value;
            Heade8.innerHTML = lbl_S8.value;
            Heade9.innerHTML = lbl_S9.value;
            Heade10.innerHTML = lbl_S10.value;
            Heade11.innerHTML = lbl_S11.value;
            Heade12.innerHTML = lbl_S12.value;
            Heade13.innerHTML = lbl_S13.value;
            Heade14.innerHTML = lbl_S14.value;
            Heade15.innerHTML = lbl_S15.value;

            lbl_BalCurrent.innerHTML = parseFloat((txt_CurrentQty1.value == "" ? "0" : txt_CurrentQty1.value))
            + parseFloat((txt_CurrentQty2.value == "" ? "0" : txt_CurrentQty2.value))
            + parseFloat((txt_CurrentQty3.value == "" ? "0" : txt_CurrentQty3.value))
            + parseFloat((txt_CurrentQty4.value == "" ? "0" : txt_CurrentQty4.value))
            + parseFloat((txt_CurrentQty5.value == "" ? "0" : txt_CurrentQty5.value))
            + parseFloat((txt_CurrentQty6.value == "" ? "0" : txt_CurrentQty6.value))
            + parseFloat((txt_CurrentQty7.value == "" ? "0" : txt_CurrentQty7.value))
            + parseFloat((txt_CurrentQty8.value == "" ? "0" : txt_CurrentQty8.value))
            + parseFloat((txt_CurrentQty9.value == "" ? "0" : txt_CurrentQty9.value))
            + parseFloat((txt_CurrentQty10.value == "" ? "0" : txt_CurrentQty10.value))
            + parseFloat((txt_CurrentQty11.value == "" ? "0" : txt_CurrentQty11.value))
            + parseFloat((txt_CurrentQty12.value == "" ? "0" : txt_CurrentQty12.value))
            + parseFloat((txt_CurrentQty13.value == "" ? "0" : txt_CurrentQty13.value))
            + parseFloat((txt_CurrentQty14.value == "" ? "0" : txt_CurrentQty14.value))
            + parseFloat((txt_CurrentQty15.value == "" ? "0" : txt_CurrentQty15.value));

            calculate();
        }

        function RowClick(sender, eventArgs) {

            var Heade1 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S1");
            var Heade2 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S2");
            var Heade3 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S3");
            var Heade4 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S4");
            var Heade5 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S5");
            var Heade6 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S6");
            var Heade7 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S7");
            var Heade8 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S8");
            var Heade9 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S9");
            var Heade10 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S10");
            var Heade11 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S11");
            var Heade12 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S12");
            var Heade13 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S13");
            var Heade14 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S14");
            var Heade15 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S15");


            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();

            var index = eventArgs.get_itemIndexHierarchical();
            // alert("Click on row instance: " + eventArgs.get_itemIndexHierarchical());
            var row = masterTable.get_dataItems();

            var lbl_S1 = row[index].findElement("H_Size1");
            var lbl_S2 = row[index].findElement("H_Size2");
            var lbl_S3 = row[index].findElement("H_Size3");
            var lbl_S4 = row[index].findElement("H_Size4");
            var lbl_S5 = row[index].findElement("H_Size5");
            var lbl_S6 = row[index].findElement("H_Size6");
            var lbl_S7 = row[index].findElement("H_Size7");
            var lbl_S8 = row[index].findElement("H_Size8");
            var lbl_S9 = row[index].findElement("H_Size9");
            var lbl_S10 = row[index].findElement("H_Size10");
            var lbl_S11 = row[index].findElement("H_Size11");
            var lbl_S12 = row[index].findElement("H_Size12");
            var lbl_S13 = row[index].findElement("H_Size13");
            var lbl_S14 = row[index].findElement("H_Size14");
            var lbl_S15 = row[index].findElement("H_Size15");


            Heade1.innerHTML = lbl_S1.value;
            Heade2.innerHTML = lbl_S2.value;
            Heade3.innerHTML = lbl_S3.value;
            Heade4.innerHTML = lbl_S4.value;
            Heade5.innerHTML = lbl_S5.value;
            Heade6.innerHTML = lbl_S6.value;
            Heade7.innerHTML = lbl_S7.value;
            Heade8.innerHTML = lbl_S8.value;
            Heade9.innerHTML = lbl_S9.value;
            Heade10.innerHTML = lbl_S10.value;
            Heade11.innerHTML = lbl_S11.value;
            Heade12.innerHTML = lbl_S12.value;
            Heade13.innerHTML = lbl_S13.value;
            Heade14.innerHTML = lbl_S14.value;
            Heade15.innerHTML = lbl_S15.value;
        }



        function GetAllSize(index) {

            var Heade1 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S1");
            var Heade2 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S2");
            var Heade3 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S3");
            var Heade4 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S4");
            var Heade5 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S5");
            var Heade6 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S6");
            var Heade7 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S7");
            var Heade8 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S8");
            var Heade9 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S9");
            var Heade10 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S10");
            var Heade11 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S11");
            var Heade12 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S12");
            var Heade13 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S13");
            var Heade14 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S14");
            var Heade15 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_LblHead_S15");


            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();

            //  var index = eventArgs.get_itemIndexHierarchical();
            // alert("Click on row instance: " + eventArgs.get_itemIndexHierarchical());
            var row = masterTable.get_dataItems();

            var lbl_S1 = row[index].findElement("H_Size1");
            var lbl_S2 = row[index].findElement("H_Size2");
            var lbl_S3 = row[index].findElement("H_Size3");
            var lbl_S4 = row[index].findElement("H_Size4");
            var lbl_S5 = row[index].findElement("H_Size5");
            var lbl_S6 = row[index].findElement("H_Size6");
            var lbl_S7 = row[index].findElement("H_Size7");
            var lbl_S8 = row[index].findElement("H_Size8");
            var lbl_S9 = row[index].findElement("H_Size9");
            var lbl_S10 = row[index].findElement("H_Size10");
            var lbl_S11 = row[index].findElement("H_Size11");
            var lbl_S12 = row[index].findElement("H_Size12");
            var lbl_S13 = row[index].findElement("H_Size13");
            var lbl_S14 = row[index].findElement("H_Size14");
            var lbl_S15 = row[index].findElement("H_Size15");


            Heade1.innerHTML = lbl_S1.value;
            Heade2.innerHTML = lbl_S2.value;
            Heade3.innerHTML = lbl_S3.value;
            Heade4.innerHTML = lbl_S4.value;
            Heade5.innerHTML = lbl_S5.value;
            Heade6.innerHTML = lbl_S6.value;
            Heade7.innerHTML = lbl_S7.value;
            Heade8.innerHTML = lbl_S8.value;
            Heade9.innerHTML = lbl_S9.value;
            Heade10.innerHTML = lbl_S10.value;
            Heade11.innerHTML = lbl_S11.value;
            Heade12.innerHTML = lbl_S12.value;
            Heade13.innerHTML = lbl_S13.value;
            Heade14.innerHTML = lbl_S14.value;
            Heade15.innerHTML = lbl_S15.value;
        }
    </script>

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
                var combo = $find("<%= RCB_Styles.ClientID %>");
                var StyleHeadcheck = document.getElementById("ctl00_ContentPlaceHolder1_RCB_Styles_Header_Header_cbxItem");
            }
            else if (Val == 2) {
                var combo = $find("<%= RCB_KeyNumber.ClientID %>");
                var KeyHeadcheck = document.getElementById("ctl00_ContentPlaceHolder1_RCB_KeyNumber_Header_Header_cbxItem");

            }
            else if (Val == 3) {
                var combo = $find("<%= RCB_PONO.ClientID %>");
                var KeyHeadcheck = document.getElementById("ctl00_ContentPlaceHolder1_RCB_PONO_Header_Header_cbxItem");

            }


            var allCheck = "1";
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
                    allCheck = "0";
                }
            }

            if (allCheck == "1") {
                if (Val == 1) {
                    StyleHeadcheck.checked = true;
                }
                else {
                    KeyHeadcheck.checked = true;
                }
            }
            else {

                if (Val == 1) {
                    StyleHeadcheck.checked = false;
                }
                else {
                    KeyHeadcheck.checked = false;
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
                var combo = $find("<%= RCB_Styles.ClientID %>");
            }
            else if (Val == 2) {
                var combo = $find("<%= RCB_KeyNumber.ClientID %>");
            }
            else if (Val == 3) {
                var combo = $find("<%= RCB_PONO.ClientID %>");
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
                combo.set_text(text.trim());
            }
            else {
                //all checkboxes are unchecked
                //so reset the controls
                combo.set_text("");
            }
        }

        function ChangeTabOnNextButton() {

            var radtabstrip = $find('<%=RadTabStrip1.ClientID %>');
            var BtnPreVious = document.getElementById("BtnPreVious")

            var count = radtabstrip.get_tabs().get_count();
            var currentindex = radtabstrip.get_selectedIndex();
            if (ValidateGridInvoice() == false)
                return;

            var nextindex = currentindex + 1;
            if (currentindex == 1) {
                if (validateShipmentDet() == false) {
                    radtabstrip.set_selectedIndex(1);
                    return;
                }
            }

            if (currentindex >= 0) {
                BtnPreVious.className = "NavigateButton";
            }
            else {
                BtnPreVious.className = "NavigateButton1";
            }

            if (nextindex < count) {
                radtabstrip.set_selectedIndex(nextindex);
            }

            GetAllInvoice();


        }

        function ChangeTabOnPreviousButton() {

            var radtabstrip = $find('<%=RadTabStrip1.ClientID %>');
            var count = radtabstrip.get_tabs().get_count();
            var currentindex = radtabstrip.get_selectedIndex();
            var Preindex = currentindex - 1;
            if (currentindex == 1) {

                if (validateShipmentDet() == false) {
                    radtabstrip.set_selectedIndex(1);
                    return;
                }
            }
            if (currentindex != 0) {
                BtnPreVious.className = "NavigateButton";
            }
            else {
                BtnPreVious.className = "NavigateButton1";
            }

            if (Preindex >= 0) {
                radtabstrip.set_selectedIndex(Preindex);
            }


        }


        function validateShipmentDet() {
            var combo = $find("<%=RCBBuyerAddress.ClientID %>");
            var radtabstrip = $find('<%=RadTabStrip1.ClientID %>');
            if (combo._value == 0) {
                alert("Please select Buyer Address");

                return false;
            }
        }



    </script>

    <script language="JavaScript" type="text/javascript">
        function calculate() {
            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID%>").get_masterTableView();
            var count = masterTable.get_dataItems().length;



            var lbls1 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S1");
            var lbls2 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S2");
            var lbls3 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S3");
            var lbls4 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S4");
            var lbls5 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S5");
            var lbls6 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S6");
            var lbls7 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S7");
            var lbls8 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S8");
            var lbls9 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S9");
            var lbls10 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S10");
            var lbls11 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S11");
            var lbls12 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S12");
            var lbls13 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S13");
            var lbls14 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S14");
            var lbls15 = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_lblTot_S15");

          <%--  var lblTot_Total = document.getElementById("<%=lblTot_Total.ClientID%>");--%>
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
            // lblTot_Total.innerHTML = result;          



        }

    </script>


    <script language="JavaScript" type="text/javascript">
        function chkselect_C(id) {
            var masterTable = $find("<%= gv_ProdSizeEntry.ClientID %>").get_masterTableView();

            var HeadeCheck = document.getElementById("ctl00_ContentPlaceHolder1_gv_ProdSizeEntry_ctl00_ctl02_ctl00_chkselectall");

            var row = masterTable.get_dataItems();
            var CheckCondition = 0;
            for (var i = 0; i < row.length; i++) {

                if (masterTable.get_dataItems()[i].findElement("chkselect").checked == false) {


                    CheckCondition = 0;
                    break;
                }
                else
                    CheckCondition = 1;
            }
            if (CheckCondition == 0) {
                HeadeCheck.checked = false;
            }
            else
                HeadeCheck.checked = true;

        }


        function Check_All(id) {
            GetAllSize(1);

            var masterTable = $find("<%= gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var CheckIndex = 0;
            if (id.checked == true) {
                var CHRow = row[0].findElement("HRow").value;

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
                    var LbltotBalQty = masterTable.get_dataItems()[i].findElement("LbltotBalQty");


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


                    var GHRow = row[i].findElement("HRow").value;

                    var lbl_Bal1 = row[i].findElement("lbl_Bal1");
                    var lbl_Bal2 = row[i].findElement("lbl_Bal2");
                    var lbl_Bal3 = row[i].findElement("lbl_Bal3");
                    var lbl_Bal4 = row[i].findElement("lbl_Bal4");
                    var lbl_Bal5 = row[i].findElement("lbl_Bal5");
                    var lbl_Bal6 = row[i].findElement("lbl_Bal6");
                    var lbl_Bal7 = row[i].findElement("lbl_Bal7");
                    var lbl_Bal8 = row[i].findElement("lbl_Bal8");
                    var lbl_Bal9 = row[i].findElement("lbl_Bal9");
                    var lbl_Bal10 = row[i].findElement("lbl_Bal10");
                    var lbl_Bal11 = row[i].findElement("lbl_Bal11");
                    var lbl_Bal12 = row[i].findElement("lbl_Bal12");
                    var lbl_Bal13 = row[i].findElement("lbl_Bal13");
                    var lbl_Bal14 = row[i].findElement("lbl_Bal14");
                    var lbl_Bal15 = row[i].findElement("lbl_Bal15");

                    if (CHRow != GHRow) {
                        CheckIndex = 0;

                    }
                    else {
                        CheckIndex = 1;
                        CHRow = GHRow;
                    }

                    if (parseInt(lbl_S1.innerHTML) > parseInt(lbl_Bal1.innerHTML) && parseInt(lbl_Bal1.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty1.value = parseInt(lbl_Bal1.innerHTML);
                        lbl_Bal1.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal1.innerHTML) > 0) {
                        txt_CurrentQty1.value = parseInt(lbl_S1.innerHTML);
                    }

                    if (parseInt(lbl_S2.innerHTML) > parseInt(lbl_Bal2.innerHTML) && parseInt(lbl_Bal2.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty2.value = parseInt(lbl_Bal2.innerHTML);
                        lbl_Bal2.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal2.innerHTML) > 0) {
                        txt_CurrentQty2.value = parseInt(lbl_S2.innerHTML);
                    }

                    if (parseInt(lbl_S3.innerHTML) > parseInt(lbl_Bal3.innerHTML) && parseInt(lbl_Bal3.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty3.value = parseInt(lbl_Bal3.innerHTML);
                        lbl_Bal3.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal3.innerHTML) > 0) {
                        txt_CurrentQty3.value = parseInt(lbl_S3.innerHTML);
                    }

                    if (parseInt(lbl_S4.innerHTML) > parseInt(lbl_Bal4.innerHTML) && parseInt(lbl_Bal4.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty4.value = parseInt(lbl_Bal4.innerHTML);
                        lbl_Bal4.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal4.innerHTML) > 0) {
                        txt_CurrentQty4.value = parseInt(lbl_S4.innerHTML);
                    }

                    if (parseInt(lbl_S5.innerHTML) > parseInt(lbl_Bal5.innerHTML) && parseInt(lbl_Bal5.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty5.value = parseInt(lbl_Bal5.innerHTML);
                        lbl_Bal5.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal5.innerHTML) > 0) {
                        txt_CurrentQty5.value = parseInt(lbl_S5.innerHTML);
                    }

                    if (parseInt(lbl_S6.innerHTML) > parseInt(lbl_Bal6.innerHTML) && parseInt(lbl_Bal6.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty6.value = parseInt(lbl_Bal6.innerHTML);
                        lbl_Bal6.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal6.innerHTML) > 0) {
                        txt_CurrentQty6.value = parseInt(lbl_S6.innerHTML);
                    }

                    if (parseInt(lbl_S7.innerHTML) > parseInt(lbl_Bal7.innerHTML) && parseInt(lbl_Bal7.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty7.value = parseInt(lbl_Bal7.innerHTML);
                        lbl_Bal7.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal7.innerHTML) > 0) {
                        txt_CurrentQty7.value = parseInt(lbl_S7.innerHTML);
                    }


                    if (parseInt(lbl_S8.innerHTML) > parseInt(lbl_Bal8.innerHTML) && parseInt(lbl_Bal8.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty8.value = parseInt(lbl_Bal8.innerHTML);
                        lbl_Bal8.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal8.innerHTML) > 0) {
                        txt_CurrentQty8.value = parseInt(lbl_S8.innerHTML);
                    }


                    if (parseInt(lbl_S9.innerHTML) > parseInt(lbl_Bal9.innerHTML) && parseInt(lbl_Bal9.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty9.value = parseInt(lbl_Bal9.innerHTML);
                        lbl_Bal9.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal9.innerHTML) > 0) {
                        txt_CurrentQty9.value = parseInt(lbl_S9.innerHTML);
                    }


                    if (parseInt(lbl_S10.innerHTML) > parseInt(lbl_Bal10.innerHTML) && parseInt(lbl_Bal10.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty10.value = parseInt(lbl_Bal10.innerHTML);
                        lbl_Bal10.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal10.innerHTML) > 0) {
                        txt_CurrentQty10.value = parseInt(lbl_S10.innerHTML);
                    }

                    if (parseInt(lbl_S11.innerHTML) > parseInt(lbl_Bal11.innerHTML) && parseInt(lbl_Bal11.innerHTML) > 0) {
                        txt_CurrentQty11.value = parseInt(lbl_Bal11.innerHTML);
                        lbl_Bal11.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal11.innerHTML) > 0) {
                        txt_CurrentQty11.value = parseInt(lbl_S11.innerHTML);
                    }

                    if (parseInt(lbl_S12.innerHTML) > parseInt(lbl_Bal12.innerHTML) && parseInt(lbl_Bal12.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty12.value = parseInt(lbl_Bal12.innerHTML);
                        lbl_Bal12.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal12.innerHTML) > 0) {
                        txt_CurrentQty12.value = parseInt(lbl_S12.innerHTML);
                    }

                    if (parseInt(lbl_S13.innerHTML) > parseInt(lbl_Bal13.innerHTML) && parseInt(lbl_Bal13.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty13.value = parseInt(lbl_Bal13.innerHTML);
                        lbl_Bal13.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal13.innerHTML) > 0) {
                        txt_CurrentQty13.value = parseInt(lbl_S13.innerHTML);
                    }

                    if (parseInt(lbl_S14.innerHTML) > parseInt(lbl_Bal14.innerHTML) && parseInt(lbl_Bal1.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty14.value = parseInt(lbl_Bal14.innerHTML);
                        lbl_Bal14.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal14.innerHTML) > 0) {
                        txt_CurrentQty14.value = parseInt(lbl_S14.innerHTML);
                    }

                    if (parseInt(lbl_S15.innerHTML) > parseInt(lbl_Bal15.innerHTML) && parseInt(lbl_Bal14.innerHTML) > 0) {
                        if (CheckIndex == 0)
                            txt_CurrentQty15.value = parseInt(lbl_Bal15.innerHTML);
                        lbl_Bal15.innerHTML = 0;
                    }
                    else if (parseInt(lbl_Bal15.innerHTML) > 0) {
                        txt_CurrentQty15.value = parseInt(lbl_S15.innerHTML);
                    }
                    LbltotBalQty.innerHTML = parseInt(lbl_Bal1.innerHTML) + parseInt(lbl_Bal2.innerHTML) + parseInt(lbl_Bal3.innerHTML) + parseInt(lbl_Bal4.innerHTML)
                         + parseInt(lbl_Bal5.innerHTML) + parseInt(lbl_Bal6.innerHTML)
                         + parseInt(lbl_Bal7.innerHTML) + parseInt(lbl_Bal8.innerHTML) + parseInt(lbl_Bal9.innerHTML) + parseInt(lbl_Bal10.innerHTML)
                         + parseInt(lbl_Bal11.innerHTML) + parseInt(lbl_Bal12.innerHTML) + parseInt(lbl_Bal13.innerHTML)
                         + parseInt(lbl_Bal14.innerHTML) + parseInt(lbl_Bal15.innerHTML);

                    lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);


                    calculate();
                }
            }
            else {
                for (var i = 0; i < row.length; i++) {

                    masterTable.get_dataItems()[i].findElement("chkselect").checked = false;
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
                    var lbl_BalCurrent = masterTable.get_dataItems()[i].findElement("lbl_BalCurrent");
                    var LbltotBalQty = masterTable.get_dataItems()[i].findElement("LbltotBalQty");

                    var lbl_Bal1 = row[i].findElement("lbl_Bal1");
                    var lbl_Bal2 = row[i].findElement("lbl_Bal2");
                    var lbl_Bal3 = row[i].findElement("lbl_Bal3");
                    var lbl_Bal4 = row[i].findElement("lbl_Bal4");
                    var lbl_Bal5 = row[i].findElement("lbl_Bal5");
                    var lbl_Bal6 = row[i].findElement("lbl_Bal6");
                    var lbl_Bal7 = row[i].findElement("lbl_Bal7");
                    var lbl_Bal8 = row[i].findElement("lbl_Bal8");
                    var lbl_Bal9 = row[i].findElement("lbl_Bal9");
                    var lbl_Bal10 = row[i].findElement("lbl_Bal10");
                    var lbl_Bal11 = row[i].findElement("lbl_Bal11");
                    var lbl_Bal12 = row[i].findElement("lbl_Bal12");
                    var lbl_Bal13 = row[i].findElement("lbl_Bal13");
                    var lbl_Bal14 = row[i].findElement("lbl_Bal14");
                    var lbl_Bal15 = row[i].findElement("lbl_Bal15");

                    lbl_Bal1.innerHTML = parseInt(lbl_Bal1.title);
                    lbl_Bal2.innerHTML = parseInt(lbl_Bal2.title);
                    lbl_Bal3.innerHTML = parseInt(lbl_Bal3.title);
                    lbl_Bal4.innerHTML = parseInt(lbl_Bal4.title);
                    lbl_Bal5.innerHTML = parseInt(lbl_Bal5.title);
                    lbl_Bal6.innerHTML = parseInt(lbl_Bal6.title);
                    lbl_Bal7.innerHTML = parseInt(lbl_Bal7.title);
                    lbl_Bal8.innerHTML = parseInt(lbl_Bal8.title);
                    lbl_Bal9.innerHTML = parseInt(lbl_Bal9.title);
                    lbl_Bal10.innerHTML = parseInt(lbl_Bal10.title);
                    lbl_Bal11.innerHTML = parseInt(lbl_Bal11.title);
                    lbl_Bal12.innerHTML = parseInt(lbl_Bal12.title);
                    lbl_Bal13.innerHTML = parseInt(lbl_Bal13.title);
                    lbl_Bal14.innerHTML = parseInt(lbl_Bal14.title);
                    lbl_Bal15.innerHTML = parseInt(lbl_Bal15.title);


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

                    LbltotBalQty.innerHTML = parseInt(lbl_Bal1.innerHTML) + parseInt(lbl_Bal2.innerHTML) + parseInt(lbl_Bal3.innerHTML) + parseInt(lbl_Bal4.innerHTML)
                         + parseInt(lbl_Bal5.innerHTML) + parseInt(lbl_Bal6.innerHTML)
                         + parseInt(lbl_Bal7.innerHTML) + parseInt(lbl_Bal8.innerHTML) + parseInt(lbl_Bal9.innerHTML) + parseInt(lbl_Bal10.innerHTML)
                         + parseInt(lbl_Bal11.innerHTML) + parseInt(lbl_Bal12.innerHTML) + parseInt(lbl_Bal13.innerHTML)
                         + parseInt(lbl_Bal14.innerHTML) + parseInt(lbl_Bal15.innerHTML);

                    lbl_BalCurrent.innerHTML = parseInt(txt_CurrentQty1.value) + parseInt(txt_CurrentQty2.value) + parseInt(txt_CurrentQty3.value) + parseInt(txt_CurrentQty4.value) + parseInt(txt_CurrentQty5.value) + parseInt(txt_CurrentQty6.value) + parseInt(txt_CurrentQty7.value) + parseInt(txt_CurrentQty8.value) + parseInt(txt_CurrentQty9.value) + parseInt(txt_CurrentQty10.value) + parseInt(txt_CurrentQty11.value) + parseInt(txt_CurrentQty12.value) + parseInt(txt_CurrentQty13.value) + parseInt(txt_CurrentQty14.value) + parseInt(txt_CurrentQty15.value);

                    //  lbl_BalCurrent.innerHTML = "0";
                    calculate();
                }
            }
        }

        function check(index) {
            GetAllSize(index);

            var masterTable = $find("<%= gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var chkselect = row[index].findElement("chkselect");
            var CHRow = row[index].findElement("HRow");


            var CheckIndex = 0;
            if (chkselect.checked == true) {
                for (var i = 0; i < row.length; i++) {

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

                    var lbl_Bal1 = row[i].findElement("lbl_Bal1");
                    var lbl_Bal2 = row[i].findElement("lbl_Bal2");
                    var lbl_Bal3 = row[i].findElement("lbl_Bal3");
                    var lbl_Bal4 = row[i].findElement("lbl_Bal4");
                    var lbl_Bal5 = row[i].findElement("lbl_Bal5");
                    var lbl_Bal6 = row[i].findElement("lbl_Bal6");
                    var lbl_Bal7 = row[i].findElement("lbl_Bal7");
                    var lbl_Bal8 = row[i].findElement("lbl_Bal8");
                    var lbl_Bal9 = row[i].findElement("lbl_Bal9");
                    var lbl_Bal10 = row[i].findElement("lbl_Bal10");
                    var lbl_Bal11 = row[i].findElement("lbl_Bal11");
                    var lbl_Bal12 = row[i].findElement("lbl_Bal12");
                    var lbl_Bal13 = row[i].findElement("lbl_Bal13");
                    var lbl_Bal14 = row[i].findElement("lbl_Bal14");
                    var lbl_Bal15 = row[i].findElement("lbl_Bal15");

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

                    var LbltotBalQty = masterTable.get_dataItems()[i].findElement("LbltotBalQty");
                    var lbl_BalCurrent = masterTable.get_dataItems()[i].findElement("lbl_BalCurrent");




                    var GHRow = row[i].findElement("HRow");


                    if (CHRow.value == GHRow.value) {
                        if (index == i) {
                            txt_CurrentQty1.value = (parseInt(lbl_S1.innerHTML) < parseInt(lbl_Bal1.innerHTML) ? parseInt(lbl_S1.innerHTML) : parseInt(lbl_Bal1.innerHTML));
                            txt_CurrentQty2.value = (parseInt(lbl_S2.innerHTML) < parseInt(lbl_Bal2.innerHTML) ? parseInt(lbl_S2.innerHTML) : parseInt(lbl_Bal2.innerHTML));
                            txt_CurrentQty3.value = (parseInt(lbl_S3.innerHTML) < parseInt(lbl_Bal3.innerHTML) ? parseInt(lbl_S3.innerHTML) : parseInt(lbl_Bal3.innerHTML));
                            txt_CurrentQty4.value = (parseInt(lbl_S4.innerHTML) < parseInt(lbl_Bal4.innerHTML) ? parseInt(lbl_S4.innerHTML) : parseInt(lbl_Bal4.innerHTML));
                            txt_CurrentQty5.value = (parseInt(lbl_S5.innerHTML) < parseInt(lbl_Bal5.innerHTML) ? parseInt(lbl_S5.innerHTML) : parseInt(lbl_Bal5.innerHTML));
                            txt_CurrentQty6.value = (parseInt(lbl_S6.innerHTML) < parseInt(lbl_Bal6.innerHTML) ? parseInt(lbl_S6.innerHTML) : parseInt(lbl_Bal6.innerHTML));
                            txt_CurrentQty7.value = (parseInt(lbl_S7.innerHTML) < parseInt(lbl_Bal7.innerHTML) ? parseInt(lbl_S7.innerHTML) : parseInt(lbl_Bal7.innerHTML));
                            txt_CurrentQty8.value = (parseInt(lbl_S8.innerHTML) < parseInt(lbl_Bal8.innerHTML) ? parseInt(lbl_S8.innerHTML) : parseInt(lbl_Bal8.innerHTML));
                            txt_CurrentQty9.value = (parseInt(lbl_S9.innerHTML) < parseInt(lbl_Bal9.innerHTML) ? parseInt(lbl_S9.innerHTML) : parseInt(lbl_Bal9.innerHTML));
                            txt_CurrentQty10.value = (parseInt(lbl_S10.innerHTML) < parseInt(lbl_Bal10.innerHTML) ? parseInt(lbl_S10.innerHTML) : parseInt(lbl_Bal10.innerHTML));
                            txt_CurrentQty11.value = (parseInt(lbl_S11.innerHTML) < parseInt(lbl_Bal11.innerHTML) ? parseInt(lbl_S11.innerHTML) : parseInt(lbl_Bal11.innerHTML));
                            txt_CurrentQty12.value = (parseInt(lbl_S12.innerHTML) < parseInt(lbl_Bal12.innerHTML) ? parseInt(lbl_S12.innerHTML) : parseInt(lbl_Bal12.innerHTML));
                            txt_CurrentQty13.value = (parseInt(lbl_S13.innerHTML) < parseInt(lbl_Bal13.innerHTML) ? parseInt(lbl_S13.innerHTML) : parseInt(lbl_Bal13.innerHTML));
                            txt_CurrentQty14.value = (parseInt(lbl_S14.innerHTML) < parseInt(lbl_Bal14.innerHTML) ? parseInt(lbl_S14.innerHTML) : parseInt(lbl_Bal14.innerHTML));
                            txt_CurrentQty15.value = (parseInt(lbl_S15.innerHTML) < parseInt(lbl_Bal15.innerHTML) ? parseInt(lbl_S15.innerHTML) : parseInt(lbl_Bal15.innerHTML));
                        }
                    }
                }

                CalculateallfieldOFgrid(index);
            }
            else {

                var txt_CurrentQty1 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty1");
                var txt_CurrentQty2 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty2");
                var txt_CurrentQty3 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty3");
                var txt_CurrentQty4 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty4");

                var txt_CurrentQty5 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty5");
                var txt_CurrentQty6 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty6");
                var txt_CurrentQty7 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty7");
                var txt_CurrentQty8 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty8");

                var txt_CurrentQty9 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty9");
                var txt_CurrentQty10 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty10");
                var txt_CurrentQty11 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty11");
                var txt_CurrentQty12 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty12");

                var txt_CurrentQty13 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty13");
                var txt_CurrentQty14 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty14");
                var txt_CurrentQty15 = masterTable.get_dataItems()[index].findElement("txt_CurrentQty15");

                var lbl_Bal1 = row[index].findElement("lbl_Bal1");
                var lbl_Bal2 = row[index].findElement("lbl_Bal2");
                var lbl_Bal3 = row[index].findElement("lbl_Bal3");
                var lbl_Bal4 = row[index].findElement("lbl_Bal4");
                var lbl_Bal5 = row[index].findElement("lbl_Bal5");
                var lbl_Bal6 = row[index].findElement("lbl_Bal6");
                var lbl_Bal7 = row[index].findElement("lbl_Bal7");
                var lbl_Bal8 = row[index].findElement("lbl_Bal8");
                var lbl_Bal9 = row[index].findElement("lbl_Bal9");
                var lbl_Bal10 = row[index].findElement("lbl_Bal10");
                var lbl_Bal11 = row[index].findElement("lbl_Bal11");
                var lbl_Bal12 = row[index].findElement("lbl_Bal12");
                var lbl_Bal13 = row[index].findElement("lbl_Bal13");
                var lbl_Bal14 = row[index].findElement("lbl_Bal14");
                var lbl_Bal15 = row[index].findElement("lbl_Bal15");



                lbl_Bal1.innerHTML = txt_CurrentQty1.value;
                lbl_Bal2.innerHTML = txt_CurrentQty2.value;
                lbl_Bal3.innerHTML = txt_CurrentQty3.value;
                lbl_Bal4.innerHTML = txt_CurrentQty4.value;
                lbl_Bal5.innerHTML = txt_CurrentQty5.value;
                lbl_Bal6.innerHTML = txt_CurrentQty6.value;
                lbl_Bal7.innerHTML = txt_CurrentQty7.value;
                lbl_Bal8.innerHTML = txt_CurrentQty8.value;
                lbl_Bal9.innerHTML = txt_CurrentQty9.value;
                lbl_Bal10.innerHTML = txt_CurrentQty10.value;
                lbl_Bal11.innerHTML = txt_CurrentQty11.value;
                lbl_Bal12.innerHTML = txt_CurrentQty12.value;
                lbl_Bal13.innerHTML = txt_CurrentQty13.value;
                lbl_Bal14.innerHTML = txt_CurrentQty14.value;
                lbl_Bal15.innerHTML = txt_CurrentQty15.value;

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

                CalculateallfieldOFgrid(index);
            }
        }


        function CalculateallfieldOFgrid(index) {
            var masterTable = $find("<%= gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var CheckIndex = 0;

            var ALLROWID = "";

            for (var i = 0; i < row.length; i++) {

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
                var TotC1 = 0;
                var TotC2 = 0;
                var TotC3 = 0;
                var TotC4 = 0;
                var TotC5 = 0;
                var TotC6 = 0;
                var TotC7 = 0;
                var TotC8 = 0;
                var TotC9 = 0;
                var TotC10 = 0;
                var TotC11 = 0;
                var TotC12 = 0;
                var TotC13 = 0;
                var TotC14 = 0;
                var TotC15 = 0;

                var FHRowID = row[i].findElement("HRow");

                if (!ALLROWID.contains(FHRowID.value)) {
                    ALLROWID += FHRowID.value + ",";

                    for (var j = 0; j < row.length; j++) {
                        var SHRowID = row[j].findElement("HRow");
                        if (FHRowID.value == SHRowID.value) {

                            var Stxt_CurrentQty1 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty1");
                            var Stxt_CurrentQty2 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty2");
                            var Stxt_CurrentQty3 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty3");
                            var Stxt_CurrentQty4 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty4");
                            var Stxt_CurrentQty5 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty5");
                            var Stxt_CurrentQty6 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty6");
                            var Stxt_CurrentQty7 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty7");
                            var Stxt_CurrentQty8 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty8");
                            var Stxt_CurrentQty9 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty9");
                            var Stxt_CurrentQty10 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty10");
                            var Stxt_CurrentQty11 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty11");
                            var Stxt_CurrentQty12 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty12");
                            var Stxt_CurrentQty13 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty13");
                            var Stxt_CurrentQty14 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty14");
                            var Stxt_CurrentQty15 = masterTable.get_dataItems()[j].findElement("txt_CurrentQty15");
                            var lbl_BalCurrent = masterTable.get_dataItems()[j].findElement("lbl_BalCurrent");

                            TotC1 += parseInt(Stxt_CurrentQty1.value);
                            TotC2 += parseInt(Stxt_CurrentQty2.value);
                            TotC3 += parseInt(Stxt_CurrentQty3.value);
                            TotC4 += parseInt(Stxt_CurrentQty4.value);
                            TotC5 += parseInt(Stxt_CurrentQty5.value);
                            TotC6 += parseInt(Stxt_CurrentQty6.value);
                            TotC7 += parseInt(Stxt_CurrentQty7.value);
                            TotC8 += parseInt(Stxt_CurrentQty8.value);
                            TotC9 += parseInt(Stxt_CurrentQty9.value);
                            TotC10 += parseInt(Stxt_CurrentQty10.value);
                            TotC11 += parseInt(Stxt_CurrentQty11.value);
                            TotC12 += parseInt(Stxt_CurrentQty12.value);
                            TotC13 += parseInt(Stxt_CurrentQty13.value);
                            TotC14 += parseInt(Stxt_CurrentQty14.value);
                            TotC15 += parseInt(Stxt_CurrentQty15.value);
                            
                            lbl_BalCurrent.innerHTML = parseInt(Stxt_CurrentQty1.value) + parseInt(Stxt_CurrentQty2.value) + parseInt(Stxt_CurrentQty3.value) + parseInt(Stxt_CurrentQty4.value) + parseInt(Stxt_CurrentQty5.value) + parseInt(Stxt_CurrentQty6.value) + parseInt(Stxt_CurrentQty7.value) + parseInt(Stxt_CurrentQty8.value) + parseInt(Stxt_CurrentQty9.value) + parseInt(Stxt_CurrentQty10.value) + parseInt(Stxt_CurrentQty11.value) + parseInt(Stxt_CurrentQty12.value) + parseInt(Stxt_CurrentQty13.value) + parseInt(Stxt_CurrentQty14.value) + parseInt(Stxt_CurrentQty15.value);
               
                         


                        }
                      
                       
                    }


                    var TotBalQty=0;
                    for (var k = 0; k < row.length; k++) {
                        var THRowID = row[k].findElement("HRow");
                        if (FHRowID.value == THRowID.value) {

                            var lbl_Bal1 = row[k].findElement("lbl_Bal1");
                            var lbl_Bal2 = row[k].findElement("lbl_Bal2");
                            var lbl_Bal3 = row[k].findElement("lbl_Bal3");
                            var lbl_Bal4 = row[k].findElement("lbl_Bal4");
                            var lbl_Bal5 = row[k].findElement("lbl_Bal5");
                            var lbl_Bal6 = row[k].findElement("lbl_Bal6");
                            var lbl_Bal7 = row[k].findElement("lbl_Bal7");
                            var lbl_Bal8 = row[k].findElement("lbl_Bal8");
                            var lbl_Bal9 = row[k].findElement("lbl_Bal9");
                            var lbl_Bal10 = row[k].findElement("lbl_Bal10");
                            var lbl_Bal11 = row[k].findElement("lbl_Bal11");
                            var lbl_Bal12 = row[k].findElement("lbl_Bal12");
                            var lbl_Bal13 = row[k].findElement("lbl_Bal13");
                            var lbl_Bal14 = row[k].findElement("lbl_Bal14");
                            var lbl_Bal15 = row[k].findElement("lbl_Bal15");

                            var LbltotBalQty = row[k].findElement("LbltotBalQty");




                            lbl_Bal1.innerHTML = lbl_Bal1.title - TotC1;
                            lbl_Bal2.innerHTML = lbl_Bal2.title - TotC2;
                            lbl_Bal3.innerHTML = lbl_Bal3.title - TotC3;
                            lbl_Bal4.innerHTML = lbl_Bal4.title - TotC4;
                            lbl_Bal5.innerHTML = lbl_Bal5.title - TotC5;
                            lbl_Bal6.innerHTML = lbl_Bal6.title - TotC6;
                            lbl_Bal7.innerHTML = lbl_Bal7.title - TotC7;
                            lbl_Bal8.innerHTML = lbl_Bal8.title - TotC8;
                            lbl_Bal9.innerHTML = lbl_Bal9.title - TotC9;
                            lbl_Bal10.innerHTML = lbl_Bal10.title - TotC10;
                            lbl_Bal11.innerHTML = lbl_Bal11.title - TotC11;
                            lbl_Bal12.innerHTML = lbl_Bal12.title - TotC12;
                            lbl_Bal13.innerHTML = lbl_Bal13.title - TotC13;
                            lbl_Bal14.innerHTML = lbl_Bal14.title - TotC14;
                            lbl_Bal15.innerHTML = lbl_Bal15.title - TotC15;

                            LbltotBalQty.innerHTML = parseInt(lbl_Bal1.innerHTML) + parseInt(lbl_Bal2.innerHTML) + parseInt(lbl_Bal3.innerHTML) + parseInt(lbl_Bal4.innerHTML)
                               + parseInt(lbl_Bal5.innerHTML) + parseInt(lbl_Bal6.innerHTML)
                               + parseInt(lbl_Bal7.innerHTML) + parseInt(lbl_Bal8.innerHTML) + parseInt(lbl_Bal9.innerHTML) + parseInt(lbl_Bal10.innerHTML)
                               + parseInt(lbl_Bal11.innerHTML) + parseInt(lbl_Bal12.innerHTML) + parseInt(lbl_Bal13.innerHTML)
                               + parseInt(lbl_Bal14.innerHTML) + parseInt(lbl_Bal15.innerHTML);





                        }

             
                    }
                }
            }

        }
    </script>
    <script language="JavaScript" type="text/javascript">
        function OnCallDescload() {
            GetAllInvoice();
        }

        function GetAllInvoice(sender, eventArgs) {

            var radtabstrip = $find('<%=RadTabStrip1.ClientID %>');


            var count = radtabstrip.get_tabs().get_count();
            var currentindex = radtabstrip.get_selectedIndex();

            if (currentindex == 1) {
                if (ValidateGridInvoice() == false) {
                    radtabstrip.set_selectedIndex(0);
                    return;
                }
            }

         
            if (currentindex == 2) {
                if (validateShipmentDet() == false) {
                    radtabstrip.set_selectedIndex(1);
                    return;
                }
            }

           // var count = 0;
            var tot = document.getElementById('<%=HInvoiceCount.ClientID%>').value;

            if (document.getElementById('<%=HServerClient.ClientID%>').value == 1) {

                if (tot == 1)
                    return;
            }


            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var RCBInvoiceNo = $find("<%= RCBInvoiceNo.ClientID %>");
            var RCBDescription = $find("<%= RCBDescription.ClientID %>");



            var AllInvoice = "";
            var AllDesc = "";
            var items = RCBInvoiceNo.get_items();
            items.clear();

            var items = RCBDescription.get_items();
            items.clear();


            //    document.getElementById("hdn").value = "2";

            // RCBInvoiceNo.get_items().clear();

            // RCBDescription.clearSelection();



        


            for (var i = 0; i < row.length; i++) {
                var chkselect = row[i].findElement("chkselect");

                if (chkselect.checked == true) {
                    var Txtinvoice = masterTable.get_dataItems()[i].findElement("Txtinvoice");
                    var lblItemDesc = masterTable.get_dataItems()[i].findElement("LblDESCRIPTION");
                    var item = new Telerik.Web.UI.RadComboBoxItem();
                    if (!AllInvoice.contains(Txtinvoice.value.trim())) {
                        if (document.getElementById('<%=HFInvoice.ClientID %>').value == "")
                            document.getElementById('<%=HFInvoice.ClientID %>').value = Txtinvoice.value;

                        AllInvoice += Txtinvoice.value + ",";
                        item.set_text(Txtinvoice.value);
                        item.set_value(Txtinvoice.value);
                        RCBInvoiceNo.get_items().add(item);
                        RCBInvoiceNo.trackChanges();
                        RCBInvoiceNo.commitChanges();
                    }
                    var item1 = new Telerik.Web.UI.RadComboBoxItem();
                    if (!AllDesc.contains(lblItemDesc.innerHTML.trim())) {
                        if (document.getElementById('<%=HFDesc.ClientID %>').value == "")
                            document.getElementById('<%=HFDesc.ClientID %>').value = lblItemDesc.innerHTML;

                        AllDesc += lblItemDesc.innerHTML + ",";
                        item1.set_text(lblItemDesc.innerHTML);
                        item1.set_value(lblItemDesc.innerHTML);
                        RCBDescription.get_items().add(item1);
                        RCBDescription.trackChanges();
                        RCBDescription.commitChanges();


                    }
                }
            }
            return ValidateGridInvoice();
        }

        function BindDesc() {
            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var RCBInvoiceNo = $find("<%= RCBInvoiceNo.ClientID %>");
            var RCBDescription = $find("<%= RCBDescription.ClientID %>");


            for (var i = 0; i < row.length; i++) {
                var Txtinvoice = masterTable.get_dataItems()[i].findElement("Txtinvoice");
                var lblItemDesc = masterTable.get_dataItems()[i].findElement("LblDESCRIPTION");

                var item = new Telerik.Web.UI.RadComboBoxItem();


                if (!AllInvoice.contains(Txtinvoice.value)) {
                    AllInvoice += Txtinvoice.value + ",";
                    item.set_text(Txtinvoice.value);
                    item.set_value(Txtinvoice.value);
                    RCBInvoiceNo.get_items().add(item);
                    RCBInvoiceNo.trackChanges();
                    RCBInvoiceNo.commitChanges();

                    var item1 = new Telerik.Web.UI.RadComboBoxItem();
                    if (!AllDesc.contains(lblItemDesc.innerHTML)) {
                        AllDesc += lblItemDesc.innerHTML + ",";
                        item1.set_text(lblItemDesc.innerHTML);
                        item1.set_value(lblItemDesc.innerHTML);
                        RCBDescription.get_items().add(item1);
                        RCBDescription.trackChanges();
                        RCBDescription.commitChanges();
                    }
                }
            }
        }
        function GetVolWeight() {

            var TxtLength = document.getElementById("ctl00_ContentPlaceHolder1_TxtLength");
            var Txtwidth = document.getElementById("ctl00_ContentPlaceHolder1_Txtwidth");
            var TxtHeight = document.getElementById("ctl00_ContentPlaceHolder1_TxtHeight");
            var TxtCartons = document.getElementById("ctl00_ContentPlaceHolder1_TxtCartons");
            var TxtvolWeight = document.getElementById("ctl00_ContentPlaceHolder1_TxtvolWeight");
            var HstorVolQty = document.getElementById("ctl00_ContentPlaceHolder1_HVolQty");

            var volWeight = ((parseFloat((TxtLength.value == "" ? "0" : TxtLength.value)) * parseFloat((Txtwidth.value == "" ? "0" : Txtwidth.value))
                  * parseFloat((TxtHeight.value == "" ? "0" : TxtHeight.value))) / 6000) * parseFloat((TxtCartons.value == "" ? "0" : TxtCartons.value));
            TxtvolWeight.value = volWeight.toFixed(2);
            HstorVolQty.innerHTML = TxtvolWeight.value.toFixed(2);
        }

        function Showedit() {
            var DivEditCombo = document.getElementById("DivEditCombo");
            // var LblChallanNo = document.getElementById("ctl00_ContentPlaceHolder1_lblchallanno");
            DivEditCombo.className = "Show";
            //LblChallanNo.className = "Hide";
        }
        function ValidateGridInvoice() {
            var masterTable = $find("<%=gv_ProdSizeEntry.ClientID %>").get_masterTableView();
            var row = masterTable.get_dataItems();
            var CheckGrid = 0;

            var radtabstrip = $find('<%=RadTabStrip1.ClientID %>');

            var combo = $find("<%=ddlJobber.ClientID %>");
            if (combo._value == 0) {
                radtabstrip.set_selectedIndex(0);
                alert("Please select jobber");

                return false;
            }

            var combo = $find("<%=RCBBuyer.ClientID %>");
            if (combo._value == 0) {
                radtabstrip.set_selectedIndex(0);
                alert("Please select Buyer");

                return false;
            }


            for (var i = 0; i < row.length; i++) {
                var Txtinvoice = masterTable.get_dataItems()[i].findElement("Txtinvoice");
                var DDLShpCompCode = masterTable.get_dataItems()[i].findElement("DDLShpCompCode");
                var chkselect = masterTable.get_dataItems()[i].findElement("chkselect");
                if (chkselect.checked == true && Txtinvoice.value == "") {
                    radtabstrip.set_selectedIndex(0);
                    alert("Please enter Invoice No");
                    return false;
                }

                var strPremises = DDLShpCompCode.options[DDLShpCompCode.selectedIndex].value;

                if (chkselect.checked == true && strPremises == "0") {
                    radtabstrip.set_selectedIndex(0);
                    alert("Please enter Shipped premises");
                    return false;
                }


                if (chkselect.checked == true) {
                    CheckGrid = 1

                }
            }

            if (CheckGrid == 0) {
                radtabstrip.set_selectedIndex(0);
                alert("Please select at least one record from  grid !");
                return false;
            }
        }

        function ChangeINvoice() {
            document.getElementById('<%=HServerClient.ClientID%>').value = 0;

        }
    </script>
    <script type="text/javascript">
        function Validation(index, column) {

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


            var lbl_Bal1 = row[index].findElement("lbl_Bal1");
            var lbl_Bal2 = row[index].findElement("lbl_Bal2");
            var lbl_Bal3 = row[index].findElement("lbl_Bal3");
            var lbl_Bal4 = row[index].findElement("lbl_Bal4");
            var lbl_Bal5 = row[index].findElement("lbl_Bal5");
            var lbl_Bal6 = row[index].findElement("lbl_Bal6");
            var lbl_Bal7 = row[index].findElement("lbl_Bal7");
            var lbl_Bal8 = row[index].findElement("lbl_Bal8");
            var lbl_Bal9 = row[index].findElement("lbl_Bal9");
            var lbl_Bal10 = row[index].findElement("lbl_Bal10");
            var lbl_Bal11 = row[index].findElement("lbl_Bal11");
            var lbl_Bal12 = row[index].findElement("lbl_Bal12");
            var lbl_Bal13 = row[index].findElement("lbl_Bal13");
            var lbl_Bal14 = row[index].findElement("lbl_Bal14");
            var lbl_Bal15 = row[index].findElement("lbl_Bal15");

            var CHRowID = row[index].findElement("HRow");
            var txt_CBal1 = 0;
            var txt_CBal2 = 0;
            var txt_CBal3 = 0;
            var txt_CBal3 = 0;
            var txt_CBal4 = 0;
            var txt_CBal5 = 0;
            var txt_CBal6 = 0;
            var txt_CBal7 = 0;
            var txt_CBal8 = 0;
            var txt_CBal9 = 0;
            var txt_CBal10 = 0;
            var txt_CBal11 = 0;
            var txt_CBal12 = 0;
            var txt_CBal13 = 0;
            var txt_CBal14 = 0;
            var txt_CBal15 = 0;

            for (var i = 0; i < row.length; i++) {
                var GHRowID = row[i].findElement("HRow");
                if (index != i && CHRowID.value == GHRowID.value) {
                    var txt_C1 = row[i].findElement("txt_CurrentQty1");
                    var txt_C2 = row[i].findElement("txt_CurrentQty2");
                    var txt_C3 = row[i].findElement("txt_CurrentQty3");
                    var txt_C3 = row[i].findElement("txt_CurrentQty3");
                    var txt_C4 = row[i].findElement("txt_CurrentQty4");
                    var txt_C5 = row[i].findElement("txt_CurrentQty5");
                    var txt_C6 = row[i].findElement("txt_CurrentQty6");
                    var txt_C7 = row[i].findElement("txt_CurrentQty7");
                    var txt_C8 = row[i].findElement("txt_CurrentQty8");
                    var txt_C9 = row[i].findElement("txt_CurrentQty9");
                    var txt_C10 = row[i].findElement("txt_CurrentQty10");
                    var txt_C11 = row[i].findElement("txt_CurrentQty11");
                    var txt_C12 = row[i].findElement("txt_CurrentQty12");
                    var txt_C13 = row[i].findElement("txt_CurrentQty13");
                    var txt_C14 = row[i].findElement("txt_CurrentQty14");
                    var txt_C15 = row[i].findElement("txt_CurrentQty15");

                    txt_CBal1 += parseInt(txt_C1.value);
                    txt_CBal2 += parseInt(txt_C2.value);
                    txt_CBal3 += parseInt(txt_C3.value);
                    txt_CBal3 += parseInt(txt_C3.value);
                    txt_CBal4 += parseInt(txt_C4.value);
                    txt_CBal5 += parseInt(txt_C5.value);
                    txt_CBal6 += parseInt(txt_C6.value);
                    txt_CBal7 += parseInt(txt_C7.value);
                    txt_CBal8 += parseInt(txt_C8.value);
                    txt_CBal9 += parseInt(txt_C9.value);
                    txt_CBal10 += parseInt(txt_C10.value);
                    txt_CBal11 += parseInt(txt_C11.value);
                    txt_CBal12 += parseInt(txt_C12.value);
                    txt_CBal13 += parseInt(txt_C13.value);
                    txt_CBal14 += parseInt(txt_C14.value);
                    txt_CBal15 += parseInt(txt_C15.value);


                }

            }

            var MaxBal1 = parseInt(parseInt(lbl_Bal1.title) - parseInt(txt_CBal1));


            if ((parseInt(lbl_S1.innerHTML) > parseInt(MaxBal1) ? parseInt(MaxBal1) : parseInt(lbl_S1.innerHTML)) < parseInt(txt_CurrentQty1.value) && column == 1) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S1.innerHTML) > parseInt(MaxBal1) ? parseInt(MaxBal1) : parseInt(lbl_S1.innerHTML)));
                txt_CurrentQty1.value = parseInt(lbl_S1.innerHTML) > parseInt(MaxBal1) ? parseInt(MaxBal1) : parseInt(lbl_S1.innerHTML);
            }

            var MaxBal2 = parseInt(parseInt(lbl_Bal2.title) - parseInt(txt_CBal2));

            if ((parseInt(lbl_S2.innerHTML) > parseInt(MaxBal2) ? parseInt(MaxBal2) : parseInt(lbl_S2.innerHTML)) < parseInt(txt_CurrentQty2.value) && column == 2) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S2.innerHTML) > parseInt(MaxBal2) ? parseInt(MaxBal2) : parseInt(lbl_S2.innerHTML)));
                txt_CurrentQty2.value = parseInt(lbl_S2.innerHTML) > parseInt(MaxBal2) ? parseInt(MaxBal2) : parseInt(lbl_S2.innerHTML);
            }

            var MaxBal3 = parseInt(parseInt(lbl_Bal3.title) - parseInt(txt_CBal3));
        

            if ((parseInt(lbl_S3.innerHTML) > parseInt(MaxBal3) ? parseInt(MaxBal3) : parseInt(lbl_S3.innerHTML)) < parseInt(txt_CurrentQty3.value) && column == 3) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S3.innerHTML) > parseInt(MaxBal3) ? parseInt(MaxBal3) : parseInt(lbl_S3.innerHTML)));
                txt_CurrentQty3.value = parseInt(lbl_S3.innerHTML) > parseInt(MaxBal3) ? parseInt(MaxBal3) : parseInt(lbl_S3.innerHTML);
            }


            var MaxBal4 = parseInt(parseInt(lbl_Bal4.title) - parseInt(txt_CBal4));

            if ((parseInt(lbl_S4.innerHTML) > parseInt(MaxBal4) ? parseInt(MaxBal4) : parseInt(lbl_S4.innerHTML)) < parseInt(txt_CurrentQty4.value) && column == 4) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S4.innerHTML) > parseInt(MaxBal4) ? parseInt(MaxBal4) : parseInt(lbl_S4.innerHTML)));
                txt_CurrentQty4.value = parseInt(lbl_S4.innerHTML) > parseInt(MaxBal4) ? parseInt(MaxBal4) : parseInt(lbl_S4.innerHTML);
            }


            var MaxBal5 = parseInt(parseInt(lbl_Bal5.title) - parseInt(txt_CBal5));

            if ((parseInt(lbl_S5.innerHTML) > parseInt(MaxBal5) ? parseInt(MaxBal5) : parseInt(lbl_S5.innerHTML)) < parseInt(txt_CurrentQty5.value) && column == 5) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S5.innerHTML) > parseInt(MaxBal5) ? parseInt(MaxBal5) : parseInt(lbl_S5.innerHTML)));
                txt_CurrentQty5.value = parseInt(lbl_S5.innerHTML) > parseInt(MaxBal5) ? parseInt(MaxBal5) : parseInt(lbl_S5.innerHTML);
            }

            var MaxBal6 = parseInt(parseInt(lbl_Bal6.title) - parseInt(txt_CBal6));

            if ((parseInt(lbl_S6.innerHTML) > parseInt(MaxBal6) ? parseInt(MaxBal6) : parseInt(lbl_S6.innerHTML)) < parseInt(txt_CurrentQty6.value) && column == 6) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S6.innerHTML) > parseInt(MaxBal6) ? parseInt(MaxBal6) : parseInt(lbl_S6.innerHTML)));
                txt_CurrentQty6.value = parseInt(lbl_S6.innerHTML) > parseInt(MaxBal6) ? parseInt(MaxBal6) : parseInt(lbl_S6.innerHTML);
            }

            var MaxBal7 = parseInt(parseInt(lbl_Bal7.title) - parseInt(txt_CBal7));

            if ((parseInt(lbl_S7.innerHTML) > parseInt(MaxBal7) ? parseInt(MaxBal7) : parseInt(lbl_S7.innerHTML)) < parseInt(txt_CurrentQty7.value) && column == 7) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S7.innerHTML) > parseInt(MaxBal7) ? parseInt(MaxBal7) : parseInt(lbl_S7.innerHTML)));
                txt_CurrentQty7.value = parseInt(lbl_S7.innerHTML) > parseInt(MaxBal7) ? parseInt(MaxBal7) : parseInt(lbl_S7.innerHTML);
            }

            var MaxBal8 = parseInt(parseInt(lbl_Bal8.title) - parseInt(txt_CBal8));

            if ((parseInt(lbl_S8.innerHTML) > parseInt(MaxBal8) ? parseInt(MaxBal8) : parseInt(lbl_S8.innerHTML)) < parseInt(txt_CurrentQty8.value) && column == 8) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S8.innerHTML) > parseInt(MaxBal8) ? parseInt(MaxBal8) : parseInt(lbl_S8.innerHTML)));
                txt_CurrentQty8.value = parseInt(lbl_S8.innerHTML) > parseInt(MaxBal8) ? parseInt(MaxBal8) : parseInt(lbl_S8.innerHTML);
            }

            var MaxBal9 = parseInt(parseInt(lbl_Bal9.title) - parseInt(txt_CBal9));

            if ((parseInt(lbl_S9.innerHTML) > parseInt(MaxBal9) ? parseInt(MaxBal9) : parseInt(lbl_S9.innerHTML)) < parseInt(txt_CurrentQty9.value) && column == 9) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S9.innerHTML) > parseInt(MaxBal9) ? parseInt(MaxBal9) : parseInt(lbl_S9.innerHTML)));
                txt_CurrentQty9.value = parseInt(lbl_S9.innerHTML) > parseInt(MaxBal9) ? parseInt(MaxBal9) : parseInt(lbl_S9.innerHTML);
            }

            var MaxBal10 = parseInt(parseInt(lbl_Bal10.title) - parseInt(txt_CBal10));

            if ((parseInt(lbl_S10.innerHTML) > parseInt(MaxBal10) ? parseInt(MaxBal10) : parseInt(lbl_S10.innerHTML)) < parseInt(txt_CurrentQty10.value) && column == 10) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S10.innerHTML) > parseInt(MaxBal10) ? parseInt(MaxBal10) : parseInt(lbl_S10.innerHTML)));
                txt_CurrentQty10.value = parseInt(lbl_S10.innerHTML) > parseInt(MaxBal10) ? parseInt(MaxBal10) : parseInt(lbl_S10.innerHTML);
            }

            var MaxBal11 = parseInt(parseInt(lbl_Bal11.title) - parseInt(txt_CBal11));

            if ((parseInt(lbl_S11.innerHTML) > parseInt(MaxBal11) ? parseInt(MaxBal11) : parseInt(lbl_S11.innerHTML)) < parseInt(txt_CurrentQty11.value) && column == 11) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S11.innerHTML) > parseInt(MaxBal11) ? parseInt(MaxBal11) : parseInt(lbl_S11.innerHTML)));
                txt_CurrentQty11.value = parseInt(lbl_S11.innerHTML) > parseInt(MaxBal11) ? parseInt(MaxBal11) : parseInt(lbl_S11.innerHTML);
            }

            var MaxBal12 = parseInt(parseInt(lbl_Bal12.title) - parseInt(txt_CBal12));

            if ((parseInt(lbl_S12.innerHTML) > parseInt(MaxBal12) ? parseInt(MaxBal12) : parseInt(lbl_S12.innerHTML)) < parseInt(txt_CurrentQty12.value) && column == 12) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S12.innerHTML) > parseInt(MaxBal12) ? parseInt(MaxBal12) : parseInt(lbl_S12.innerHTML)));
                txt_CurrentQty12.value = parseInt(lbl_S12.innerHTML) > parseInt(MaxBal12) ? parseInt(MaxBal12) : parseInt(lbl_S12.innerHTML);
            }

            var MaxBal13 = parseInt(parseInt(lbl_Bal13.title) - parseInt(txt_CBal13));

            if ((parseInt(lbl_S13.innerHTML) > parseInt(MaxBal13) ? parseInt(MaxBal13) : parseInt(lbl_S13.innerHTML)) < parseInt(txt_CurrentQty13.value) && column == 13) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S13.innerHTML) > parseInt(MaxBal13) ? parseInt(MaxBal13) : parseInt(lbl_S13.innerHTML)));
                txt_CurrentQty13.value = parseInt(lbl_S13.innerHTML) > parseInt(MaxBal13) ? parseInt(MaxBal13) : parseInt(lbl_S13.innerHTML);
            }

            var MaxBal14 = parseInt(parseInt(lbl_Bal14.title) - parseInt(txt_CBal14));

            if ((parseInt(lbl_S14.innerHTML) > parseInt(MaxBal14) ? parseInt(MaxBal14) : parseInt(lbl_S14.innerHTML)) < parseInt(txt_CurrentQty14.value) && column == 14) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S14.innerHTML) > parseInt(MaxBal14) ? parseInt(MaxBal14) : parseInt(lbl_S14.innerHTML)));
                txt_CurrentQty14.value = parseInt(lbl_S14.innerHTML) > parseInt(MaxBal14) ? parseInt(MaxBal14) : parseInt(lbl_S14.innerHTML);
            }

            var MaxBal15 = parseInt(parseInt(lbl_Bal15.title) - parseInt(txt_CBal15));

            if ((parseInt(lbl_S15.innerHTML) > parseInt(MaxBal15) ? parseInt(MaxBal15) : parseInt(lbl_S15.innerHTML)) < parseInt(txt_CurrentQty15.value) && column == 15) {

                alert("Current Qty should be less than or equal to Balance Qty." + (parseInt(lbl_S15.innerHTML) > parseInt(MaxBal15) ? parseInt(MaxBal15) : parseInt(lbl_S15.innerHTML)));
                txt_CurrentQty15.value = parseInt(lbl_S15.innerHTML) > parseInt(MaxBal15) ? parseInt(MaxBal15) : parseInt(lbl_S15.innerHTML);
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


        }

     <%--   function DisplayText3(control) {
            var Txt_Style = document.getElementById('<%=Txt_Style.ClientID%>');
            Txt_Style.value = control.options[control.selectedIndex].text;
            Txt_Style.focus();

        }--%>

        function CheckOriginalrate() {
            var currRate = document.getElementById('<%=TxtCurrencyRate.ClientID%>');
            var Actualrate = document.getElementById('<%=HActualRate.ClientID%>');

            var CalMargin = parseFloat(Actualrate.value) + (parseFloat(Actualrate.value) * 10) / 100;

            if (parseFloat(currRate.value) > CalMargin) {
                alert("Currency rate more than 10%  of actual rate");
            }
        }
        function GetLinkName() {
                       
            document.getElementById('<%=HPopupSearch.ClientID %>').value = 0;

        }
        function GetLinkName2() {

            if(document.getElementById('<%=HDept.ClientID %>').value==31)                
                     document.getElementById('<%=HPopupSearch.ClientID %>').value = 0;                
            else
                     document.getElementById('<%=HPopupSearch.ClientID %>').value = 1;
        }
    </script>
    <style type="text/css">
        .tdcomman {
            font-size: 14px;
            font-family: Calibri;
            text-align: left;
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
            width: 88px;
        }

        .S_DropDown {
            width: 40px;
        }

        .Heading {
            font-size: 12px;
            font-family: Calibri;
            font-weight: bold;
            width: 100px;
            padding-left: 30px;
        }

        .Heading1 {
            font-size: 12px;
            font-family: Calibri;
            font-weight: bold;
            width: 80px;
            padding-left: 0px;
        }



        .text {
            font-size: 11px;
            font-family: Calibri;
            text-align: left;
            padding-left: 2px;
            height: 20px;
            border-radius: 4px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }


        .textBox {
            font-size: 12px;
            font-family: Calibri;
            width: 138px;
            height: 20px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
        }

        .textBoxNumeric {
            font-size: 12px;
            font-family: Calibri;
            width: 138px;
            height: 20px;
            box-shadow: 1px 1px 5px #CCC;
            border: 1px solid #CCC;
            text-align: right;
        }

        .btnsearch {
            border-left: 1px solid #9EB6CE;
            border-bottom: 1px solid #9EB6CE;
            /*background: url("mvwres://Telerik.Web.UI, Version=2008.3.1016.35, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Office2007.Grid.sprite.gif") repeat-x scroll 0px -200px #D3DBE9;*/
            text-align: center;
            font-size: 12px;
            font-family: Calibri;
            width: 61px;
            margin-right: 3px;
            height: 21px;
        }

        .textboxShip {
            background-image: url(images/bg.png);
            border: 1px solid #6297BC;
            width: 50px;
            text-align: center;
            tab-size: 4px;
            color: #6297BC;
            height: 20px;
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

        .lblTot {
            font-weight: bold;
            font-family: Calibri;
            font-size: 13px;
            width: 50px;
        }

        .NavigateButton {
            border-left: 1px solid #9eb6ce;
            border-bottom: solid 1px #9eb6ce;
            background: url('mvwres://Telerik.Web.UI, Version=2008.3.1016.35, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Office2007.Grid.sprite.gif') 0 -200px repeat-x #d3dbe9;
            text-align: center;
            font-size: 12px;
            font-family: Calibri;
            width: 80px;
        }

        .NormalButton {
            border-left: 1px solid #9eb6ce;
            border-bottom: solid 1px #9eb6ce;
            background: url('mvwres://Telerik.Web.UI, Version=2008.3.1016.35, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Office2007.Grid.sprite.gif') 0 -200px repeat-x #d3dbe9;
            text-align: center;
            font-size: 12px;
            font-family: Calibri;
            width: 50px;
            height: 25px;
        }

        .SaveButton {
            border-left: 1px solid #9eb6ce;
            border-bottom: solid 1px #9eb6ce;
            background: url('mvwres://Telerik.Web.UI, Version=2008.3.1016.35, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Office2007.Grid.sprite.gif') 0 -200px repeat-x #d3dbe9;
            text-align: center;
            font-size: 12px;
            font-family: Calibri;
            width: 80px;
            height: 25px;
        }



        .NavigateButton1 {
            border-left: 1px solid #9eb6ce;
            border-bottom: solid 1px #9eb6ce;
            background: url('mvwres://Telerik.Web.UI, Version=2008.3.1016.35, Culture=neutral, PublicKeyToken=121fae78165ba3d4/Telerik.Web.UI.Skins.Office2007.Grid.sprite.gif') 0 -200px repeat-x #d3dbe9;
            text-align: center;
            font-size: 12px;
            font-family: Calibri;
            width: 80px;
            display: none;
        }

        .Hide {
            display: none;
            width: 150px;
            height: 24px;
        }

        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=70);
            opacity: 0.7;
        }

        .BorderStyle {
            background-color: #FFFFFF;
            width: 550px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

        .textboxEditable {
            width: 90px;
            height: 20px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 0px;
            font-weight: 200;
            font-size: 13px;
            text-align: left;
            font-family: Calibri;
            box-shadow: 1px 1px 5px #CCC;
            padding-left: 2px;
        }

        .textboxEditableCH {
            width: 120px;
            height: 20px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 0px;
            font-weight: 200;
            font-size: 13px;
            text-align: left;
            font-family: Calibri;
            box-shadow: 1px 1px 5px #CCC;
            padding-left: 2px;
        }

        .ddlboxEditable {
            width: 112px;
            height: 22px;
            border-radius: 3px;
            border: 1px solid #CCC;
            padding: 0px;
            font-weight: 200;
            font-size: 13px;
            font-family: Calibri;
            box-shadow: 1px 1px 5px #CCC;
        }

        .TxtRemarks {
            border: 1px solid #BBD7FA !important;
            resize: none !important;
            width: 197px !important;
        }


        .select-editable {
            position: relative;
            background-color: white;
            border: solid grey 1px;
            width: 160px;
            height: 18px;
            height: 22px;
        }

            .select-editable select {
                position: absolute;
                top: 0px;
                left: 0px;
                font-size: 14px;
                border: none;
                width: 160px;
                margin: 0;
                height: 22px;
            }

            .select-editable input {
                position: absolute;
                top: 0px;
                left: 0px;
                width: 141px;
                padding: 1px;
                font-size: 12px;
                border: none;
                height: 20px;
            }

                .select-editable select:focus, .select-editable input:focus {
                    outline: none;
                }

        #cb_GrdSearchChallan {
            display: none;
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <asp:HiddenField ID="HCompcode" runat="server" />
    <asp:HiddenField ID="HLoginName" runat="server" />
    <asp:HiddenField ID="HDate" runat="server" />
    <asp:HiddenField ID="HDept" runat="server" />
    <asp:HiddenField ID="HVolQty" runat="server" />
    <input type="hidden" id="HFInvoice" runat="server" />
    <input type="hidden" id="HFDesc" runat="server" />
    <input type="hidden" id="HInvoiceCount" runat="server" />
    <input type="hidden" id="HServerClient" runat="server" />
    <input type="hidden" id="HTMlCompcode" />
    <input type="hidden" id="HTMlPOprocesssType" />
    <input type="hidden" id="HTMlrdDate" />
    <input type="hidden" id="HSelectedChalan" runat="server" />
    <input type="hidden" id="HPopupSearch" runat="server" />
    <input type="hidden" id="HTMLPopupType" />

    <table style="width: 1267px;">
        <tr>
            <td align="left" style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">&nbsp;</td>
            <td colspan="3" align="center">
                <h1><strong>
                    <asp:Label ID="LblHeaderName" runat="server"></asp:Label>
                    <asp:HiddenField ID="HCountGrdProd" runat="server" />
                </strong></h1>
            </td>
        </tr>
    </table>
    <telerik:RadSkinManager ID="RadSkinManager1" runat="server" Skin="Vista"></telerik:RadSkinManager>
    <telerik:RadTabStrip runat="server" ID="RadTabStrip1" MultiPageID="RadMultiPage1" SelectedIndex="0" Skin="Office2007" OnClientTabSelected="GetAllInvoice" Width="1225px">
        <Tabs>
            <telerik:RadTab Text="Challan Details" Width="185px" PageViewID="chalDetID" CssClass="myButtons" Selected="true"></telerik:RadTab>
            <telerik:RadTab Text="Shipment Details" Width="185px" CssClass="myButtons"></telerik:RadTab>
            <telerik:RadTab Text="Carton Weight & Dimension Details" Width="250px" CssClass="myButtons" Selected="True"></telerik:RadTab>
        </Tabs>
    </telerik:RadTabStrip>
    <telerik:RadMultiPage runat="server" ID="RadMultiPage1" SelectedIndex="0" CssClass="outerMultiPage" Height="520px">
        <telerik:RadPageView runat="server" ID="RadPageView1">
            <table style="width: 80%">
                <tr>
                    <td align="left" style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">&nbsp;</td>
                    <td colspan="3"></td>
                </tr>
                <tr>
                    <td align="left" style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Jobber</td>
                    <td style="width: 200px">
                        <div style="width: 200px; text-align: left;">
                            <telerik:RadComboBox ID="ddlJobber" runat="server" HighlightTemplatedItems="true" DropDownWidth="200px"
                                AllowCustomText="true" Width="200px" SkinID="ChooseClientPart" Filter="Contains" AutoPostBack="true" OnSelectedIndexChanged="ddlJobber_SelectedIndexChanged"
                                Skin="Office2007">
                            </telerik:RadComboBox>
                        </div>
                    </td>
                    <td align="left" style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Challan Number </td>
                    <td class="Heading1">
                        <asp:Label ID="lblchallanno" runat="server"></asp:Label>
                        <%--      <a onclick="Showedit();" style="text-decoration: none; color: blue; text-underline-position: below"><u>Edit</u></a>
                        <span style="padding-left: 20px">
                            <asp:LinkButton ID="LnkMore" runat="server" Text="More.." ToolTip="More filter"></asp:LinkButton>
                        </span>--%>
                        <div style="width: 100px; text-align: left;" id="DivEditCombo" class="Hide">
                            <telerik:RadComboBox ID="RCBChallanList" runat="server" HighlightTemplatedItems="true" DropDownWidth="200px" AutoPostBack="true"
                                AllowCustomText="true" Width="200px" SkinID="ChooseClientPart" OnSelectedIndexChanged="RCBChallanList_SelectedIndexChanged"
                                Skin="Office2007">
                            </telerik:RadComboBox>
                        </div>
                        <asp:ImageButton ID="ImgMerchantSearch" ImageUrl="~/images/searchicon.png" runat="server" AlternateText="Search.." Height="25px" Width="40px" Visible="false" ToolTip="Search Existing Challan" OnClientClick="GetLinkName();" />
                        <asp:ImageButton ID="LnkMore" ImageUrl="~/images/magnifier.png" runat="server" AlternateText="Search.." Height="25px" Width="25px" OnClientClick="GetLinkName2();" />

                    </td>
                    <td align="left" style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Challan Date</td>
                    <td class="Heading">
                        <asp:Label ID="lblOrderDt" runat="server"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="width: 100px; padding-left: 10px; font-weight: bold" class="tdcomman">Buyer</td>
                    <td style="width: 200px; text-align: left;" class="tdcomman">
                        <div style="width: 200px; text-align: left;">
                            <telerik:RadComboBox ID="RCBBuyer" runat="server" HighlightTemplatedItems="true" DropDownWidth="200px" AutoPostBack="true"
                                AllowCustomText="true" Width="200px" SkinID="ChooseClientPart" Filter="Contains"
                                Skin="Office2007" OnSelectedIndexChanged="RCBBuyer_SelectedIndexChanged">
                            </telerik:RadComboBox>
                        </div>
                    </td>
                    <td align="left" style="width: 70px; padding-left: 10px; font-weight: bold" class="tdcomman">Style</td>
                    <td style="width: 200px;" class="tdcomman">
                        <div style="width: 200px; text-align: left;">
                            <telerik:RadComboBox ID="RCB_Styles" runat="server" HighlightTemplatedItems="true" DropDownWidth="200px" AutoPostBack="true"
                                AllowCustomText="true" Width="200px" SkinID="ChooseClientPart"
                                Skin="Office2007" OnSelectedIndexChanged="RCB_Styles_SelectedIndexChanged" Filter="Contains">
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
                                <%# Eval("StyleNO") %> 
                                        </asp:Label>
                                    </div>
                                </ItemTemplate>
                                <CollapseAnimation Duration="200" Type="OutQuint" />
                            </telerik:RadComboBox>
                        </div>
                    </td>
                    <td align="left" style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman">Key Number</td>
                    <td>
                        <telerik:RadComboBox ID="RCB_KeyNumber" runat="server" HighlightTemplatedItems="true" DropDownWidth="200px" AutoPostBack="true"
                            AllowCustomText="true" Width="120px" SkinID="ChooseClientPart" Filter="Contains"
                            Skin="Office2007" OnSelectedIndexChanged="RCB_KeyNumber_SelectedIndexChanged">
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
                                        <%# Eval("KeyNo") %> 
                                    </asp:Label>
                                </div>
                            </ItemTemplate>
                            <CollapseAnimation Duration="200" Type="OutQuint" />
                        </telerik:RadComboBox>
                    </td>
                </tr>
                <tr>
                    <td align="left" style="font-family: Calibri; font-size: 14px; width: 160px; padding-left: 10px; font-weight: bold; vertical-align: top">Enter Remark</td>
                    <td style="font-family: Calibri; font-size: 12px; width: 200px">

                        <telerik:RadTextBox ID="TxtRemark" runat="server" TextMode="MultiLine" CssClass="TxtRemarks"></telerik:RadTextBox>

                    </td>
                    <td align="left" style="padding-left: 10px; font-weight: bold" class="tdcomman">Jobber Address</td>
                    <td align="left" style="font-weight: bold" class="tdcomman">
                        <asp:Label ID="LblJobberAddress" runat="server"></asp:Label></td>
                    <td align="left" style="width: 160px; padding-left: 10px; font-weight: bold" class="tdcomman">&nbsp;PO No.</td>
                    <td>
                         <telerik:RadComboBox ID="RCB_PONO" runat="server" HighlightTemplatedItems="true" DropDownWidth="150px" AutoPostBack="true"
                            AllowCustomText="true" Width="120px" SkinID="ChooseClientPart" Filter="Contains"
                            Skin="Office2007" OnSelectedIndexChanged="RCB_PONO_SelectedIndexChanged">
                            <HeaderTemplate>
                                <div onclick="StopPropagation(event)" class="combo-item-template">
                                    <asp:CheckBox runat="server" ID="Header_cbxItem" Checked="false" onclick="onHeaderCheckBoxClick(this,3)" />
                                    <asp:Label runat="server" ID="lbl" AssociatedControlID="Header_cbxItem"> 
          Select All
                                    </asp:Label>
                                </div>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <div onclick="StopPropagation(event)" class="combo-item-template">
                                    <asp:CheckBox runat="server" ID="cbxItem" Checked="false" onclick="onCheckBoxClick(this,3)" />
                                    <asp:Label runat="server" ID="lblItem" AssociatedControlID="cbxItem">
                                        <%# Eval("PONUMBER") %> 
                                    </asp:Label>
                                </div>
                            </ItemTemplate>
                            <CollapseAnimation Duration="200" Type="OutQuint" />
                        </telerik:RadComboBox>
                    </td>
                </tr>

                <tr>
                    <td align="left" class="td" colspan="6">
                        <table>
                            <tr>
                                <td>
                                    <%--      <asp:UpdatePanel ID="UpdateMaingrid" runat="server">
                                        <ContentTemplate>--%>


                                    <telerik:RadGrid ID="gv_ProdSizeEntry" runat="server" Skin="Office2007" AutoGenerateColumns="false" Height="370px" ClientSettings-Scrolling-AllowScroll="true" OnItemCreated="gv_ProdSizeEntry_ItemCreated" ClientSettings-Scrolling-UseStaticHeaders="true" OnItemDataBound="gv_ProdSizeEntry_ItemDataBound" OnPreRender="gv_ProdSizeEntry_PreRender">

                                        <ClientSettings>
                                            <ClientEvents OnRowClick="RowClick" />
                                            <Scrolling AllowScroll="True" UseStaticHeaders="True" />

                                        </ClientSettings>
                                        <MasterTableView NoMasterRecordsText="No record Found">

                                            <RowIndicatorColumn>
                                                <HeaderStyle Width="20px" />
                                            </RowIndicatorColumn>
                                            <ExpandCollapseColumn>
                                                <HeaderStyle Width="20px" />
                                            </ExpandCollapseColumn>
                                            <Columns>
                                                <telerik:GridTemplateColumn HeaderText="Select">
                                                    <HeaderTemplate>
                                                        <asp:CheckBox ID="chkselectall" runat="server" onclick="Check_All(this);" Style="display: none" />
                                                    </HeaderTemplate>
                                                    <HeaderStyle HorizontalAlign="Center" Width="30px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="30px" />
                                                    <ItemTemplate>
                                                        <asp:CheckBox ID="chkselect" runat="server" onclick="chkselect_C(this);" />
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Style <br/> Key No" UniqueName="Style">
                                                    <HeaderStyle HorizontalAlign="Left" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Left" Width="70px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_Style" runat="server" Text='<%#Eval("StyleNo") %>'></asp:Label>
                                                        <asp:Label ID="lbl_StyleID" runat="server" Text='<%#Eval("StyleID") %>' Style="display: none"></asp:Label>
                                                        <asp:Label ID="lblItemDesc" runat="server" Text='<%#Eval("DESCRIPTION") %>' Visible="false"></asp:Label>
                                                        <br />
                                                        <br />
                                                        <asp:Label ID="lblkeyNo" runat="server" Text='<%#Eval("KeyNo") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Print <br/> Colour" UniqueName="Print">
                                                    <HeaderStyle HorizontalAlign="Left" Width="60px" />
                                                    <ItemStyle HorizontalAlign="Left" Width="60px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbl_Print" runat="server" Text='<%#Eval("PrintName") %>'></asp:Label>
                                                        <asp:Label ID="lbl_PrintID" runat="server" Text='<%#Eval("PrintID") %>' Style="display: none"></asp:Label>
                                                        <br />
                                                        <br />
                                                        <asp:Label ID="lbl_Color" runat="server" Text='<%#Eval("colorName") %>'></asp:Label>
                                                        <asp:Label ID="lbl_ColorID" runat="server" Text='<%#Eval("ColorID") %>' Style="display: none"></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="PO No <br/> Desc." UniqueName="PONumber">
                                                    <HeaderStyle HorizontalAlign="Left" Width="70px" />
                                                    <ItemStyle HorizontalAlign="Left" Width="70px" />
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblpoNumber" runat="server" Text='<%#Eval("PoNumber") %>'></asp:Label>
                                                        <br />
                                                        <br />
                                                        <asp:Label ID="LblDESCRIPTION" runat="server" Text='<%#Eval("DESCRIPTION") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="">
                                                    <HeaderStyle HorizontalAlign="Center" Width="80px" />
                                                    <ItemStyle Width="80px" HorizontalAlign="Left" Font-Bold="true" />
                                                    <ItemTemplate>
                                                        <%-- <span style="text-align: right; width: 100%">
                                                            <asp:Label ID="lblOrder" runat="server" Text='<%#Eval("Quantity") %>'></asp:Label>
                                                        </span>--%>
                                                    BO Qty 
                                                        <br />
                                                        <span style="color: green">Avilable</span>
                                                        <br />
                                                        Current
                                                        <%--<span style="text-align: left; width: 100%">
                                                            <asp:Label ID="lblexFactorydate" runat="server" Text='<%#Eval("EX_FACTORY_DATE") %>' Style="padding-right: 10px"></asp:Label>
                                                        </span>--%>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>

                                                <telerik:GridTemplateColumn HeaderText="S1" UniqueName="h_S1">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>


                                                        <asp:Label ID="LblHead_S1" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S1" runat="server" Text="0"></asp:Label>
                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S1" runat="server" CssClass='<%# (Eval("s1").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s1") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal1" runat="server" Text='<%#Eval("Bal1") %>' ToolTip='<%#Eval("Bal1") %>' Style="color: green" Font-Size="12px" />

                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty1" runat="server" CssClass='<%# (Eval("s1").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                            <asp:HiddenField ID="HRow" runat="server" Value='<%#Eval("Row") %>' />

                                                            <asp:HiddenField ID="H_Size1" runat="server" Value='<%#Eval("Size1") %>' />
                                                            <asp:HiddenField ID="H_Size2" runat="server" Value='<%#Eval("Size2") %>' />
                                                            <asp:HiddenField ID="H_Size3" runat="server" Value='<%#Eval("Size3") %>' />
                                                            <asp:HiddenField ID="H_Size4" runat="server" Value='<%#Eval("Size4") %>' />
                                                            <asp:HiddenField ID="H_Size5" runat="server" Value='<%#Eval("Size5") %>' />
                                                            <asp:HiddenField ID="H_Size6" runat="server" Value='<%#Eval("Size6") %>' />
                                                            <asp:HiddenField ID="H_Size7" runat="server" Value='<%#Eval("Size7") %>' />
                                                            <asp:HiddenField ID="H_Size8" runat="server" Value='<%#Eval("Size8") %>' />
                                                            <asp:HiddenField ID="H_Size9" runat="server" Value='<%#Eval("Size9") %>' />
                                                            <asp:HiddenField ID="H_Size10" runat="server" Value='<%#Eval("Size10") %>' />
                                                            <asp:HiddenField ID="H_Size11" runat="server" Value='<%#Eval("Size11") %>' />
                                                            <asp:HiddenField ID="H_Size12" runat="server" Value='<%#Eval("Size12") %>' />
                                                            <asp:HiddenField ID="H_Size13" runat="server" Value='<%#Eval("Size13") %>' />
                                                            <asp:HiddenField ID="H_Size14" runat="server" Value='<%#Eval("Size14") %>' />
                                                            <asp:HiddenField ID="H_Size15" runat="server" Value='<%#Eval("Size15") %>' />
                                                            <asp:HiddenField ID="HRate" runat="server" Value='<%#Eval("rate") %>' />
                                                            <asp:HiddenField ID="HAmount" runat="server" Value='<%#Eval("amt") %>' />
                                                            <asp:HiddenField ID="HamountInr" runat="server" Value='<%#Eval("amt_inr") %>' />
                                                            <asp:HiddenField ID="HCartonF" runat="server" Value='<%#Eval("contfr") %>' />
                                                            <asp:HiddenField ID="HCartonT" runat="server" Value='<%#Eval("contto") %>' />
                                                            <asp:HiddenField ID="HInvoiceNo" runat="server" Value='<%#Eval("invno") %>' />
                                                            <asp:HiddenField ID="HStatus" runat="server" Value='<%#Eval("status") %>' />
                                                            <asp:HiddenField ID="HActCompcode" runat="server" Value='<%#Eval("Act_CompCode") %>' />
                                                            <asp:HiddenField ID="HRemarks" runat="server" Value='<%#Eval("Remark") %>' />
                                                            <asp:HiddenField ID="HCQty1" runat="server" Value='<%#Eval("CQty1") %>' />
                                                            <asp:HiddenField ID="HCQty2" runat="server" Value='<%#Eval("CQty2") %>' />
                                                            <asp:HiddenField ID="HCQty3" runat="server" Value='<%#Eval("CQty3") %>' />
                                                            <asp:HiddenField ID="HCQty4" runat="server" Value='<%#Eval("CQty4") %>' />
                                                            <asp:HiddenField ID="HCQty5" runat="server" Value='<%#Eval("CQty5") %>' />
                                                            <asp:HiddenField ID="HCQty6" runat="server" Value='<%#Eval("CQty6") %>' />
                                                            <asp:HiddenField ID="HCQty7" runat="server" Value='<%#Eval("CQty7") %>' />
                                                            <asp:HiddenField ID="HCQty8" runat="server" Value='<%#Eval("CQty8") %>' />
                                                            <asp:HiddenField ID="HCQty9" runat="server" Value='<%#Eval("CQty9") %>' />
                                                            <asp:HiddenField ID="HCQty10" runat="server" Value='<%#Eval("CQty10") %>' />
                                                            <asp:HiddenField ID="HCQty11" runat="server" Value='<%#Eval("CQty11") %>' />
                                                            <asp:HiddenField ID="HCQty12" runat="server" Value='<%#Eval("CQty12") %>' />
                                                            <asp:HiddenField ID="HCQty13" runat="server" Value='<%#Eval("CQty13") %>' />
                                                            <asp:HiddenField ID="HCQty14" runat="server" Value='<%#Eval("CQty14") %>' />
                                                            <asp:HiddenField ID="HCQty15" runat="server" Value='<%#Eval("CQty15") %>' />


                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S2" UniqueName="h_S2">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>
                                                        <asp:Label ID="LblHead_S2" runat="server"></asp:Label>

                                                        <br />
                                                        <asp:Label ID="lblTot_S2" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S2" runat="server" CssClass='<%# (Eval("s2").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s2") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal2" runat="server" Text='<%#Eval("Bal2") %>' ToolTip='<%#Eval("Bal2") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty2" runat="server" CssClass='<%# (Eval("s2").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S3" UniqueName="h_S3">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S3" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S3" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S3" runat="server" CssClass='<%# (Eval("s3").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s3") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal3" runat="server" Text='<%#Eval("Bal3") %>' ToolTip='<%#Eval("Bal3") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty3" runat="server" CssClass='<%# (Eval("s3").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S4" UniqueName="h_S4">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S4" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S4" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S4" runat="server" CssClass='<%# (Eval("s4").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s4") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal4" runat="server" Text='<%#Eval("Bal4") %>' ToolTip='<%#Eval("Bal4") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty4" runat="server" CssClass='<%# (Eval("s4").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S5" UniqueName="h_S5">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>
                                                        <asp:Label ID="LblHead_S5" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S5" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S5" runat="server" CssClass='<%# (Eval("s5").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s5") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal5" runat="server" Text='<%#Eval("Bal5") %>' ToolTip='<%#Eval("Bal5") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty5" runat="server" CssClass='<%# (Eval("s5").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S6" UniqueName="h_S6">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>
                                                        <asp:Label ID="LblHead_S6" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S6" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S6" runat="server" CssClass='<%# (Eval("s6").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s6") %> '></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal6" runat="server" Text='<%#Eval("Bal6") %>' ToolTip='<%#Eval("Bal6") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty6" runat="server" CssClass='<%# (Eval("s6").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S7" UniqueName="h_S7">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S7" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S7" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S7" runat="server" CssClass='<%# (Eval("s7").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s7") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal7" runat="server" Text='<%#Eval("Bal7") %>' ToolTip='<%#Eval("Bal7") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty7" runat="server" CssClass='<%# (Eval("s7").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S8" UniqueName="h_S8">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>
                                                        <asp:Label ID="LblHead_S8" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S8" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S8" runat="server" CssClass='<%# (Eval("s8").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s8") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal8" runat="server" Text='<%#Eval("Bal8") %>' ToolTip='<%#Eval("Bal8") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty8" runat="server" CssClass='<%# (Eval("s8").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="S9" UniqueName="h_S9">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>
                                                        <asp:Label ID="LblHead_S9" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S9" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S9" runat="server" CssClass='<%# (Eval("s9").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s9") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal9" runat="server" Text='<%#Eval("Bal9") %>' ToolTip='<%#Eval("Bal9") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty9" runat="server" CssClass='<%# (Eval("s9").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn Display="false" HeaderText="S10" UniqueName="h_S10">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S10" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S10" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S10" runat="server" CssClass='<%# (Eval("s10").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s10") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal10" runat="server" Text='<%#Eval("Bal10") %>' ToolTip='<%#Eval("Bal10") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty10" runat="server" CssClass='<%# (Eval("s10").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn Display="false" HeaderText="S11" UniqueName="h_S11">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>
                                                        <asp:Label ID="LblHead_S11" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S11" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S11" runat="server" CssClass='<%# (Eval("s11").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s11") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal11" runat="server" Text='<%#Eval("Bal11") %>' ToolTip='<%#Eval("Bal11") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty11" runat="server" CssClass='<%# (Eval("s11").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn Display="false" HeaderText="S12" UniqueName="h_S12">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S12" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S12" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S12" runat="server" CssClass='<%# (Eval("s12").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s12") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal12" runat="server" Text='<%#Eval("Bal12") %>' ToolTip='<%#Eval("Bal12") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty12" runat="server" CssClass='<%# (Eval("s12").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn Display="false" HeaderText="S13" UniqueName="h_S13">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S13" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S13" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S13" runat="server" CssClass='<%# (Eval("s13").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s13") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal13" runat="server" Text='<%#Eval("Bal13") %>' ToolTip='<%#Eval("Bal13") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty13" runat="server" CssClass='<%# (Eval("s13").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn Display="false" HeaderText="S14" UniqueName="h_S14">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S14" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S14" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S14" runat="server" CssClass='<%# (Eval("s14").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s14") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal14" runat="server" Text='<%#Eval("Bal14") %>' ToolTip='<%#Eval("Bal14") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty14" runat="server" CssClass='<%# (Eval("s14").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn Display="false" HeaderText="S15" UniqueName="h_S15">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" VerticalAlign="Bottom" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <HeaderTemplate>

                                                        <asp:Label ID="LblHead_S15" runat="server"></asp:Label>
                                                        <br />
                                                        <asp:Label ID="lblTot_S15" runat="server" Text="0"></asp:Label>

                                                    </HeaderTemplate>
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_S15" runat="server" CssClass='<%# (Eval("s15").ToString()=="0"?"Hide":"") %> ' Font-Size="12px" Text='<%#Eval("s15") %>'></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_Bal15" runat="server" Text='<%#Eval("Bal15") %>' ToolTip='<%#Eval("Bal15") %>' Style="color: green" Font-Size="12px" />
                                                            <br />
                                                            <asp:TextBox ID="txt_CurrentQty15" runat="server" CssClass='<%# (Eval("s15").ToString()=="0"?"Hide":"textbox") %> ' MaxLength="10" onKeyup="checkNumeric(this);" Text="0" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Total Qty">
                                                    <HeaderStyle HorizontalAlign="Center" Width="50px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="50px" />
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:Label ID="lbl_ShipQuantity" runat="server" Font-Size="14px"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="LbltotBalQty" runat="server" Font-Size="14px" Style="color: green"></asp:Label>
                                                            <br />
                                                            <asp:Label ID="lbl_BalCurrent" runat="server" Font-Size="14px"></asp:Label>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Store">
                                                    <HeaderStyle HorizontalAlign="Center" Width="80px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="80px" />
                                                    <ItemTemplate>

                                                        <asp:Label ID="lbl_Store" runat="server" Font-Size="13px" Text='<%#Eval("Store") %>'></asp:Label>

                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Rate">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:TextBox ID="TxtRate" runat="server" CssClass="textbox" onKeyup="checkNumeric(this);" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Carton From">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:TextBox ID="TxtCartnFrom" runat="server" CssClass="textbox" onKeyup="checkNumeric(this);" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Carton To">
                                                    <HeaderStyle HorizontalAlign="Center" Width="40px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="40px" />
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <asp:TextBox ID="TxtCArtnTo" runat="server" CssClass="textbox" onKeyup="checkNumeric(this);" Width="30px"></asp:TextBox>
                                                        </span>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Invoice </br> Status">
                                                    <HeaderStyle HorizontalAlign="Center" Width="95px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="95px" />
                                                    <ItemTemplate>
                                                        <span style="text-align: center">
                                                            <telerik:RadMaskedTextBox ID="Txtinvoice" runat="server" Mask="LL/####/##-##" Width="83px" Style="border: 1px solid #6297BC;" onchange="ChangeINvoice();"></telerik:RadMaskedTextBox>
                                                        </span>
                                                        <br />
                                                        <br />
                                                        <span style="text-align: center">
                                                            <asp:DropDownList ID="DDLStatus" runat="server" CssClass="B_DropDown">
                                                                <asp:ListItem Text="Partial" Value="0"></asp:ListItem>
                                                                <asp:ListItem Text="Shipped" Value="1"></asp:ListItem>
                                                                <asp:ListItem Text="Short Shipped" Value="2"></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </span>

                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                                <telerik:GridTemplateColumn HeaderText="Prod Premises">
                                                    <HeaderStyle HorizontalAlign="Center" Width="95px" />
                                                    <ItemStyle HorizontalAlign="Center" Width="95px" />
                                                    <ItemTemplate>
                                                        <asp:DropDownList ID="DDLShpCompCode" runat="server" CssClass="B_DropDown">
                                                        </asp:DropDownList>
                                                    </ItemTemplate>
                                                </telerik:GridTemplateColumn>
                                            </Columns>
                                        </MasterTableView>
                                        <FilterMenu EnableTheming="True" Skin="Office2007">
                                            <CollapseAnimation Duration="200" Type="OutQuint" />
                                        </FilterMenu>
                                        <HeaderContextMenu EnableTheming="True" Skin="Office2007">
                                            <CollapseAnimation Duration="200" Type="OutQuint" />
                                        </HeaderContextMenu>
                                    </telerik:RadGrid>
                                    <%--  </ContentTemplate>
                                    </asp:UpdatePanel>--%>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>

            </table>
        </telerik:RadPageView>
        <telerik:RadPageView runat="server" ID="RadPageView2">
            <br />
            <br />

            <table style="width: 70%">
                <tr>
                    <td class="Heading">Vehicle No.</td>
                    <td>
                        <asp:TextBox ID="TxtVehicleNo" runat="server" CssClass="textBox"></asp:TextBox></td>
                    <td class="Heading">Shipped Mode</td>
                    <td>
                        <div style="width: 142px">

                            <telerik:RadComboBox ID="RCBShippedMode" runat="server" AllowCustomText="true" DropDownWidth="141px" HighlightTemplatedItems="true" Skin="Office2007" SkinID="ChooseClientPart" Width="141px" Filter="Contains">
                                <Items>
                                    <telerik:RadComboBoxItem Text="Air" Value="1" />
                                    <telerik:RadComboBoxItem Text="C&F Air" Value="2" />
                                    <telerik:RadComboBoxItem Text="Sea" Value="3" />
                                    <telerik:RadComboBoxItem Text="Air-Sea" Value="4" />
                                    <telerik:RadComboBoxItem Text="Sea-Air" Value="5" />
                                    <telerik:RadComboBoxItem Text="By Road" Value="6" />
                                </Items>


                            </telerik:RadComboBox>

                        </div>
                    </td>

                    <td class="Heading">Buyer Address <span style="font-size: 15px; color: red">*</span></td>
                    <td>
                        <div style="width: 142px">

                            <telerik:RadComboBox ID="RCBBuyerAddress" runat="server" HighlightTemplatedItems="true"
                                AllowCustomText="true" Width="170px" SkinID="ChooseClientPart" Filter="Contains"
                                Skin="Office2007">
                            </telerik:RadComboBox>

                        </div>
                    </td>

                </tr>

                <tr>
                    <td class="Heading">Currency</td>
                    <td>
                        <div style="width: 142px">

                            <telerik:RadComboBox ID="RCBCurrency" runat="server" HighlightTemplatedItems="true" DropDownWidth="141px"
                                AllowCustomText="true" Width="141px" SkinID="ChooseClientPart" Filter="Contains" AutoPostBack="true" OnSelectedIndexChanged="RCBCurrency_SelectedIndexChanged"
                                Skin="Office2007">
                            </telerik:RadComboBox>

                        </div>

                    </td>
                    <td class="Heading">S. Tax</td>
                    <td>
                        <asp:TextBox ID="TxtStax" runat="server" CssClass="textBoxNumeric" onKeyup="checkNumeric(this);"></asp:TextBox>
                    </td>

                    <td class="Heading">Container No.</td>
                    <td>
                        <asp:TextBox ID="TxtContainerNo" runat="server" CssClass="textBox"></asp:TextBox>
                    </td>

                </tr>

                <tr>
                    <td class="Heading">Currency Rate</td>
                    <td>
                        <asp:TextBox ID="TxtCurrencyRate" runat="server" CssClass="textBoxNumeric" onKeyup="checkNumeric(this);" onblur="CheckOriginalrate();"></asp:TextBox>
                        <asp:HiddenField ID="HActualRate" runat="server" />

                    </td>
                    <td class="Heading">Disc.</td>
                    <td>
                        <asp:TextBox ID="TxtDiscount" runat="server" CssClass="textBoxNumeric" onKeyup="checkNumeric(this);"></asp:TextBox>
                    </td>

                    <td class="Heading">Driver Name</td>
                    <td>
                        <div style="width: 142px">

                            <asp:TextBox ID="TxtDriverName" runat="server" CssClass="textBox"></asp:TextBox>

                        </div>
                    </td>

                </tr>

                <tr>
                    <td class="Heading">Duty</td>
                    <td>
                        <asp:TextBox ID="TxtDuty" runat="server" CssClass="textBoxNumeric" onKeyup="checkNumeric(this);"></asp:TextBox>

                    </td>
                    <td class="Heading">Penalty</td>
                    <td>
                        <asp:TextBox ID="TxtPenalty" runat="server" CssClass="textBoxNumeric" onKeyup="checkNumeric(this);"></asp:TextBox>
                    </td>

                    <td class="Heading">Driver ID</td>
                    <td>
                        <asp:TextBox ID="TxtDriverID" runat="server" CssClass="textBox"></asp:TextBox>
                    </td>

                </tr>

                <tr>
                    <td class="Heading">Freight</td>
                    <td>
                        <div style="width: 142px">

                            <telerik:RadComboBox ID="RCBFreight" runat="server" HighlightTemplatedItems="true" DropDownWidth="141px"
                                AllowCustomText="true" Width="141px" SkinID="ChooseClientPart" Filter="Contains"
                                Skin="Office2007">
                                <Items>
                                    <telerik:RadComboBoxItem Text="To Pay" Value="1" />
                                    <telerik:RadComboBoxItem Text="Prepaid" Value="2" />
                                </Items>
                            </telerik:RadComboBox>

                        </div>

                    </td>
                    <td class="Heading">Freight</td>
                    <td>
                        <asp:TextBox ID="TxtFreight" runat="server" CssClass="textBoxNumeric" onKeyup="checkNumeric(this);"></asp:TextBox>
                    </td>

                    <td class="Heading">Final Dest.</td>
                    <td>
                        <div style="width: 142px">

                            <telerik:RadComboBox ID="RCBFinalDestination" runat="server" HighlightTemplatedItems="true" DropDownWidth="141px"
                                AllowCustomText="true" Width="141px" SkinID="ChooseClientPart" Filter="Contains"
                                Skin="Office2007">
                            </telerik:RadComboBox>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td class="Heading" style="text-align: left; width: 100px">
                        <asp:CheckBox ID="ChkOwnVehicle" runat="server" Text="Own Vehicle" /></td>
                    <td colspan="5">&nbsp;</td>
                </tr>
            </table>
        </telerik:RadPageView>
        <telerik:RadPageView runat="server" ID="RadPageView3">

            <table style="width: 1142px;">
                <tr>
                    <td style="text-align: right">
                        <asp:Button ID="BtnDeleteChallan" runat="server" Text="Delete" OnClick="BtnDeleteChallan_Click" CssClass="SaveButton" />
                        <asp:Button ID="BtnAddnew" runat="server" Text="New" OnClick="BtnAddnew_Click" CssClass="SaveButton" />
                        <asp:Button ID="BtnPrint" runat="server" Text="Print" OnClick="BtnPrint_Click" CssClass="SaveButton" />
                        <asp:Button ID="BtnSave" runat="server" Text="Save" OnClick="BtnSave_Click" CssClass="SaveButton" OnClientClick="return ConfirmFinalSave();" /></td>
                </tr>
            </table>
            <%-- <div style="float:right">
            <asp:Button ID="Button1" runat="server" Text="Save" OnClick="BtnSave_Click" CssClass="SaveButton" OnClientClick="return ConfirmFinalSave();" />
            </div>--%>

            <table style="width: 1138px; margin-top: -7px">

                <tr>
                    <td class="Heading">Challan No:-</td>
                    <td colspan="13" align="left" class="Heading">
                        <asp:Label ID="LblCartonChallanNo" runat="server"></asp:Label>
                        <asp:HiddenField ID="HSelectedId" runat="server" />
                        <asp:HiddenField ID="HSelID" runat="server" />

                    </td>
                </tr>
                <tr>
                    <td class="Heading">Inv No.
                    </td>
                    <td class="Heading">Type</td>

                    <td>
                        <div class="Heading" align="center">
                            Decription
                        </div>

                    </td>

                    <td class="Heading">Length</td>

                    <td class="Heading">Width</td>
                    <td class="Heading">Height</td>
                    <td class="Heading">Uom</td>

                    <td class="Heading">Ctns</td>

                    <td class="Heading">Vol weight</td>


                    <td class="Heading">Gross weight</td>
                    <td class="Heading">Net weight</td>

                    <td class="Heading">Net Net weight</td>

                    <td>&nbsp;</td>

                    <td>&nbsp;</td>

                </tr>
                <tr>
                    <td>
                        <div style="width: 120px; text-align: left;">

                            <telerik:RadComboBox ID="RCBInvoiceNo" runat="server" HighlightTemplatedItems="true" DropDownWidth="120px"
                                AllowCustomText="true" Width="120px" SkinID="ChooseClientPart"
                                Skin="Office2007">
                            </telerik:RadComboBox>
                        </div>

                    </td>
                    <td align="right">
                        <asp:TextBox ID="TxtType" runat="server" CssClass="textboxShip"></asp:TextBox>
                    </td>

                    <td align="right" width="150px;">
                        <div style="width: 100px; text-align: left;">
                            <telerik:RadComboBox ID="RCBDescription" runat="server" HighlightTemplatedItems="true" DropDownWidth="100px"
                                AllowCustomText="true" Width="100px" SkinID="ChooseClientPart"
                                Skin="Office2007">
                            </telerik:RadComboBox>
                        </div>

                    </td>

                    <td align="right">
                        <asp:TextBox ID="TxtLength" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0" onchange="GetVolWeight();"></asp:TextBox>
                    </td>

                    <td align="right">
                        <asp:TextBox ID="Txtwidth" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0" onchange="GetVolWeight();"></asp:TextBox>
                    </td>
                    <td align="right">
                        <asp:TextBox ID="TxtHeight" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0" onchange="GetVolWeight();"></asp:TextBox>
                    </td>
                    <td align="right">
                        <asp:TextBox ID="TxtUOM" runat="server" CssClass="textboxShip" Enabled="false" Text="CMS"></asp:TextBox>
                    </td>

                    <td align="right">
                        <asp:TextBox ID="TxtCartons" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0" onchange="GetVolWeight();"></asp:TextBox>
                    </td>

                    <td align="right">
                        <asp:TextBox ID="TxtvolWeight" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0" Style="border-color: red"></asp:TextBox>
                    </td>


                    <td align="right">
                        <asp:TextBox ID="TxtGrossweight" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0" Style="border-color: red"></asp:TextBox>
                    </td>
                    <td align="right">
                        <asp:TextBox ID="TxtNetweight" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0"></asp:TextBox>
                    </td>

                    <td align="right">
                        <asp:TextBox ID="TxtNetNetweight" runat="server" CssClass="textboxShip" onKeyup="checkNumeric(this);" Text="0"></asp:TextBox>
                    </td>



                </tr>
            </table>
            <asp:UpdatePanel ID="UpdateCartonDetail" runat="server">
                <Triggers>
                    <asp:PostBackTrigger ControlID="BtnAdd" />
                    <asp:PostBackTrigger ControlID="BtnDelete" />
                </Triggers>
                <ContentTemplate>


                    <table>
                        <tr>
                            <td align="right">
                                <asp:Button ID="BtnAdd" runat="server" Text="Add" OnClick="BtnAdd_Click" CssClass="NormalButton" />

                                <asp:Button ID="BtnDelete" runat="server" OnClick="BtnDelete_Click" Text="Delete" CssClass="NormalButton" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <telerik:RadGrid ID="RdGridCartornDet" runat="server" Skin="Office2007" AutoGenerateColumns="false" Width="1128px" Height="350px" OnItemCommand="RdGridCartornDet_ItemCommand" ClientSettings-EnablePostBackOnRowClick="true" OnItemDataBound="RdGridCartornDet_ItemDataBound" ShowFooter="true">
                                    <FooterStyle BackColor="Gray" ForeColor="White" HorizontalAlign="Right" />
                                    <MasterTableView>
                                        <RowIndicatorColumn>
                                            <HeaderStyle Width="60px" />
                                        </RowIndicatorColumn>
                                        <ExpandCollapseColumn>
                                            <HeaderStyle Width="60px" />
                                        </ExpandCollapseColumn>
                                        <Columns>
                                            <telerik:GridTemplateColumn HeaderText="Inv No." ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="120px" ItemStyle-Width="120px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblInvNo" runat="server" Text='<%#Eval("InvNo") %>'></asp:Label>
                                                    <asp:HiddenField ID="HId" runat="server" Value='<%#Eval("Id") %>' />
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Type" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="80px" ItemStyle-Width="80px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblType" runat="server" Text='<%#Eval("Type") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Description" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="150px" ItemStyle-Width="150px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblDescription" runat="server" Text='<%#Eval("Description") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Length" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="60px" ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblLength" runat="server" Text='<%#Eval("Length") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Width" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="60px" ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblWidth" runat="server" Text='<%#Eval("Width") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Height" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="60px" ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblHeight" runat="server" Text='<%#Eval("Height") %>'></asp:Label>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="UOM" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="60px" ItemStyle-Width="60px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblUOM" runat="server" Text='<%#Eval("UOM") %>'></asp:Label>
                                                </ItemTemplate>

                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotHead" runat="server" Text="Total" Font-Bold="true"></asp:Label>
                                                </FooterTemplate>

                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Ctns" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblCtns" runat="server" Text='<%#Eval("Ctns") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotCtns" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Vol weight" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblVolweight" runat="server" Text='<%#Eval("VolWeight") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotVolweight" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn HeaderText="Gross weight" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblGrossweight" runat="server" Text='<%#Eval("GrossWeight") %>'></asp:Label>
                                                </ItemTemplate>

                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotGrossweight" runat="server"></asp:Label>
                                                </FooterTemplate>
                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Net weight" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblNetweight" runat="server" Text='<%#Eval("NetWeight") %>'></asp:Label>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotNetweight" runat="server"></asp:Label>
                                                </FooterTemplate>

                                            </telerik:GridTemplateColumn>

                                            <telerik:GridTemplateColumn HeaderText="Net Net weight" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="70px" ItemStyle-Width="70px">
                                                <ItemTemplate>
                                                    <asp:Label ID="LblNetNetweight" runat="server" Text='<%#Eval("NetNetWeight") %>'></asp:Label>
                                                </ItemTemplate>

                                                <FooterTemplate>
                                                    <asp:Label ID="LblTotNetNetweight" runat="server"></asp:Label>
                                                </FooterTemplate>

                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                </telerik:RadGrid>
                            </td>
                        </tr>
                    </table>
                </ContentTemplate>
            </asp:UpdatePanel>
        </telerik:RadPageView>
    </telerik:RadMultiPage>
    <br />
    <table width="88%">
        <tr>
            <td style="text-align: left; padding-left: 10px">
                <input id="BtnPreVious" type="button" value="<<Previous" onclick="ChangeTabOnPreviousButton();" class="NavigateButton1" /></td>
            <td style="text-align: right; padding-right: 14px">
                <input type="button" value="Next>>" onclick="ChangeTabOnNextButton();" class="NavigateButton" /></td>
        </tr>
    </table>
    <br />
    <br />
    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" PopupControlID="Panel1"
        TargetControlID="LnkMore" BackgroundCssClass="modalBackground" CancelControlID="Btncancel2" X="300" Y="170">
    </asp:ModalPopupExtender>
    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" PopupControlID="Panel1"
        TargetControlID="ImgMerchantSearch" BackgroundCssClass="modalBackground" CancelControlID="Btncancel2" X="300" Y="170">
    </asp:ModalPopupExtender>

    <asp:Panel ID="Panel1" runat="server" Height="428px" Width="630px" CssClass="BorderStyle" Style="text-align: right;">

        <table>
            <tr>
                <td colspan="4" align="center" style="font-family:Calibri;font-size:18px;font-weight:bold;padding-left: 180px;">
                      <label id="LblpopTitle" style="font-family:Calibri;font-size:15px"></label>
                </td>
                <td  colspan="2">
                    <asp:Button ID="Btncancel2" runat="server" Text="X" />
                </td>
            </tr>
                 <tr>
                <td colspan="6" align="center" style="font-family:Calibri;font-size:15px">
                       
                </td>
            </tr>
    

            <tr>

                <td style="font-family: Calibri; font-size: 15px; width: 40px">Party:
                </td>
                <td style="width: 150px">
                    <select id="DDLParty" style="font-family: Calibri; font-size: 15px; width: 150px; border: 1px solid black"></select>


                </td>



                <td style="font-family: Calibri; font-size: 15px; width: 70px">Challan No:
                </td>
                <td style="width: 90px">
                    <div class="select-editable">
                        <select id="DDLChallanno"></select>
                        <input type="text" id="TxtChallanno" />
                    </div>


                </td>

                <td style="width: 90px">
                    <input type="button" id="BtnGetChallanOnServer" value="Search" class="btnsearch" />
                </td>
                <td style="width: 50px">
                    <asp:Button ID="BtnShowServer" runat="server" Text="Show" OnClick="BtnShowServer_Click" class="btnsearch" /></td>
            </tr>
                <tr>
                <td colspan="6" align="center" style="font-family:Calibri;font-size:15px">
                          <br />
                </td>
            </tr>
    
            <tr>
                <td colspan="6" align="center" style="padding-left: 10px;">
                    <table id="GrdSearchChallan"></table>
                    <div id="GrdSearchChallanPagging"></div>
                </td>
            </tr>
        </table>



    </asp:Panel>



</asp:Content>

