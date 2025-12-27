<%@ Page Title="" Language="C#" MasterPageFile="~/RichaMAster.master" AutoEventWireup="true" CodeFile="VehicleMaster.aspx.cs" Inherits="Vehicle_VehicleMaster" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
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

    </style>
    <script>
        var URL = "VehicleMaster.aspx";


        $(document).ready(function () {

            BindMake();
            BindVEHICLETYPE();
            BindInsuranceCompany();

            $("#btnNew").click(function () {
                New();
            })
            $("#btnSave").click(function () {
                SaveRecord();
            })

            BindVehCategory();
            BindCompany();


            $('#ddlCompany').change(function () {
                var CompanyID = $("#ddlCompany").find("option:selected").val();
                BindPremises(CompanyID, '');
            });

            $('#txtPurchaseDate').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            }).datepicker("setDate", "0");

            $('#txtValidUpTO').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            });

            $('#txtPollution').datepicker({
                changeMonth: true,
                changeYear: true,
                dateFormat: 'dd-M-yy',
            });

            $("#txtAllSearch").keypress(function (event) {
                if (event.keyCode == 13) {
                    EmployeeDetailsGrid();
                }
            });

            $("#txtRegnumber").blur(function (event) {
                GetData($("#txtRegnumber").val());
            });

            $("#txtAllVehicleSearch").keypress(function (event) {
                if (event.keyCode == 13) {
                    VehicleDetailsGrid();
                }
            });
            $("#btnEmpSearch").click(function () {
                $("#divcheckEmpDetails").dialog({
                    width: 1050,
                    height: 450,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 20],
                    title: "Search Employee"
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");

                EmployeeDetailsGrid();
            });

            $("#btnSearch").click(function () {
                $("#divcheckVEHICLE").dialog({
                    width: 1050,
                    height: 450,
                    resizable: false,
                    modal: true,
                    autoOpen: true,
                    position: ['center', 20],
                    title: "Search VEHICLE"
                }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("text-align", "left");

                VehicleDetailsGrid();
            });

            New();
        });

        function New() {
            $("#txtRegnumber").val('');
            $("#ddlMake").val('');
            $("#ddlVehicleType").val('');
            $("#txtInsuranceNo").val('');
            $("#txtValidUpTO").val('');
            $("#txtEmpCode").val('');
            $("#txtEmpName").val('');
            $("#txtDesignation").val('');
            $("#txtPollution").val('');
            $("#ddlInsuranceCompany").val('');
            $("#txtInsuranceAmount").val('');
            $("#txtInsurancePremium").val('');
        }

        function BindVehCategory() {

            $('#ddlVehicleCategory').find("option").remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/VehCategory",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    for (var i in sou) {
                        $("#ddlVehicleCategory").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindCompany() {

            $('#ddlCompany').find("option").remove();

            $.ajax(
            {
                type: "GET",
                url: URL + "/BindCompany",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    for (var i in sou) {
                        $("#ddlCompany").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindPremises(companyid, CompCode) {

            $('#ddlPremises').find("option").remove();


            $.ajax(
            {
                type: "GET",
                url: URL + "/BindPremises",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: { companyid: JSON.stringify(companyid) },
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    for (var i in sou) {
                        if (CompCode == sou[i].DataID)
                            $("#ddlPremises").append("<option value='" + sou[i].DataID + "' Selected='Selected' >" + sou[i].DataValue + "</option>");
                        else
                            $("#ddlPremises").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindMake() {

            $('#ddlMake').find("option").remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindMake",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    for (var i in sou) {
                        $("#ddlMake").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                    $('#ddlMake').editableSelect({
                        effects: 'default', onSelect: function (element) {
                            $("#hdSelectMail").val($(this).val());
                        }
                    });



                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindVEHICLETYPE() {

            $('#ddlVehicleType').find("option").remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindVEHICLETYPE",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    for (var i in sou) {
                        $("#ddlVehicleType").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                    $('#ddlVehicleType').editableSelect({
                        effects: 'default', onSelect: function (element) {
                            $("#hdSelectMail").val($(this).val());
                        }
                    });
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function BindInsuranceCompany() {

            $('#ddlInsuranceCompany').find("option").remove();
            $.ajax(
            {
                type: "GET",
                url: URL + "/BindInsuranceCompany",
                contentType: "application/json; charset=utf-8",
                async: false,
                data: {},
                dataType: "json",
                success: function (response) {

                    var sou = response.d;
                    for (var i in sou) {
                        $("#ddlInsuranceCompany").append("<option value='" + sou[i].DataID + "' >" + sou[i].DataValue + "</option>");
                    }

                    $('#ddlInsuranceCompany').editableSelect({
                        effects: 'default', onSelect: function (element) {
                            $("#hdSelectMail").val($(this).val());
                        }
                    });



                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });

        }

        function EmployeeDetailsGrid() {

            $("#txtAllSearch").focus();
            var datatype = "json";
            var Check = $("#txtAllSearch").val();
            if (Check == "" || Check == "0") {

                datatype = "local";
            }
            var JEmpName = $("#txtAllSearch").val();;
            var JEmployeeStatus = $("#EmployeeStatus").find("option:selected").val();
            var JF_Name = "";
            var JPF_Number = "0";
            var JESI_number = "0";

            var CompID = "0"; //$("#HCompID").val();
            var Premises = ''; //$("#DvPremises").jqxComboBox('val');


            $('#tblempdetails').jqGrid('GridUnload');
            $("#tblempdetails").jqGrid({
                url: URL + "/BindData",
                mtype: 'POST',
                datatype: datatype,
                serializeGridData: function (getData) {
                    return JSON.stringify(getData);
                },
                loadonce: true,
                ajaxGridOptions: { contentType: "application/json" },
                postData: { EmpName: JEmpName, EmployeeStatus: JEmployeeStatus, F_Name: JF_Name, PF_Number: JPF_Number, ESI_number: JESI_number, CompID: CompID, Premises: Premises },
                colNames: ['Location', 'CODE', 'EMPLOYEE', 'EMPCD', 'FATHER NAME', 'ADHAR NO', 'DEPARTMENT', 'DESIGNATION', 'CATEGORY', 'DOB', 'JOINING DT'
                        , 'SALARY'
                        , 'STATUS', 'LEAVING D.', 'UAN#', 'LEAVING R.'
                        , 'ADDRESS', 'PF19_DATE', 'PF3A_DATE', 'PF10_DATE', 'FILENUMBER', '', 'PF', 'ESI', 'Pay Date', 'PF WITHDRAWAL DATE', '', '', ''],
                colModel: [
                            { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 50 },
                            { name: 'CODE', index: 'CODE', align: 'left', width: 50 },
                            { name: 'EMPLOYEE', index: 'EMPLOYEE', align: 'left', width: 130, },
                            { name: 'EMPCD', index: 'EMPCD', align: 'center', width: 100, search: false, hidden: true },
                            { name: 'FATHERNAME', index: 'FATHERNAME', align: 'left', width: 115, },
                            { name: 'Id_Detail', index: 'Id_Detail', align: 'left', width: 105, },
                            { name: 'DEPARTMENT', index: 'DEPARTMENT', align: 'Left', width: 80, },
                            { name: 'DESIGNATION', index: 'DESIGNATION', align: 'left', width: 80, },
                            { name: 'CATEGORY_NAME', index: 'CATEGORY_NAME', align: 'left', width: 50, hidden: true },
                            { name: 'DOB', index: 'DOB', align: 'Left', width: 65, search: false, },
                            { name: 'DOJ', index: 'DOJ', align: 'Left', width: 65, search: false, },
                            { name: 'GS', index: 'GS', align: 'Left', width: 50, search: false, hidden: true },
                            { name: 'STATUS', index: 'STATUS', align: 'Left', width: 50 },
                            { name: 'DOL', index: 'DOL', align: 'Left', width: 65, search: false },
                            { name: 'uan_No', index: 'uan_No', align: 'Left', width: 60, hidden: true },
                            { name: 'LREASON', index: 'LREASON', align: 'Left', width: 65, search: false, hidden: true },
                            { name: 'PERADDRESS', index: 'PERADDRESS', align: 'Left', width: 100, hidden: true },
                            { name: 'PF19_DATE', index: 'PF19_DATE', align: 'Left', width: 60, search: false, hidden: true },
                            { name: 'PF3A_DATE', index: 'PF3A_DATE', align: 'Left', width: 60, search: false, hidden: true },
                            { name: 'PF10_DATE', index: 'PF10_DATE', align: 'Left', width: 60, search: false, hidden: true },
                            { name: 'FILENUMBER', index: 'FILENUMBER', align: 'Left', width: 60, search: false, hidden: true },
                            { name: 'COMPANYID', index: 'COMPANYID', align: 'Left', width: 60, search: false, hidden: true },
                            { name: 'PFNUMBER', index: 'PFNUMBER', align: 'Left', width: 60, hidden: true },
                            { name: 'ESINUMBER', index: 'ESINUMBER', align: 'Left', width: 60, hidden: true },
                            { name: 'PDATE', index: 'PDATE', align: 'Left', width: 60, search: false, hidden: true },
                            { name: 'PF19_DT', index: 'PF19_DT', align: 'Left', width: 60, search: false, hidden: true },

                            { name: 'MobileNo', index: 'MobileNo', align: 'Left', hidden: true },
                            { name: 'MailID', index: 'MailID', align: 'Left', hidden: true },
                            { name: 'Report_To_Name', index: 'Report_To_Name', align: 'Left', hidden: true },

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

                    var COMPANYID = $('#tblempdetails').jqGrid('getCell', rowid, 'COMPANYID');
                    var CODE = $('#tblempdetails').jqGrid('getCell', rowid, 'CODE');
                    var EMPLOYEE = $('#tblempdetails').jqGrid('getCell', rowid, 'EMPLOYEE');
                    var DESIGNATION = $('#tblempdetails').jqGrid('getCell', rowid, 'DESIGNATION');


                    $('#hdEmpCompanyID').val(COMPANYID);
                    $('#txtEmpCode').val(CODE);
                    $('#txtEmpName').val(EMPLOYEE);
                    $('#txtDesignation').val(DESIGNATION);

                    $('#divcheckEmpDetails').dialog("option", "hide", { effect: "size", duration: 1000 }).dialog("close");
                }
            });
            $("#tblempdetails").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });

        }

        function SaveRecord() {

            //if (Code == "") {
            //    alert("Enter Code");
            //    $("#btnSubmit").show();
            //    return;
            //}
            //if (Name == "") {
            //    alert("Enter Name");
            //    $("#btnSubmit").show();
            //    return;
            //}

            var VechicleCategory = $('#ddlVehicleCategory').find("option:selected").val();
            var REGNUMBER = $('#txtRegnumber').val();
            var DATEOFPURCHASE = $('#txtPurchaseDate').val();

            var MAKE = $('#ddlMake').val();
            var VEHICLETYPE = $('#ddlVehicleType').val();
            var FuelType = $('#ddlFuelType').find("option:selected").val();

            var CompanyID = $('#ddlCompany').find("option:selected").val();

            var CompCode = $('#ddlPremises').find("option:selected").val();
            var InsuranceNo = $('#txtInsuranceNo').val();
            var InsuranceDue = $('#txtValidUpTO').val();
            var InsuranceType = $('#ddlInsuranceType').find("option:selected").val();
            var EMPCODE = $('#txtEmpCode').val();
            var EMPCompanyID = $('#hdEmpCompanyID').val();
            var EMPDesig = $('#txtDesignation').val();
            var Pollution = $('#txtPollution').val();
            var InsuranceCompany = $('#ddlInsuranceCompany').val();

            var InsuranceAmount = $("#txtInsuranceAmount").val();
            var InsurancePremium = $("#txtInsurancePremium").val();

            if (REGNUMBER == "") { alert("Enter Reg. Number"); $("#btnSubmit").show(); return; }
            if (MAKE == "") { alert("Enter MAKE"); $("#btnSubmit").show(); return; }
            if (VEHICLETYPE == "") { alert("Enter VEHICLETYPE"); $("#btnSubmit").show(); return; }
            if (CompCode == "") { alert("Enter Premises"); $("#btnSubmit").show(); return; }
            if (EMPCODE == "") { alert("Enter Employee Code"); $("#btnSubmit").show(); return; }

            $.ajax({
                type: 'POST',
                url: URL + "/SaveRecord",
                data: "{VechicleCategory:" + JSON.stringify(VechicleCategory) + ",REGNUMBER:" + JSON.stringify(REGNUMBER) + ",DATEOFPURCHASE:" + JSON.stringify(DATEOFPURCHASE) +
                     ",MAKE:" + JSON.stringify(MAKE) + ",VEHICLETYPE:" + JSON.stringify(VEHICLETYPE) + ",FuelType:" + JSON.stringify(FuelType) + ",CompanyID:" + JSON.stringify(CompanyID) +
                     ",CompCode:" + JSON.stringify(CompCode) + ",InsuranceNo:" + JSON.stringify(InsuranceNo)
                     + ",InsuranceDue:" + JSON.stringify(InsuranceDue) + ",InsuranceType:" + JSON.stringify(InsuranceType)
                     + ",EMPCODE:" + JSON.stringify(EMPCODE) + ",EMPCompanyID:" + JSON.stringify(EMPCompanyID) + ",EMPDesig:" + JSON.stringify(EMPDesig)
                     + ",Pollution:" + JSON.stringify(Pollution) + ",InsuranceCompany:" + JSON.stringify(InsuranceCompany)
                     + ",InsuranceAmount:" + JSON.stringify(InsuranceAmount) + ",InsurancePremium:" + JSON.stringify(InsurancePremium) + "}",
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                success: function (response) {

                    if (parseInt(response.d) > 0) {
                        alert('Record Saved successfully ! ');

                        // window.open("Thanks.aspx", "_self");
                    }
                    $("#btnSubmit").show();
                }
            });
            $("#btnSubmit").show();
        }

        function VehicleDetailsGrid() {

            $("#txtAllVehicleSearch").focus();
            var datatype = "json";
            var Check = $("#txtAllVehicleSearch").val();
            //if (Check == "" || Check == "0") {
            //    datatype = "local";
            //}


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
                colNames: ['VechicleCategory', 'REGNUMBER', 'EMPCODE', 'EMPL Name', 'DATEOFPURCHASE', 'MAKE', 'VEHICLETYPE', 'InsuranceNo', 'InsuranceDue', 'InsuranceType'],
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
                            { name: 'InsuranceType', index: 'InsuranceType', align: 'left', width: 80, }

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
                    //var CODE = $('#tblempdetails').jqGrid('getCell', rowid, 'CODE');
                    //var EMPLOYEE = $('#tblempdetails').jqGrid('getCell', rowid, 'EMPLOYEE');
                    var REGNUMBER = $('#tblVehicledetails').jqGrid('getCell', rowid, 'REGNUMBER');

                    GetData(REGNUMBER);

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
                        $("#txtInsuranceAmount").val(this.InsurancePremium);
                        $("#txtInsurancePremium").val(this.InsuranceAmount);

                    });

                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }


    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
         <div id="app" style="text-align: left;" >
            <input id="hdFeedbackType" type="hidden" value="2" />
            <div class="main-content container-fluid" style="max-width: 2000px;">
                <section id="basic-horizontal-layouts" class="basic-choices">
                    <input id="hdSelectMail" type="hidden" />
                    <div class="row match-height">
                        <div class="col-md-12 col-12">
                            <div class="card">
                                <div class="card-header">
                                    <h4 class="card-title" id="HTitle">VEHICLE MASTER</h4>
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
                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>VEHICLE CATEGORY</label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select" id="ddlVehicleCategory">
                                                        </select>
                                                    </div>
                                                </div>
                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>Reg. Number</label>
                                                </div>
                                                <div class="col-md-2 col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <input type="text" id="txtRegnumber" class="form-control text-uppercase" name="email-id" placeholder="HRXXXXXXXX" />
                                                    </div>
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>Purchase Date</label>
                                                </div>
                                                <div class="col-md-2 col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <input type="text" id="txtPurchaseDate" class="form-control" name="email-id" placeholder="Purchase Date" />
                                                    </div>
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>MAKE</label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select text-uppercase" id="ddlMake">
                                                        </select>
                                                    </div>
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>Vehicle Type</label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select text-uppercase" id="ddlVehicleType">
                                                        </select>
                                                    </div>
                                                </div>



                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>FUEL TYPE</label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select" id="ddlFuelType">
                                                            <option value="Petrol">Petrol</option>
                                                            <option value="Diesel">Diesel</option>
                                                            <option value="C.N.G">C.N.G</option>
                                                        </select>
                                                    </div>
                                                </div>





                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>Company</label>
                                                </div>
                                                <div class="col-md-4 col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select" id="ddlCompany">
                                                        </select>
                                                    </div>
                                                </div>
                                                <div class="col-md-2  col-sm-12 cust">
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>Premises</label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select" id="ddlPremises">
                                                        </select>
                                                    </div>
                                                </div>


                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Insurance No.
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtInsuranceNo" class="form-control" placeholder="Insurance No." />
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Vaild UPTO
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtValidUpTO" class="form-control" placeholder="Valid UPTO" />
                                                </div>

                                                <div class="col-md-4 col-sm-12 form-group cust">
                                                </div>


                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Insurance Premium
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtInsurancePremium" style="text-align: right;" class="form-control" placeholder="" />
                                                </div>
                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Insured Value
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtInsuranceAmount" style="text-align: right;" class="form-control" placeholder="IDV" />
                                                </div>
                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Pollution Valid UPTO
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtPollution" class="form-control" placeholder="Pollution Valid UPTO" />
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Insurance Company / Type                                                      
                                                    </label>
                                                </div>

                                                <div class="col-md-4  col-sm-12 cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select text-uppercase" id="ddlInsuranceCompany">
                                                        </select>
                                                    </div>
                                                </div>


                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <div class="form-check" style="padding-left: 0em;">
                                                        <select class="choices form-select" id="ddlInsuranceType">
                                                            <option value=""></option>
                                                            <option value="Comprehensive">Comprehensive</option>
                                                            <option value="Third party">Third party</option>
                                                            <option value="Zero dep">Zero dep</option>
                                                        </select>
                                                    </div>
                                                </div>
                                                <div class="col-md-4 col-sm-12 cust">
                                                </div>

                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Employee Code
                                                    </label>
                                                    <input id="btnEmpSearch" type="button" class="btn btn-primary me-1 mb-1" style="width: 25px; height: 25px; padding: 0px;" value=".." />
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtEmpCode" class="form-control" placeholder="CODE" disabled="disabled" />
                                                    <input type="hidden" id="hdEmpCompanyID" />
                                                </div>
                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Employee Name
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtEmpName" class="form-control" placeholder="Name" disabled="disabled" />
                                                </div>


                                                <div class="col-md-2  col-sm-12 cust">
                                                    <label>
                                                        Designation
                                                    </label>
                                                </div>
                                                <div class="col-md-2  col-sm-12 form-group cust">
                                                    <input type="text" id="txtDesignation" class="form-control" placeholder="Designation" disabled="disabled" />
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


            <div id="divcheckEmpDetails" style="display: none">
                <fieldset class="scheduler-border" style="width: 966px; border: 1px solid #d4dfe7;">
                    <table style="width: 960px">
                        <tr>
                            <td colspan="3">
                                <select id="EmployeeStatus" style="width: 60px; height: 29px; font-size: 12px">
                                    <option value="1">Active</option>
                                    <option value="0">De-Active</option>
                                    <option value="2">Both</option>
                                </select>
                                <input class="EmptxtmasterE" id="txtAllSearch"
                                    style="width: 875px; padding: 5px; text-transform: uppercase; font-size: 12px;" placeholder="Search" />
                            </td>
                        </tr>
                    </table>
                </fieldset>
                <table id="tblempdetails"></table>
                <div id="DvConfirm">
                    <label id="LblMessage"></label>
                </div>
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

