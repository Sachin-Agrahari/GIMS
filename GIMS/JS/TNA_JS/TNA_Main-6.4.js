var URL = "TnAupdationNew.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var ApiPort = "";

$(document).ready(function () {
    $("#TxtglobalSearch").show();
    $('input[name=ActivityType]:radio').change(function () {
        if (($(this).val() == 1)) {
            $('#calid').show();
        }
        else {
            $('#calid').hide();
        }
        BindTNAGrid($(this).val());
    });

    $('#calender').change(function () {
        BindTNAGrid(1);
    });

    $("#btnSave").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;

        });
        $("#btnSave").removeClass('btn_primary');
        $("#btnSave").addClass('btn_primary7');
        $("#btnCloseDt").removeClass('btn_primary7');
        $("#btnCloseDt").addClass('btn_primary');
        $("#btnclComp").removeClass('btn_primary7');
        $("#btnclComp").addClass('btn_primary');
        UpdateRecord();
    });

    $("#btnStitchSave").click(function () {


        var LineNo = $("#ddlLineNo").igCombo("value").length == 0 ? "" : $("#ddlLineNo").igCombo("value");
        var QAName = $("#dvQA").igCombo("value") ? "" : $("#dvQA").igCombo("value");
        var Tailor = $("#txtNoTalior").val();
        var OrderWise = $("#hdOrderWise").val();
        var rowId = $("#hdTNARowID").val();
        var O_Compcode = $("#ddlActPremises").igCombo("value");

        $('#GrdTna').jqGrid("setCell", rowId, 'LineNo', LineNo);
        $('#GrdTna').jqGrid("setCell", rowId, 'QAName', QAName);
        $('#GrdTna').jqGrid("setCell", rowId, 'Tailor', Tailor);
        $('#GrdTna').jqGrid("setCell", rowId, 'O_CompCode', O_Compcode);


        $.ajax({
            type: 'POST',
            url: URL + "/UpdateTailor",
            data: "{LineNo:" + JSON.stringify(LineNo) + ",QAName:" + JSON.stringify(QAName) + ",Tailor:" + JSON.stringify(Tailor) + ",OrderWiseID:" + JSON.stringify(OrderWise)
                + ",O_Compcode:" + JSON.stringify(O_Compcode) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (response) {

                

            },
            error: function (textStatus, errorThrown) {
                alert('Something going wrong  !');

            }

        });


    });

    $("#btnCloseDt").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;

        });
        $("#btnCloseDt").removeClass('btn_primary');
        $("#btnCloseDt").addClass('btn_primary7');
        $("#btnSave").removeClass('btn_primary7');
        $("#btnSave").addClass('btn_primary');
        $("#btnclComp").removeClass('btn_primary7');
        $("#btnclComp").addClass('btn_primary');
        DeleteRecordClosure();
    });

    $("#btnclComp").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;
        });

        $("#btnclComp").removeClass('btn_primary');
        $("#btnclComp").addClass('btn_primary7');

        $("#btnCloseDt").removeClass('btn_primary7');
        $("#btnCloseDt").addClass('btn_primary');
        $("#btnSave").removeClass('btn_primary7');
        $("#btnSave").addClass('btn_primary');
        DeleteRecordCompl();
    });

    $('#SelOrderType').change(function () {
        var ActivityType = $("input[name='ActivityType']:checked").val();
        BindTNAGrid(ActivityType);
    });

    $('#SelType').change(function () {

        if ($('#SelType').find("option:selected").val() == "1" || $('#SelType').find("option:selected").val() == "6") {
            $("#FDate").show();
            $("#TDate").show();
        }
        else {
            $("#FDate").hide();
            $("#TDate").hide();
        }

        var ActivityType = $("input[name='ActivityType']:checked").val();
        BindTNAGrid(ActivityType);
    });

    $(".ShipDate").change(function () {
        var ActivityType = $("input[name='ActivityType']:checked").val();
        BindTNAGrid(ActivityType);
    });

    $("#TxtglobalSearch").blur(function () {
        if ($('#TxtglobalSearch').val() == '') {
            $("#MasterStyleID").val('');
            var ActivityType = $("input[name='ActivityType']:checked").val();
            BindTNAGrid(ActivityType);
        }
    });
    $("#ddlLineNo").igCombo({
        width: 150,
        height: 28,
    });
    //$("#ddlActPremises").change(function () {
    //    BindLine();
    //});
    BindActPremises();
    BindLine();
    BindQA();

    $(document).delegate("#ddlActPremises", "igcomboselectionchanged", function (evt, ui) {
        BindLine();
    });

});

function CActTooltip(Tooltip) {
    alert(Tooltip.title);
};

function OnLoadCallEditMethod(Compcode, LoginID, LoginUser, targetDate, CompletionDate, ClosuredDate, Buyer
    , Brand, Style, KeyNo, Activity, profile, CurrentDate, ShippedType, fromDate, ToDate, styleid, StyleNo, OrderType, ReportType, Api) {
    ApiPort = Api;
    $("#MasterStyleID").val(styleid);
    $("#TxtglobalSearch").val(StyleNo);
    $("#HReportType").val(ReportType);
    //$(document).ajaxStart(function () {        
    //    //myInterval = setInterval(function () {
    //    //   // counter = counter + 100;
    //    //    $("#lblRow").text(" Please Wait While Loading Data " + counter + "...");
    //    //}, 500);
    //    $("#wait").css("display", "block");
    //});
    //$(document).ajaxComplete(function () {
    //    clearInterval(myInterval);
    //    $("#wait").css("display", "none");
    //});

    $("#HFilterBuyer").val(Buyer);
    $("#HFilterBrand").val(Brand);
    $("#HFilterStyle").val(Style);
    $("#HFilterKeyNumber").val(KeyNo);
    $("#HFilterActivity").val(Activity);

    $("#HUserProfile").val(profile);
    $("#HCurrentDate").val(CurrentDate);

    $("#HCompcode").val(Compcode);
    $("#HLoginID").val(LoginID);
    $("#HLoginUser").val(LoginUser);
    if (Compcode == '' || LoginID == '' || LoginUser == '') {
        alert('Session Expired !');
        return;
    }

    $('#calid').hide();


    $("#HTargetDatePer").val(targetDate);
    $("#HCompleteDatePer").val(CompletionDate);
    $("#HClosureDatePer").val(ClosuredDate);

    //if (ClosuredDate == 0) {
    //    $("#btnCloseDt").hide();
    //}
    //if (CompletionDate == 0) {
    //    $("#btnclComp").hide();
    //}
    $(".ShipDate").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#calender").datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    if (ShippedType == "0") {
        $("#FDate").hide();
        $("#TDate").hide();
    }
    else {
        $("#FDate").show();
        $("#TDate").show();
    }

    $("#SelType").val(ShippedType).find('option:selected');

    $("#SelOrderType").val(OrderType).find('option:selected');

    var SelOrderType = $("#SelOrderType").find('option:selected').val();

    $("#FDate").val(fromDate);
    $("#TDate").val(ToDate);

    if (Activity == 'All' || SelOrderType == 3) {
        $("input[name=ActivityType][value=3]").prop('checked', true);
        BindTNAGrid(3);
    }
    else if (Activity == 'Completed' || SelOrderType == 2) {
        $("input[name=ActivityType][value=2]").prop('checked', true);
        BindTNAGrid(2);
    }
    else if (Activity == 'Delayed' || SelOrderType == 0) { // Delayed
        $("input[name=ActivityType][value=0]").prop('checked', true);
        BindTNAGrid(0);
    }
    else if (Activity == 'Due' || SelOrderType == 1) { //Due
        $("input[name=ActivityType][value=1]").prop('checked', true);
        $('#calid').show();
        BindTNAGrid(1);
    }
    else if (Activity == 'Hold' || SelOrderType == 4) { //Due
        $("input[name=ActivityType][value=4]").prop('checked', true);

        BindTNAGrid(4);
    }

    CheckSession().done(function (data) {
        if (data.d == "0")
            alert("Session expired !");
        return;
    });

    if (StyleNo != "")
        $("input[name=ActivityType][value=3]").prop('checked', true);
}

