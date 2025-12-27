var URL = "TNAEntry.aspx";
var CheckHoverPremisesEvent = 0;
var CheckHoverBuyerEvent = 0;
var RefreshGrid = 0;
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var GlobalX = 0;
var GlobalY = 0;
$(document).ready(function () {

    //$('BtnFull').click(function () {
    //    $(this).find('span').text(function (_, value) { return value == '-' ? '+' : '-' });
    //    $(this).nextUntil('tr.header').slideToggle(100, function () {
    //    });
    //});

    if ($("#HFlat").val() == "") {
        var table = $('.tblGD').DataTable({

            "scrollY": "500px",
            "scrollCollapse": true,
            "paging": false,
            "bFilter": false,
            "bLengthChange": false,
            "bInfo": false,
            "ordering": false,
            "columnDefs": [
                { "visible": false, "targets": 1 }
            ],
            "drawCallback": function (settings) {
                var api = this.api();
                var rows = api.rows({ page: 'current' }).nodes();
                var last = null;
                var CountGroup = 0;
                var OpenChk = 1;
                var Color = "";
                api.column(1, { page: 'current' }).data().each(function (group, i) {

                    if (last !== group) {
                        // if (OpenChk == 1) {
                        $("#Img" + CountGroup).attr('src', '/images/minus.gif');
                        $(".RowClass" + CountGroup).show();
                        // OpenChk = 0;
                        // }
                        $("#td-" + CountGroup).addClass(Color);
                        Color = "";

                        CountGroup = CountGroup + 1;
                        $(rows).eq(i).attr('id', CountGroup);
                        $(rows).eq(i).addClass('RowClass' + CountGroup);
                        $(rows).eq(i).hide();
                        $(rows).eq(i).before(
                            '<tr class="group" onclick="ExpandCollapse(' + CountGroup + ');"><td id="td-' + CountGroup + '" colspan="12" class=' + Color + '> <img src="/images/plus1.png" id="Img' + CountGroup + '"  class="ImageIcon"><b> ' + group + ' </b></td></tr>'
                        );
                        last = group;

                        $("#Img" + CountGroup).attr('src', '/images/minus.gif');
                        $(".RowClass" + CountGroup).show();
                    }
                    else {
                        $(rows).eq(i).addClass('AllClass');
                        $(rows).eq(i).addClass('RowClass' + CountGroup);
                        $(rows).eq(i).attr('id', CountGroup);
                        /// $(rows).eq(i).hide();
                        //                    alert($('#ddlComplete-' + i).find('option:selected').val().toUpperCase().trim());                         

                        if ($('#txtColor-' + i).val() != "") {

                            if (Color == "TblRowHighlightRed")
                                OpenChk = 1;

                            if (Color != "TblRowHighlightRed")
                                Color = $('#txtColor-' + i).val();
                        }

                    }

                });
            }

        });
    }
    else {

        var table = $('.tblGD').DataTable({

            "bPaginate": false,
            "bFilter": false,
            "bSort": false,
            "bInfo": false,
            "fnDrawCallback": function (oSettings) {
                if (oSettings.aiDisplay.length === 0) {
                    return;
                }
                var nTrs = $('#tFlowRate tbody tr');
                var iColspan = nTrs[0].getElementsByTagName('td').length;
                var sLastGroup = "";
                for (var i = 0, nTrsL = nTrs.length ; i < nTrsL; i++) {
                    var iDisplayIndex = oSettings._iDisplayStart + i;
                    var sGroup = oSettings.aoData[oSettings.aiDisplay[iDisplayIndex]]._aData[0];
                    if (sGroup != sLastGroup) {
                        var nGroup = document.createElement('tr');
                        var nCell = document.createElement('td');
                        nCell.colSpan = iColspan;
                        nCell.className = "group";
                        nCell.innerHTML = sGroup;
                        nGroup.appendChild(nCell);
                        nTrs[i].parentNode.insertBefore(nGroup, nTrs[i]);
                        sLastGroup = sGroup;
                    }
                }
            },
            "sScrollY": "500px",
            "bScrollCollapse": true,
        });
    }

    //$("#DV_TNAMain").attr('title', 'Double click to jump on top !');

    $("#TxtKeyNo").keypress(function (e) {
        var key = e.which;
        if (key == 13) {
            var SelKeyText = $("#TxtKeyNo").val();

            BindReport(SelKeyText);
            var JOrderReport = $('input[name=OrderReport]:checked').val();
            if (JOrderReport == 1) {
                OrderReportSummery(SelKeyText)
            }

            return false;

        }
    });
    $(document).bind("dblclick", function () {
        window.scrollTo(10, -10);
        $('#MasterContentPlaceHolder').animate({
            scrollTop: 0
        }, 1)
    });
    $("#BtnSave").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;
        });

        if (ValidateData() == false)
            return;

        var GridMaindata = GetTbaleJsonData();
        if (GridMaindata.length <= 0) {
            alert('No record to save !')
            return;
        }

        $("#DvConfirm").dialog({
            autoOpen: true,
            modal: true,
            draggable: true,
            resizable: false,
            position: ['center', 'center'],
            height: 150,
            width: 200,
            title: "Confirmation required",
            buttons: {
                confirm: function () {
                    SaveTnARecord(GridMaindata);
                    $("#DvConfirm").dialog('close');
                },
                cancel: function (button) {
                    $("#DvConfirm").dialog('close');
                },
            }
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $("#BtnPreview").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;
        });

        url = "/TandAapproval/TnAStatusPopup.aspx?key_Number=" + $("#HKey_Number").val();
        window.open(url, 'popup_window', 'width=1200,height=600,left=100,top=100,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
    });

    $("#Btnback").click(function () {
        window.open('/TNA/TnAupdation.aspx?ReportType=1', '_Self');
    });

    $("#BtnExClosureDate").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;

        });
        DeleteRecordClosure();
    });

    $("#BtnClearCompletionDate").click(function () {
        CheckSession().done(function (data) {
            if (data.d == "0")
                alert("Session expired !");
            return;
        });

        DeleteRecordCompl();
    });
});
function OnLoadCallEditMethod(Compcode, UserGroupPremises, UserProfile, LoginName, Key_number, LoginID, Flat, CurrentDate, ClearCompletionDate, ClearExpectedDate, Style) {
    $("#HKey_Number").val(Key_number);
    $("#HCompcode").val(Compcode);
    $("#HLoginId").val(LoginID);
    $("#HLoginName").val(LoginName);
    $("#HFlat").val(Flat);
    $("#HStyle").val(Style);


    BindReport(Flat);


    if (ClearCompletionDate == 1) {
        $("#BtnClearCompletionDate").show();
    }
    if (ClearExpectedDate == 1) {
        $("#BtnExClosureDate").show();
    }

    var SplitCurr = CurrentDate.split('-');
    var Year = SplitCurr[2];
    var Month = SplitCurr[1] - 1;
    var Days = SplitCurr[0];

    $('.CTargetDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(Year, Month, Days),
    });

    $('.CClosureDate').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(Year, Month, Days),
    });

    $('.CDateRevised').datepicker({
        dateFormat: 'dd-M-yy',
        minDate: new Date(Year, Month, (Days - 5)),
        maxDate: new Date(Year, Month, Days),
    });
}

