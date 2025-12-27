<%@ Page Language="C#" AutoEventWireup="true" Inherits="Forms_LeaveApplication_Leaverequest_popup" CodeFile="Leaverequest_popup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1">


    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script src="/js/CommnUserControl/jquery-1.12.4.js"></script>

    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>


    <link href="/JS/CommnUserControl/igCombo/infragistics.theme.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/igCombo/infragistics.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/igCombo/modernizr-2.8.3.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.core.js"></script>
    <script src="/JS/CommnUserControl/igCombo/infragistics.lob.js"></script>


    <script src="/JS/CommnUserControl/grid.locale-en.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.min.js" type="text/javascript"></script>
    <script src="/JS/CommnUserControl/jquery.jqGrid.src.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />

    <script src="../JS/CommnUserControl/bootstrap.min.js"></script>
    <link href="../../../JS/CommnUserControl/bootstrap.min.css" rel="stylesheet" />

    <link href="../JS/CommnUserControl/jqGrid.bootstrap.css" rel="stylesheet" />

    <style type="text/css">
        .myLabel {
            border: 2px solid #AAA;
            border-radius: 4px;
            padding: 2px 2px;
            /*  margin: 2px;*/
            background: #DDD;
            display: inline-block;
        }

        .ui-igedit {
            height: 25px;
        }

        .myLabel input[type="file"] {
            position: fixed;
            top: -1000px;
        }

        .listbox {
            font-family: Arial;
            font-size: 11.5px;
            font-weight: normal;
            line-height: 15px;
            color: #333;
            border: 1px solid #003300;
            text-align: left;
            padding: 0px 0 0 3px;
            background-color: white;
            /*background-color: #F5FEE7; background-color: #E7FCFE;*/
        }

        .auto-style1 {
            width: 100px;
        }

        .ui-jqgrid {
            font-size: 12px;
        }

        [tooltip]:before {
            /* needed - do not touch */
            content: attr(tooltip);
            position: absolute;
            opacity: 0;
            /* customizable */
            transition: all 0.15s ease;
            padding: 10px;
            color: white;
            /*color: #333;*/
            border-radius: 10px;
            box-shadow: 2px 2px 1px silver;
            z-index: 99999;
        }

        [tooltip]:hover:before {
            /* needed - do not touch */
            opacity: 1;
            /* customizable */
            background: #ff6a00;
            margin-top: 25px;
            margin-left: -120px;
        }

        [tooltip]:not([tooltip-persistent]):before {
            pointer-events: none;
        }
    </style>

    <script type="text/javascript">
        var URL = "LeaveRequest_popup.aspx";
        var Premises = "";
        var test = new FormData();
        $(document).ready(function () {

            $('#BtnView').click(function () {
                var JEmpCode = $("#txtEmpCode").val();
                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }
                BindEmpDetails(0);
                test = new FormData();
            });

            $("#txtEmpCode").keydown(function (e) {
                if (e.keyCode == 13) {
                    var JEmpCode = $("#txtEmpCode").val();
                    if (JEmpCode == "" || JEmpCode == "0") {
                        alert("Please Enter Employee Code!")
                        return;
                    }
                    BindEmpDetails(0);
                    test = new FormData();
                }
            });

            $("#txtEmpCode").blur(function (e) {

                var JEmpCode = $("#txtEmpCode").val();
                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }
                BindEmpDetails(0);
                test = new FormData();

            });

            $("#txtFromDate").change(function () {
                var JEmpCode = $("#txtEmpCode").val();
                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }
                // EmployeeDetailsGrid();
                BindEmpDetails(1);
                test = new FormData();
            });

            $("#txtToDate").change(function () {
                var JEmpCode = $("#txtEmpCode").val();
                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }
                // EmployeeDetailsGrid();
                BindEmpDetails(1);
                test = new FormData();
            });


            $('input[type=radio][name=ApplyType]').change(function () {
                var JEmpCode = $("#txtEmpCode").val();
                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }
                // EmployeeDetailsGrid();
                BindEmpDetails(1);
                test = new FormData();
            });

            $('#BtnSave').click(function () {

                var CntFile = 0, CntLeaveValue = 0, CntLeaveCode = 0, CntReason = 0, DDate = "", CntVisitLocation = 0, cntPunch = 0;
                var idDetails = jQuery("#GrnLeaveData").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {

                    var RowID = idDetails[j];

                    var FName = $('#GrnLeaveData').jqGrid('getCell', RowID, 'FName')
                    var fileUpload = $("#Img" + RowID).get(0);
                    var files = fileUpload.files;
                    if (files.length != 0)
                        CntFile = 1;

                    var LeaveCodeText = $('#ddlLeaveCode-' + RowID).find("option:selected").text();
                    var LeaveCode = $('#ddlLeaveCode-' + RowID).find("option:selected").val();
                    var LeaveType = $('#ddlLeaveType-' + RowID).find("option:selected").val();
                    var LeaveValue = $('#ddlLeaveValue-' + RowID).find("option:selected").val();
                    var VisitLocation = $('#ddlVisitLocation-' + RowID).find("option:selected").val();

                    var Reason = $('#txtReason-' + RowID).val();

                    var PunchTime = $('#txtPunchTime-' + RowID).val();

                    if (LeaveCode != "") {
                        DDate = $('#GrnLeaveData').jqGrid('getCell', RowID, 'DDate')
                        // $("#lblH").html("Are you sure to submit " + (LeaveCode == "L03" ? "OD" : LeaveCode) + " application <br/>Date of <label style='color:red' >" + DDate + "</label> ");
                        $("#lblH").html("Are you sure to submit " + LeaveCodeText + " application <br/>Date of <label style='color:red' >" + DDate + "</label> ");
                    }

                    if (LeaveType == ".50" && LeaveValue == "")
                        CntLeaveValue = 1

                    if (LeaveCode != "" && LeaveType == "" && LeaveCode != "MIS")
                        CntLeaveCode = 1;

                    if (LeaveCode == "MIS" && PunchTime == "")
                        cntPunch = 1;

                    if (Reason == "" && LeaveCode != "")
                        CntReason = 1;

                    if (LeaveCodeText.trim() == "OD" && VisitLocation.trim() == "")
                        CntVisitLocation = 1;


                }

                if (CntLeaveCode == 1) {
                    alert("Please Select Leave Type");
                    return;
                }

                if (CntReason == 1) {
                    alert("Enter Reason");
                    return;
                }

                if (cntPunch == 1) {
                    alert("Enter Punch Time");
                    return;
                }


                if (CntVisitLocation == 1) {
                    alert("Select Visit Location");
                    return;
                }

                if (CntLeaveValue == 1) {
                    /// LeaveValue = "F";
                    // alert("Please Select Leave Value where Leave Type of Half Day");
                    // return;
                }

                //if (CntFile == 0) {
                //    alert("Please Attach OD file");
                //    return;
                //}

                $("#DvConfirm").dialog({
                    title: "Warning !",
                    width: 300,
                    height: 150,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    buttons: {
                        "Yes": function () {
                            Save();
                            $('#DvConfirm').dialog("close");
                        },
                        "No": function () {
                            $('#DvConfirm').dialog("close");
                        }
                    }, position: ['center', 'center']

                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri")
                    .css("padding-left", "7px").css("font-weight", "bold");



            });

            $('#BtnSearch').click(function () {
                OpenEmpSearchPopup();
            });

            $('#BtnNew').click(function () {
                New();
            });

        });

        function checkBox(e) {
            e = e || event;
            e.stopPropagation ? e.stopPropagation() : e.cancelBubble = false;
            if ($("#AllLeaveCode").is(":checked")) {

                var idDetails = jQuery("#GrnLeaveData").getDataIDs();
                for (var j = 0; j < idDetails.length; j++) {

                    var RowID = idDetails[j];

                    var MainCnt = $('#GrnLeaveData').jqGrid('getCell', 1, 'Cnt');
                    var MainLeaveCode = $('#ddlLeaveCode-' + 1).find("option:selected").val();
                    var MainLeaveType = $('#ddlLeaveType-' + 1).find("option:selected").val();

                    var Cnt = $('#GrnLeaveData').jqGrid('getCell', RowID, 'Cnt');
                    var Status = $('#GrnLeaveData').jqGrid('getCell', RowID, 'Status');

                    if (MainCnt != 1 && Cnt != 1 && Status.toString().trim() == "A") {

                        var LeaveCode = $('#ddlLeaveCode-' + RowID).find("option:selected").val();
                        if (LeaveCode == "") {
                            // $('#ddlLeaveCode-' + RowID).find("option:selected").val(MainLeaveCode);
                            $('#ddlLeaveCode-' + RowID + ' option[value="' + MainLeaveCode + '"]').attr("selected", "selected");
                        }

                        var LeaveType = $('#ddlLeaveType-' + RowID).find("option:selected").val();
                        if (LeaveType == "") {
                            // $('#ddlLeaveValue-' + RowID).find("option:selected").val(MainLeaveType);
                            $('#ddlLeaveType-' + RowID + ' option[value="' + MainLeaveType + '"]').attr("selected", "selected");
                        }
                    }

                }

            }
        };

        function OnLoadCallMethod(DDate, PayCode) {

            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                minDate: 0,
            });//.datepicker("setDate", "0");

            $('#txtToDate').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                minDate: 0,
            });//.datepicker("setDate", "0");

            $('#txtFromDate').val(DDate);
            $('#txtToDate').val(DDate);

            if (PayCode != "") {
                $("#txtEmpCode").val(PayCode);
                $("#txtEmpCode").attr("disabled", true);
                BindEmpDetails(1);
            }

        }

        function GetEMPCode(rowid) {
            var EMPCode = $('#TblDetailSearch').jqGrid('getCell', rowid, 'CODE')
            $("#txtEmpCode").val(EMPCode);
        }

        function BindPremises(Compcode) {
            Premises = "";
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                data: { CompCode: JSON.stringify(Compcode) },
                dataType: "json",
                success: function (response) {

                    $.each(response.d, function () {
                        Premises += "<option value='" + this.Compcode + "' > " + this.N_Compcode + " </option>";
                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }


        //Bind Employee Information
        function BindEmpDetails(Mode) {

            var JEmpCode = $("#txtEmpCode").val();
            //if (JEmpCode == "" || JEmpCode == "0") {
            //    alert("Please Enter Employee Code!")
            //    return;
            //}
            $("#txtName").val('');
            $("#txtCompany").val('');
            $("#txtDepartment").val('');
            $("#txtDesignation").val('');

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindEmpDetails",
                contentType: "application/json; charset=utf-8",
                data: { EmpCode: JSON.stringify(JEmpCode) },
                dataType: "json",
                success: function (response) {

                    var cnt = 0;
                    $.each(response.d, function () {
                        $("#txtName").val(this.EMPL_NAME);
                        $("#txtCompany").val(this.N_Compcode);
                        $("#txtDepartment").val(this.DEPARTMENT_NAME);
                        $("#txtDesignation").val(this.DESIGNATION_NAME);
                        $("#hdCompanyID").val(this.CompanyID);
                        $("#txtReportingHead").val(this.Report_To_Name);
                        cnt = 1;

                        //alert(new Date(this.BackDay));

                        if (Mode == 0) {
                            $("#txtFromDate").datepicker("destroy");
                            $('#txtFromDate').datepicker({
                                dateFormat: 'dd-M-yy',
                                changeMonth: true,
                                changeYear: true,
                                minDate: new Date(this.BackDay),
                                maxDate: +31
                            }).datepicker("setDate", "0");

                            $("#txtToDate").datepicker("destroy");
                            $('#txtToDate').datepicker({
                                dateFormat: 'dd-M-yy',
                                changeMonth: true,
                                changeYear: true,
                                minDate: new Date(this.BackDay),
                                maxDate: +31
                            }).datepicker("setDate", "0");
                        }

                        BindPremises(this.Compcode)
                    });
                    EmployeeDetailsGrid();
                    //if (cnt == 0) {
                    //    alert("Record not Found");
                    //}

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function GetGridValue() {

            var Billable = "";
            var GridJdata = new Array();
            var idDetails = jQuery("#GrnLeaveData").getDataIDs();

            var Arrindex = 0;

            for (var j = 0; j < idDetails.length; j++) {

                var RowID = idDetails[j];
                var FName = $('#GrnLeaveData').jqGrid('getCell', RowID, 'FName');
                var Cnt = $('#GrnLeaveData').jqGrid('getCell', RowID, 'Cnt');
                var fileUpload = $("#Img" + RowID).get(0);
                var files = fileUpload.files;
                if (files.length == 0)
                    FName = $('#GrnLeaveData').jqGrid('getCell', RowID, 'oldFileName');

                if ($('#ddlLeaveCode-' + RowID).find("option:selected").val() != "" && Cnt == "0") {
                    GridJdata[Arrindex] = {
                        "CODE": $('#txtEmpCode').val()
                        , "DDate": $('#GrnLeaveData').jqGrid('getCell', RowID, 'DDate')
                        , "LeaveName": $('#ddlLeaveCode-' + RowID).find("option:selected").text()
                        , "LeaveCode": $('#ddlLeaveCode-' + RowID).find("option:selected").val()
                        , "LeaveType": $('#ddlLeaveType-' + RowID).find("option:selected").val()
                        , "LeaveValue": ($('#ddlLeaveType-' + RowID).find("option:selected").val() == ".50" ? "F" : "") //$('#ddlLeaveValue-' + RowID).find("option:selected").val()
                        , "Reason": $('#txtReason-' + RowID).val()
                        , "VisitLocation": $('#ddlVisitLocation-' + RowID).find("option:selected").val()
                        , "FName": FName
                        , "CompanyID": $('#hdCompanyID').val()
                        , "Punch_In_Date": $('#txtPunchTime-' + RowID).val()
                    }
                    Arrindex += 1;
                }
            }

            if (Arrindex == 0)
                alert("record not found");

            return GridJdata;
        }

        function New() {
            $('#GrnLeaveData').jqGrid('GridUnload');
            $("#txtEmpCode").val('');
            $("#txtName").val('');
            $("#txtCompany").val('');
            $("#txtDepartment").val('');
            $("#txtDesignation").val('');
        }

        function Save() {

            var JEmpCode = $("#txtEmpCode").val();
            if (JEmpCode == "" || JEmpCode == "0") {
                alert("Please Enter Employee Code!")
                return;
            }

            var Griddata = GetGridValue();
            $.ajax({
                type: 'POST',
                url: URL + "/Save",
                data: "{GridJdata:" + JSON.stringify(Griddata) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (response.d == "1") {
                        alert("Record Save Successfully !");
                        location.reload();
                    }
                    else
                        alert("Some Error occur !");
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });
        }

        function UploadFile() {

            var idDetails = jQuery("#GrnLeaveData").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {

                var RowID = idDetails[j];
                var FName = $('#GrnLeaveData').jqGrid('getCell', RowID, 'FName');

                var fileUpload = $("#Img" + RowID).get(0);
                var files = fileUpload.files;
                if (files.length != 0) {
                    test.append(FName, files[0]);
                }
            }

            $.ajax({
                url: "DocumnetHandler.ashx",
                type: "POST",
                contentType: false,
                processData: false,
                data: test,
                success: function (result) {
                    alert(result);
                    test = new FormData();
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });


        }

        function EmployeeDetailsGrid() {

            var EmpCode = $("#txtEmpCode").val();
            //if (EmpCode == "" || EmpCode == "0") {
            //    alert("Please Enter Employee Code!")
            //    return;
            //}
            var FDate = $("#txtFromDate").val();
            var TDate = $("#txtToDate").val();
            var hdCompanyID = $("#hdCompanyID").val();
            var ShowType = $("#ddlShowType").find("option:selected").val();
            var ApplyType = $('input[name="ApplyType"]:checked').val();


            $('#GrnLeaveData').jqGrid('GridUnload');
            $("#GrnLeaveData").jqGrid({
                url: URL + "/BindLeaveData",
                mtype: 'POST',
                datatype: 'json',
                styleUI: 'Bootstrap',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                //loadonce: true,<input id="AllLeaveCode" type="checkbox" onclick="checkBox(event)" />
                ajaxGridOptions: { contentType: "application/json" },
                postData: { EmpCode: EmpCode, FDate: FDate, TDate: TDate, ShowType: ShowType, CompanyID: hdCompanyID, ApplyType: ApplyType },
                colNames: ['Date', 'Status', 'Leave Code  ', 'Leave Type', 'Punch Time', 'Leave Value', 'Visit Location', 'Reason', '', '', '', '', '', ''],
                colModel: [
                            { name: 'DDate', index: 'DDate', align: 'left', width: 80 },
                            { name: 'Status', index: 'Status', align: 'left', width: 40, hidden: true },

                            { name: 'LeaveCode', index: 'LeaveCode', align: 'left', width: 130, formatter: ddlLeaveCode },
                            { name: 'LeaveType', index: 'LeaveType', align: 'left', width: 120, formatter: ddlLeaveType, hidden: (ApplyType == "MIS" ? true : false) },
                            { name: 'PunchTime', index: 'PunchTime', align: 'left', width: 80, formatter: txtPunchTime, hidden: (ApplyType == "MIS" ? false : true) },
                            { name: 'LeaveValue', index: 'LeaveValue', align: 'left', width: 110, formatter: ddlLeaveValue, hidden: true },
                            { name: 'Premises', index: 'Premises', align: 'left', width: 110, formatter: ddlVisitLocation, hidden: (ApplyType == "MIS" ? true : false) },
                            { name: 'Reason', index: 'Reason', align: 'left', width: 200, formatter: txtReason },
                            { name: 'AttchName', index: 'AttchName', align: 'center', width: 100, formatter: AttchName, hidden: true },
                            { name: 'FName', index: 'FName', align: 'center', width: 80, hidden: true },
                            { name: 'Cnt', index: 'Cnt', align: 'center', width: 80, hidden: true },
                            { name: 'AttchedFileName', index: 'AttchedFileName', align: 'center', width: 80, hidden: true },
                            { name: 'oldFileName', index: 'oldFileName', align: 'center', width: 80, hidden: true },
                            { name: 'VisitLocation', index: 'VisitLocation', align: 'center', width: 80, hidden: true }
                ],

                //height: 300,
                //autowidth: true,
                //rowNum: 2000,
                //rowList: [50, 100, 200, 200, 500, 600, 800, 1000, 5000, 10000, ],
                //sortorder: 'desc',
                //emptyrecords: 'Record Not Found',
                //viewrecords: true,
                //cmTemplate: { sortable: false },
                //gridview: true,
                //footerrow: false,
                //shrinkToFit: false,
                //ignoreCase: true,
                autowidth: true,
                shrinkToFit: false,
                width: '100%',
                height: 150,
                // width: 1050,
                rowNum: 1000,
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                loadComplete: function () {
                    var idDetails = jQuery("#GrnLeaveData").getDataIDs();

                    $(".timeEditor").igDateEditor({
                        width: 60,
                        //dateInputFormat: "HH:mm",
                        dateInputFormat: "time",
                        regional: "en-US",
                        placeHolder: "Pick Date",
                        dataMode: "editModeText",
                        //buttonType: "clear",
                        selectionOnFocus: "atStart",
                        maxValue: new Date(),
                        datepickerOptions: {
                            showWeek: true
                        },
                        focus: function (evt, ui) {

                            var Hid = this.id;
                            var txtInTime = $("#" + Hid).igDateEditor("option", "value");
                            if (txtInTime == "") {
                                var Data = $('#GrnLeaveData').jqGrid('getCell', Hid.split('-')[1], 'DDate');
                                $("#" + Hid).igDateEditor("value", new Date(Data));

                                //  OpenPunchPopup(Hid.split('-')[1]);

                            }
                        },
                        textChanged: function (evt, ui) {
                            //   var Hid = this.id;
                            // $("#Chk" + Hid.split('-')[1]).prop("checked", true);
                        },
                        pick12HourFormat: true
                    });



                    for (var j = 0; j < idDetails.length; j++) {
                        var RowNO = idDetails[j];

                        var VisitLocation = $('#GrnLeaveData').jqGrid('getCell', RowNO, 'VisitLocation');
                        var Cnt = $('#GrnLeaveData').jqGrid('getCell', RowNO, 'Cnt');
                        $("#ddlVisitLocation-" + RowNO).val(VisitLocation).find("option:selected");
                        var LeaveCode = $("#ddlLeaveCode-" + RowNO).find("option:selected").text();

                        var PunchTime = $('#txtPunchTime-' + RowNO).val();
                        if (PunchTime == "")
                            $('#txtPunchTime-' + RowNO).igDateEditor({ "disabled": true });
                        else
                            $('#txtPunchTime-' + RowNO).igDateEditor({ "disabled": false });

                        if (Cnt != "1" && LeaveCode.trim() == "OD") {
                            $("#ddlVisitLocation-" + RowNO).removeAttr("disabled");
                        }

                    }

                },
                cmTemplate: { sortable: false },
                //   sortcolumn: 'EDPNo',
                //  sortdirection: 'asc',
                jsonReader: {
                    page: function (obj) { return 1; },
                    total: function (obj) { return 1; },
                    records: function (obj) { return obj.d.length; },
                    root: function (obj) { return obj.d; },
                    repeatitems: false,
                },
                afterEditCell: function (id, name, val, IRow, ICol) {
                    saverow = IRow;
                    savecol = ICol;
                },
            });
            //  onchange="UploadGENERAL(' + options.rowId + ')"    $("#GrnLeaveData").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
        }

        function AttchName(cellvalue, options, rowObject) {
            var style = "";
            if (rowObject.Cnt == "1")
                style = "disabled=disabled";

            if (rowObject.AttchName != '') {
                return '<a href="javascript:void(0)" id="ArecImage-' + options.rowId + '" style="padding-right:5px;" onclick="OpenImage(' + options.rowId + ')"><u>View</u></a><label class="myLabel"><input type="file" id="Img' + options.rowId + '" ' + style + ' class="ImgeC"   accept=".png, .jpg, .jpeg,.pdf" /> <u>Upload</u></label>';
            } else {
                return '  <img id="imgupload-' + options.rowId + '" style="width:20px;height:20px;vertical-align: middle;" src="../../images/Body/Add.png" /> <label class="myLabel"><input type="file" id="Img' + options.rowId + '" ' + style + ' onchange=FileChange(' + options.rowId + ') class="ImgeC"  accept=".png, .jpg, .jpeg,.pdf"  /> <u>Upload</u></label>';
            }
        }

        function FileChange(RowID) {
            $("#imgupload-" + RowID).attr('src', "../../images/Body/Yes.png");
        }

        function OpenImage(RowID) {
            var FName = $('#GrnLeaveData').jqGrid('getCell', RowID, 'AttchedFileName');
            window.open("/UploadDocument/Leave/" + FName + "");
        }


        function ddlLeaveCode(cellvalue, options, rowObject) {

            var EmpCode = $("#txtEmpCode").val();
            var hdCompanyID = $("#hdCompanyID").val();
            var ApplyType = $('input[name="ApplyType"]:checked').val();

            var style = "";
            if (rowObject.Cnt == "1")
                style = "disabled=disabled";

            var CtrlStr = "<select " + style + " id='ddlLeaveCode-" + options.rowId + "' onchange=LeaveCodeChange(" + options.rowId + ") style='Width:120px' > <option value=''> </option> ";

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindLeaveCode",
                contentType: "application/json; charset=utf-8",
                data: { Code: JSON.stringify(EmpCode), DateOffice: JSON.stringify(rowObject.DDate), CompID: JSON.stringify(hdCompanyID), ApplyType: JSON.stringify(ApplyType) },
                dataType: "json",
                async: false,
                success: function (response) {
                    $.each(response.d, function () {
                        if (rowObject.LeaveCode == this.DataID)
                            CtrlStr += " <option value='" + this.DataID + "' selected='selected' >" + this.DataValue + "</option> ";
                        else
                            CtrlStr += " <option value='" + this.DataID + "' >" + this.DataValue + " </option> ";
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
            CtrlStr += "  </select> ";

            return CtrlStr;
        }

        function ddlLeaveType(cellvalue, options, rowObject) {

            var style = "";
            if (rowObject.Cnt == 1)
                style = "disabled=disabled";

            var CtrlStr = "<select id='ddlLeaveType-" + options.rowId + "' " + style + " style='width:120px' onchange=ChangeLeaveType(" + options.rowId + ") > "
            CtrlStr += " <option value=''></option>";

            if (rowObject.LeaveType == ".25")
                CtrlStr += " <option value='.25' selected='selected'>Quarter</option>";
            else
                CtrlStr += " <option value='.25'>Quarter</option>";

            if (rowObject.LeaveType == ".50" || rowObject.LeaveType == "0.5")
                CtrlStr += " <option value='.50' selected='selected'>Half Day</option> ";
            else
                CtrlStr += " <option value='.50'>Half Day</option> ";

            if (rowObject.LeaveType == ".75")
                CtrlStr += " <option value='.75' selected='selected'>Three Fourth</option> ";
            else
                CtrlStr += " <option value='.75'>Three Fourth</option> ";

            if (rowObject.LeaveType == "1.0")
                CtrlStr += " <option value='1.0' selected='selected'>Full Day</option> ";
            else
                CtrlStr += " <option value='1.0'>Full Day</option> ";

            CtrlStr += " </select>";
            return CtrlStr;
        }

        function ddlVisitLocation(cellvalue, options, rowObject) {

            var disabled = "";

            if (rowObject.LeaveValue == '' || rowObject.Cnt == "1")
                disabled = "disabled=disabled";

            var CtrlStr = "<select  id='ddlVisitLocation-" + options.rowId + "'  style='width:100px' " + disabled + " > ";
            CtrlStr += " <option value=''></option>";
            CtrlStr += Premises;
            CtrlStr += " </select>";

            return CtrlStr;
        }

        function ddlLeaveValue(cellvalue, options, rowObject) {

            var disabled = "";

            if (rowObject.LeaveValue == '' || rowObject.Cnt == "1")
                disabled = "disabled=disabled";

            var CtrlStr = "<select  id='ddlLeaveValue-" + options.rowId + "'  style='width:100px' " + disabled + " > ";
            CtrlStr += " <option value=''></option>";
            if (rowObject.LeaveValue == "F")
                CtrlStr += " <option value='F' selected='selected' >First Half</option>";
            else
                CtrlStr += " <option value='F'>First Half</option>";

            if (rowObject.LeaveValue == "S")
                CtrlStr += " <option value='S' selected='selected' >Second Half</option> ";
            else
                CtrlStr += " <option value='S'>Second Half</option> ";
            CtrlStr += " </select>";

            return CtrlStr;
        }

        function LeaveCodeChange(RowID) {

            var LeaveCode = $("#ddlLeaveCode-" + RowID).find("option:selected").text();
            if (LeaveCode.trim() == 'MISPUNCH') {
                $("#ddlVisitLocation-" + RowID).attr("disabled", "disabled");
                $("#ddlLeaveType-" + RowID).attr("disabled", "disabled");
                $("#ddlLeaveValue-" + RowID).attr("disabled", "disabled");
                $("#txtPunchTime-" + RowID).removeAttr("disabled");
                $('#txtPunchTime-' + RowID).igDateEditor({ "disabled": false });
            }
            else if (LeaveCode.trim() == 'OD') {
                $("#ddlVisitLocation-" + RowID).removeAttr("disabled");
                $('#txtPunchTime-' + RowID).igDateEditor({ "disabled": true });
                $('#txtPunchTime-' + RowID).val('');
            }
            else {
                $("#ddlVisitLocation-" + RowID).val('').find("option:selected").val();
                $("#ddlVisitLocation-" + RowID).attr("disabled", "disabled");
                $('#txtPunchTime-' + RowID).igDateEditor({ "disabled": true });
                $('#txtPunchTime-' + RowID).val('');
            }
        }

        function ChangeLeaveType(RowID) {
            var LeaveType = $("#ddlLeaveType-" + RowID).find("option:selected").val();
            if (LeaveType == '.50')
                $("#ddlLeaveValue-" + RowID).removeAttr("disabled");
            else {

                $("#ddlLeaveValue-" + RowID).attr("disabled", "disabled");
            }
        }

        function txtPunchTime(cellvalue, options, rowObject) {
            var style = "";
            if (rowObject.Punch_In_Date == "")
                style = "disabled=disabled";

            var CtrlStr = "   <input id='txtPunchTime-" + options.rowId + "' " + style + " class='timeEditor'   type='text' value='" + rowObject.Punch_In_Date + "' />";

            return CtrlStr;
        }

        function txtReason(cellvalue, options, rowObject) {

            var style = "";
            if (rowObject.Cnt == "1")
                style = "disabled=disabled";
            // var CtrlStr = "<input id='txtReason-" + options.rowId + "' " + style + " title='Please mention proper reason if any sickness (fever etc..)' style='width:192px'  type='text' value='" + rowObject.Reason + "' /> ";
            //var CtrlStr = " <div class='tooltip'>";
            var CtrlStr = '<span tooltip="Please mention proper reason if any sickness (fever etc..)" id="SpnAdvan">';
            //CtrlStr += "  <span class='tooltiptext'>Please mention proper reason if any sickness (fever etc..)</span> ";
            CtrlStr += "   <input id='txtReason-" + options.rowId + "' " + style + " style='width:192px'  type='text' value='" + rowObject.Reason + "' />";
            CtrlStr += " </div> ";

            return CtrlStr;
        }

    </script>


</head>
<body>
    <form id="form1" runat="server">

        <div>
            <div>
                <input type="hidden" id="hdCompanyID" />

                <div class="col-sm-9 col-xs-12">

                    <div class="row form-group">
                        <div class="col-sm-12 col-xs-12 text-center">
                            <label style="font-size: 22px;">OD/Leave Application</label>
                        </div>
                    </div>

                    <div class="row">

                        <div class="col-sm-2 col-xs-4 ">
                            <label>PayCode</label>
                        </div>
                        <div class="col-sm-3 col-xs-8  form-group">
                            <input id="txtEmpCode" type="text" class="form-control" style="text-transform: uppercase" placeholder="Code" />
                        </div>

                        <div class="col-sm-1">
                        </div>

                        <div class="col-sm-2 col-xs-4 ">
                            <label>Name</label>
                        </div>
                        <div class="col-sm-4 col-xs-8 form-group">
                            <input id="txtName" type="text" disabled class="form-control" placeholder="Name" />
                        </div>


                    </div>

                    <div class="row">


                        <div class="col-sm-2 col-xs-4">
                            <label>Department</label>
                        </div>
                        <div class="col-sm-3 col-xs-8  form-group">
                            <input id="txtDepartment" type="text" disabled class="form-control" placeholder="Department" />
                        </div>

                        <div class="col-sm-1">
                        </div>

                        <div class="col-sm-2 col-xs-4 ">
                            <label>Designation</label>
                        </div>
                        <div class="col-sm-4 col-xs-8 form-group">
                            <input id="txtDesignation" type="text" disabled class="form-control" placeholder="Designation" />
                        </div>


                    </div>

                    <div class="row">

                        <div class="col-sm-2  col-xs-4">
                            <label>Company</label>
                        </div>
                        <div class="col-sm-3 col-xs-8  form-group ">
                            <input id="txtCompany" type="text" disabled class="form-control" placeholder="Company" />
                        </div>

                        <div class="col-sm-1 ">
                        </div>

                        <div class="col-sm-2 col-xs-4">
                            <label>Reporting Head    </label>
                        </div>
                        <div class="col-sm-4 col-xs-8  form-group ">
                            <input id="txtReportingHead" type="text" disabled class="form-control" placeholder="Reporting Head" />
                        </div>

                    </div>


                    <div class="row">

                        <div class="col-sm-2  col-xs-2 hidden-xs">
                            <label>Date</label>
                        </div>
                        <div class="col-sm-3 col-xs-4">
                            <input id="txtFromDate" type="text" style="width: 90px;" readonly placeholder="From Date" />
                        </div>

                        <div class="col-sm-1">
                        </div>

                        <div class="col-sm-2 col-xs-2">
                            <label>To    </label>
                        </div>
                        <div class="col-sm-4 col-xs-4 form-group">
                            <input id="txtToDate" type="text" style="width: 90px;" readonly placeholder="To Date" />
                        </div>

                    </div>

                    <div class="row">

                        <div class="col-sm-12  col-xs-12 text-center">
                            <input id="rdLeave" type="radio" name="ApplyType" checked="checked" value="Leave" />
                            <label>Leave</label>

                            <input id="rdMIS" type="radio" name="ApplyType" value="MIS" />
                            <label>Mispunch</label>
                        </div>


                    </div>

                    <div class="row form-group">

                        <div class="col-sm-12 col-xs-12">
                            <table id="GrnLeaveData">
                            </table>
                        </div>

                    </div>

                    <div class="row  form-group">


                        <div class="col-sm-7 col-xs-12">
                        </div>
                        <div class="col-sm-5 col-xs-12">
                            <input id="BtnNew" type="button" class="btn btn-round btn-default" value="Refresh" />
                            <input id="BtnSave" type="button" class="btn btn-round btn-default" value="Save" />
                            <input id="BtnView" type="button" style='float: right; display: none;' class="btn btn-round btn-default" value="View" />

                            <select id="ddlShowType" style="width: 80px; display: none;">
                                <option value="">All</option>
                                <option value="OD">OD</option>
                                <option value="SL">SL</option>
                                <option value="CL">CL</option>
                                <option value="EL">EL</option>
                            </select>
                        </div>

                    </div>



                </div>

            </div>

        </div>
    </form>

    <div id="DvConfirm" style="overflow: hidden; display: none">
        <div id="lblH">Please Check Date Before Submit OD/Leave ?</div>
    </div>

</body>
</html>
