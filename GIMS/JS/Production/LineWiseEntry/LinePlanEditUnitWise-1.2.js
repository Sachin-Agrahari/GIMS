var URL = "LinePlanEditUnitWise.aspx";
var StateData = [];
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var EffectedRow = [];
$(document).ready(function () {
    $('#BtnShow').click(function () {
        BindData();
    });
    $('#Btnsave').click(function () {
        UpdatePlanDetail();
    });

});
function OnLoadCallEditMethod(Username) {
    $('#HUsername').val(Username);

    $('#TxtStartDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    _BindPremises();
    BindData();

}
function _BindPremises() {
    var DDLCtrl = "DDLPremises";

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;


            $("#" + DDLCtrl).igCombo({

                dataSource: sou,
                //width: "270px",
                width: 180,
                height: 28,
                dropDownWidth: 150,
                dropDownHeight: 150,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                //headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + DDLCtrl + "\");' /> Select All</label></div>",
                //footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",

                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Focus me...",
                dropDownOrientation: "bottom",
                multiSelection: {
                    enabled: true,
                    showCheckboxes: true,
                },
            });



        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindData() {

    var FDate = $("#TxtStartDate").val();
    var Premises = GetSelectedItemfromDropDown('DDLPremises');

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindData",
        contentType: "application/json; charset=utf-8",
        data: { FromDate: JSON.stringify(FDate), Premises: JSON.stringify(Premises) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#personDataTable").empty();
            $("#personDataTable").append(response.d);
            Merge(2);
            Merge(1);
            StateData.push(response.d);

            $('.CsmallCss').keyup(function () {
                var CtrlArr = $(this).attr('id').split('-');
                var Row = CtrlArr[1];
                var Col = CtrlArr[2];
                $('#HEffectedOP-' + Row + '-' + Col).val(1);


            });

            $('.CsmallQtyCss').keyup(function () {
                var CtrlArr = $(this).attr('id').split('-');
                var Row = CtrlArr[1];
                var Col = CtrlArr[2];
                $('#HEffectedOP-' + Row + '-' + Col).val(1);

            });

            //$('.CsmallCss').keyup(function () {
            //    var CtrlArr = $(this).attr('id').split('-');
            //    var idx = EffectedRow.indexOf(CtrlArr[1]);
            //    if (idx == -1) {
            //        EffectedRow.push(CtrlArr[1])
            //    }

            //});
            //$('.CsmallQtyCss').keyup(function () {
            //    var CtrlArr = $(this).attr('id').split('-');
            //    var idx = EffectedRow.indexOf(CtrlArr[1]);

            //    if (idx == -1) {
            //        EffectedRow.push(CtrlArr[1])
            //    }
            // });

        },
        failure: function (errMsg) {
            $('#personDataTable').text(errMsg);
        }
    });
}
function BindDataHeader(id) {
    var FDate = $("#TxtStartDate").val();
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDataHeader",
        contentType: "application/json; charset=utf-8",
        data: { FromDate: JSON.stringify(FDate) },
        dataType: "json",
        async: false,
        success: function (response) {
            $("#HeaderBind").empty();

            $("#HeaderBind").append(response.d);

            var HeadWidth = $("#HeaderBind").width();
            var ScreenWidth = screen.width;
            if (parseInt(ScreenWidth) < parseInt(HeadWidth)) {
                $("#wrapper").css("overflow-x", "Auto");
            }


        },
        failure: function (errMsg) {
            $('#HeaderBind').text(errMsg);
        }
    });
}
function Merge(Column_number_to_Merge) {

    $('#personDataTable').each(function () {

        // var Column_number_to_Merge = 1;

        // Previous_TD holds the first instance of same td. Initially first TD=null.
        var Previous_TD = null;
        var i = 1;
        $("tbody", this).find('tr').each(function () {
            // find the correct td of the correct column
            // we are considering the table column 1, You can apply on any table column
            var Current_td = $(this).find('td:nth-child(' + Column_number_to_Merge + ')');



            if (Previous_TD == null) {
                // for first row
                Previous_TD = Current_td;
                i = 1;
            }
            else if (Current_td.text() == Previous_TD.text()) {
                // the current td is identical to the previous row td
                // remove the current td
                Current_td.remove();
                // increment the rowspan attribute of the first row td instance
                Previous_TD.attr('rowspan', i + 1);
                i = i + 1;
            }
            else {
                // means new value found in current td. So initialize counter variable i
                Previous_TD = Current_td;
                i = 1;
            }
        });


    });
}
function restrictInput(myfield, e, restrictionType, checkdot) {

    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);

    if (e.keyCode == 37 || e.keyCode == 38 || e.keyCode == 39 || e.keyCode == 40 || e.keyCode == 46)
        return true;

    // if user pressed esc... remove focus from field...
    if (code == 27 || code == 36 || character == '%' || character == '&' || character == '(' || character == ')') { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {

        if ($(myfield).val().indexOf('.') !== -1 && character == '.')
            return false;

        //New check No of floating Values allowed
        if (typeof checkdot != 'undefined') {
            if (checkdot == 0 && character == '.') {
                return false;
            }

            //if (checkdot > 0) {
            //    if ($(myfield).val().substring($(myfield).val().indexOf('.')).length > checkdot) {
            //        return false;
            //    }
            //}
        }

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
function UpdatePlanDetail() {

    var Username = $('#HUsername').val();

    var GridMaindata = GetTableData();
    if (GridMaindata.length == 0)
    {
        alert('No record change to save !');
        return;
    }

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + ",Username:" + JSON.stringify(Username) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = parseInt(response.d);
            if (MainRet > 0) {
                alert('Record Updated Successfully !');
                BindData();
            }
            else {
                alert('Something going wrong  !');
            }
        },
        error: function (textStatus, errorThrown) {
            alert('Something going wrong  !');
        }

    });
}
function GetTableData() {

    var GridJdata = new Array();
    var Countarr = 0;
    var rowCount = $('#personDataTable tr').length;
    for (var row = 1; row < rowCount - 1; row++) {

        //var found = EffectedRow.includes(row.toString());
        //if (found == false)
        //    continue;


        for (var Col = 3; Col <= 7; Col++) {

            var Effflag = $('#HEffectedOP-' + row + '-' + Col).val();
            if (Effflag == 0)
                continue;

            $('#TxtOP-' + row + '-' + Col).attr('title')

            var FilterData = $('#TxtOP-' + row + '-' + Col).attr('title').split('$');

            var ColumnNo = FilterData[0];
            var PlanDate = $('#LblPlanDate-' + ColumnNo).text();
            var CompCode = FilterData[1];
            var Line = FilterData[2];
            var Key_number = FilterData[3];
            var StyleId = FilterData[4];

            var OP = $('#TxtOP-' + row + '-' + Col).val();
            var PlanQty = $('#TxtQty-' + row + '-' + Col).val();
            var Eff = $('#TxtEff-' + row + '-' + Col).val();
            var Hour = $('#TxtHour-' + row + '-' + Col).val();

            GridJdata[Countarr] = {
                "PlanDate": PlanDate
                    , "CompCode": CompCode
                    , "Line": Line
                    , "Key_number": Key_number
                    , "StyleId": StyleId
                    , "OP": OP
                    , "PlanQty": PlanQty
                    , "Eff": Eff
                    , "Hour": Hour

            }
            Countarr += 1;
        }

    }
    return GridJdata;
}
function GetSelectedItemfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;

}