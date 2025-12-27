<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeFile="VehicleFuel-Repair.aspx.cs" Inherits="Vehicle_VehicleFuel_Repair" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">

    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="assets/css/bootstrap.css" />
    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="Multiselect/jquery-editable-select.js"></script>
    <link href="Multiselect/jquery-editable-select.css" rel="stylesheet" />

    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <link href="assets/css/JqGrid.css" rel="stylesheet" />
    <script src="../JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
    <link href="../JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />

    <style>
        .cust {
            padding-top: 5px;
            padding-bottom: 5px;
        }

        div label {
            margin-top: 7px;
        }

        .es-list {
            max-height: 200px !important;
            width: 250px !important;
        }
    </style>
    <script>
        var URL = "VehicleFuel-Repair.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        $(document).ready(function () {

            BindType();

            $('#txtTransactDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtBillSlipDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            });

            //  VehicleServiceDetailsGrid('');

            $("#btnNew").click(function () {
                New();
            })

            $("#ddlVehicleServiceType").change(function () {
                VehicleServiceDetailsGrid('');
            })

            $("#txtTransactDate").change(function () {
                VehicleServiceDetailsGrid('');
            })

            $("#btnAdd").click(function () {
                //var Regnumber = $("#txtRegnumber").val();
                //if (Regnumber == "") { alert("Enter Vehicle. Number");  return; }

                //var Mileage = $("#txtKM").val();
                //if (Mileage == "") { alert("Enter Mileage");  return; }

                //var SlipType = $("#ddlSlipType").find("option:selected").val();
                //if (SlipType != "CASH")
                //{
                //    var BillSlipNo = $("#txtBillSlipNo").val();
                //    var BillSlipDate = $("#txtBillSlipDate").val();

                //    if (BillSlipNo == "") {
                //        alert(BillSlipNo + " No."); return;
                //    }

                //    if (BillSlipDate == "") {
                //        alert(BillSlipDate + " Date"); return;
                //    }

                //}

                //var Type = $("#ddlType").val();
                //if (Type == "" || Type == "0") { alert("Enter Type"); return; }

                //var Quantity = $("#txtQuantity").val();
                //if (Quantity == "" || Quantity == "0") { alert("Enter Quantity"); return; }

                //var Rate = $("#txtRate").val();
                //if (Rate == "" || Rate == "0") { alert("Enter Rate"); return; }

                GetGridData();
            })

            $("#btnCancel").click(function () {
                RefreshAdd();
            })

            $("#btnSave").click(function () {
                SaveRecord();
            })



            //$("#txtRegnumber").click(function (event) {

            //});

            $("#txtAllVehicleSearch").keypress(function (event) {
                if (event.keyCode == 13) {
                    VehicleDetailsGrid();
                }
            });

            $("#btnSearch").click(function () {
                $("#divTransDetail").dialog({
                    width: 1050,
                    height: 450,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 20],
                    title: "Search VEHICLE"
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");

                VehicleTransDetailsGrid();
            });

            $("#txtAllTransSearch").keypress(function (event) {
                if (event.keyCode == 13) {
                    VehicleTransDetailsGrid();
                }
            });


            New();
        });

        function cal(Row) {
            var Qty = $('#txtQuantity-' + Row).val()
            var Rate = $('#txtRate-' + Row).val()
            $('#txtAmount-' + Row).val((parseFloat(Qty) * parseFloat(Rate == "" ? "0" : Rate)))
        }

        function VehiclePopup(Ctrl) {

            $("#divcheckVEHICLE").dialog({
                width: 1050,
                height: 450,
                resizable: false,
                modal: true,
                autoOpen: true,
                position: ['center', 20],
                title: "Search VEHICLE"
            }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");

            $("#hdCtrlVehicle").val(Ctrl);
            VehicleDetailsGrid();
        }

        function restrictInput(myfield, e, restrictionType, checkdot) {
            if (!e) var e = window.event
            if (e.keyCode) code = e.keyCode;
            else if (e.which) code = e.which;
            var character = String.fromCharCode(code);

            // if (character == '.')
            //  return false;

            // if user pressed esc... remove focus from field...
            if (code == 27) { this.blur(); return false; }

            //var count = (myfield.value.toString().match(/./g) || []).length;
            //if (count > 1 && character == '.')
            //    return false;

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

        function New() {
            //$("#txtRegnumber").val('');
            //$("#txtKM").val('');
            //$("#ddlParty").val('');
            //$("#txtBillSlipNo").val('');
            //$("#txtBillSlipDate").val('');

            $("#btnSave").show();

            $('#txtTransactDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            //$('#txtBillSlipDate').datepicker({
            //    changeMonth: true,
            //    changeYear: true,
            //    dateFormat: 'dd-M-yy',
            //});

            // GenerateTaxNo();

            // $("#btnSave").val("Save");
            //   RefreshAdd();
            var Date = $("#txtTransactDate").val();

            $.ajax(
           {
               type: "GET",
               url: URL + "/GenerateTaxNo",
               contentType: "application/json; charset=utf-8",
               data: { DDate: JSON.stringify(Date) },
               dataType: "json",
               async: false,
               success: function (response) {
                   $("#hdTransactNo").val(response.d);
                   VehicleServiceDetailsGrid('');
               },
               failure: function (errMsg) {
                   $('#errorMessage').text(errMsg);
               }
           });

              

            //  GetGridData();

        }

        function BindParty() {

            $('.Party').find("option").remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindParty",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    $(".Party").append("<option value='0' ></option>");
                    for (var i in sou) {
                        $(".Party").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindType() {

            $('.Type').find("option").remove();
            var VehicleServiceType = $("#ddlVehicleServiceType").find("option:selected").val();
            //if (VehicleServiceType == "Fuel") {

            //    $(".Type").append("<option value='0' ></option>");
            //    $('.Type').editableSelect({
            //        effects: 'default'
            //    });

            //}
            //else {

                $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindType",
                    contentType: "application/json; charset=utf-8",
                    async: false,
                    data: { type: JSON.stringify(VehicleServiceType) },
                    dataType: "json",
                    success: function (response) {

                        var sou = response.d;
                        $(".Type").append("<option value='0' ></option>");
                        for (var i in sou) {
                            $(".Type").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                        }
                        //$('.Type').editableSelect({
                        //    effects: 'default'
                        //});
                        SetGDValue();
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });

            //}

        }

        function AddNewData(MaxRow, GridJdata, TransactNo) {

            var LastIndex = 0;
            var idDetails = jQuery("#tblVehicleService").getDataIDs();

            TransactNo = $("#hdTransactNo").val();

            var Count = (15 - idDetails.length) > 0 ? 15 - idDetails.length : 5;

            for (var k = 0; k < Count; k++) {
                GridJdata[MaxRow] = {

                    "SrNo": MaxRow + 1
                    , "TransactNo": TransactNo
                    , "TransactDt": $('#txtTransactDate').val()
                    , "VehicleNo": ""
                    , "Vehicle_KM": ""
                    , "PartyName": ""
                    , "SlipType": ""
                    , "SlipBillNo": ""
                    , "SlipBillDate": ""
                    , "Type": ""
                    , "Quantity": ""
                    , "Rate": ""
                    , "Amount": ""
                    , "PartyID": "0"
                    , "Edit": "0"

                }

               // var Max = parseFloat(TransactNo.slice(TransactNo.length - 5)) + 1;
               //TransactNo = TransactNo.slice(0, 6) + (Max.toString().length < 5 ? "0".repeat(5 - Max.toString().length) : "") + Max.toString();
                $("#hdTransactNo").val(TransactNo);
                MaxRow += 1;

            }

            return GridJdata;
        }

        function GetGridData() {

            var TransactNo = 0;
            var GridJdata = new Array();

            var LastIndex = 0;
            var ExistedGrpNo = "";
            var ConverGropNo = "";
            var NewQty = 0;

            var RowNo = $("#HSelectedRow").val();
            var SrNo = $('#tblVehicleService').jqGrid('getCell', RowNo, 'SrNo');

            var idDetails = jQuery("#tblVehicleService").getDataIDs();
            var j = 0;
            var ArrCount = 0;
            if (idDetails.length > 0) {

                for (j = 0; j < idDetails.length; j++) {

                    var currRow = idDetails[j];

                    GridJdata[ArrCount] = {
                        "SrNo": (ArrCount + 1)
                        , "TransactNo": $('#txtTransactNo-' + currRow).val() //TransactNo
                        , "VEHICLECODE": $('#tblVehicleService').jqGrid('getCell', currRow, 'VEHICLECODE')//$('#txtVehicleNo-' + currRow).val()
                        , "Vehicle_KM": $('#txtVehicle_KM-' + currRow).val()
                        , "PartyID": $('#ddlPartyName-' + currRow).find("option:selected").val()
                        , "SlipType": $('#ddlSlipType-' + currRow).find("option:selected").val()
                        , "SlipBillNo": $('#txtSlipBillNo-' + currRow).val()
                        , "SlipBillDate": $('#txtSlipBillDate-' + currRow).val()
                        , "Type": $('#ddlType-' + currRow).val()
                        , "Quantity": $('#txtQuantity-' + currRow).val()
                        , "Rate": $('#txtRate-' + currRow).val()
                        , "Amount": $('#txtAmount-' + currRow).val()
                        , "TransactDt": $('#txtTransactDate').val()
                        , "Edit": $('#tblVehicleService').jqGrid('getCell', currRow, 'Edit')
                        , "VehicleNo": $('#tblVehicleService').jqGrid('getCell', currRow, 'VehicleNo')
                        , "EmpCode": $('#tblVehicleService').jqGrid('getCell', currRow, 'EmpCode')
                    }
                    //  var Max = parseFloat(TransactNo.slice(TransactNo.length - 5)) + 1;

                    //   TransactNo = TransactNo.slice(0, 6) + (Max.toString().length < 5 ? "0".repeat(5 - Max.toString().length) : "") + Max.toString()

                    // TransactNo = TransactNo + 1;
                    ArrCount += 1;

                }

            }


            var Reccount = 0;
            //if ($('#BTNUpdate').val() != 'Add' && CopyFlag != 1 && ExistedGrpNo != '') {
            //    var mydata = GridJdata;
            //}
            //else {

            var mydata = AddNewData(ArrCount, GridJdata, TransactNo);
            //}

            jQuery("#tblVehicleService").jqGrid("clearGridData");
            for (var i = 0; i < mydata.length; i++) {
                Reccount += 1;
                jQuery("#tblVehicleService").jqGrid('addRowData', Reccount, mydata[i]);
            }

            BindParty();
            BindType();


            //   RefreshAdd();
        }

        function SetGDValue() {

            var idDetails = jQuery("#tblVehicleService").getDataIDs();
            if (idDetails.length > 0) {

                for (j = 0; j < idDetails.length; j++) {

                    var currRow = idDetails[j];
                    var PartyID = $('#tblVehicleService').jqGrid('getCell', currRow, 'PartyID');
                    var SlipType = $('#tblVehicleService').jqGrid('getCell', currRow, 'SlipType');
                    var Type = $('#tblVehicleService').jqGrid('getCell', currRow, 'Type');

                    $("#ddlPartyName-" + currRow).val(PartyID).find("option:selected");
                    $("#ddlSlipType-" + currRow).val(SlipType).find("option:selected");
                    $("#ddlType-" + currRow).val(Type);
                }
            }

        }

        function RefreshAdd() {
            //  $('#ddlType').val('0');
            //$('#txtQuantity').val('');
            //$('#txtRate').val('');
            //$('#txtAmount').val('');
            //$("#btnCancel").hide();

            //$('#txtRegnumber').val('');
            //$('#txtKM').val('');
            //$('#txtBillSlipNo').val('');
            //$('#txtBillSlipDate').val('');
            //$('#ddlParty').val(0).find("option:selected");
            //$('#ddlType').val('');

            //$("#btnAdd").val("Add");
            //$("#HSelectedRow").val(0);
        }

        function VehicleServiceDetailsGrid(TRXNo) {

            var datatype = "json";
            //var Check = $("#txtAllVehicleSearch").val();
            //if (TRXNo == "") {
            //    datatype = "local";
            //}
            var TransactDt = $('#txtTransactDate').val()
            var TRXType = $('#ddlVehicleServiceType').find("option:selected").val()

            $('#tblVehicleService').jqGrid('GridUnload');
            $("#tblVehicleService").jqGrid({
                url: URL + "/TransDetail",
                mtype: 'POST',
                datatype: datatype,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { TRXNo: TRXNo, TransactDt: TransactDt, TRXType: TRXType },
                colNames: ['Sr No.', 'Transact No.', 'Vehicle Number', 'Mileage', 'Party', 'SlipType', 'Slip/Bill No.', 'Slip/Bill Dt.', 'Type', 'Quantity', 'Rate', 'Amount'
                            , '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],
                colModel: [
                            { name: 'SrNo', index: 'SrNo', align: 'left', width: 30, search: false },
                            { name: 'FTransactNo', index: 'FTransactNo', align: 'left', width: 70, search: false, formatter: FnTransactNo },
                            { name: 'FVehicleNo', index: 'FVehicleNo', align: 'left', width: 100, search: false, formatter: FnVehicleNo },
                            { name: 'FVehicle_KM', index: 'FVehicle_KM', align: 'left', width: 80, search: false, formatter: FnVehicle_KM },
                            { name: 'FPartyName', index: 'FPartyName', align: 'left', width: 150, search: false, formatter: FnPartyName },
                            { name: 'FSlipType', index: 'FSlipType', align: 'left', width: 100, search: false, formatter: FnSlipType },
                            { name: 'FSlipBillNo', index: 'FSlipBillNo', align: 'left', width: 80, search: false, formatter: FnSlipBillNo },
                            { name: 'FFSlipBillDate', index: 'FSlipBillDate', align: 'left', width: 80, search: false, formatter: FnSlipBillDate },
                            { name: 'FType', index: 'FType', align: 'left', width: 150, search: false, formatter: FnType },
                            { name: 'FFQuantity', index: 'FQuantity', align: 'right', width: 60, search: false, formatter: FnQty },
                            { name: 'FRate', index: 'FRate', align: 'right', width: 60, search: false, formatter: FnRate },
                            { name: 'FnAmount', index: 'FAmount', align: 'right', width: 60, search: false, formatter: FnAmount },

                            { name: 'VehicleNo', index: 'VehicleNo', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'Vehicle_KM', index: 'Vehicle_KM', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'PartyID', index: 'PartyID', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'SlipType', index: 'SlipType', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'SlipBillNo', index: 'SlipBillNo', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'SlipBillDate', index: 'SlipBillDate', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'Type', index: 'Type', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'Quantity', index: 'Quantity', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'Rate', index: 'Rate', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'Amount', index: 'Amount', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'TransactNo', index: 'TransactNo', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'TransactDt', index: 'TransactDt', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'Edit', index: 'Edit', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'EmpCode', index: 'EmpCode', align: 'right', width: 100, search: false, hidden: true },
                            { name: 'VEHICLECODE', index: 'VEHICLECODE', align: 'right', width: 100, search: false, hidden: true }
                ],
                height: 400,
                width: 1100,
                rowNum: 2000,
                rowList: [5000, 10000, 20000, 30000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: false,
                shrinkToFit: false,
                ignoreCase: true,
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                loadComplete: function () {

                    BindParty();
                    BindType();
                    SetGDValue();

                    GetGridData();
                    $('.SlipBillDate').datepicker({
                        changeMonth: true,
                        changeYear: true,
                        dateFormat: 'dd-M-yy',
                    });
                },
            });
            //  $("#tblVehicleService").jqGrid('inlineNav', { edit: true, add: true});
            // $("#tblVehicleService").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });



        }

        function FnTransactNo(cellvalue, options, rowObject) {
            return '<input id="txtTransactNo-' + options.rowId + '" style="width: 70px;" type="text" disabled="disabled" value="' + rowObject.TransactNo + '" /> ';
        }

        function FnVehicleNo(cellvalue, options, rowObject) {
            return '<input id="txtVehicleNo-' + options.rowId + '" style="width: 100px;" type="text" onClick="VehiclePopup(\'' + options.rowId + '\')"  value="' + rowObject.VehicleNo + '" /> ';
        }
        function FnVehicle_KM(cellvalue, options, rowObject) {
            return '<input id="txtVehicle_KM-' + options.rowId + '" style="width: 80px;text-align: right;"  type="text" value="' + rowObject.Vehicle_KM + '" /> ';
        }
        function FnPartyName(cellvalue, options, rowObject) {
            var str = '<select id="ddlPartyName-' + options.rowId + '" Style="width: 150px;" class="Party" > ';
            str += ' </select>';
            return str;

        }
        function FnSlipType(cellvalue, options, rowObject) {
            var str = '<select id="ddlSlipType-' + options.rowId + '" Style="width: 100px;" > ';
            if (rowObject.SlipType == "SLIP")
                str += '   <option value="SLIP" selected="selected" >SLIP No. / Date</option> ';
            else
                str += '   <option value="SLIP">SLIP No. / Date</option> ';

            if (rowObject.SlipType == "BILL")
                str += '   <option value="BILL" selected="selected">BILL No. / Date </option>';
            else
                str += '   <option value="BILL">BILL No. / Date </option>';

            if (rowObject.SlipType == "CASH")
                str += '   <option value="CASH" selected="selected" >CASH </option> ';
            else
                str += '   <option value="CASH">CASH </option> ';

            str += ' </select>';

            return str;
        }

        function FnSlipBillNo(cellvalue, options, rowObject) {
            return '<input id="txtSlipBillNo-' + options.rowId + '" style="width: 80px;"  type="text" value="' + rowObject.SlipBillNo + '" /> ';
        }
        function FnSlipBillDate(cellvalue, options, rowObject) {
            return '<input id="txtSlipBillDate-' + options.rowId + '"  style="width: 80px;" class="SlipBillDate" type="text" value="' + rowObject.SlipBillDate + '" /> ';
        }
        function FnType(cellvalue, options, rowObject) {
            var str = '<select id="ddlType-' + options.rowId + '" Style="width: 150px;" class="Type" > ';
            str += ' </select>';

            return str;//'<input id="txtType-' + options.rowId + '"  type="text" value="' + rowObject.Type + '" /> ';
        }
        function FnQty(cellvalue, options, rowObject) {
            return '<input id="txtQuantity-' + options.rowId + '"  style="width: 55px;text-align: right;" type="text"  onkeypress="return restrictInput(this, event,  integerOnly,3);" onchange="cal(' + options.rowId + ')" value="' + rowObject.Quantity + '" /> ';
        }
        function FnRate(cellvalue, options, rowObject) {
            return '<input id="txtRate-' + options.rowId + '" style="width: 55px;text-align: right;" type="text" onkeypress="return restrictInput(this, event,  integerOnly,3);" onchange="cal(' + options.rowId + ')"  value="' + rowObject.Rate + '" /> ';
        }
        function FnAmount(cellvalue, options, rowObject) {
            return '<input id="txtAmount-' + options.rowId + '" style="width: 55px;text-align: right;" type="text" disabled="disabled" value="' + rowObject.Amount + '" /> ';
        }

        function GetGridDataForSave() {
            var GridJdata = new Array();
            var LastIndex = 0;

            var idDetails = jQuery("#tblVehicleService").getDataIDs();
            if (idDetails.length > 0) {
                for (var j = 0; j < idDetails.length; j++) {
                    var currRow = idDetails[j];

                    if ($('#txtVehicleNo-' + currRow).val() != "") {
                        if ($('#ddlPartyName-' + currRow).find("option:selected").text() == "") {
                            alert('Select Party !');
                            return false;
                        }

                        if ($('#ddlType-' + currRow).find("option:selected").text() == "") {
                            alert('Select Type !');
                            return false;
                        }

                        if ($('#txtSlipBillNo-' + currRow).val() == "") {
                            alert('Enter Slip/Bill No. !');
                            return false;
                        }

                        if ($('#txtRate-' + currRow).val() == "") {
                            alert('Enter Rate !');
                            return false;
                        }

                        if ($('#txtQuantity-' + currRow).val() == "") {
                            alert('Enter Qty !');
                            return false;
                        }

                        if ($('#txtVehicle_KM-' + currRow).val() == "") {
                            alert('Enter Mileage !');
                            return false;
                        }


                        GridJdata[j] = {

                            "TransactNo": $('#txtTransactNo-' + currRow).val()
                            , "VehicleCode": $('#tblVehicleService').jqGrid('getCell', currRow, 'VEHICLECODE')// $('#txtVehicleNo-' + currRow).val()
                            , "Vehicle_KM": $('#txtVehicle_KM-' + currRow).val()
                            , "Party": $('#ddlPartyName-' + currRow).find("option:selected").text()
                            , "SlipType": $('#ddlSlipType-' + currRow).find("option:selected").val()
                            , "SlipBillNo": $('#txtSlipBillNo-' + currRow).val()
                            , "SlipBillDate": $('#txtSlipBillDate-' + currRow).val()
                            , "Type": $('#ddlType-' + currRow).val()
                            , "Quantity": $('#txtQuantity-' + currRow).val()
                            , "Rate": $('#txtRate-' + currRow).val()
                            , "Amount": $('#txtAmount-' + currRow).val()
                            , "Edit": $('#tblVehicleService').jqGrid('getCell', currRow, 'Edit')
                            , "EMPCODE": $('#tblVehicleService').jqGrid('getCell', currRow, 'EmpCode')
                        }
                    }
                }

            }
            else {
                alert('No record to save !');
                return false;
            }
            return GridJdata;

        }

        function SaveRecord() {


            var VehicleServiceType = $('#ddlVehicleServiceType').find("option:selected").val();
            var TransactDate = $('#txtTransactDate').val();

            var Grddata = GetGridDataForSave();
            if (Grddata == false)
                return;

            $("#btnSave").hide();

            var AddType = 1;
            if ($("#btnSave").val() == "Save")
                AddType = 1;
            else
                AddType = 0;

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{VehicleServiceType:" + JSON.stringify(VehicleServiceType) + ",TransactDate:" + JSON.stringify(TransactDate) +
                     ",Grddata:" + JSON.stringify(Grddata) + ",AddType:" + JSON.stringify(AddType) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    if (parseInt(response.d) > 0) {
                        alert('Record Saved successfully ! ');
                        New();
                        // window.open("Thanks.aspx", "_self");
                    }
                    $("#btnSave").show();
                }
            });
            $("#btnSave").show();
        }

        function VehicleDetailsGrid() {

            //$("#txtAllVehicleSearch").focus();
            var datatype = "json";
            var Check = $("#txtAllVehicleSearch").val();
            // if (Check == "" || Check == "0") {
            // datatype = "local";
            //  }


            $('#tblVehicledetails').jqGrid('GridUnload');
            $("#tblVehicledetails").jqGrid({
                url: URL + "/BindVehicleData",
                mtype: 'POST',
                datatype: datatype,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Search: Check },
                colNames: ['VechicleCategory', 'REGNUMBER', 'EMPCODE', 'EMPL Name', 'DATEOFPURCHASE', 'MAKE', 'VEHICLETYPE', 'InsuranceNo', 'InsuranceDue', 'InsuranceType', ''],
                colModel: [
                            { name: 'VechicleCategory', index: 'VechicleCategory', align: 'left', width: 100 },
                            { name: 'REGNUMBER', index: 'REGNUMBER', align: 'left', width: 100 },
                            { name: 'EMPCODE', index: 'EMPCODE', align: 'left', width: 50 },
                            { name: 'EMPL_Name', index: 'EMPL_Name', align: 'Left', width: 100, },
                            { name: 'DATEOFPURCHASE', index: 'DATEOFPURCHASE', align: 'left', width: 100, },
                            { name: 'MAKE', index: 'MAKE', align: 'left', width: 80, search: false, },
                            { name: 'VEHICLETYPE', index: 'VEHICLETYPE', align: 'left', width: 80, },
                            { name: 'InsuranceNo', index: 'InsuranceNo', align: 'left', width: 80, },
                            { name: 'InsuranceDue', index: 'InsuranceDue', align: 'Left', width: 80, },
                            { name: 'InsuranceType', index: 'InsuranceType', align: 'left', width: 80, },
                            { name: 'VECHICLECODE', index: 'VECHICLECODE', align: 'left', width: 80, hidden: true }

                ],

                height: 300,
                width: 950,
                rowNum: 2000,
                rowList: [5000, 10000, 20000, 30000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: false,
                shrinkToFit: false,
                ignoreCase: true,
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                ondblClickRow: function (rowid) {

                    //var COMPANYID = $('#tblempdetails').jqGrid('getCell', rowid, 'COMPANYID');
                    var CODE = $('#tblVehicledetails').jqGrid('getCell', rowid, 'EMPCODE');
                    var VECHICLECODE = $('#tblVehicledetails').jqGrid('getCell', rowid, 'VECHICLECODE');
                    //var EMPLOYEE = $('#tblempdetails').jqGrid('getCell', rowid, 'EMPLOYEE');
                    var REGNUMBER = $('#tblVehicledetails').jqGrid('getCell', rowid, 'REGNUMBER', CODE);
                    var Ctrl = $("#hdCtrlVehicle").val();


                    $('#tblVehicleService').jqGrid('setCell', Ctrl, 'EmpCode', CODE);
                    $('#tblVehicleService').jqGrid('setCell', Ctrl, 'VEHICLECODE', VECHICLECODE);
                    $("#txtVehicleNo-" + Ctrl).val(REGNUMBER);

                    //  GetData(REGNUMBER);

                    $('#divcheckVEHICLE').dialog("option", "hide", { effect: "size", duration: 1000 }).dialog("close");
                }
            });
            $("#tblVehicledetails").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

        }


        function GetData(REGNUMBER) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/GetData",
                contentType: "application/json; charset=utf-8",
                data: { REGNUMBER: JSON.stringify(REGNUMBER) },
                dataType: "json",
                async: true,
                success: function (response) {

                    $.each(response.d, function () {

                        $('#ddlVehicleCategory').val(this.VechicleCategory).find("option:selected");
                        $('#txtRegnumber').val(this.REGNUMBER);
                        $('#txtPurchaseDate').val(this.DATEOFPURCHASE);

                        $('#ddlMake').val(this.MAKE);
                        $('#ddlVehicleType').val(this.VEHICLETYPE);
                        $('#ddlFuelType').val(this.FuelType).find("option:selected").val();

                        $('#ddlCompany').val(this.CompanyID).find("option:selected").val();

                        BindPremises(this.CompanyID, this.CompCode)

                        //$('#ddlPremises').val(this.CompCode).find("option:selected").val();
                        $('#txtInsuranceNo').val(this.InsuranceNo);
                        $('#txtValidUpTO').val(this.InsuranceDue);
                        $('#ddlInsuranceType').val(this.InsuranceType).find("option:selected").val();
                        $('#txtEmpCode').val(this.EMPCODE);
                        $('#hdEmpCompanyID').val(this.EMPCompanyID);
                        $('#txtPollution').val(this.Pollution);
                        $('#txtEmpName').val(this.EMPL_Name);
                        $('#txtDesignation').val(this.EMPDesig);
                        $('#ddlInsuranceCompany').val(this.InsuranceCompany);
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }

        function VehicleTransDetailsGrid() {

            var datatype = "json";
            var Check = $("#txtAllTransSearch").val();
            if (Check == "" || Check == "0") {
                datatype = "local";
            }


            $('#tblTransDetail').jqGrid('GridUnload');
            $("#tblTransDetail").jqGrid({
                url: URL + "/BindData",
                mtype: 'POST',
                datatype: datatype,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { Search: Check },
                colNames: ['Transact No.', 'Transact Date.', 'Service Type', 'Vehicle No', 'Mileage', 'Party', 'Amount', 'SlipType', 'Slip/BillNo', 'Slip/BillDate', ''],
                colModel: [
                            { name: 'TRXNo', index: 'TRXNo', align: 'left', width: 100 },
                            { name: 'TRX_DATE', index: 'TRX_DATE', align: 'left', width: 80 },
                            { name: 'Service_Type', index: 'Service_Type', align: 'left', width: 80 },
                            { name: 'VehicleNo', index: 'VehicleNo', align: 'left', width: 80 },
                            { name: 'Vehicle_KM', index: 'Vehicle_KM', align: 'right', width: 80 },
                            { name: 'PartyName', index: 'PartyName', align: 'left', width: 100 },
                            { name: 'Amount', index: 'Amount', align: 'right', width: 100 },
                            { name: 'SlipType', index: 'SlipType', align: 'left', width: 80 },
                            { name: 'SlipBillNo', index: 'SlipBillNo', align: 'left', width: 80 },
                            { name: 'SlipBillDate', index: 'SlipBillDate', align: 'left', width: 80 },
                            { name: 'PartyID', index: 'PartyID', align: 'left', width: 80, search: false, hidden: true }
                ],
                height: 200,
                width: 1000,
                rowNum: 2000,
                rowList: [5000, 10000, 20000, 30000],
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                footerrow: false,
                shrinkToFit: false,
                ignoreCase: true,
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                ondblClickRow: function (rowid) {

                    $("#txtTransactNo").val($('#tblTransDetail').jqGrid('getCell', rowid, 'TRXNo'));
                    $("#txtTransactDate").val($('#tblTransDetail').jqGrid('getCell', rowid, 'TRX_DATE'));
                    $("#ddlVehicleServiceType").val($('#tblTransDetail').jqGrid('getCell', rowid, 'Service_Type')).find("option:selected");
                    //$("#txtRegnumber").val($('#tblTransDetail').jqGrid('getCell', rowid, 'VehicleNo'));
                    //$("#txtKM").val($('#tblTransDetail').jqGrid('getCell', rowid, 'Vehicle_KM'));
                    //$("#ddlParty").val($('#tblTransDetail').jqGrid('getCell', rowid, 'PartyID')).find("option:selected");
                    //$("#ddlSlipType").val($('#tblTransDetail').jqGrid('getCell', rowid, 'SlipType')).find("option:selected");

                    //$("#txtBillSlipNo").val($('#tblTransDetail').jqGrid('getCell', rowid, 'SlipBillNo'));
                    //$("#txtBillSlipDate").val($('#tblTransDetail').jqGrid('getCell', rowid, 'SlipBillDate'));

                    $('#divTransDetail').dialog("option", "hide", { effect: "size", duration: 1000 }).dialog("close");

                    VehicleServiceDetailsGrid($('#tblTransDetail').jqGrid('getCell', rowid, 'TRXNo'));

                    $("#btnSave").val("Update");
                }
            });
            $("#tblTransDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

        }

        //function Loadform(Paycode, CompanyID) {
        //    GetData(Paycode, CompanyID);
        //}

    </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div id="app" style="text-align: left;">
        <input id="hdCtrlVehicle" type="hidden" value="2" />

        <input id="hdTransactNo" type="hidden" value="" />

        <input id="hdFeedbackType" type="hidden" value="2" />
        <div class="main-content container-fluid" style="max-width: 1150px;">
            <section id="basic-horizontal-layouts" class="basic-choices">
                    <input id="hdSelectMail" type="hidden" />
                    <div class="row match-height">
                        <div class="col-md-12 col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title" id="HTitle">Vehicle Transaction </h4>
                                    <%--   FEEDBACK ON WFX DEMO / SUGGESTIONS --%>
                                </div>
                                <div class="card-content">
                                    <div class="card-body">
                                        <div class="form-body">
                                            <div class="row">


                                                <div class="col-sm-12 d-flex justify-content-end">
                                                    <input id="btnNew" type="button" class="btn btn-primary me-1 mb-1" value="New" />
                                                    <input id="btnSearch" type="button" class="btn btn-primary me-1 mb-1" value="Search" />
                                                    <input id="btnSave" type="button" class="btn btn-primary me-1 mb-1" value="Save" />
                                                </div>
                                                <div class="col-md-2  col-sm-12">
                                                    <label>Service Type</label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select" id="ddlVehicleServiceType">
                                                            <option value="Fuel">Fuel</option>
                                                            <option value="Repair">Repair</option>
                                                        </select>
                                                    </div>
                                                </div>

                                                <div class="col-md-2  col-sm-12">
                                                    <label>Transact Date</label>
                                                </div>
                                                <div class="col-md-2 col-sm-12 form-group">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <input type="text" id="txtTransactDate" class="form-control" name="email-id" />
                                                    </div>
                                                </div>
                                                <div class="col-md-3  col-sm-12 form-group">
                                                </div>
                                                <div class="col-md-1  col-sm-12 form-group">

                                                    <input id="HSelectedRow" type="hidden" value="0" />
                                                    <input id="btnAdd" type="button" class="btn" value="Add" style="background-color: #5a8dee; color: black; width: 70px; padding-left: 20px;" />
                                                    <input id="btnCancel" type="button" style='display: none; background-color: #5a8dee; color: black; width: 70px; padding-left: 15px;' class="btn" value="Cancel" />

                                                </div>



                                                <div class="col-md-12  col-sm-12 form-group" style="margin-top: 15px;">
                                                    <table id="tblVehicleService"></table>
                                                </div>
                                            </div>
                                        </div>

                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </section>


        </div>


        <div id="divTransDetail" style="display: none">
            <fieldset class="scheduler-border" style="width: 966px; border: 1px solid #d4dfe7;">
                <table style="width: 960px">
                    <tr>
                        <td colspan="3">
                            <input class="EmptxtmasterE" id="txtAllTransSearch"
                                style="width: 875px; padding: 5px; text-transform: uppercase; font-size: 12px;" placeholder="Search" />
                        </td>
                    </tr>
                </table>
            </fieldset>

            <table id="tblTransDetail"></table>

        </div>


        <div id="divcheckVEHICLE" style="display: none">
            <fieldset class="scheduler-border" style="width: 966px; border: 1px solid #d4dfe7;">
                <table style="width: 960px">
                    <tr>
                        <td colspan="3">
                            <input class="EmptxtmasterE" id="txtAllVehicleSearch"
                                style="width: 875px; padding: 5px; text-transform: uppercase; font-size: 12px;" placeholder="Search" />
                        </td>
                    </tr>
                </table>
            </fieldset>

            <table id="tblVehicledetails"></table>
        </div>
    </div>

</asp:Content>

