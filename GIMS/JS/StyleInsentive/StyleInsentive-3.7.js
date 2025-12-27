var URL = "StyleInsentive.aspx";
var CheckAddEdit = 1; // 1 for New - 2 for Edit
var CheckExc = 1;



$(document).ready(function () {
    BindPremise();
    var currentTime = new Date();
    // First Date Of the month 
    var startDateFrom = new Date(currentTime.getFullYear(), currentTime.getMonth(), 1);
    // Last Date Of the Month 
    //r startDateTo = new Date(currentTime.getFullYear(), currentTime.getMonth(), 0);
    var startDateTo = new Date();
    $('#TxtTDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", startDateTo);

    //$('#TxtFDate').datepicker({
    //    dateFormat: 'dd-M-yy',
    //}).datepicker("setDate", startDateFrom);

    $("#BtnAddNew").removeClass('Show');
    $("#BtnAddNew").addClass('Hide');
    $("#BtnConfirm").removeClass('Show');
    $("#BtnConfirm").addClass('Hide');

    $("#BtnEdit").removeClass('Show');
    $("#BtnEdit").addClass('Hide');

    $("#BtnExport").addClass('Hide');

    $("#BtnView").click(function () {

        if (CheckAddEdit == 0)
            CheckExc = 0;

        if (CheckExc == 1) {
            if ($("#TxtFDate").val() == "") {
                alert('Enter From Date');

                return;
            }
            if ($("#TxtTDate").val() == "") {
                alert('Enter To Date');
                return;
            }
            var Check = CheckDuplicateFYData();
            var number = Check.replace(/[^0-9]/g, '')
            if (number != 0) {
                alert('Record already Exist');
                return;
            }
        }

        BindGrid(CheckExc);
        $("#BtnView").removeClass('ButtonChange');
        $("#BtnView").addClass('ButtonNormal');

    });

    $("#BtnOpen").click(function () {

        $('#AllfuntionJqGrid').jqGrid('clearGridData');
        $("#TdTMain").addClass('Hide');
        $("#TdFMain").addClass('Hide');
        $("#TdTHead").addClass('Hide');
        $("#TdFHead").addClass('Hide');
        $("#BtnConfirm").addClass('Hide');

        $("#TdGetMain").removeClass('Hide');

        $("#BtnSave").removeClass('Show');
        $("#BtnSave").addClass('Hide');

        $("#BtnExport").removeClass('Hide');
        $("#BtnExport").addClass('Show');

        $("#BtnOpen").removeClass('Show');
        $("#BtnOpen").addClass('Hide');


        $("#BtnAddNew").addClass('Show');
        $("#BtnAddNew").removeClass('Hide');

        $("#BtnEdit").removeClass('Hide');
        $("#BtnEdit").removeClass('Show');
        GetlastDate();
        BindFinalInsentiveFY();
        CheckAddEdit = 0;
    });
    $("#BtnAddNew").click(function () {

        $("#BtnConfirm").removeClass('Show');
        $("#BtnConfirm").addClass('Hide');
        $("#BtnEdit").removeClass('Show');
        $("#BtnEdit").addClass('Hide');

        $('#DDLFYData').val(0);
        $("#TdTMain").removeClass('Hide');
        $("#TdFMain").removeClass('Hide');

        $("#TdTHead").removeClass('Hide');
        $("#TdFHead").removeClass('Hide');
        $("#TdGetMain").addClass('Hide');

        $("#BtnSave").removeClass('Hide');
        $("#BtnSave").addClass('Show');

        $("#BtnExport").removeClass('Show');
        $("#BtnExport").addClass('Hide');

        $("#BtnOpen").removeClass('Hide');
        $("#BtnOpen").addClass('Show');

        $("#BtnAddNew").addClass('Hide');
        $("#BtnAddNew").removeClass('Show');
        CheckAddEdit = 1;
        CheckExc = 1;
        $('#AllfuntionJqGrid').jqGrid('GridUnload');

    });

    $("#BtnSave").click(function () {
        $("#BtnSave").addClass('Hide');
        SaveStyleIncentive();
    });
    $("#BtnConfirm").click(function () {

        Confirm();
    });

    $("#BtnMCSave").click(function () {

        var FinalDataID = $("#DDLFYData").find("option:selected").val();
        var Line_no = $("#DllLineNo").find("option:selected").val();
        var Mech_Code = $("#DllMCName").find("option:selected").text();
        var Mech_Name = $("#DllMCName").find("option:selected").val();


        $.ajax({
            type: 'POST',
            url: URL + "/SaveMechanic",
            data: "{UniQID:" + JSON.stringify(FinalDataID) + ",Line_no:" + JSON.stringify(Line_no) + ",Mech_Code:" + JSON.stringify(Mech_Code) + ",Mech_Name:" + JSON.stringify(Mech_Name) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {
                alert("Record Updated");
                BindMechanicGrid(FinalDataID);
            }
        });


    });

    $("#BtnMCAdd").click(function () {
        $("#LblDesignation").text("M/C MECHANIC");


        $("#DVSuperWiseR").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 220,
            width: 400,
            title: "Add SUPERVISOR"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

        $("#DVSuperWiseR").dialog('option', 'title', "Add " + $("#LblDesignation").text());
    });

    $("#ADetailExcel").click(function () {
        var FinalDataID = $("#DDLFYData").find("option:selected").val();
        if (typeof FinalDataID === "undefined" || FinalDataID == "0") {
            alert("Data not found to Export !please save data first ");
            FinalDataID = 0;
            return;
        }

        ExportExcel(FinalDataID, 0);

    });
    $("#AGroupExcel").click(function () {
        var FinalDataID = $("#DDLFYData").find("option:selected").val();
        if (typeof FinalDataID === "undefined" || FinalDataID == "0") {
            alert("Data not found to Export !please save data first ");
            FinalDataID = 0;
            return;
        }

        ExportExcel(FinalDataID, 1);

    });
    $("#DDLPremises").change(function () {
        $("#BtnView").removeClass('ButtonNormal');
        $("#BtnView").addClass('ButtonChange');
        GetlastDate();

        BindFinalInsentiveFY();
        $("#btnSaveIncentive").show();
    });
    $("#DDLFYData").change(function () {
        $("#BtnView").removeClass('ButtonNormal');
        $("#BtnView").addClass('ButtonChange');
    });
    $("#TxtFDate").change(function () {
        $("#BtnView").removeClass('ButtonNormal');
        $("#BtnView").addClass('ButtonChange');
    });
    $("#TxtTDate").change(function () {
        $("#BtnView").removeClass('ButtonNormal');
        $("#BtnView").addClass('ButtonChange');
    });
    $("#BtnExport").hover(function () {
        $("#DvShowList").slideDown();

    });
    $("#DvShowList").mouseleave(function () {
        $("#DvShowList").slideUp();
    });
    $("#BtnSearch").click(function () {
        FindUserDetail();
    });
    $('#TxtEmpCode').keyup(function (e) {
        if (e.keyCode == 13) {
            FindUserDetail();
        }
    });
    $('#TxtEmpCode').blur(function () {
        FindUserDetail();
    });
    $("#BtnEmplSave").click(function () {
        SaveSuperWiserDetail();
    });
    $("#BtnEdit").click(function () {
        BindIncentiveEmployee();
        PopupFloorEnSupervi();
        $("#btnSaveIncentive").css('color', 'white')
    })
    $("#btnSaveIncentive").click(function () {

        InsertDataIncentive();
    })
    $("#btnTransferIncentive").click(function () {
        //SaveTransferIncentive();
    })

    /// $("#btnTransferIncentive").show();
});

function BindPremise() {
    $('#DDLPremises').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLPremises').append($("<option></option>").attr("value", this.CompCode).text(this.N_CompCode));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindGrid() {

    var Compcode = $("#DDLPremises").find("option:selected").val();
    var FinalDataID = $("#DDLFYData").find("option:selected").val();
    if (CheckExc == 1)
        FinalDataID = 0;
    var FDate = $("#TxtFDate").val();
    var TDate = $("#TxtTDate").val();
    if (typeof FinalDataID === "undefined") {
        FinalDataID = 0;
    }


    $('#AllfuntionJqGrid').jqGrid('GridUnload')
    $("#AllfuntionJqGrid").jqGrid({
        url: URL + "/BindIncentiveGrid",
        datatype: 'json',
        mtype: 'POST',
        serializeGridData: function (postData) {
            return JSON.stringify(postData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { compcode: Compcode, FromDate: FDate, ToDate: TDate, FinalDataID: FinalDataID },
        loadonce: true,
        colNames: ['', '', 'Line No', 'Style No', 'Style No', 'Group Style','SMV', 'Plan Qty', 'Qty Made', 'Plan Hrs', 'Actual Hrs'
            , 'Eff %', 'Incentive', 'Start', 'Complete', 'Status'
            , '<a href="javascript:void(0);" onclick="AddSuperwiser(0)" >Floor Incharge</a><br/><img src="/images/Row_Add.png" class="imgClass" onclick="AddSuperwiser(0)" />'
            , '<a href="javascript:void(0);" onclick="AddSuperwiser(1)" >Supervisor</a> <br/><img src="/images/Row_Add.png" class="imgClass" onclick="AddSuperwiser(1)" />'
            , '<a href="javascript:void(0);" onclick="AddSuperwiser(2)" >QC</a>  <br/><img src="/images/Row_Add.png" class="imgClass" onclick="AddSuperwiser(2)" />'
            , '<a href="javascript:void(0);" onclick="AddSuperwiser(3)" >QA</a> <br/><img src="/images/Row_Add.png" class="imgClass" onclick="AddSuperwiser(3)" />'
            , '<a href="javascript:void(0);" onclick="AddSuperwiser(4)" >M/C MECHANIC</a> <br/><img src="/images/Row_Add.png" class="imgClass" onclick="AddSuperwiser(4)" />'
            , 'Amount', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [

                     {
                         name: 'Check_Box', index: 'Check_Box', editable: false, search: false, width: 20, align: 'center', resizable: false, edittype: 'checkbox',
                         formatoptions: { disabled: false }, editoptions: { value: "True:False" }, formatter: checkboxFormatter, sortable: false, hidden: true
                     },
                    { name: 'Unit', index: 'Unit', align: 'left', hidden: true },
                    { name: 'lineNo', index: 'lineNo', width: 30, align: 'left', },
                    { name: 'STYLENO', index: 'STYLENO', align: 'left', hidden: true },
                    { name: 'Main_Styleno', index: 'Main_Styleno', width: 80, align: 'left', formatter: LblMainStyle },
                    { name: 'GroupStyleNo', index: 'GroupStyleNo', width: 80, align: 'center', formatter: DDLGroupStyle },
                    { name: 'SMV', index: 'PlanHrs', width: 40, align: 'right', },
                    { name: 'PlanQty', index: 'PlanQty', width: 30, align: 'right', formatter: lblPlanQty },
                    { name: 'Qty_Made', index: 'Qty_Made', width: 40, align: 'right', formatter: LnkOpenPOpup },
                    { name: 'PlanHrs', index: 'PlanHrs', width: 40, align: 'right', },
                    { name: 'ActualHrs', index: 'ActualHrs', width: 40, align: 'right' },
                    { name: 'Eff', index: 'Eff', width: 35, align: 'right', formatter: LinkEffPopup },
                    { name: 'incentive', index: 'incentive', width: 55, align: 'center', formatter: DDlIncentive },

                    { name: 'Prod_Start_dt', index: 'Prod_Start_dt', width: 75, align: 'left' },
                    { name: 'Prod_End_dt', index: 'Prod_End_dt', width: 75, align: 'left' },
                    { name: 'StyleStatus', index: 'StyleStatus', width: 80, align: 'center', formatter: DDlStyleStatus },

                    { name: 'FlCardno', index: 'Cardno', width: 110, align: 'center', formatter: DDlFlName },
                    //{ name: 'FloorInChName', index: 'Name', width: 80, align: 'left', formatter: lblFlCardno },

                    { name: 'SupCardno', index: 'Cardno', width: 110, align: 'center', formatter: DDlSupName },
                    //{ name: 'SupName', index: 'Name', width: 80, align: 'left', formatter: lblSupCardno },

                    { name: 'QcCardno', index: 'Cardno', width: 110, align: 'center', formatter: DDlQcName },
                    //{ name: 'QcName', index: 'Name', width: 80, align: 'left', formatter: lblQcCardno },

                    { name: 'QACardno', index: 'Cardno', width: 110, align: 'center', formatter: DDlQAName },
                    //{ name: 'QAName', index: 'Name', width: 80, align: 'left', formatter: lblQACardno },

                    { name: 'MCCardno', index: 'Cardno', width: 90, align: 'center', formatter: DDlMCName },

                    { name: 'Amount', index: 'Amount', align: 'right', hidden: true },
                    { name: 'CompCode', index: 'CompCode', align: 'left', hidden: true, },
                    { name: 'keyNo', index: 'keyNo', align: 'left', hidden: true, },
                    { name: 'LineID', index: 'LineID', align: 'left', hidden: true, },
                    { name: 'STYLEID', index: 'STYLEID', align: 'left', hidden: true, },
                    { name: 'Floor_InchargeName', index: 'Floor_InchargeName', align: 'left', hidden: true, },
                    { name: 'Superviser_Name', index: 'Superviser_Name', align: 'left', hidden: true, },
                    { name: 'QC_Name', index: 'QC_Name', align: 'left', hidden: true, },
                    { name: 'QA_Name', index: 'QA_Name', align: 'left', hidden: true, },
                    { name: 'MC_Name', index: 'MC_Name', align: 'left', hidden: true, },
                    { name: 'FromDT', index: 'FromDT', align: 'left', hidden: true, },
                    { name: 'ToDT', index: 'ToDT', align: 'left', hidden: true, },
                    { name: 'AllRelatedStyle', index: 'AllRelatedStyle', align: 'left', hidden: true, },
                    { name: 'Incentive', index: 'Incentive', align: 'left', hidden: true, },
                    { name: 'Status', index: 'Status', align: 'left', hidden: true, },
                    { name: 'UniQueID', index: 'UniQueID', align: 'left', hidden: true, },
                    { name: 'CumPlanhr', index: 'CumPlanhr', align: 'left', hidden: true, },
                    { name: 'MailFlag', index: 'MailFlag', align: 'left', hidden: true, },
                    { name: 'GroupStyle', index: 'GroupStyle', align: 'left', hidden: true, },
                    { name: 'Floor_InchargeCardNo', index: 'Floor_InchargeCode', align: 'left', hidden: true, },
                    { name: 'Superviser_CardNo', index: 'Superviser_Code', align: 'left', hidden: true, },
                    { name: 'QC_CardNo', index: 'QC_Code', align: 'left', hidden: true, },
                    { name: 'QA_CardNo', index: 'QA_Code', align: 'left', hidden: true, },
        ],
        pager: '#Pagging',
        rowNum: 1000,
        height: 400,
        width: 1300,
        rowList: [1000, 2000, 3000],
        viewrecords: true,
        gridview: true,
        multiselect: false,
        footerrow: true,
        ignoreCase: true,
        multiSearch: true,
        sortorder: 'desc',
        shrinkToFit: false,
        headertitles: true,
        scrollOffset: 0,
        cmTemplate: { sortable: false },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
            //   id: "0"
        },

        loadComplete: function () {

            var idDetails = jQuery("#AllfuntionJqGrid").getDataIDs();
            var FromDT = $('#AllfuntionJqGrid').jqGrid('getCell', 1, 'FromDT');
            var ToDT = $('#AllfuntionJqGrid').jqGrid('getCell', 1, 'ToDT');
            BindFloorIncharge(FromDT, ToDT);
            BindSUPERVISOR(FromDT, ToDT);
            BindQC(FromDT, ToDT);
            BindCQA(FromDT, ToDT);
            BindCMC(FromDT, ToDT);
            var Arrindex = 0;
            var lblsumProd = 0;
            var lblsumPlan = 0;
            var lblsumAmt = 0;
            var OldLine = "";

            for (var j = 0; j < idDetails.length; j++) {
                CurrRow = j + 1;
                var FinchargeName = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Floor_InchargeName');
                var Superviser_Name = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Superviser_Name');
                var QC_Name = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'QC_Name');
                var QA_Name = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'QA_Name');

                var MC_Name = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'MC_Name');

                var Status = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Status');
                var lineNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'lineNo');
                var keyNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'keyNo');

                var MainStyle = $("#lblMainStyle_" + CurrRow).text();
                var styleGrp = "<option value='" + keyNo + "'>" + MainStyle + "</option>";
                $("." + lineNo).append(styleGrp);

                $('#lblFlCardno_' + CurrRow).text(FinchargeName);
                $("#lblFlCardno_" + CurrRow).attr("title", FinchargeName);
                $('#lblSupCardno_' + CurrRow).text(Superviser_Name);
                $("#lblSupCardno_" + CurrRow).attr("title", Superviser_Name);
                $('#lblQcCardno_' + CurrRow).text(QC_Name);
                $("#lblQcCardno_" + CurrRow).attr("title", QC_Name);
                $('#lblQACardno_' + CurrRow).text(QA_Name);
                $("#lblQACardno_" + CurrRow).attr("title", QA_Name);

                $('#lblMCCardno_' + CurrRow).text(MC_Name);
                $("#lblMCCardno_" + CurrRow).attr("title", MC_Name);

                $("#BtnConfirm").removeClass('Show');
                $("#BtnConfirm").addClass('Hide');

                if ($('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'MailFlag') == "" && CheckExc == 0) {

                    $("#BtnConfirm").removeClass('Hide');
                    $("#BtnConfirm").addClass('Show');

                    $("#btnSaveIncentive").removeClass('Hide');
                    $("#btnSaveIncentive").addClass('Show');

                }
                else {
                    $("#btnSaveIncentive").removeClass('Show');
                    $("#btnSaveIncentive").addClass('Hide');

                }

                if (FinalDataID == 0) {
                    var FIncharge = $('#DllFlorInch_' + CurrRow).find("option:selected").val();
                    $('#DllFlorInch_' + CurrRow).attr("title", FIncharge);

                    var SuperViser = $('#DllSupName_' + CurrRow).find("option:selected").val();
                    $('#DllSupName_' + CurrRow).attr("title", SuperViser);

                    var QcCardno = $('#DllQcName_' + CurrRow).find("option:selected").val();
                    $('#DllQcName_' + CurrRow).attr("title", QcCardno);

                    var QAName = $('#DllQAName_' + CurrRow).find("option:selected").val();
                    $('#DllQAName_' + CurrRow).attr("title", QAName);

                    var MCName = $('#DllMCName_' + CurrRow).find("option:selected").val();
                    $('#DllMCName_' + CurrRow).attr("title", MC_Name);

                }

                var Floor_InchargeCardNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Floor_InchargeCardNo');
                var Superviser_CardNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Superviser_CardNo');
                var QC_CardNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'QC_CardNo');
                var QA_CardNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'QA_CardNo');

                if (FinchargeName != "") {
                    //  $('#DllFlorInch_' + CurrRow).text(Floor_InchargeCardNo).attr("selected", "selected");

                    $('#DllFlorInch_' + CurrRow + ' option').filter(function () {
                        //alert(this.text);
                        return this.text == Floor_InchargeCardNo;
                    }).attr('selected', true);

                    $('#DllFlorInch_' + CurrRow).attr("title", FinchargeName);
                }

                if (Superviser_Name != "") {
                    // $('#DllSupName_' + CurrRow).val(Superviser_Name).attr("selected", "selected");
                    $('#DllSupName_' + CurrRow + ' option').filter(function () {
                        return this.text == Superviser_CardNo;
                    }).attr('selected', true);
                    $('#DllSupName_' + CurrRow).attr("title", Superviser_Name);
                }

                if (QC_Name != "") {
                    // $('#DllQcName_' + CurrRow).val(QC_Name).attr("selected", "selected");
                    $('#DllQcName_' + CurrRow + ' option').filter(function () {
                        return this.text == QC_CardNo;
                    }).attr('selected', true);
                    $('#DllQcName_' + CurrRow).attr("title", QC_Name);
                }

                if (QA_Name != "") {
                    //$('#DllQAName_' + CurrRow).val(QA_Name).attr("selected", "selected");
                    $('#DllQAName_' + CurrRow + ' option').filter(function () {
                        return this.text == QA_CardNo;
                    }).attr('selected', true);
                    $('#DllQAName_' + CurrRow).attr("title", QA_Name);
                }

                if (MC_Name != "") {
                    $('#DllMCName_' + CurrRow).val(MC_Name).attr("selected", "selected");
                    $('#DllMCName_' + CurrRow).attr("title", MC_Name);
                }

                lblsumPlan += parseFloat($('#lblConvRate_' + CurrRow).text());
                lblsumProd += parseFloat($('#lblQtyTobeMade_' + CurrRow).text());
                lblsumAmt += parseFloat($('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Amount'));
            }

            var LNo = "";
            $('#DllLineNo').find('option').remove();
            for (var j = 0; j < idDetails.length; j++) {
                var CurrRow = j + 1;
                var GroupStyle = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'GroupStyle');
                var lineNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'lineNo');

                if (LNo != lineNo) {
                    LNo = lineNo;
                    $('#DllLineNo').append($("<option></option>").attr("value", lineNo.toUpperCase()).text(lineNo.toUpperCase()));
                }


                $("#DDLgroupStyleNo-" + CurrRow + " option").each(function () {
                    if ($(this).text() == GroupStyle) {
                        $(this).attr("selected", "selected");
                        return;
                    }
                });


            }

            var $self = $(this)
            $self.jqGrid("footerData", "set", {
                PlanQty: "<label  class='lblFooterBug'>" + lblsumPlan + "</label>", Qty_Made: "<label  class='lblFooterBug'>" + lblsumProd + "</label>",
                Eff: "<label  class='lblFooterBug'>" + ((lblsumProd / lblsumPlan) * 100).toFixed(1) + "</label>",
                Amount: "<label  class='lblFooterBug'>" + lblsumAmt + "</label>"
            });
        },
    });

    $("#AllfuntionJqGrid").jqGrid("setGroupHeaders", {
        useColSpanStyle: true,
        groupHeaders: [{
            startColumnName: "Prod_Start_dt",
            numberOfColumns: 2,
            titleText:
                '<table style="border-spacing:0px;">' +
                '<tr>' +
                    '<td id="h0">Production Date</td>' +
                   // '<td id="h1">Floor Incharge</td>' +
                    //'<td id="h2">Superviser</td>' +
                    // '<td id="h3">QC</td>' +
                    //  '<td id="h4">QA</td>' +
                '</tr>' +
                '</table>',
        }]
    });

    BindMechanicGrid(FinalDataID);

    $("#h0").css({
        width: "170px",
        //borderRightWidth: "1px",
        //borderRightColor: "#c5dbec", // the color from jQuery UI which you use
        //borderRightStyle: "solid",
        //padding: "4px 0 4px 0"
    });
    $("#h1").css({
        width: "170px",
        borderRightWidth: "1px",
        borderRightColor: "#c5dbec", // the color from jQuery UI which you use
        borderRightStyle: "solid",
        padding: "4px 0 4px 0"
    });
    $("#h2").css({
        width: "170px",
        borderRightWidth: "1px",
        borderRightColor: "#c5dbec", // the color from jQuery UI which you use
        borderRightStyle: "solid",
        padding: "4px 0 4px 0"
    });
    $("#h3").css({
        width: "170px",
        borderRightWidth: "1px",
        borderRightColor: "#c5dbec", // the color from jQuery UI which you use
        borderRightStyle: "solid",
        padding: "4px 0 4px 0"
    });
    $("#h4").css({
        width: "169px",
        borderRightWidth: "1px",
        borderRightColor: "#c5dbec", // the color from jQuery UI which you use
        borderRightStyle: "solid",
        padding: "4px 0 4px 0"
    });
}