function Popup() {

    $("#tblGD0").dialog({
        width: 600,
        height: 430,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
        title: ''

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri").css("font-weight", "bold").css("font-size", "15px");

    $('#tblGD0').dialog('open');
    $('#tblGD0').parent().appendTo($("form:first"))

};
function BindReport(Flat) {

    var Key_Number = $("#HKey_Number").val();
    var LoginName = $("#HLoginName").val();
    var Style = $("#HStyle").val();

    $('#DV_TNAMain').empty();
    var screen = $(window).width();
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        async: false,

        data: {
            Key_Number: JSON.stringify(Key_Number), userName: JSON.stringify(LoginName), Screen: JSON.stringify(screen), Flat: JSON.stringify(Flat), Style: JSON.stringify(Style)
        },
        dataType: "json",
        success: function (response) {
            $('#DV_TNAMain').append(response.d);
            $("#StyleDetail").text($("#StyleNo").text());
        },
        failure: function (errMsg) {
            alert.text(errMsg);
        }
    });


}
function clickStyledet(Ctrl) {
    if ($("#DvStyleDet").hasClass("Hide")) {
        $("#DvStyleDet").removeClass('Hide');
        $("#SpnStyledetPlus").text('-');
        //$("#SpnStyledetName").text('Style Detail');
    }
    else {
        $("#DvStyleDet").addClass('Hide');
        $("#SpnStyledetPlus").text('+');
        // $("#SpnStyledetName").text('Style Detail');
    }
}
function clickShppeddet(Ctrl, rowNo) {
    if ($("#DvShippedDet" + rowNo).hasClass("Hide")) {
        $("#DvShippedDet" + rowNo).removeClass('Hide');
        $(Ctrl).text('-');
    }
    else {
        $("#DvShippedDet" + rowNo).addClass('Hide');
        $(Ctrl).text('+');
    }
}
var CheckExpand = 1;
function ExpandAll(Ctrl) {
    if (CheckExpand == 1) {
        $("#SpnExpandName").text('Expand')
        $("#SpnExpandPlus").text('+')
        CheckExpand = 0;
        $("#SpnStyledetPlus").text('+');
        // $("#SpnStyledetName").text('Style Detail');
        $("#DvStyleDet").addClass('Hide');
        $(".odd").hide();
        $(".even").hide();
        $(".ImageIcon").attr('src', '/images/plus1.png');
    }
    else {

        CheckExpand = 1;
        $("#SpnExpandPlus").text('-');
        $("#SpnExpandName").text('Collapse');

        $("#SpnStyledetPlus").text('-');
        // $("#SpnStyledetName").text('Style Detail');
        $("#DvStyleDet").removeClass('Hide');
        $(".odd").show();
        $(".even").show();
        $(".ImageIcon").attr('src', '/images/minus.gif');

        window.scrollTo(GlobalX, GlobalY);

    }


    // AddDateTimePicker();

}
function OpenLog(Ctrl, RowNo, ActId, actName) {
    var Compcode = $("#HCompcode").val();
    var Key_number = $("#HKey_Number").val();
    BindEDItablePOGrid(Compcode, Key_number, ActId, actName);
}
function GetTbaleJsonData() {
    var GridJdata = new Array();
    var rowLength = $('#TblTNA tr').length;



    var Countarr = 0;
    for (var j = 0; j < rowLength; j++) {

        if ($("#ChkSelect-" + j).prop('checked')) {
            GridJdata[Countarr] = {
                "TargetDate": $("#TxtTargetDate-" + j).val()
                , "ClosureDate": $("#TxtDateClosure-" + j).val()
                , "CompleteDate": $("#TxtCompleteDt-" + j).val()
                , "ActivityId": $("#txtActId-" + j).val()
                , "OrderId": $("#txtOrderId-" + j).val()
                , "Remark": $("#TxtRemark-" + j).val()
                , "Status": $("#ddlComplete-" + j).find('option:selected').text()
                , "StatusId": $("#ddlComplete-" + j).find('option:selected').val()
                , "ClosureRemark": $("#TxtClosureRemark-" + j).val()
                , "Compcode": $("#HCompcode").val()
            }
            Countarr += 1;
        }

    }
    return GridJdata;
}
function BindEDItablePOGrid(Compcode, Key_Number, ActivityId, actName) {
    $("#GrdLogDet").find("tr:gt(0)").remove();
    var Style = $("#HStyle").val();

    $.ajax(
  {
      type: "GET",
      url: URL + "/BindTNALog",
      contentType: "application/json; charset=utf-8",

      data: { Compcode: JSON.stringify(Compcode), Key_Number: JSON.stringify(Key_Number), ActivityId: JSON.stringify(ActivityId), Style: JSON.stringify(Style) },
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
              strTable += "</tr>";

          });

          $("#GrdLogDet").append(strTable);

          $("#DvLogDetail").dialog({
              autoOpen: true,
              modal: true,
              draggable: true,
              resizable: false,
              position: ['center', 'center'],
              height: 350,
              width: 660,
              title: actName
          }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");

      },
      failure: function (errMsg) {
          $('#errorMessage').text(errMsg);
      }
  });


}
function SaveTnARecord(GridMaindata) {

    var Key_number = $("#HKey_Number").val();
    var LoginID = $("#HLoginId").val();
    var Compcode = $("#HCompcode").val();
    var LoginName = $("#HLoginName").val();
    var Style = $("#HStyle").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) + ",Key_number:" + JSON.stringify(Key_number) + ",LoginID:" + JSON.stringify(LoginID) +
            ",Compcode:" + JSON.stringify(Compcode) + ",LoginName:" + JSON.stringify(LoginName) + ",Style:" + JSON.stringify(Style) +
            "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) > 0) {
                alert('Record saved successfully !');
                window.location.reload();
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
function StatusChange(Ctrl, Rowno, oldstatus) {
    var CompleteDate = $("#TxtCompleteDt-" + Rowno).val();
    if (CompleteDate == '') {
        if ($(Ctrl).find('option:selected').val() == 'Complete') {
            alert('Select Complete Date !');
            $(Ctrl).val(oldstatus).find('option:selected');
            $("#ChkSelect-" + Rowno).prop('checked', false);

        }
        else {
            $("#ChkSelect-" + Rowno).prop('checked', true);
        }
    }
    else {
        $("#ChkSelect-" + Rowno).prop('checked', true);
    }

}
function CompDtChange(Ctrl, Rowno) {
    $("#ChkSelect-" + Rowno).prop('checked', true);
    if ($(Ctrl).val() != '') {
        $("#ddlComplete-" + Rowno).val('Complete').find('option:selected');
        $("#ddlComplete-" + Rowno).prop("disabled", true);
        var ActivityId = $("#txtActId-" + Rowno).val();
        var FiTLOCk = $("#txtFit_Lock-" + Rowno).val();

        if (FiTLOCk != 'Y' && ActivityId == 1124) {
            OpenCPLAvg(Rowno);
        }
        else if (ActivityId == 1137) {
            OpenCPLAvg(Rowno);
        }

    }
    else {
        $("#ddlComplete-" + Rowno).val('N/A').find('option:selected');
        $("#ddlComplete-" + Rowno).prop("disabled", false);
    }
}
function TargetDateChange(Ctrl, RowNo) {
    $("#ChkSelect-" + RowNo).prop('checked', true);
}
function ClosureDateChange(Ctrl, RowNo) {
    $("#ChkSelect-" + RowNo).prop('checked', true);
}
function RemarkChange(Ctrl, RowNo) {
    $("#ChkSelect-" + RowNo).prop('checked', true);
}
function ClosureRemarkChange(Ctrl, RowNo) {
    $("#ChkSelect-" + RowNo).prop('checked', true);
}
function ValidateData() {
    var GridJdata = new Array();
    var rowLength = $('#TblTNA tr').length;
    var Check = 0;

    for (var j = 0; j < rowLength; j++) {
        if ($("#ChkSelect-" + j).prop('checked')) {
            var txtFit_Lock = $("#txtFit_Lock-" + j).val();
            var actId = $("#txtActId-" + j).val();

            var TxtCompleteDt = $("#TxtCompleteDt-" + j).val();


            if (txtFit_Lock == 'N' && actId == 1124 && TxtCompleteDt != "") {
                Check = 1;
                alert('First Complete FIT Closure Avg. Activity on Style');
                return false;
            }

            if (txtFit_Lock == 'N' && actId == 1137 && TxtCompleteDt != "") {
                Check = 1;
                alert('Enter FIT Closure Avg. on Style');
                return false;
            }
        }
    }


}
function ExpandCollapse(GroupNo) {
    if ($(".RowClass" + GroupNo).is(":visible")) {
        $(".RowClass" + GroupNo).hide();
        $("#Img" + GroupNo).attr('src', '/images/plus1.png');
    }
    else {
        $("#Img" + GroupNo).attr('src', '/images/minus.gif');
        $(".RowClass" + GroupNo).show();

    }

}
function OpenCPLAvg(Rowno) {
    var KeyNo = $("#HKey_Number").val();
    var Style = $("#HStyle").val();

    var page = "../ExportOrder/UpDation/FabricCPLAvgUpdation/Default.aspx?keyNo=" + KeyNo + "&Style=" + Style + "";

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
                //$("#HFlat").val(Flat);
                //BindReport($("#HFlat").val());
                window.location.reload();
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
                //BindReport(Flat);
                //$("#HFlat").val(Flat);
                // BindReport($("#HFlat").val());
                window.location.reload();
            }

        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}

function GetMainGridJsonData() {
    var GridJdata = new Array();

    var rowLength = $('#TblTNA tr').length;
    var Countarr = 0;
    for (var j = 0; j < rowLength; j++) {
        if ($("#ChkSelect-" + j).prop('checked')) {
            var Rowno = j;

            GridJdata[Countarr] = {

                "KeyNo": $("#HKey_Number").val()
                , "ExpDate": $('#TxtDateClosure-' + Rowno).val()
                 , "CurrentStatus": $("#ddlComplete-" + Rowno).find('option:selected').text()
                 , "Statusremark": $("#TxtRemark-" + Rowno).val()
                 , "completionDt": $("#TxtCompleteDt-" + Rowno).val()
                 , "ClosureRemark": $("#TxtClosureRemark-" + Rowno).val()
                 , "activId": $("#txtActId-" + Rowno).val()
                 , "RID": $("#txtOrderId-" + Rowno).val()
                 , "targetDate": $("#TxtTargetDate-" + Rowno).val()
                 , "Compcode": $("#HCompcode").val()
                 , "LoginUser": $("#HLoginName").val()


            }
            Countarr += 1;
        }
    }

    return GridJdata;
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

