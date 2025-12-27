<%@ Page Language="C#" AutoEventWireup="true" Inherits="Forms_LeaveApplication_ETM_popup" Codebehind="ETM_popup.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Employee Temperature Management</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js"></script>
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

        .cText {
            font-family: Calibri;
            font-size: 13px;
            height: 28px;
            border: 1px solid #999;
            border-radius: 5px;
        }
    </style>
    <script type="text/javascript">
        var URL = "ETM_popup.aspx";
        var digitsOnly = /[1234567890]/g;
        var integerOnly = /[0-9\.]/g;
        var alphaOnly = /[A-Za-z]/g;
        var usernameOnly = /[0-9A-Za-z\._-]/g;

        var test = new FormData();
        $(document).ready(function () {
            $('#BtnView').click(function () {
                var JEmpCode = $("#txtEmpCode").val();
                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }
                BindEmpDetails();
                test = new FormData();
            });
            $("#txtEmpCode").keydown(function (e) {
                if (e.keyCode == 13) {
                    GetEcodeEvent();
                }
            });
            $("#txtEmpCode").blur(function (e) {
                GetEcodeEvent();
            });
            $('#BtnSave').click(function () {
                var JEmpCode = $("#txtEmpCode").val();

                if (JEmpCode == "" || JEmpCode == "0") {
                    alert("Please Enter Employee Code!")
                    return;
                }

                Save();
            });
            $('#BtnSearch').click(function () {
                OpenEmpSearchPopup();
            });
            $('#BtnNew').click(function () {
                ResetControl();
            });
            $('#txtTempIn').keypress(function (e) {
                if (e.keyCode == 13) {
                    $('#BtnSave').focus();
                }
            });
            $('#txtTempIn').keyup(function (e) {              

                var Temp1 = $(this).val();
                //var JEmpCodeAr = $("#txtEmpCode").val();
                //var res = Temp1.charAt(0);

                //if (res.match(alphaOnly) != null) {
                //    return;
                //}

                if (Temp1 > 150) {
                    alert('Please check temperature you have entered may be wrong ! ( ' + Temp1 + ')');
                }
                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();
                $('#txtTempInTime').val(time);
            });

            $('#txtTempOut').keypress(function (e) {
                if (e.keyCode == 13) {
                    $('#BtnSave').focus();
                }
            });
            $('#txtTempOut').keyup(function (e) {               

                var Temp2 = $(this).val();
                if (Temp2 > 150) {
                    alert('Please check temperature you have entered may be wrong ! ( ' + Temp2 + ')');
                }
                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();
                $('#txtTempOutTime').val(time);

            });
            $('#txtFromDate').change(function () {
                EmployeeDetailsGrid();
                DateValidate();
            });
        

            $('#ddlCompany').change(function () {
                var Company = $('#ddlCompany').find('option:selected').val();
                $('#hdCompanyID').val(Company);
                EmployeeDetailsGrid();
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
        function OnLoadCallMethod(DDate) {
            ResetControl();
            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                maxDate: 0,
            }).datepicker("setDate", "0");
            BindCompany();
            $('#ddlCompany').val(1).find('option:selected');            
            $('#hdCompanyID').val(1);
            

            EmployeeDetailsGrid();
            $('#txtEmpCode').focus();
        }
        function GetEMPCode(rowid) {
            var EMPCode = $('#TblDetailSearch').jqGrid('getCell', rowid, 'CODE')
            $("#txtEmpCode").val(EMPCode);
        }

        //Bind Employee Information
        function BindEmpDetails() {

            $('#txtTempIn').val('');
            $('#txtTempInTime').val('');
            $('#txtTempOut').val('');
            $('#txtTempOutTime').val('');

            var JEmpCode = $("#txtEmpCode").val();
            var FromDate = $('#txtFromDate').val();
            $("#txtName").val('');
            $("#txtCompany").val('');
            $("#txtDepartment").val('');
            $("#txtDesignation").val('');

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindEmpDetails",
                contentType: "application/json; charset=utf-8",
                data: { EmpCode: JSON.stringify(JEmpCode), FromDate: JSON.stringify(FromDate) },
                dataType: "json",
                success: function (response) {


                    var cnt = 0;
                    $.each(response.d, function () {

                        $("#txtEmpCode").val(JEmpCode);

                        $("#txtName").val(this.EMPL_NAME);
                        $("#txtCompany").val(this.N_Compcode);
                        $("#txtDepartment").val(this.DEPARTMENT_NAME);
                        $("#txtDesignation").val(this.DESIGNATION_NAME);
                       // $("#hdCompanyID").val(this.CompanyID);
                        $("#txtReportingHead").val(this.Report_To_Name);

                        if (this.Temp1 == "" || this.Temp1 == "0") {
                            $('#txtTempOut').prop('disabled', true);

                            $('#txtTempIn').prop('disabled', false);

                            //  $('#txtTempOutTime').prop('disabled', true);
                            $('#txtTempIn').focus();
                        }
                        else if (this.Temp2 == "" || this.Temp2 == "0") {

                            $('#txtTempIn').val(this.Temp1);
                            $('#txtTempInTime').val(this.InTime);

                            $('#txtTempIn').prop('disabled', true);
                            $('#txtTempOut').prop('disabled', false);

                            // $('#txtTempInTime').prop('disabled', true);
                            $('#txtTempOut').focus();

                        }
                        else {

                            $('#txtTempIn').val(this.Temp1);
                            $('#txtTempInTime').val(this.InTime);

                            $('#txtTempOut').val(this.Temp2);
                            $('#txtTempOutTime').val(this.OutTime);

                            $('#txtTempIn').prop('disabled', true);
                            //$('#txtTempInTime').prop('disabled', true);

                            $('#txtTempOut').prop('disabled', true);
                            //$('#txtTempOutTime').prop('disabled', true);
                            $('#txtEmpCode').focus();
                            $('#txtEmpCode').select();

                        }

                        // 
                        // $('#txtTempOut').val(this.Temp2);

                    });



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
                        , "LeaveCode": $('#ddlLeaveCode-' + RowID).find("option:selected").val()
                        , "LeaveType": $('#ddlLeaveType-' + RowID).find("option:selected").val()
                        , "LeaveValue": ($('#ddlLeaveType-' + RowID).find("option:selected").val() == ".50" ? "F" : "") //$('#ddlLeaveValue-' + RowID).find("option:selected").val()
                        , "Reason": $('#txtReason-' + RowID).val()
                        , "FName": FName
                        , "CompanyID": $('#hdCompanyID').val()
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

            var FromDate = $('#txtFromDate').val();
            var TempIn = $('#txtTempIn').val();

            var ToDate = $('#txtToDate').val();
            var TempOut = $('#txtTempOut').val();
            var CompanyID = $('#hdCompanyID').val();

            if (TempOut != '' && TempOut != '0') {
                if (TempIn == '' || TempIn == '0') {
                    alert('Please enter first In Temperature !');
                    return;
                }
            }
            //var Griddata = GetGridValue();

            $.ajax({
                type: 'POST',
                url: URL + "/SaveDetail",
                data: "{JEmpCode:" + JSON.stringify(JEmpCode) + ",FromDate:" + JSON.stringify(FromDate) +
                    ",CompanyID:" + JSON.stringify(CompanyID) + ",TempIn:" + JSON.stringify(TempIn) + ",TempOut:" + JSON.stringify(TempOut) +

                    "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {
                    if (parseInt(response.d) > 0) {
                        alert("Temperature Updated successfully !");
                        ResetControl();
                        EmployeeDetailsGrid();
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
            var FDate = $("#txtFromDate").val();
            var TDate = $("#txtToDate").val();
            var hdCompanyID = $("#hdCompanyID").val();
            var ShowType = $("#ddlShowType").find("option:selected").val();


            $('#GrnLeaveData').jqGrid('GridUnload');
            $("#GrnLeaveData").jqGrid({
                url: URL + "/BindLeaveData",
                mtype: 'POST',
                datatype: 'json',
                styleUI: 'Bootstrap',
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                ajaxGridOptions: { contentType: "application/json" },
                postData: { EmpCode: EmpCode, FDate: FDate, CompanyID: hdCompanyID },
                colNames: ['Emp CODE', 'Name', 'Department', 'DESIGNATION_NAME', 'In Temp.', 'Out Temp.'],
                colModel: [
                            { name: 'CODE', index: 'CODE', align: 'left', width: 80 },
                            { name: 'EMPL_NAME', index: 'EMPL_NAME', align: 'left', width: 200 },
                            { name: 'DEPARTMENT_NAME', index: 'DEPARTMENT_NAME', align: 'left', width: 200 },
                            { name: 'DESIGNATION_NAME', index: 'DESIGNATION_NAME', align: 'left', width: 200 },
                            { name: 'Temp1', index: 'Temp1', align: 'right', width: 110 },
                            { name: 'Temp2', index: 'Temp2', align: 'right', width: 200 },

                ],

                autowidth: true,
                shrinkToFit: false,
                width: '100%',
                height: 150,

                rowNum: 1000,
                sortorder: 'desc',
                emptyrecords: 'Record Not Found',
                viewrecords: true,
                gridview: true,
                cmTemplate: { sortable: false },
                ondblClickRow: function (ids, e) {
                    var SanjayCODE = $('#GrnLeaveData').jqGrid('getCell', ids, 'CODE');
                    $('#txtEmpCode').val(SanjayCODE);
                    $('#txtEmpCode').trigger('blur');
                },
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

            var style = "";
            if (rowObject.Cnt == "1")
                style = "disabled=disabled";

            var CtrlStr = "<select " + style + " id='ddlLeaveCode-" + options.rowId + "' style='Width:120px' > <option value=''> </option> ";

            if (rowObject.LeaveCode == "L03")
                CtrlStr += " <option value='L03' selected='selected' >ON DUTY </option> ";
            else
                CtrlStr += " <option value='L03' >ON DUTY </option> ";

            if (rowObject.LeaveCode == "LEAVE")
                CtrlStr += " <option value='LEAVE' selected='selected' >LEAVE </option> ";
            else
                CtrlStr += " <option value='LEAVE' >LEAVE</option> ";

            //if (rowObject.LeaveCode == "L03")
            //    CtrlStr += " <option value='L03' selected='selected' >L03 - ON DUTY </option> ";
            //else
            //    CtrlStr += " <option value='L03' >L03 - ON DUTY </option> ";

            //CtrlStr += " <option value='L01' disabled='disabled'  " + (rowObject.LeaveCode == "L01" ? "selected='selected'" : "") + " >L01 - CASUAL LEAVE </option> ";
            //CtrlStr += " <option value='L02' disabled='disabled'  " + (rowObject.LeaveCode == "L02" ? "selected='selected'" : "") + ">L02 - EARN LEAVE </option>  ";        
            //CtrlStr += " <option value='L03' " + (rowObject.LeaveCode == "L03" ? "selected='selected'" : "") + " >L03 - ON DUTY </option> ";
            //CtrlStr += " <option value='L04' disabled='disabled' " + (rowObject.LeaveCode == "L04" ? "selected='selected'" : "") + " >L04 - LEAVE WITHOUT PAY </option>  ";
            //CtrlStr += " <option value='L05' disabled='disabled' " + (rowObject.LeaveCode == "L05" ? "selected='selected'" : "") + " >L05 - SHORT LEAVE (1) </option>  ";
            //CtrlStr += " <option value='L06' disabled='disabled' " + (rowObject.LeaveCode == "L06" ? "selected='selected'" : "") + " >L06 - SHORT LEAVE (2) </option>  ";
            //CtrlStr += " <option value='L07' disabled='disabled' " + (rowObject.LeaveCode == "L07" ? "selected='selected'" : "") + " >L07 - ESI </option>  ";
            //CtrlStr += " <option value='L08' disabled='disabled' " + (rowObject.LeaveCode == "L08" ? "selected='selected'" : "") + " >L08 - SL </option>  ";
            //CtrlStr += " <option value='L09' disabled='disabled' " + (rowObject.LeaveCode == "L09" ? "selected='selected'" : "") + " >L09 - ABSENT </option>  ";
            //CtrlStr += " <option value='L10' disabled='disabled' " + (rowObject.LeaveCode == "L10" ? "selected='selected'" : "") + " >L10 - ABS </option>  ";
            //CtrlStr += " <option value='L11' disabled='disabled' " + (rowObject.LeaveCode == "L11" ? "selected='selected'" : "") + " >L11 - HOLIDAY </option>  ";
            //CtrlStr += " <option value='L12' disabled='disabled' " + (rowObject.LeaveCode == "L12" ? "selected='selected'" : "") + " >L12 - COMP LEAVE </option>  ";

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
        function ChangeLeaveType(RowID) {
            var LeaveType = $("#ddlLeaveType-" + RowID).find("option:selected").val();
            if (LeaveType == '.50')
                $("#ddlLeaveValue-" + RowID).removeAttr("disabled");
            else
                $("#ddlLeaveValue-" + RowID).attr("disabled", "disabled");

        }
        function txtReason(cellvalue, options, rowObject) {

            var style = "";
            if (rowObject.Cnt == "1")
                style = "disabled=disabled";

            var CtrlStr = "<input id='txtReason-" + options.rowId + "' " + style + " style='width:192px'  type='text' value='" + rowObject.Reason + "' /> ";

            return CtrlStr;
        }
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
        function DateValidate() {
            var Currdate = new Date();
            var SelDate = new Date($('#txtFromDate').val().replace('-', ' ').replace('-', ' '));
            if ((Currdate.getDate() == SelDate.getDate() && Currdate.getMonth() == SelDate.getMonth() && Currdate.getYear() == SelDate.getYear())) {
                $('#txtTempIn').prop('disabled', false);
                $('#txtTempOut').prop('disabled', false);
            }
            else {
                $('#txtTempIn').prop('disabled', true);
                $('#txtTempOut').prop('disabled', true);
            }
        }
        function ResetControl() {
            $('#txtEmpCode').val('');
            $('#txtName').val('');
            $('#txtDepartment').val('');
            $('#txtDesignation').val('');
            $('#txtCompany').val('');
            $('#txtReportingHead').val('');
            $('#txtTempIn').val('');
            $('#txtTempOut').val('');
            $('#txtTempInTime').val('');
            $('#txtTempOutTime').val('');

            $('#txtTempIn').prop('disabled', false);
            $('#txtTempOut').prop('disabled', false);
            //$('#txtTempInTime').prop('disabled', false);
            // $('#txtTempOutTime').prop('disabled', false);
            $('#txtEmpCode').focus();

            $('#txtFromDate').datepicker({
                dateFormat: 'dd-M-yy',
                changeMonth: true,
                changeYear: true,
                maxDate: 0,
            }).datepicker("setDate", "0");
        }
        function GetEcodeEvent() {
            var JEmpCodeAr = $("#txtEmpCode").val();


            var ArrEmpCOde = JEmpCodeAr.split('-');
            var JEmpCode = '';

            if (ArrEmpCOde.length > 1) {
                JEmpCode = ArrEmpCOde[0]
                $("#txtEmpCode").val(JEmpCode);
                $('#hdCompanyID').val(ArrEmpCOde[0]);
            }
            else {
                JEmpCode = JEmpCodeAr;
            }

            //if (JEmpCode == "" || JEmpCode == "0") {
            //    alert("Please Enter Employee Code!")
            //    return;
            //}
            BindEmpDetails();

            $('#txtTempIn').focus();
            test = new FormData();
        }
        function BindCompany(CompCode) {

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCompany",
                contentType: "application/json; charset=utf-8",
                data: {},
                dataType: "json",
                success: function (response) {
                    $.each(response.d, function () {
                        $('#ddlCompany').append($("<option></option>").attr("value", this.DataId).text(this.DataValue));
                    });
                    
                    
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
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
                            <label style="font-size: 22px;">Employee Temperature Management</label>
                        </div>
                    </div>

                    <div class="row">


                        <div class="col-sm-2  col-xs-4">
                            <label>Company </label>
                        </div>
                        <div class="col-sm-3 col-xs-8  form-group ">
                            <select id="ddlCompany" class="form-control">
                            </select>
                            <input id="txtCompany" type="text" disabled class="form-control" placeholder="Company" style="display: none" />
                        </div>

                        <div class="col-sm-1 ">
                        </div>

                        <div class="col-sm-2 col-xs-4">
                            <label>Date</label>
                        </div>
                        <div class="col-sm-4 col-xs-8  form-group ">
                            <input id="txtFromDate" type="text" style="width: 90px;" class="cText" disabled="disabled" placeholder="From Date" />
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
                            <label>
                                <%--Designation--%>
                                Reporting Head
                            </label>
                        </div>
                        <div class="col-sm-4 col-xs-8 form-group">
                            <input id="txtDesignation" type="text" disabled class="form-control" placeholder="Designation" style="display: none" />
                            <input id="txtReportingHead" type="text" disabled class="form-control" placeholder="Reporting Head" />
                        </div>


                    </div>




                    <div class="row">

                        <div class="col-sm-2  col-xs-4">
                            <label>Temperature IN</label>
                        </div>
                        <div class="col-sm-3 col-xs-8  form-group ">
                            <input id="txtTempIn" type="text" style="width: 60px; text-align: right" class="cText" maxlength="6" placeholder="In Temp." onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" />

                            <input id="txtTempInTime" type="text" style="width: 90px; text-align: right" class="cText" maxlength="6" placeholder="In Temp time" onkeypress="return restrictInput(this, event, integerOnly);" onfocus="this.select();" disabled="disabled" />

                        </div>


                        <div class="col-sm-1">
                        </div>

                        <div class="col-sm-2 col-xs-4">
                            <label>Temperature Out  </label>
                        </div>
                        <div class="col-sm-4 col-xs-8  form-group ">
                            <%-- <input id="txtToDate" type="text" style="width: 90px;" class="cText" readonly placeholder="To Date" />--%>


                            <input id="txtTempOut" type="text" style="width: 60px; text-align: right" class="cText" maxlength="6" placeholder="Out Temp." onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" />


                            <input id="txtTempOutTime" type="text" style="width: 90px; text-align: right" class="cText" maxlength="6" placeholder="Out Temp Time" onkeypress="return restrictInput(this, event, integerOnly);" onclick="this.select();" disabled="disabled" />
                        </div>



                    </div>
                    <div class="row  form-group">


                        <div class="col-sm-5 col-xs-12">
                        </div>

                        <div class="col-sm-5 col-xs-12">
                            <input id="BtnNew" type="button" class="btn btn-round btn-default" value="Refresh" />
                            <input id="BtnSave" type="button" class="btn btn-round btn-default" value="Save" />
                            <input id="BtnView" type="button" style='float: right; display: none;' class="btn btn-round btn-default" value="View" />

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
                            <%--  <input id="BtnNew" type="button" class="btn btn-round btn-default" value="Refresh" />
                            <input id="BtnSave" type="button" class="btn btn-round btn-default" value="Save" />
                            <input id="BtnView" type="button" style='float: right; display: none;' class="btn btn-round btn-default" value="View" />--%>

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
</body>
</html>