function BindMechanicGrid(FinalDataID) {


    $('#JqGrid_Mechanic').jqGrid('GridUnload')
    $("#JqGrid_Mechanic").jqGrid({
        url: URL + "/BindMechanicGrid",
        datatype: 'json',
        mtype: 'POST',
        serializeGridData: function (postData) {
            return JSON.stringify(postData);
        },
        ajaxGridOptions: { contentType: "application/json" },

        postData: { UniqueID: FinalDataID },

        loadonce: true,
        colNames: ['Line No', 'Code', 'Name', 'Amt', '', ''],

        colModel: [
                    { name: 'Line_No', index: 'Line_No', align: 'left', width: 100, formatter: LBLLineAmt },
                    { name: 'Mech_Code', index: 'Mech_Code', width: 100, align: 'left' },
                    { name: 'Mech_name', index: 'Mech_name', width: 200, align: 'left' },
                    { name: 'Mech_Amt', index: 'Mech_Amt', width: 60, align: 'right', },
                    { name: 'UniQueID', index: 'UniQueID', align: 'left', hidden: true, },
                    { name: 'Delete', index: 'Delete', align: 'left', width: 30, formatter: LBLDel_mech }
        ],
        pager: '#Pagging_Mechanic',
        rowNum: 1000,
        height: 250,
        width: 550,
        rowList: [1000, 2000, 3000],
        viewrecords: true,
        gridview: true,
        multiselect: false,
        footerrow: true,
        ignoreCase: true,
        multiSearch: true,
        sortorder: 'desc',
        shrinkToFit: false,
        headertitles: true,
        scrollOffset: 0,
        cmTemplate: { sortable: false },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
            //   id: "0"
        },

        loadComplete: function () {

        },
    });
}