//var counter = 0;
var myInterval = 0;
function GlobalMasterSearchByStyle(AllStyle, AllKeyNO) {
    if (AllKeyNO.toString().indexOf('SO-') >= 0)
        $('#SelOrderType').val(1).find("option:selected");

    $("input[name=ActivityType][value=3]").prop('checked', true);
    BindTNAGrid(3);
}

function BindTNAGrid(ActivityStatus) {


    var Count = 0;
    //  var Datastatus = $("input[name='ActivityType']:checked").val();

    var OrderTypeSelected = $('#SelOrderType').find("option:selected").val();
    var TypeSelected = $('#SelType').find("option:selected").val();

    var Compcode = $("#HCompcode").val();
    var LoginID = $("#HLoginID").val();
    var DueDate = "";

    if (ActivityStatus == 1)
        DueDate = $("#calender").val();

    var FDate = $("#FDate").val();
    var TDate = $("#TDate").val();

    var Fillter_Buyer = "";
    var Fillter_Style = "";
    var Fillter_login = "";
    var Fillter_name = "";
    var Fillter_act_name = "";
    var Fillter_Color = "";

    Fillter_Buyer = $("#HFilterBuyer").val();
    if (typeof $("#gs_name").val() !== "undefined")
        Fillter_Buyer = $("#gs_name").val();

    Fillter_Style = $("#HFilterStyle").val();
    if (typeof $("#gs_STYLENO").val() !== "undefined")
        Fillter_Style = $("#gs_STYLENO").val();

    if (typeof $("#gs_login").val() !== "undefined")
        Fillter_login = $("#gs_login").val();

    if (typeof $("#gs_act_name").val() !== "undefined")
        Fillter_act_name = $("#gs_act_name").val();

    if (typeof $("#gs_Color").val() !== "undefined")
        Fillter_Color = $("#gs_Color").val();

    var Style = $("#MasterStyleID").val();
    var ReportType = $("#HReportType").val();

    if (OrderTypeSelected == 4) {
        $(".Pattern").show();
        $(".bulk").hide();
    }
    else {
        $(".Pattern").hide();
        $(".bulk").show();
    }

    var SampleShow = true;
    if (OrderTypeSelected == 1)
        SampleShow = false;

    $('#GrdTna').jqGrid('GridUnload');
    $("#GrdTna").jqGrid({
        url: URL + "/Bindtimeaction",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {

            counter = 0;
            myInterval = setInterval(function () {
                //if (counter != 100)
                counter = counter + 1;
                //$("#lblRow").text(" Please Wait While Loading Data " + counter + "% ");
                $("#lblRow").text(" Load Time In second " + counter + " ");
            }, 1000);

            $("#wait").css("display", "block");

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Status: ActivityStatus, OrderTypeSelected: OrderTypeSelected, TypeSelected: TypeSelected
            , Compcode: Compcode, LoginID: LoginID, DueDate: DueDate, FDate: FDate, TDate: TDate, Style: Style, ReportType: ReportType
        },
        colNames: ['', '', '', '', '', 'Responsible'
            , 'Buyer', 'Style No', 'Key <br/> Number', 'Qty', 'Activity', '', 'Print/Color', '<span style="" >Target<br/> Closure Dt</span>'
            , 'Expected<br/> Closure Dt', 'Current<br/>  Status', '', 'Status<br/>  Remark'
            , 'Completion<br/>  Date', 'PCD', 'SRF Date', 'Days<br/> Delayed', 'Remark', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', '', ''
        ],
        colModel: [
            { name: 'Select', index: 'Select', align: 'center', width: 20, formatter: ChkSelect, search: false },
            { name: 'Log', index: 'Log', align: 'left', width: 25, formatter: ALog, search: false },
            { name: 'OrderWiseID', index: 'OrderWiseID', align: 'right', width: 60, hidden: true, search: false },
            { name: 'ActivityID', index: 'ActivityID', align: 'right', width: 60, hidden: true, search: false },
            { name: 'Fit_Lock', index: 'Fit_Lock', align: 'right', width: 60, hidden: true, search: false },
            { name: 'login', index: 'login', sorttype: 'text', align: 'left', editable: false, formatter: ddlActResposible, width: 100, search: true },
            { name: 'name', index: 'name', sorttype: 'text', editable: false, align: 'left', width: 90, search: true },
            { name: 'STYLENO', index: 'STYLENO', sorttype: 'text', align: 'left', width: 110, formatter: ASTYLENO, searchoptions: { sopt: ['cn'] } },
            { name: 'KeyNo', index: 'KeyNo', align: 'left', hidden: true, search: true },
            { name: 'QUANTITY', index: 'QUANTITY', align: 'right', sorttype: 'int', width: 40, search: false },
            { name: 'act_name', index: 'act_name', sorttype: 'text', align: 'left', width: 120, formatter: Aact_name, search: true },
            { name: 'LineNoD', index: 'LineNoD', align: 'center', width: 70, formatter: HLineNo, search: false, hidden: SampleShow },
            { name: 'Color', index: 'Color', align: 'left', editable: false, width: 80, sortable: false, search: true, },
            {
                name: 'TARGETDATE', index: 'TARGETDATE', align: 'center', width: 65, formatter: TxtTargetDt, search: false, formatoptions: { srcformat: 'd-m-Y', newformat: 'd-M-Y' }
            },
            { name: 'ExClosuredt', index: 'ExClosuredt', align: 'center', width: 60, formatter: TxtEx_Closure_dt, search: false },
            { name: 'status', index: 'status', align: 'center', width: 70, formatter: Selstatus, search: false },
            { name: 'statusD', index: 'statusD', jsonmap: "status", align: 'center', hidden: true, search: false },

            { name: 'REMARK', index: 'REMARK', align: 'center', width: 76, formatter: TxtREMARK, search: false },
            { name: 'statusDateRevised', index: 'statusDateRevised', align: 'center', width: 70, formatter: TxtcompletionDt, search: false },
            { name: 'PCD', index: 'PCD', align: 'center', width: 65, formatter: "date", formatoptions: { srcformat: 'Y-m-d', newformat: 'd-M-Y' }, search: false },
            { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'center', width: 65, formatter: "date", formatoptions: { srcformat: 'Y-m-d', newformat: 'd-M-Y' }, search: false },
            { name: 'DaysDelayed', index: 'DaysDelayed', sorttype: 'int', align: 'right', width: 40, formatter: LblDaysDelayed, search: false },
            { name: 'ClosureRemark', index: 'ClosureRemark', align: 'center', width: 80, formatter: txtClosureRemark, search: false },
            //{ name: 'TARGETDATE', index: 'TARGETDATE', align: 'left' },

            { name: 'TNA_ENTRY_DATE', index: 'TNA_ENTRY_DATE', formatter: "date", formatoptions: { srcformat: 'd-m-Y', newformat: 'd-M-Y' }, align: 'left', hidden: true },
            { name: 'DTTM', index: 'DTTM', align: 'left', hidden: true },
            { name: 'Brand', index: 'Brand', align: 'left', hidden: true, search: true },
            { name: 'Depend_ActName', index: 'Depend_ActName', align: 'left', hidden: true, search: true },
            { name: 'DependAct', index: 'DependAct', align: 'left', hidden: true, search: true },
            { name: 'TARGET_DATE', index: 'TARGET_DATE', align: 'left', hidden: true },
            { name: 'Ex_Closure_dt', index: 'Ex_Closure_dt', align: 'left', hidden: true },
            { name: 'UpdateAct', index: 'UpdateAct', align: 'left', hidden: true },
            { name: 'CompCode', index: 'CompCode', align: 'left', hidden: true },
            { name: 'colourID', index: 'colourID', align: 'left', hidden: true },
            { name: 'printID', index: 'printID', align: 'left', hidden: true },
            { name: 'Style_NO', index: 'Style_NO', align: 'left', hidden: true },
            { name: 'UserID', index: 'UserID', align: 'left', hidden: true },
            { name: 'SRF_Date', index: 'SRF_Date', align: 'left', hidden: true },
            { name: 'LineNo', index: 'LineNo', align: 'left', hidden: true },
            { name: 'QAName', index: 'QAName', align: 'left', hidden: true },
            { name: 'Tailor', index: 'Tailor', align: 'left', hidden: true },
            { name: 'O_CompCode', index: 'O_CompCode', align: 'left', hidden: true },

        ],
        pager: '#GrdTnaPaging',

        height: 360,
        width: 1300,
        rowNum: 50,
        rowList: [50, 100, 200, 500],
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,
        loadonce: true,
        ignoreCase: true,
        cmTemplate: { sortable: true },
        jsonReader: {
            page: function (obj) {
                return 1;
            },
            total: function (obj) {
                //counter = obj.d.length;
                //$("#lblRow").text(" Please Wait While Loading Data " + obj.d.length + "...");
                return 1;
            },
            records: function (obj) {
                return obj.d.length;
            },
            root: function (obj) {
                return obj.d;
            },
            repeatitems: false,
        },
        ondblClickRow: function (rowId) {
            $("#GrdTna").data('CurrentRow', rowId);

            var KeyNo = $('#GrdTna').jqGrid("getCell", rowId, 'KeyNo');
            var ActivityID = $('#GrdTna').jqGrid("getCell", rowId, 'ActivityID');
            var UpdateAct = $('#GrdTna').jqGrid("getCell", rowId, 'UpdateAct');
            var colourID = $('#GrdTna').jqGrid("getCell", rowId, 'colourID');
            var printID = $('#GrdTna').jqGrid("getCell", rowId, 'printID');
            var CompCode = $('#GrdTna').jqGrid("getCell", rowId, 'CompCode');

            if (ActivityID == 1160)
                OpenPoUpdate(KeyNo, 'F', UpdateAct, colourID, printID, CompCode);
            if (ActivityID == 1161)
                OpenPoUpdate(KeyNo, 'A', UpdateAct, colourID, printID, CompCode);

        },
        loadComplete: function () {

            var CurrentDate = $("#HCurrentDate").val();

            var SplitCurr = CurrentDate.split('-');
            var Year = SplitCurr[2];
            var Month = SplitCurr[1] - 1;
            var Days = SplitCurr[0];

            $(".ClosureDate").datepicker({
                dateFormat: 'dd-M-yy',
                minDate: new Date(Year, Month, Days),
            });
            //$(".CompleteDate").datepicker({
            //    dateFormat: 'dd-M-yy',
            //    minDate: new Date(Year, Month, (Days - 60)),
            //    maxDate: new Date(Year, Month, Days),
            //});

            if (OrderTypeSelected == 1) {
                $("#GrdTna").jqGrid('hideCol', ["PCD"]);
                $("#GrdTna").jqGrid('showCol', ["ORDER_DATE"]);
            }
            else {
                $("#GrdTna").jqGrid('showCol', ["PCD"]);
                $("#GrdTna").jqGrid('hideCol', ["ORDER_DATE"]);
            }



            var idDetails = jQuery("#GrdTna").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {
                var RowNO = idDetails[j];
                var status = $('#GrdTna').jqGrid('getCell', RowNO, 'statusD');
                if (status == "")
                    status = 'Not Started';
                //$("#DDLStatus" + RowNO).val(status).find('option:selected');
                //$("#DDLStatus" + RowNO).val(status).change();
                //$("#DDLStatus" + RowNO + " option[value='" + status + "']").attr("selected", true);
                //$("#DDLStatus" + RowNO).find("option:contains('" + status + "')").attr("selected", true);

                // $("#DDLStatus" + RowNO).find('option[text="' + status + '"]').val();

                //$('#DDLStatus' + RowNO + ' option:contains(' + status + ')').each(function () {
                //    if ($(this).text() == status) {
                //        $(this).attr('selected', 'selected');
                //        return false;
                //    }
                //    return true;
                //});

                $('#DDLStatus' + RowNO).val(status);


                var SRF_Date = $('#GrdTna').jqGrid("getCell", RowNO, 'SRF_Date');
                var SplitCurr_Act = SRF_Date.split('/');
                var Year_Act = SplitCurr_Act[2];
                var Month_Act = SplitCurr_Act[1] - 1;
                var Days_Act = SplitCurr_Act[0];

                $("#TxtcompletionDt" + RowNO).datepicker({
                    dateFormat: 'dd-M-yy',
                    minDate: new Date(Year_Act, Month_Act, Days_Act),
                    maxDate: new Date(Year, Month, Days),
                });

            }


            if (Count == 0) {

                $("#gs_name").val(Fillter_Buyer);
                $("#gs_STYLENO").val(Fillter_Style);
                $("#gs_login").val(Fillter_login);
                $("#gs_act_name").val(Fillter_act_name);
                $("#gs_Color").val(Fillter_Color);


                setTimeout(function () {

                    var grid = $("#GrdTna");
                    var postdata = grid.jqGrid('getGridParam', 'postData');

                    var filterArray = new Array();
                    var filterConidtion;

                    filterConidtion = new Object();
                    filterConidtion.field = "name";
                    filterConidtion.op = "cn";
                    filterConidtion.data = Fillter_Buyer;
                    filterArray.push(filterConidtion);

                    filterConidtion = new Object();
                    filterConidtion.field = "STYLENO";
                    filterConidtion.op = "cn";
                    filterConidtion.data = Fillter_Style;
                    filterArray.push(filterConidtion);

                    filterConidtion = new Object();
                    filterConidtion.field = "login";
                    filterConidtion.op = "cn";
                    filterConidtion.data = Fillter_login;
                    filterArray.push(filterConidtion);

                    filterConidtion = new Object();
                    filterConidtion.field = "act_name";
                    filterConidtion.op = "cn";
                    filterConidtion.data = Fillter_act_name;
                    filterArray.push(filterConidtion);

                    filterConidtion = new Object();
                    filterConidtion.field = "Color";
                    filterConidtion.op = "cn";
                    filterConidtion.data = Fillter_Color;
                    filterArray.push(filterConidtion);

                    jQuery.extend(postdata, {
                        filters: {
                            "groupOp": "and",
                            "rules": filterArray
                        }
                    });

                    grid.jqGrid('setGridParam', {
                        search: true,
                        postData: postdata
                    });

                    grid.trigger("reloadGrid", [{
                        page: 1
                    }]);

                    //for (var j = 0; j < idDetails.length; j++) {
                    //    var RowNO = idDetails[j];
                    //    var UserID = $('#GrdTna').jqGrid('getCell', RowNO, 'UserID');
                    //    var ActivityID = $('#GrdTna').jqGrid('getCell', RowNO, 'ActivityID');

                    //    BindActResposible(RowNO, UserID, ActivityID);
                    //}

                    Count += 1;
                }, 50);

            }

            clearInterval(myInterval);
            $("#wait").css("display", "none");
            counter = 0;

        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;
        }
    });

    jQuery("#GrdTna").jqGrid('filterToolbar', {
        autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn"
    });

}