function LBLLineAmt(cellvalue, options, rowObject) {

    var str = '';
    str = '  <span><Label style="font-size: 9px;" id="lblLine_' + options.rowId + '">' + rowObject.Line_No + '</Label> / ' + rowObject.LineAmt + '</span> ';
    return str;
}

function LBLDel_mech(cellvalue, options, rowObject) {
    var str = '';
    if (rowObject.UpChk == "0") {
        $("#BtnMCSave").removeClass('Hide');
        str = '<a href="javascript:void(0)" onclick="POP_DeleteMerch(' + rowObject.MID + ');"><img src="../../../images/Delete.png"  style="width:15px" /></a>';
    }
    else {
        $("#BtnMCSave").addClass('Hide');
    }
    return str;
}


function checkboxFormatter(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="ChkSelect' + options.rowId + '"  class="check" name="checkboxIsCC" >';
}

function LblMainStyle(cellvalue, options, rowObject) {
    var GetAllStyle = rowObject.AllRelatedStyle;
    var CountStyle = GetAllStyle.split(",");
    if (CountStyle.length > 1)
        return '<lable id="lblMainStyle_' + options.rowId + '" title="' + GetAllStyle + '" style="Color:red">' + cellvalue + '</lable>';
    else
        return '<lable id="lblMainStyle_' + options.rowId + '" title="' + GetAllStyle + '">' + cellvalue + '</lable>';

}
//Floor Incharge
function lblPlanQty(cellvalue, options, rowObject) {

    return '<a href="javascript:void(0)" onclick="PlanQtyOpenPop(' + options.rowId + ');"> <lable id="lblConvRate_' + options.rowId + '">' + cellvalue + '</lable></a>';
}
//Floor Incharge
function LnkOpenPOpup(cellvalue, options, rowObject) {

    return '<a href="javascript:void(0)" onclick="OpenPop(' + options.rowId + ');"> <lable id="lblQtyTobeMade_' + options.rowId + '">' + cellvalue + '</lable></a>';
}
function LinkEffPopup(cellvalue, options, rowObject) {

    if (options.rowId != '')
        return '<a href="javascript:void(0)" onclick="EffPopup(' + options.rowId + ');"><lable id="lblEff_' + options.rowId + '">' + cellvalue + '</lable></a>';
    else
        return '<a href="javascript:void(0)"><lable id="lblEff_' + options.rowId + '">' + cellvalue + '</lable></a>';

}
//Floor Incharge
function DDlFlName(cellvalue, options, rowObject) {

    var str = ' <span style="width:50px"> <select id="DllFlorInch_' + options.rowId + '" ';
    str += 'class="DllFlorInch" onchange="CallFloor(this,' + options.rowId + ');"></select> ';

    str += '<Label style="font-size: 9px;" id="lblFlorInch_' + options.rowId + '" >' + rowObject.Floor_Amt + '</Label>  </span> ';

    return str;

    // return ' <select id="DllFlorInch_' + options.rowId + '" class="DllFlorInch" onchange="CallFloor(this,' + options.rowId + ');"></select><Label>' + rowObject.Floor_Amt + '</Label>';
}
//Floor Incharge
function lblFlCardno(cellvalue, options, rowObject) {

    return '<lable id="lblFlCardno_' + options.rowId + '">0</lable>';
}
//Surevisior
function DDlSupName(cellvalue, options, rowObject) {

    var str = ' <span style="width:50px"><select id="DllSupName_' + options.rowId + '" class="DllSupName" onchange="CallSuperWiser(this,' + options.rowId + ');"></select></span>';
    str += '  <span><Label style="font-size: 9px;" id="lblSupName_' + options.rowId + '" >' + rowObject.Superviser_Amt + '</Label></span> ';
    return str;

    //return '<select id="DllSupName_' + options.rowId + '" class="DllSupName" onchange="CallSuperWiser(this,' + options.rowId + ');"></select><Label>' + rowObject.Superviser_Amt + '</Label>';
}
//Floor Surevisior
function lblSupCardno(cellvalue, options, rowObject) {

    return '<lable id="lblSupCardno_' + options.rowId + '">0</lable>';
}
// QC
function DDlQcName(cellvalue, options, rowObject) {

    var str = ' <span style="width:50px"><select id="DllQcName_' + options.rowId + '" class="DllQcName" onchange="CallQC(this,' + options.rowId + ');"></select></span>';
    str += '  <span><Label style="font-size: 9px;" id="lblQcName_' + options.rowId + '">' + rowObject.QC_Amt + '</Label></span> ';
    return str;

    //return '<select id="DllQcName_' + options.rowId + '" class="DllQcName" onchange="CallQC(this,' + options.rowId + ');"></select><Label>' + rowObject.QC_Amt + '</Label>';
}
//Floor Surevisior
function lblQcCardno(cellvalue, options, rowObject) {

    return '<lable id="lblQcCardno_' + options.rowId + '">0</lable>';
}
// QA
function DDlQAName(cellvalue, options, rowObject) {

    var str = ' <span style="width:50px"><select id="DllQAName_' + options.rowId + '" class="DllQAName" onchange="CallQA(this,' + options.rowId + ');"></select></span>';
    str += '  <span><Label style="font-size: 9px;" id="lblQAName_' + options.rowId + '" >' + rowObject.QA_Amt + '</Label></span> ';
    return str;
    //return '<select id="DllQAName_' + options.rowId + '" class="DllQAName" onchange="CallQA(this,' + options.rowId + ');"></select><Label>' + rowObject.QA_Amt + '</Label>';
}
// MC
function DDlMCName(cellvalue, options, rowObject) {

    var str = ' <span style="width:50px"><select id="DllMCName_' + options.rowId + '" class="DllMCName" onchange="CallMC(this,' + options.rowId + ');"></select></span>';
    str += '  <span><Label style="font-size: 9px;" id="lblMCName_' + options.rowId + '">' + rowObject.MC_Amt + '</Label></span> ';

    str = ' <a href="javascript:void(0)" onclick="PopupMechanic(' + options.rowId + ');"> <lable id="lblMechanic_' + options.rowId + '">' + rowObject.MC_Amt + '</lable></a> ';
    return str;
    //return '<select id="DllQAName_' + options.rowId + '" class="DllQAName" onchange="CallQA(this,' + options.rowId + ');"></select><Label>' + rowObject.QA_Amt + '</Label>';
}

function DDlStyleStatus(cellvalue, options, rowObject) {
    var Status = rowObject.Status;
    if (Status.trim().toUpperCase() == "CLOSED") {
        return '<select style="width: 74px;" id="DDlStyleStatus_' + options.rowId + '"  ><option selected="selected">Closed</option><option>Partial</option><option>Already Closed</option></select>';
    } else if (Status.trim().toUpperCase() == "PARTIAL") {
        return '<select style="width: 74px;" id="DDlStyleStatus_' + options.rowId + '"  ><option>Closed</option><option selected="selected">Partial</option><option>Already Closed</option></select>';
    } else {
        return '<select style="width: 74px;" id="DDlStyleStatus_' + options.rowId + '"   ><option>Closed</option><option>Partial</option><option selected="selected">Already Closed</option> </select>';
    }
}
function DDlIncentive(cellvalue, options, rowObject) {

    var Status = rowObject.Status;
    var Incentive = rowObject.Incentive;
    if (Incentive.trim().toUpperCase() == "YES") {
        return '<select id="DDlIncentive_' + options.rowId + '"><option value="Yes" selected="selected">Yes</option><option value="No">No</option></select>';
    } else if (Status.trim().toUpperCase() == "ALREADY CLOSED") { // Incentive "disabled" by User Manoj
        return '<select id="DDlIncentive_' + options.rowId + '"  ><option value="Yes">Yes</option><option value="No" selected="selected">No</option></select>';
    } else {
        return '<select id="DDlIncentive_' + options.rowId + '"><option value="Yes">Yes</option><option value="No" selected="selected">No</option></select>';
    }
}
function DDLGroupStyle(cellvalue, options, rowObject) {
    return '<select id="DDLgroupStyleNo-' + options.rowId + '" style="width:79px;" class=' + rowObject.lineNo + ' onchange="GroupStylechange(this);"><option value="0">-Select-</option></select>';
}
function lblQACardno(cellvalue, options, rowObject) {

    return '<lable id="lblQACardno_' + options.rowId + '">0</lable>';
}
function BindFloorIncharge(FromDT, ToDT) {
    $('.DllFlorInch').find('option').remove();

    var Compcode = $("#DDLPremises").find("option:selected").val();
    var FDate = FromDT;// $("#TxtFDate").val();
    var TDate = ToDT;// $("#TxtTDate").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFloorIncharge",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DllFlorInch').append($("<option></option>").attr("value", "N/A").text("N/A"));
            $.each(response.d, function () {
                $('.DllFlorInch').append($("<option></option>").attr("value", this.FEmpl_Name).text(this.FCode));
            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindSUPERVISOR(FromDT, ToDT) {
    $('.DllSupName').find('option').remove();
    var Compcode = $("#DDLPremises").find("option:selected").val();
    var FDate = FromDT;// $("#TxtFDate").val();
    var TDate = ToDT;// $("#TxtTDate").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindSUPERVISOR",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DllSupName').append($("<option></option>").attr("value", "N/A").text("N/A"));
            $.each(response.d, function () {
                $('.DllSupName').append($("<option></option>").attr("value", this.SEmpl_Name).text(this.SCode));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindQC(FromDT, ToDT) {
    $('.DllQcName').find('option').remove();
    var Compcode = $("#DDLPremises").find("option:selected").val();
    var FDate = FromDT;// $("#TxtFDate").val();
    var TDate = ToDT;//$("#TxtTDate").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindQC",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DllQcName').append($("<option></option>").attr("value", "N/A").text("N/A"));
            $.each(response.d, function () {
                $('.DllQcName').append($("<option></option>").attr("value", this.QCEmpl_Name).text(this.QCCode));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindCQA(FromDT, ToDT) {
    $('.DllQAName').find('option').remove();
    var Compcode = $("#DDLPremises").find("option:selected").val();
    var FDate = FromDT;//$("#TxtFDate").val();
    var TDate = ToDT;// $("#TxtTDate").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCQA",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DllQAName').append($("<option></option>").attr("value", "N/A").text("N/A"));
            $.each(response.d, function () {
                $('.DllQAName').append($("<option></option>").attr("value", this.QAEmpl_Name).text(this.QACode));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindCMC(FromDT, ToDT) {
    $('.DllMCName').find('option').remove();
    var Compcode = $("#DDLPremises").find("option:selected").val();
    var FDate = FromDT;//$("#TxtFDate").val();
    var TDate = ToDT;// $("#TxtTDate").val();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindCMC",
        contentType: "application/json; charset=utf-8",
        data: { Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $('.DllMCName').append($("<option></option>").attr("value", "N/A").text("N/A"));
            $.each(response.d, function () {
                $('.DllMCName').append($("<option></option>").attr("value", this.MCEmpl_Name.toUpperCase()).text(this.MCCode.toUpperCase()));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function CallFloor(Ctrl, Rowid) {
    $('#ChkSelect' + Rowid).prop('checked', true);
    //$("#lblFlCardno_" + Rowid).text($(Ctrl).val());
    //$("#lblFlCardno_" + Rowid).attr("title", $(Ctrl).val());

    $(Ctrl).attr("title", $(Ctrl).val());
}
function CallSuperWiser(Ctrl, Rowid) {
    $('#ChkSelect' + Rowid).prop('checked', true);
    //$("#lblSupCardno_" + Rowid).text($(Ctrl).val());
    //$("#lblSupCardno_" + Rowid).attr("title", $(Ctrl).val());
    $(Ctrl).attr("title", $(Ctrl).val());
}
function CallQC(Ctrl, Rowid) {
    $('#ChkSelect' + Rowid).prop('checked', true);
    //$("#lblQcCardno_" + Rowid).text($(Ctrl).val());
    //$("#lblQcCardno_" + Rowid).attr("title", $(Ctrl).val());
    $(Ctrl).attr("title", $(Ctrl).val());
}
function CallQA(Ctrl, Rowid) {

    $('#ChkSelect' + Rowid).prop('checked', true);
    //$("#lblQACardno_" + Rowid).text($(Ctrl).val());
    //$("#lblQACardno_" + Rowid).attr("title", $(Ctrl).val());
    $(Ctrl).attr("title", $(Ctrl).val());
}

function CallMC(Ctrl, Rowid) {

    $('#ChkSelect' + Rowid).prop('checked', true);
    //$("#lblQACardno_" + Rowid).text($(Ctrl).val());
    //$("#lblQACardno_" + Rowid).attr("title", $(Ctrl).val());
    $(Ctrl).attr("title", $(Ctrl).val());
}

function SaveStyleIncentive() {
    //var Check = CheckDuplicateFYData();

    //    var number = Check.replace(/[^0-9]/g, '')
    //    if (number != 0) {
    //       alert('Record already Exist');
    //       return;
    //   }

    var GridJdata = GetGridValue();
    $.ajax({
        type: 'POST',
        url: URL + "/InsertGridValue",
        data: "{GridJdata:" + JSON.stringify(GridJdata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            if (response.d != 0)
                ExportExcel(response.d, 1);

        }
    });
}
function Confirm() {

    $('#dialog_Confirm').dialog({
        title: 'Final Confirmation ?',
        width: 250,
        height: 200,
        modal: true,
        resizable: false,
        draggable: false,
        buttons: [{
            text: 'Yes, Confirmed !',
            click: function () {

                var FinalDataID = $("#DDLFYData").find("option:selected").val();

                $.ajax({
                    type: 'POST',
                    url: URL + "/Confirm",
                    data: "{UniqID:" + FinalDataID + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {

                        if (response.d == "1")
                            alert("Please Save Incentive");
                        else {
                            SaveTransferIncentive();
                            $("#BtnSave").removeClass('Show');
                            $("#BtnConfirm").addClass('Hide');
                            //$("#BtnEdit").addClass('Hide');
                            $("#btnSaveIncentive").hide();
                            //  $("#btnTransferIncentive").show();
                            $("#BtnSave").addClass('Hide');
                            $("#BtnSave").removeClass('Show');
                            $("#BtnSave").addClass('Hide');
                        }


                    }
                });

                $(this).dialog('close');
            }
        },
        {
            text: 'No !',
            click: function () {
                $(this).dialog('close');
            }
        }]
    });


}
function GetGridValue() {

    var GridJdata = new Array();
    var idDetails = jQuery("#AllfuntionJqGrid").getDataIDs();
    var Compcode = $("#DDLPremises").find("option:selected").val();
    var Arrindex = 0;

    for (var j = 0; j < idDetails.length; j++) {
        var CurrRow = j + 1;
        var ch = $('#ChkSelect' + CurrRow).prop('checked');
        var Incentive = $('#DDlIncentive_' + CurrRow).find("option:selected").text()
        var Status = $('#DDlStyleStatus_' + CurrRow).find("option:selected").text()

        var selgroupStyle = $("#DDLgroupStyleNo-" + CurrRow).find("option:selected").text();

        // if (Status.trim().toUpperCase() == "CLOSED" || (Status.trim().toUpperCase() == "ALREADY CLOSED")) {
        GridJdata[Arrindex] = {

            "Unit": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Unit')
            , "KeyNo": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'keyNo')
            , "lineId": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'LineID')
            , "lineNo": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'lineNo')
            , "STYLEId": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'STYLEID')
            , "STYLENO": ($('#lblMainStyle_' + CurrRow).prop('title') == "" ? "0" : $('#lblMainStyle_' + CurrRow).prop('title'))
            , "FR_STYLENO": ($('#lblMainStyle_' + CurrRow).text() == "" ? "0" : $('#lblMainStyle_' + CurrRow).text())
            , "PlanQty": ($('#lblConvRate_' + CurrRow).text() == "" ? "0" : $('#lblConvRate_' + CurrRow).text())
            , "Qty_Made": ($('#lblQtyTobeMade_' + CurrRow).text() == "" ? "0" : $('#lblQtyTobeMade_' + CurrRow).text())
            , "Efficency": ($('#lblEff_' + CurrRow).text() == "" ? "0" : $('#lblEff_' + CurrRow).text())
            , "Prod_Start_dt": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Prod_Start_dt')
            , "Prod_End_dt": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Prod_End_dt')
            , "FlCardno": ($('#DllFlorInch_' + CurrRow).find("option:selected").text() == "" ? "0" : $('#DllFlorInch_' + CurrRow).find("option:selected").text())
            , "FloorInChName": $('#DllFlorInch_' + CurrRow).attr("title")
            , "SupCardno": ($('#DllSupName_' + CurrRow).find("option:selected").text() == "" ? "0" : $('#DllSupName_' + CurrRow).find("option:selected").text())
            , "SupName": $('#DllSupName_' + CurrRow).attr("title")
            , "QcCardno": ($('#DllQcName_' + CurrRow).find("option:selected").text() == "" ? "0" : $('#DllQcName_' + CurrRow).find("option:selected").text())
            , "QcName": $('#DllQcName_' + CurrRow).attr("title")
            , "QACardno": ($('#DllQAName_' + CurrRow).find("option:selected").text() == "" ? "0" : $('#DllQAName_' + CurrRow).find("option:selected").text())

            , "MC_Name": ""// $('#DllMCName_' + CurrRow).attr("title")
            , "MC_CardNo": ""// ($('#DllMCName_' + CurrRow).find("option:selected").text() == "" ? "0" : $('#DllMCName_' + CurrRow).find("option:selected").text())

            , "QAName": $('#DllQAName_' + CurrRow).attr("title")
            , "Amount": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Amount')
            , "ReportFDate": $('#TxtFDate').val()
            , "ReportTDate": $('#TxtTDate').val()
            , "PlanHour": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'PlanHrs')
            , "ActualHour": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'ActualHrs')
            , "Incentive": Incentive
            , "Status": Status
            , "CumPlanhr": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'CumPlanhr')
            , "UniqID": $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'UniQueID')
            , "selgroupStyle": selgroupStyle
            , "Floor_Incharge_Amt": ($('#lblFlorInch_' + CurrRow).text() == "" ? "0" : $('#lblFlorInch_' + CurrRow).text())
            , "Superviser_Amt": ($('#lblSupName_' + CurrRow).text() == "" ? "0" : $('#lblSupName_' + CurrRow).text())
            , "QC_Amt": ($('#lblQcName_' + CurrRow).text() == "" ? "0" : $('#lblQcName_' + CurrRow).text())
            , "QA_Amt": ($('#lblQAName_' + CurrRow).text() == "" ? "0" : $('#lblQAName_' + CurrRow).text())
            , "MC_Amt": ($('#lblMCName_' + CurrRow).text() == "" ? "0" : $('#lblMCName_' + CurrRow).text())
        }

        Arrindex += 1;
        //  }
    }
    return GridJdata;
}

function BindFinalInsentiveFY() {
    $('#DDLFYData').find('option').remove();
    var Compcode = $("#DDLPremises").find("option:selected").text();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindFinalInsentive",
        contentType: "application/json; charset=utf-8",
        data: { Unit: JSON.stringify(Compcode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                $('#DDLFYData').append($("<option></option>").attr("value", this.UniQueID).text(this.FinalInsentiveDate));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function GetlastDate() {
    $("#TxtFDate").removeAttr("disabled");
    var Compcode = $("#DDLPremises").find("option:selected").text();
    $.ajax(
    {
        type: "GET",
        url: URL + "/Lastdate",
        contentType: "application/json; charset=utf-8",
        data: { Unit: JSON.stringify(Compcode) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                //$("#TxtFDate").val(this.LastDate);
                //$("#TxtFDate").val("26-Dec-2016");

                $('#TxtFDate').datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: this.LastDate
                }).datepicker("setDate", this.LastDate);


                // if (this.Pre == "1")
                //    $("#TxtFDate").attr("disabled", "disabled");
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });


}
function CheckDuplicateFYData() {
    var Compcode = $("#DDLPremises").find("option:selected").text();
    var FDate = $("#TxtFDate").val();
    var TDate = $("#TxtTDate").val();


    return $.ajax(
  {
      type: "GET",
      url: URL + "/CheckDuplicateDataInFY",
      contentType: "application/json; charset=utf-8",
      data: { Compcode: JSON.stringify(Compcode), FromDate: JSON.stringify(FDate), ToDate: JSON.stringify(TDate) },
      dataType: "json",
      async: false,
      success: function (response) {

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  }).responseText;
}
function ExportExcel(FinalId, ExcelType) {
    var OpenDates = "";
    var FDate = "";
    var TDate = "";

    var Compcode = $("#DDLPremises").find("option:selected").val();
    if (CheckAddEdit == 0) {
        var OpenDates = $("#DDLFYData").find("option:selected").text();
        OpenDates = OpenDates.replace("TO", ",");

        var array = OpenDates.split(',');

        FDate = array[0];
        TDate = array[1];
    }
    else {
        FDate = $("#TxtFDate").val();
        TDate = $("#TxtTDate").val();
    }

    window.open("/ExportOrder/UpDation/IncentiveReport/InsentiveReport.aspx?FinalId=" + FinalId + "&Compcode=" + Compcode + "&FDate=" + FDate + "&TDate=" + TDate + "&ExcelType=" + ExcelType + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}
function OpenPop(CurrRowId) {

    var CurrStyleNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'STYLENO');
    var AllRelatedStyle = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'AllRelatedStyle');
    window.open("/Production/Report/LinePlan/DefaultPopup.aspx?ActProd=1&StyleNo=" + AllRelatedStyle.trim() + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}
function EffPopup(CurrRowId) {

    var Lineno = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'lineNo');
    var Compcode = $("#DDLPremises").find("option:selected").val();
    var Key_number = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'keyNo');
    var UniQueID = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'UniQueID');
    var FromDate = "";
    var ToDate = "";

    var FinalDataID = $("#DDLFYData").find("option:selected").val();

    FromDate = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'Prod_Start_dt');
    //ToDate = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'Prod_End_dt');
    ToDate = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'ToDT');
    //if (typeof FinalDataID === "undefined" || FinalDataID == "0") {
    //    FromDate = $("#TxtFDate").val()
    //    ToDate = $("#TxtTDate").val()
    //}
    //else {

    //    var Opendate = $("#DDLFYData").find("option:selected").text();

    //    var n = Opendate.indexOf("TO");
    // FromDate = Opendate.substring(0, n);
    // ToDate = Opendate.substring(n + 2, Opendate.length);
    //}
    if (CheckExc == 1)
        UniQueID = 0;

    window.open("/Production/Report/LinePlan/ActVsPlanedSL.aspx?Lineno=" + Lineno + "&Compcode=" + Compcode + "&Key_number=" + Key_number + "&FromDate=" + FromDate.trim() + "&ToDate=" + ToDate.trim() + "&UniQueID=" + UniQueID + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}
function PlanQtyOpenPop(CurrRowId) {

    var CurrStyleNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'STYLENO');
    var AllRelatedStyle = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRowId, 'AllRelatedStyle');
    window.open("/Production/Report/LinePlan/DefaultPopup.aspx?StyleNo=" + AllRelatedStyle.trim() + "", "popUpWindow", "height=650,width=1000,left=10,top=10,,scrollbars=yes,menubar=no");
    return false;
}

function POP_DeleteMerch(CurrRowId) {

    $('#dialog_box').dialog({
        title: 'Confirm ?',
        width: 250,
        height: 150,
        modal: true,
        resizable: false,
        draggable: false,
        buttons: [{
            text: 'Yes, delete it!',
            click: function () {
                var FinalDataID = $("#DDLFYData").find("option:selected").val();

                $.ajax({
                    type: 'POST',
                    url: URL + "/DeleteMerch",
                    data: "{MID:" + JSON.stringify(CurrRowId) + ",UniqueID:" + JSON.stringify(FinalDataID) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert("Deleted Successfully");
                        BindMechanicGrid(FinalDataID);
                    }
                });
                $(this).dialog('close');
            }
        },
        {
            text: 'No !',
            click: function () {
                $(this).dialog('close');
            }
        }]
    });

}

function GroupStylechange(Ctrl) {
    var idDetails = jQuery("#AllfuntionJqGrid").getDataIDs();
    var selStyle = $(Ctrl).find("option:selected").text();
    $(Ctrl).attr("title", selStyle)

    //var OldLine = "";
    //var OldStyle = "";
    //for (var j = 0; j < idDetails.length; j++) {
    //    var CurrRow = j + 1;
    //    var GroupStyle = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'GroupStyle');
    //    var lineNo = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'lineNo');


    //    if (OldLine != lineNo) {

    //        var FInsentive = $("#DDlIncentive_" + CurrRow).find("option:selected").text();
    //        var FStatus = $("#DDlStyleStatus_" + CurrRow).find("option:selected").text();
    //        var FFloorInch = $("#DllFlorInch_" + CurrRow).find("option:selected").text();
    //        var FSuperInch = $("#DllSupName_" + CurrRow).find("option:selected").text();
    //        var FQcInch = $("#DllQcName_" + CurrRow).find("option:selected").text();
    //        var FQAInch = $("#DllQAName_" + CurrRow).find("option:selected").text();
    //        var MainStyle = $('#AllfuntionJqGrid').jqGrid('getCell', CurrRow, 'Main_Styleno');

    //        OldLine = lineNo;

    //        var retval = []

    //        $("." + lineNo).each(function (index, obj) {

    //            var GroupStyle = $(this).find("option:selected").text();
    //            alert(lineNo)
    //            alert(lineNo)
    //        });



    //    }





    //}
}

function AddSuperwiser(UserType) {

    $("#LblEmplName").text('');
    $("#LblEmplDesg").text('');
    $("#TxtEmpCode").val('');
    $("#RowDetailId").css('display', 'none');
    $("#RowSavelId").css('display', 'none');

    //$("#DVSuperWiseR").data("UserType", UserType);

    var Compcode = $("#DDLPremises").find("option:selected").text();
    $("#LblPremises").text(Compcode);
    if (UserType == 0)
        $("#LblDesignation").text("FLOOR INCHARGE");
    if (UserType == 1)
        $("#LblDesignation").text("SUPERVISOR");
    if (UserType == 2)
        $("#LblDesignation").text("QC");
    if (UserType == 3)
        $("#LblDesignation").text("QA");
    if (UserType == 4)
        $("#LblDesignation").text("M/C MECHANIC");


    $("#DVSuperWiseR").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 220,
        width: 400,
        title: "Add SUPERVISOR",
        close: function (ev, ui) {
            $("#DVSuperWiseR").dialog('close');
        }
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

    $("#DVSuperWiseR").dialog('option', 'title', "Add " + $("#LblDesignation").text());

}
function FindUserDetail() {

    var Compcode = $("#DDLPremises").find("option:selected").val();
    var Empcode = $("#TxtEmpCode").val();
    var FDate = $("#TxtFDate").val();
    var TDate = $("#TxtTDate").val();

    $("#LblEmplName").text('');
    $("#LblEmplDesg").text('');
    $("#RowDetailId").css('display', 'none');
    $("#RowSavelId").css('display', 'none');

    if (Empcode == '')
        return;

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindEmpDetail",
        contentType: "application/json; charset=utf-8",
        data: { Premises: JSON.stringify(Compcode), EmpCode: JSON.stringify(Empcode), Fdate: JSON.stringify(FDate), TDate: JSON.stringify(TDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                if (this.EmpName != "") {
                    $("#LblEmplName").text(this.EmpName);
                    $("#LblEmplDesg").text(this.Designation);
                    $("#RowDetailId").css('display', '');
                    $("#RowSavelId").css('display', '');
                }

            });
        },
        failure: function (errMsg) {

            $('#errorMessage').text(errMsg);
        }
    });

}
function SaveSuperWiserDetail() {
    // var FDate = $("#TxtFDate").datepicker({ dateFormat: 'dd-M-yy' }).val();

    var FDate = $("#TxtFDate").val();
    var TDate = $("#TxtTDate").val();

    var Compcode = $("#DDLPremises").find("option:selected").val();
    var Empcode = $("#TxtEmpCode").val();
    var Designation = $("#LblDesignation").text();
    var EmpName = $("#LblEmplName").text();
    if (EmpName == '')
        return;

    if (Empcode.indexOf('http') != -1)
        return;

    $.ajax({
        type: 'POST',
        url: URL + "/SaveSuperWiser",
        data: "{FDate:" + JSON.stringify(FDate) + ",TDate:" + JSON.stringify(TDate) + ",Compcode:" + JSON.stringify(Compcode) + ",Desg:" + JSON.stringify(Designation) + ",EmpCode:" + JSON.stringify(Empcode) + ",Empname:" + JSON.stringify(EmpName) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            alert(response.d);

            BindFloorIncharge(FDate, TDate);
            BindSUPERVISOR(FDate, TDate);
            BindQC(FDate, TDate);
            BindCQA(FDate, TDate);
        }
    });
}
// Update
function PopupFloorEnSupervi() {
    $("#DivFloorEnSupervi").dialog({
        width: 650,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
        title: 'Employee Incentive'

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    $('#DivFloorEnSupervi').dialog('open');
    $('#DivFloorEnSupervi').parent().appendTo($("form:first"))
    return false;


};


function PopupMechanic() {

    if (CheckExc == 0) {
        $("#DV_MECHANIC").dialog({
            width: 600,
            height: 430,
            resizable: false,
            modal: true,
            autoOpen: false,
            position: ['center', 'center'],
            title: 'Mechanic Incentive'

        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

        $('#DV_MECHANIC').dialog('open');
        $('#DV_MECHANIC').parent().appendTo($("form:first"))
    }
};

function BindIncentiveEmployee() {

    $("#DivAppend").empty();
    var DDLFYData = $("#DDLFYData").find("option:selected").val();
    var DDLFYDataText = $("#DDLFYData").find("option:selected").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindIncentiveEmployee",
        contentType: "application/json; charset=utf-8",
        data: { UniQueID: JSON.stringify(DDLFYData) },
        dataType: "json",
        async: false,
        success: function (response) {
            var Table = "";
            var oldDes = "";
            var oldOT = "";
            var ID = 0;
            var RowSpan = 1;
            var RowSpano = 1;

            var tr1 = "<tr><td colspan='7' align='center' style='font-weight:bold'>" + DDLFYDataText + "</td></tr>";
            var tr2 = "<tr><td class='tableHeader'></td><td class='tableHeader'>Designation</td><td class='tableHeader' >Code</td><td class='tableHeader' >Name</td><td class='tableHeader' >Status</td>" +
            "<td align='right' style='font-weight:bold;padding-right: 2px;' class='Hidetd' >Amt</td><td style='font-weight:bold;padding-right: 2px;'>Incentive</td></tr>";

            $.each(response.d, function () {
                ID++;
                Table += "<tr id='" + ID + "' style='font-size: 10px;'>";

                if (this.OT != oldOT) {
                    var Ot = "";
                    if (this.OT == "N") {
                        Ot = "Incentive Allow"
                    } else {
                        Ot = "Incentive Not Allow"
                    }
                    Table = Table.replace('OTRowSpan', RowSpano);
                    Table += "<td rowspan='OTRowSpan' style='vertical-align: top;' ><label class='lblFloorInc' >" + Ot + "</label></td>";
                    oldOT = this.OT;
                    RowSpano = 1;
                }
                else {
                    RowSpano += 1;
                }

                if (this.Degination != oldDes) {
                    Table = Table.replace('ChangeRowSpan', RowSpan);
                    Table += "<td rowspan='ChangeRowSpan' style='vertical-align: top;' ><label class='lblFloorInc' >" + this.Degination + "</label></td>";
                    oldDes = this.Degination;
                    RowSpan = 1;
                }
                else {
                    RowSpan += 1;
                }
                var Status = "";
                if (this.Status.trim() != "ACTIVE") {
                    Status = "<span style='color:red'>" + this.Status + "</span>"
                } else {
                    Status = this.Status;
                }
                var CssChange = "";
                if (this.Amt != this.ActAmt) {
                    CssChange = "border: 1px solid red;"
                }

                Table += "<td style='height: 20px;'><input type='hidden' value=" + this.UniQueID + " id='HtxtUniQueID-" + ID + "' /><input type='hidden' value='" + this.Degination + " ' id='txtDegination-" + ID + "' /><input type='hidden' value='" + this.Unit + " ' id='txUnit-" + ID + "' /><input type='hidden' value='" + this.OT + " ' id='txOT-" + ID + "' /><input type='hidden' value='" + this.CompanyName + " ' id='txCompanyName-" + ID + "' /><label class='lblFloorInc' id='lblCode-" + ID + "'>" + this.Code + "</label></td>";
                Table += "<td><label class='lblFloorInc' id='lblEMPName-" + ID + "'>" + this.EMPName + "</label></td>";
                Table += "<td><label class='lblFloorInc' id='lblStatus-" + ID + "'>" + Status + "</label></td>";
                Table += "<td class='Hidetd' align='right'><label style='padding-right: 2px;' id='lblAmt-" + ID + "'>" + this.Amt + "</label></td>";
                Table += "<td align='center' style='width:60px'><input type='text' class='ActAmt' value='" + this.ActAmt + "' id='txtEntryAmt-" + ID + "' style='width:45px;border: 1px solid #a8b1a8;text-align:right;height: 16px;" + CssChange + "' onkeypress='return restrictInput(event);' onkeyup='HighliteBtnsave(" + ID + ");' onclick='this.select();'/></td>";
                Table += "</tr>";


            });


            Table = Table.replace('ChangeRowSpan', RowSpan);
            Table = Table.replace('OTRowSpan', RowSpano);
            $("#DivAppend").append("<table id='FloorSupperviEtc' border='1'cellpadding='0' cellspacing='0' style='width: 605px;'  >" + tr1 + tr2 + Table + "</table>");


        },
        failure: function (errMsg) {

            $('#errorMessage').text(errMsg);
        }
    });
}
function HighliteBtnsave(ID) {
    $("#btnSaveIncentive").css('color', 'red')
    $('#txtEntryAmt-' + ID + '').css('border', '1px solid red')

}
function BindIncentiveEmployeePrint() {

    var Table = "";
    var DDLFYData = $("#DDLFYData").find("option:selected").val();
    var DDLFYDataText = $("#DDLFYData").find("option:selected").text();
    var Premises = $("#DDLPremises").find("option:selected").text();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindIncentiveEmployee",
        contentType: "application/json; charset=utf-8",
        data: { UniQueID: JSON.stringify(DDLFYData) },
        dataType: "json",
        async: false,
        success: function (response) {

            var oldDes = "";
            var ID = 0;
            var RowSpan = 1;
            var CalActAmt = 0;
            var oldOT = "";
            var RowSpano = 1;
            var Dev = "<div style='float:left;padding-left: 5px;'>" + Premises + "</div>";
            var tr1 = "<tr><td colspan='6' align='right' style='font-weight:bold;padding-right: 2px;'>" + Dev + DDLFYDataText + "</td></tr>";
            var tr2 = "<tr><td colspan='3'></td><td align='left' style='font-weight:bold;font-size: 10px;padding-left: 5px;' >Name</td><td style='font-weight:bold;font-size: 10px;padding-left: 5px;' >Status</td>" +
            "<td align='right' style='font-weight:bold;padding-right: 2px;font-size: 10px;'>Incentive</td></tr>";
            $.each(response.d, function () {
                ID++;
                Table += "<tr id='" + ID + "' style='font-size: 10px;'>";

                if (this.OT != oldOT) {
                    var Ot = "";
                    if (this.OT == "N") {
                        Ot = "Incentive Allow"
                    } else {
                        Ot = "Incentive Not Allow"
                    }

                    Table = Table.replace('OTRowSpan', RowSpano);
                    Table += "<td rowspan='OTRowSpan' style='vertical-align: top;font-weight:bold' ><label class='lblPrint' >" + Ot + "</label></td>";
                    oldOT = this.OT;
                    RowSpano = 1;
                }
                else {
                    RowSpano += 1;
                }

                if (this.Degination != oldDes) {
                    Table = Table.replace('ChangeRowSpan', RowSpan);
                    Table += "<td rowspan='ChangeRowSpan' style='vertical-align: top;font-weight:bold' ><label class='lblPrint' >" + this.Degination + "</label></td>";
                    oldDes = this.Degination;
                    RowSpan = 1;
                }
                else {
                    RowSpan += 1;
                }
                var ActualAmt = this.ActAmt;
                CalActAmt += parseFloat(ActualAmt);
                Table += "<td><label class='lblPrint' id='lblCode-" + ID + "'>" + this.Code + "</label></td>";
                Table += "<td><label class='lblPrint' id='lblEMPName-" + ID + "'>" + this.EMPName + "</label></td>";
                Table += "<td><label class='lblPrint' id='lblEMPName-" + ID + "'>" + this.Status + "</label></td>";
                Table += "<td align='right' style='width:60px;padding-right: 2px'>" + ActualAmt + "</td>";
                Table += "</tr>";


            });

            var date = new Date();
            var hours = date.getHours();
            var minutes = date.getMinutes();
            var ampm = hours >= 12 ? 'pm' : 'am';
            var month = date.getMonth();
            var day = date.getDate();
            var year = date.getFullYear();
            var monthNames = ["Jan", "Fab", "Mar", "Apr", "May", "Jun",
                "Jul", "Aug", "Sept", "Oct", "Nov", "Dec"];

            Table = Table.replace('ChangeRowSpan', RowSpan);
            Table = Table.replace('OTRowSpan', RowSpano);
            var Cal = "<tr><td colspan='5'align='right' style='font-weight:bold;padding-right: 2px;font-size: 10px' >Total:- </td><td  align='right' style='font-weight:bold;padding-right: 2px;font-size: 10px'>" + CalActAmt + "</td></tr>"
            var DateTime = "<div style='font-size: 10px;height:50px;float:right;margin-top:25px'>" + day + "-" + monthNames[month] + "-" + year + "    " + hours + "." + minutes + ampm + "</div>"
            Table = "<table  border='1' cellSpacing='0' cellPadding='0' style='width: 508px;border-width: 1px;'  >" + tr1 + tr2 + Table + Cal + "</table>" + DateTime + "";


        },
        failure: function (errMsg) {

            $('#errorMessage').text(errMsg);
        }
    });
    return Table;
}
function InsertDataIncentive() {

    var GridJdata = gettableData();

    $.ajax({
        type: 'POST',
        url: URL + "/InsertDataIncentive",
        data: "{EmpIncentive:" + JSON.stringify(GridJdata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {

            if (ret != 0) {
                alert("Record Transfer Successfully !")
                $('#DivFloorEnSupervi').dialog('close');
            } else {

                alert("Please Try Again");
            }

        }
    });

}
function gettableData() {

    var GridJdata = new Array();
    var rowCount = $('#FloorSupperviEtc tr ').length;
    var Arrindex = 0;
    for (var CurrRow = 1; CurrRow < rowCount - 1; CurrRow++) {

        GridJdata[Arrindex] = {
            "UniQueID": $("#HtxtUniQueID-" + CurrRow + "").val()
           , "Degination": $("#txtDegination-" + CurrRow + "").val()
           , "Code": $("#lblCode-" + CurrRow + "").text()
           , "EMPName": $("#lblEMPName-" + CurrRow + "").text()
           , "Amt": $("#lblAmt-" + CurrRow + "").text()
           , "ActAmt": ($('#txtEntryAmt-' + CurrRow).val() == "" ? "0" : $('#txtEntryAmt-' + CurrRow).val())
            , "Unit": $("#txUnit-" + CurrRow + "").val()
            , "OT": $("#txOT-" + CurrRow + "").val()
            , "Status": $("#lblStatus-" + CurrRow + "").text()
            , "CompanyName": $("#txCompanyName-" + CurrRow + "").val()

        }
        Arrindex += 1;
    }
    return GridJdata;
}

function SaveTransferIncentive() {

    var UniQID = $("#DDLFYData").find("option:selected").val();

    $.ajax({
        type: 'POST',
        url: URL + "/TransferIncentive",
        data: "{UniQID:" + JSON.stringify(UniQID) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.d;

            alert(r.d);
            //if (ret != 0) {
            //    alert("Record Transfer Successfully !")
            //    $('#DivFloorEnSupervi').dialog('close');
            //} else {

            //    alert("Please Try Again");
            //}

        }
    });

}
function GetOlnyUnicID() {

    var GridJdata = new Array();
    var rowCount = $('#FloorSupperviEtc tr ').length;
    var Arrindex = 0;
    for (var CurrRow = 1; CurrRow < rowCount - 1; CurrRow++) {

        GridJdata[Arrindex] = {
            "UniQueID": $("#HtxtUniQueID-" + CurrRow + "").val()
        }
        Arrindex += 1;
    }
    return GridJdata;
}
function restrictInput(e) {
    if (e.which != 8 && e.which != 0 && (e.which < 48 || e.which > 57)) {
        return false;
    }
}
function printDiv(elementId) {

    var returntable = BindIncentiveEmployeePrint();
    var a = document.getElementById('printing-css').value;
    window.frames["print_frame"].document.title = "Employee Incentive";
    window.frames["print_frame"].document.body.innerHTML = '<style>' + a + '</style>' + returntable;
    window.frames["print_frame"].window.focus();
    window.frames["print_frame"].window.print();


}