function ddlActResposible(cellvalue, options, rowObject) {

    //var SelOrderType = $("#SelOrderType").find("option:selected").val();

    //var str = '';
    //if (SelOrderType == "1" && rowObject.Editable == "1") {
    //    str = '<select  id="ddlActResposible-' + options.rowId + '" class="ActResposible" onchange="ValiDateCellQty(' + options.rowId + ')" style="width:70px; font-weight: 200;font-size: 12px;  font-family: Calibri;box-shadow: 1px 1px 5px #CCC;">';
    //    str += '<option value="" ></option>';
    //    str += '</select>';
    //}
    //else {
    str = '<label>' + rowObject.login + '</label>';
    //}

    return str;
}

function BindActResposible(RowNO, UserID, ActivityID) {

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindActResposible",
            contentType: "application/json; charset=utf-8",
            data: { UserID: JSON.stringify(UserID), ActivityID: JSON.stringify(ActivityID) },
            dataType: "json",
            success: function (response) {
                var DataSource = response.d;
                var idDetails = jQuery("#GrdTna").getDataIDs();

                $("#ddlActResposible-" + RowNO).igCombo({
                    dataSource: DataSource,
                    width: 120,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 300,
                    textKey: "DataValue",
                    valueKey: "DataId",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    placeHolder: "Responsible",
                    dropDownOrientation: "bottom",
                    enableClearButton: false,
                    // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },

                });

                $("#ddlActResposible-" + RowNO).igCombo("select", UserID);

                $(document).delegate(".ActResposible", "igcomboselectionchanged", function (evt, ui) {
                    var ctl = evt.currentTarget.id.toString().split("-");

                    //  ValiDateCellQty(ctl[1]);

                });


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}


function ChkSelect(cellvalue, options, rowObject) {
    return '<input type="checkbox" id="chkSelect' + options.rowId + '" class="ChkGrd" >';
}
function ALog(cellvalue, options, rowObject) {
    // http://localhost:58825/images/StyleDetail.png

    //  return '<a id="ALog' + options.rowId + '"href="javascript:void(0);" onclick="OpenSyleDetailpop(' + options.rowId + ')">Log<img  src="../../TandAapproval/images/write_icon.gif"  alt="my image" width="25"  height="25"/></a></br>';
    var ReportType = $("#HReportType").val();
    if (ReportType == "1")
        return '<a id="ALog' + options.rowId + '"href="javascript:void(0);" onclick="OpenSyleDetailpop(\'' + options.rowId + '\')"><img  src="../../images/StyleDetailNew.png"  alt="my image" width="25"  height="25" title="Style Detail"/></a></br>';
    else
        return '<a id="ALog' + options.rowId + '"href="javascript:void(0);" onclick="OpenSyleDetailpop(\'' + options.rowId + '\')"><img  src="../../images/StyleDetail.png"  alt="my image" width="25"  height="25" title="Style Detail"/></a></br>';
}
function ASTYLENO(cellvalue, options, rowObject) {
    var str = "";
    // str = " <div  class='tooltipCustom' > ";
    if (rowObject.ActivityID == 1160)
        str += '<a id="astyle' + options.rowId + '"  onmouseover="StylemouseOver(this,\'' + rowObject.KeyNo + '\',\'' + rowObject.CompCode + '\');" onclick="OpenPoUpdate(\'' + rowObject.KeyNo + '\',\'F\',' + rowObject.UpdateAct + ',\'' + rowObject.colourID + '\',\'' + rowObject.printID + '\',\'' + rowObject.CompCode + '\');" ><u>' + cellvalue + ' </u></a>';//title="Click to open PO detail ( ' + cellvalue + ' ) ! " 
    if (rowObject.ActivityID == 1161)
        str += '<a id="astyle' + options.rowId + '"  onmouseover="StylemouseOver(this,\'' + rowObject.KeyNo + '\',\'' + rowObject.CompCode + '\');"  onclick="OpenPoUpdate(\'' + rowObject.KeyNo + '\',\'A\',' + rowObject.UpdateAct + ',\'' + rowObject.colourID + '\',\'' + rowObject.printID + '\',\'' + rowObject.CompCode + '\');"  ><u>' + cellvalue + ' </u></a>'; //title="Click to open PO detail ( ' + cellvalue + ' ) ! "
    else
        str += '<a id="astyle' + options.rowId + '"  onmouseover="StylemouseOver(this,\'' + rowObject.KeyNo + '\',\'' + rowObject.CompCode + '\');"  onclick="OpenStyleDet(this,' + options.rowId + ',\'' + rowObject.CompCode + '\');"  ><u>' + cellvalue + ' </u></a>';//title="Click to open display Style detail ( ' + cellvalue + ' ) ! "

    str += '<a id="TNAReport' + options.rowId + '"href="javascript:void(0);" onclick="PrintReport(\'' + options.rowId + '\')"><img  src="../../images/StyleDetailNew.png"  alt="my image" width="25"  height="25" title="Style Detail"/></a> ';

    //title="Sample Merchant :-    ' + rowObject.TNA_ENTRY_DATE + '\n\n Dependent Activity :    ' + rowObject.Depend_ActName
    //   + '\n\n Last Modify Date:    ' + rowObject.DTTM + '">

    //str += cellvalue;
    //str += "  <div class='tooltiptextCustom'> <b style='font-size:14px;' > " + cellvalue;
    //str += " <br/> <br/>  <table> ";
    //str += "    <tr><td style='font-weight: bold;' >Sample Merchant :-</td><td>" + cellvalue + "</td></tr> ";
    //str += "    <tr><td style='font-weight: bold;' >Sampling Type :-</td><td>" + cellvalue + "</td></tr> ";
    //str += "    <tr><td style='font-weight: bold;' >Colour :-</td><td>" + cellvalue + "</td></tr> ";
    //str += "  </table></div> ";

    //str += "</div>";
    return str;
}

function BindLine() {

    $('#ddlLineNo').find('option').remove();

    //  var Compcode = $("#HCompcode").val();
    var Compcode = $("#ddlActPremises").igCombo("value");
    $.ajax(
        {
            type: "GET",
            url: "..//Line/GetLineList?compcode=" + Compcode + "&department=Sampling",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response, function () {
                    $('#ddlLineNo').append($("<option></option>").attr("value", this.Text).text(this.Text));
                });
                $("#ddlLineNo").igCombo("dataBind");
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindActPremises() {

    $('#ddlActPremises').find('option').remove();

    $.ajax(
        {
            type: "GET",
            url: "/Premises/Premises",
            contentType: "application/json; charset=utf-8",
            async: false,
            data: {},
            dataType: "json",
            success: function (response) {
                $.each(response.aaData, function () {
                    $('#ddlActPremises').append($("<option></option>").attr("value", this.CompCode).text(this.N_CompCode));
                });
                $("#ddlActPremises").igCombo({
                    width: 150,
                    height: 28,
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindQA(UserID) {


    $.ajax(
        {
            type: "GET",
            url: "UpdateResposibleTNA.aspx/BindActResposible?UserID=0&ActivityID=0",
            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            success: function (response) {
                var DataSource = response.d;

                $("#dvQA").igCombo({
                    dataSource: DataSource,
                    width: 150,
                    height: 28,
                    dropDownWidth: 250,
                    dropDownHeight: 200,
                    textKey: "DataValue",
                    valueKey: "DataID",
                    filteringType: "local",
                    filteringCondition: "contains",
                    highlightMatchesMode: "contains",
                    locale: {
                        placeHolder: "Responsible",
                    },
                    dropDownOrientation: "bottom",
                    enableClearButton: false,
                    // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                    footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                    itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                    multiSelection: {
                        enabled: false,
                        showCheckboxes: false,
                    },

                });

                $("#dvQA").igCombo("value", UserID);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}
function StylemouseOver(ctrl, KeyNo, CompCode) {

    var OrderType = $("#SelOrderType").find("option:selected").val();

    $.ajax({
        type: "GET",
        url: URL + "/StyleTooltipData",
        contentType: "application/json; charset=utf-8",
        data: { Key_number: JSON.stringify(KeyNo), compcode: JSON.stringify(CompCode), OrderType: JSON.stringify(OrderType) },
        dataType: "json",
        asyc: false,
        success: function (response) {

            $(ctrl).attr("title", response.d);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });


}

function Aact_name(cellvalue, options, rowObject) {
    return '<a onclick="CActTooltip(this)" id="AActName' + options.rowId + '"  title="TNA Entry Date:    ' + rowObject.TNA_ENTRY_DATE + '\n\n Dependent Activity :    ' + rowObject.Depend_ActName
        + '\n\n Last Modify Date:    ' + rowObject.DTTM + '"> <u> ' + cellvalue + '</u> </a>';
}

function TxtTargetDt(cellvalue, options, rowObject) {
    //$.fn.fmatter.call(this, "date", new Date(cellValue), opts, rwd);
    var Styledet = '';
    if ($("#HTargetDatePer").val() == '0') {
        Styledet = "disabled=disabled";
    }

    return '<input type="text" id="TxttargetDate' + options.rowId + '" ' + Styledet + ' class="TargetDate TxtDate" value="'
        + rowObject.TARGET_DATE + '"  onchange="targetchange(this,' + options.rowId + ');">';
}

function TxtEx_Closure_dt(cellvalue, options, rowObject) {
    var Styledet = '';
    if (($("#HUserProfile").val() != "ADMIN" && (rowObject.status == 'Complete' || rowObject.status == 'N/A' || rowObject.ActivityID == 480
        || rowObject.ActivityID == 824 //|| $("input[name='ActivityType']:checked").val() == 3
    )) || rowObject.DependAct == 1) {
        Styledet = "disabled=disabled";
    }
    if (rowObject.status == 'Not Started' || rowObject.status == '') {
        Styledet = '';
    }

    return '<input type="text" id="TxtEx_ClosureDate' + options.rowId + '" ' + Styledet + ' class="ClosureDate TxtDate" value="' + rowObject.Ex_Closure_dt + '"  onchange="Exclosurechange(this,' + options.rowId + ');">';
}

function HLineNo(cellvalue, options, rowObject) {
    var Styledet = '';
    if (rowObject.ActivityID == 394) {
        if (rowObject.LineNo == null || rowObject.LineNo == '')
            Styledet = ' <input type="button" class="btn_primary7" style="width:60px;" onClick="StitchPoup(' + options.rowId + ')" value="Add Line" /> ';
        else
            Styledet = ' <input type="button" class="btn_primary7" style="width:60px;"   onClick="StitchPoup(' + options.rowId + ')" value="Edit Line" /> ';
    }

    return Styledet;
}

function StitchPoup(rowId) {

    var LineNo = $('#GrdTna').jqGrid("getCell", rowId, 'LineNo');
    var QAName = $('#GrdTna').jqGrid("getCell", rowId, 'QAName');
    var Tailor = $('#GrdTna').jqGrid("getCell", rowId, 'Tailor');
    var OrderWise = $('#GrdTna').jqGrid("getCell", rowId, 'OrderWiseID');
    var O_CompCode = $('#GrdTna').jqGrid("getCell", rowId, 'O_CompCode');

    $("#ddlActPremises").igCombo("value", O_CompCode);
    BindLine();

    $("#dvQA").igCombo("value", QAName);
    $("#txtNoTalior").val(Tailor);
    $("#hdOrderWise").val(OrderWise);
    $("#hdTNARowID").val(rowId);

    $("#ddlLineNo").igCombo("value", LineNo);

    $("#Dv_StitchDialog").dialog({
        autoOpen: false,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        width: 300,
        height: 250,
        show: 'blind',
        hide: 'blind'
    })

    $("#Dv_StitchDialog").dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function Selstatus(cellvalue, options, rowObject) {
    var Styledet = '', ACT_UPDATE = '';

    //if (rowObject.status == 'Complete' || rowObject.ActivityID == 480 || rowObject.ActivityID == 824 || $("input[name='ActivityType']:checked").val() == 3) {


    //$(".DStatus").append('<option val="Not Started">Not Started</option>');
    //$(".DStatus").append('<option val="Complete">Complete</option>');
    //$(".DStatus").append('<option val="N/A">N/A</option>');

    if ($("#HUserProfile").val() != "ADMIN" && rowObject.status == 'Complete') {
        ACT_UPDATE = "disabled=disabled";
    }

    if (rowObject.ActivityID == 480 || rowObject.ActivityID == 824) {
        ACT_UPDATE = "disabled=disabled";
    }

    if (rowObject.DependAct == "1") {
        Styledet = "disabled=disabled";
    }

    var dv_Style = '<select id="DDLStatus' + options.rowId + '" ' + ACT_UPDATE + ' title="' + cellvalue + '" class="DStatus" onchange="ChangeStatus(this,' + options.rowId + ');">';
    dv_Style += '<option val="Not Started">Not Started</option>';
    dv_Style += '<option val="Complete" ' + Styledet + ' >Complete</option>';
    if ($("#SelOrderType").find("option:selected").val() == 4 || $("#SelOrderType").find("option:selected").val() == 1) {
        dv_Style += '<option val="Hold">Hold (For Clarification )</option>';
        //  dv_Style += '<option val="Hold">Hold</option>';
        dv_Style += '<option val="Accept">Accept(Ok)</option>';
        dv_Style += '<option val="Not Ok">Not Ok</option>';
    }
    else {
        dv_Style += '<option val="N/A">N/A</option>';
    }

    return dv_Style;
}


function TxtREMARK(cellvalue, options, rowObject) {
    var Styledet = '';
    //if (rowObject.status == 'Complete' || rowObject.ActivityID == 480 || rowObject.ActivityID == 824 || $("input[name='ActivityType']:checked").val() == 3) {

    if (($("#HUserProfile").val() != "ADMIN" && (rowObject.status == 'Complete' || rowObject.status == 'N/A' || rowObject.ActivityID == 480
        || rowObject.ActivityID == 824 //|| $("input[name='ActivityType']:checked").val() == 3
    )) || rowObject.DependAct == 1) {
        // Styledet = "disabled=disabled";
    }
    return '<input type="text" id="TxtREMARK' + options.rowId + '" value="' + cellvalue + '" class="TxtREMARK" ' + Styledet + ' onchange="RemarkChange(' + options.rowId + ')">';
}

function TxtcompletionDt(cellvalue, options, rowObject) {
    var Styledet = '';
    //if (rowObject.status == 'Complete' || rowObject.ActivityID == 480 || rowObject.ActivityID == 824 || $("input[name='ActivityType']:checked").val() == 3) {

    if (($("#HUserProfile").val() != "ADMIN" && (rowObject.status == 'Complete' || rowObject.status == 'N/A' || rowObject.ActivityID == 480
        || rowObject.ActivityID == 824 //|| $("input[name='ActivityType']:checked").val() == 3
    )) || rowObject.DependAct == 1) {//|| rowObject.ActivityID == 1162

        Styledet = "disabled=disabled";
    }
    return '<input type="text" id="TxtcompletionDt' + options.rowId + '" ' + Styledet + '  class="CompleteDate TxtDate" value="' + cellvalue
        + '"  onchange="CompleteDate(this,' + options.rowId + ');">';
}

function LblDaysDelayed(cellvalue, options, rowObject) {
    var stylename = "";
    if (parseInt(cellvalue) < 0)
        stylename = "Style=color:Orange";
    else if (parseInt(cellvalue) > 0)
        stylename = "Style=color:red";
    else if (parseInt(cellvalue) >= 0)
        stylename = "Style=color:Green";
    if (parseInt(cellvalue) < 0)
        cellvalue = parseInt(cellvalue) * (-1);


    return '<span ' + stylename + '>' + cellvalue + '</span>';

    //return '<label id="LblDelayDate' + options.rowId + '" ' + stylename + '>' + cellvalue + '</label>';

    //var stylename = "";
    //if (parseInt(cellvalue) < 0)
    //    return '<span style="color:Orange">' + cellValue + '</span>';
    //else if (parseInt(cellvalue) > 0)
    //    return '<span style="color:red">' + cellValue + '</span>';
    //else if (parseInt(cellvalue) >= 0)
    //    return '<span style="color:Green">' + cellValue + '</span>';
    //if (parseInt(cellvalue) < 0) {
    //    cellvalue = parseInt(cellvalue) * (-1);
    //    return '<span style="color:Green">' + cellValue + '</span>';
    //}

}

function txtClosureRemark(cellvalue, options, rowObject) {
    var Styledet = '';
    //if (rowObject.status == 'Complete' || rowObject.ActivityID == 480 || rowObject.ActivityID == 824 || $("input[name='ActivityType']:checked").val() == 3) {
    if (($("#HUserProfile").val() != "ADMIN" && (rowObject.status == 'Complete' || rowObject.status == 'N/A' || rowObject.ActivityID == 480
        || rowObject.ActivityID == 824 // || $("input[name='ActivityType']:checked").val() == 3
    )) || rowObject.DependAct == 1) {
        Styledet = "disabled=disabled";
    }

    return '<input type="text" id="txtClosureRemark' + options.rowId + '" value="' + cellvalue + '" class="TxtREMARK" ' + Styledet
        + ' OnClick="OpenRemarkDialog(\'' + ("txtClosureRemark" + options.rowId) + '\',' + rowObject.OrderWiseID + ')"  onchange="ClosureRemarkChange(' + options.rowId + ')" >';
}


function OpenRemarkDialog(Ctrl, OrderWiseId) {

    $("#txtRemark").val($("#" + Ctrl).val());

    $("#GrdLogDet").find("tr:gt(0)").remove();

    $("#div_Remark").dialog({
        autoOpen: true,
        modal: true,
        draggable: false,
        resizable: false,
        position: ['center', 'center'],
        width: 400,
        height: 300,
        show: 'blind',
        hide: 'blind',
        beforeClose: function () {
            $("#" + Ctrl).val($("#txtRemark").val());
        }
    })

    $.ajax({
        type: "GET",
        url: URL + "/BindTNALog",
        contentType: "application/json; charset=utf-8",

        data: { OrderWiseId: JSON.stringify(OrderWiseId) },
        dataType: "json",
        success: function (response) {
            var strTable = "";
            $.each(response.d, function () {
                strTable += "<tr>";
                strTable += "<td>" + this.PreStatus + "</td>";
                strTable += "<td>" + this.TargetDate + "</td>";
                strTable += "<td>" + this.RevisedDate + "</td>";
                strTable += "<td>" + this.CompleteDate + "</td>";
                strTable += "<td>" + this.UpdatedDate + "</td>";
                strTable += "<td>" + this.Remark + "</td>";
                strTable += "</tr>";

            });

            $("#GrdLogDet").append(strTable);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function Exclosurechange(Ctrl, RowNO) {
    $('#chkSelect' + RowNO).prop('checked', 'checked');
}

function CompleteDate(Ctrl, RowNO) {
    // RowArrNO = RowNO - 1;
    var idDetails = jQuery("#GrdTna").getDataIDs();

    $('#chkSelect' + RowNO).prop('checked', 'checked');
    if ($(Ctrl).val() != '') {

        $("#DDLStatus" + RowNO).val('Complete').find('option:selected');
        $("#DDLStatus" + RowNO).attr('disabled', 'disabled');
        var FiTLOCk = $('#GrdTna').jqGrid('getCell', RowNO, 'Fit_Lock');
        var ActivityId = $('#GrdTna').jqGrid('getCell', RowNO, 'ActivityID');

        if (FiTLOCk != 'Y' && ActivityId == 1124) {
            OpenCPLAvg(RowNO);
        }
        else if (ActivityId == 1137 || ActivityId == 1181) {
            OpenCPLAvg(RowNO);
        }
    }
    else {
        $("#DDLStatus" + RowNO).val('N/A').find('option:selected');
        $("#DDLStatus" + RowNO).attr('disabled', false);
    }

}
function UpdateRecord() {
    var GridMaindata = GetMainGridJsonData();
    var RetunrVal = "";
    if (GridMaindata.length <= 0) {
        alert('No record to save !');
        return;
    }
    $.ajax({
        type: 'POST',
        url: URL + "/Updaterecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {

            var SplitVal = response.d.split('$');
            if (SplitVal.length > 1 && SplitVal[0] == 1) {
                alert('First Complete FIT Closure Avg. Activity on Key Number ' + SplitVal[1] + '');
            }
            else if (SplitVal.length > 1 && SplitVal[0] == 2) {
                alert('Enter FIT Closure Avg. on Key Number ' + SplitVal[1] + '');
            }
            else {
                alert('Record successfully saved !');
                var ActivityStatus = $("input[name='ActivityType']:checked").val();
                BindTNAGrid(ActivityStatus);
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');

        }

    });

}
function GetMainGridJsonData() {
    var GridJdata = new Array();
    var idDetails = jQuery("#GrdTna").getDataIDs();
    if (idDetails.length > 0) {
        var Countarr = 0;
        for (var j = 0; j < idDetails.length; j++) {
            var Rowno = idDetails[j];
            if ($('#chkSelect' + Rowno).is(':checked')) {

                GridJdata[Countarr] = {

                    "KeyNo": $('#GrdTna').jqGrid('getCell', idDetails[j], 'KeyNo')
                    , "ExpDate": $('#TxtEx_ClosureDate' + Rowno).val()
                    , "CurrentStatus": $("#DDLStatus" + Rowno).find('option:selected').val()
                    , "Statusremark": $("#TxtREMARK" + Rowno).val()
                    , "completionDt": $("#TxtcompletionDt" + Rowno).val()
                    , "ClosureRemark": $("#txtClosureRemark" + Rowno).val()
                    , "activId": $('#GrdTna').jqGrid('getCell', idDetails[j], 'ActivityID')
                    , "RID": $('#GrdTna').jqGrid('getCell', idDetails[j], 'OrderWiseID')
                    , "targetDate": $("#TxttargetDate" + Rowno).val()
                    , "Compcode": $('#GrdTna').jqGrid('getCell', idDetails[j], 'CompCode')// $("#HCompcode").val()
                    , "LoginUser": $("#HLoginUser").val()


                }
                Countarr += 1;
            }
        }
    }
    return GridJdata;
}
function DeleteRecordClosure() {
    var GridMaindata = GetMainGridJsonData();

    if (GridMaindata.length <= 0) {
        alert('No record to Delete !');
        return;
    }
    $.ajax({
        type: 'POST',
        url: URL + "/DeleteExCloseDate",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != 0) {
                alert('Ex-Closure  Date Clear successfully !');

                var ActivityStatus = $("input[name='ActivityType']:checked").val();
                BindTNAGrid(ActivityStatus);
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}
function DeleteRecordCompl() {
    var GridMaindata = GetMainGridJsonData();

    if (GridMaindata.length <= 0) {
        alert('No record to Delete completion date !');
        return;
    }
    $.ajax({
        type: 'POST',
        url: URL + "/DeleteCompltionDate",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (response.d != 0) {
                alert('Complete Date Clear successfully !');

                var ActivityStatus = $("input[name='ActivityType']:checked").val();
                BindTNAGrid(ActivityStatus);
            }


        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}
function ChangeStatus(Ctrl, RowNo) {
    $('#chkSelect' + RowNo).prop('checked', 'checked');

    if ($(Ctrl).find('option:selected').val() == 'Complete') {
        if ($("#TxtcompletionDt" + RowNo).val() == '') {

            $(Ctrl).val('Not Started').find('option:selected');
            alert('Please select Complete Date First !');
            return;
        }
        else {
            $(Ctrl).attr('disabled', 'disabled');
        }
    }

}

function OpenPoUpdate(Key, MatType, UpdateAct, colourID, printID, compcode) {
    //var ArrId = Rowno - 1;
    //var idDetails = jQuery("#GrdTna").getDataIDs(); idDetails[ArrId]

    // var KeyNo = $('#GrdTna').jqGrid('getCell', Rowno, 'KeyNo');

    if (isNaN(colourID)) {
        colourID = 0;
    }
    if (isNaN(printID)) {
        printID = 0;
    }

    var page = "";


    if (UpdateAct == 0) {
        if (MatType == "A")
            page = "/Purchase/Update/PO_RateUpdation.aspx?KeyNO=" + Key + "&colourId=" + colourID + "&PrintId=" + printID + "&MatType=A";

        if (MatType == "F")
            page = "/Purchase/Update/PO_RateUpdation.aspx?KeyNO=" + Key + "&colourId=" + colourID + "&PrintId=" + printID + "&MatType=F";

        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                height: 550,
                width: 1300,
                title: "PO Detail"
            });
    }
    else {
        if (MatType == "A")
            page = "/Purchase/Update/AccessoryFlow_And_DeliveryUpdateion/DefaultPopup.aspx?KeyNo=" + Key + "";
        if (MatType == "F")
            page = "/Purchase/Update/FabricFlow_And_DeliveryUpdation/DefaultPopup.aspx?KeyNo=" + Key + "";

        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                height: 650,
                width: 1300,
                title: "PO Detail"
            });
    }



    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function OpenStyleDet(Ctrl, Rowno, compcode) {
    //var ArrId = Rowno - 1;
    //var idDetails = jQuery("#GrdTna").getDataIDs(); idDetails[ArrId]
    var KeyNo = $('#GrdTna').jqGrid('getCell', Rowno, 'KeyNo');
    var StyleId = $('#GrdTna').jqGrid('getCell', Rowno, 'Style_NO');

    var page = "/Production/Report/LinePlan/LinePlan_SketchPopup.aspx?width=0&styleNo=&CurrentQty=0&CompCode=0&FDate=0&TDate=&Key_number=" + KeyNo + "&StyleId=" + StyleId + "";
    var OrderTypeSelected = $('#SelOrderType').find("option:selected").val();

    if (OrderTypeSelected == 1) {
        page = "/Reports/CommonReport.aspx?Key_Number=" + KeyNo + "&Compcode=" + compcode + "";

        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                height: 700,
                width: 1200,
                title: "Sample Request"
            });
    }
    else {
        var $dialog = $('<div></div>')
            .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
            .dialog({
                autoOpen: false,
                modal: true,
                height: 570,
                width: 700,
                title: "Style Detail"
            });
    }
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function OpenCPLAvg(Rowno) {
    //var ArrId = Rowno - 1;
    //var idDetails = jQuery("#GrdTna").getDataIDs();
    var KeyNo = $('#GrdTna').jqGrid('getCell', Rowno, 'KeyNo');
    //alert(idDetails[ArrId]);
    //alert(KeyNo);

    var StyleId = $('#GrdTna').jqGrid('getCell', Rowno, 'Style_NO');
    var page = "../ExportOrder/UpDation/FabricCPLAvgUpdation/Default.aspx?keyNo=" + KeyNo + "&Style=" + StyleId + "";

    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 695,
            width: 1140,
            title: "CPL Avg  Update",
            id: 'divFitClosuer'
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}
function OpenSyleDetailpop(Rowno) {
    //alert(Rowno);
    //var ArrId = Rowno - 1;
    //var idDetails = jQuery("#GrdTna").getDataIDs();


    var StyleId = $('#GrdTna').jqGrid('getCell', Rowno, 'Style_NO');
    var KeyNo = $('#GrdTna').jqGrid('getCell', Rowno, 'KeyNo');
    window.location.href = "/TNA/TNAEntry.aspx?KeyNo=" + KeyNo + "&Style=" + StyleId + "";

}

function PrintReport(Rowno) {

    var StyleId = $('#GrdTna').jqGrid('getCell', Rowno, 'Style_NO');
    var KeyNo = $('#GrdTna').jqGrid('getCell', Rowno, 'KeyNo');
    var CompCode = $('#GrdTna').jqGrid('getCell', Rowno, 'CompCode');

    var URL = "";
    if (KeyNo.indexOf('PT') >= 0) {
        URL = "/Reports/CommonReport.aspx?Key_Number=" + KeyNo + "&Compcode=" + CompCode + "&PrintBy=&Location=OnlineGims&RepType=1&Type=PT";
    }
    else if (KeyNo.indexOf('DS') >= 0) {
        URL = "/Reports/CommonReport.aspx?Key_Number=" + KeyNo + "&Compcode=" + CompCode + "&PrintBy=&Location=OnlineGims&RepType=1&Type=E";
    }
    else if (KeyNo.indexOf('DP') >= 0) {
        URL = "/Reports/CommonReport.aspx?Key_Number=" + KeyNo + "&Compcode=" + CompCode + "&PrintBy=&Location=OnlineGims&RepType=1&Type=D";
    }
    else
        URL = "/Reports/TNAReport.aspx?KeyNo=" + KeyNo + "&Style=" + StyleId + "&Temp_Type=";



    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + URL + '" width="100%" height="100%"></iframe>')
        .dialog({
            autoOpen: true,
            modal: true,
            height: 800,
            width: 900,
            title: "TNA Report"
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

}

function RemarkChange(RowNO) {
    $('#chkSelect' + RowNO).prop('checked', 'checked');
}
function ClosureRemarkChange(RowNO) {
    $('#chkSelect' + RowNO).prop('checked', 'checked');
}
function targetchange() {

}
function CheckSession() {

    return $.ajax({
        type: 'POST',
        url: URL + "/CheckSession",
        contentType: 'application/json; charset=utf-8',
        data: "{}",
        dataType: 'json',
        async: false,
        success: function (data) {
            console.log(data);
        }
    });



}