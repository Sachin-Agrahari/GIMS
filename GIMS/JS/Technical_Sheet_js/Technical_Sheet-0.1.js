var URL2 = "";
var URL = "DefaultPOP.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {

    $('#txtDDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", 0);

    //$("#btnView").click(function () {
    //    BindLineNo();
    //});

    $("#txtDDate").change(function () {
        BindData();
    });
    $("#ddlPremises").change(function () {
        BindData();
    });


    $("#btnView").click(function () {
        var Premises = $("#ddlPremises").find('option:selected').val();
        var Date = $("#txtDDate").val();
        //if (Premises == 0) {
        //    alert('Please select Premises !');
        //    return;
        //}
        if (Date == '') {
            alert('Please select Date !');
            return;
        }

        BindPrintData();
        printpage();
        //setTimeout(function () {
        //    ExportToExcel();
        //}, 500);

        //$("#DvBuyerSelPopup").dialog({
        //    title: "Choose Buyer",
        //    width: 350,
        //    height: 100,
        //    resizable: false,
        //    modal: true,
        //    autoOpen: true,
        //    position: ['center', 'center'],
        //}).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $("#BtnDone").click(function () {
        var Buyer = $("#DDLBuyers").find('option:selected').val();
        if (Buyer == 0) {
            alert('Please select Buyer To view report !');
            return;
        }
        //  $("#DvBuyerSelPopup").dialog('close');

        BindPrintData();

        $("#dvPrint_Table").dialog({
            title: "Inspection Report",
            width: 950,
            height: 600,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });


    $("#btnCancel").click(function () {

        $("#btnAdd").val('Add');
        $("#Hid").val(0);

        $("#btnCancel").hide();
        $("#btnAdd").css('width', '75px');

        $("#ddlType").prop("disabled", false);
        $("#TxtStyle").prop("disabled", false);
        ResetControl();
    });

    $("#btnAdd").click(function () {

        if (Validate() == false)
            return;


        if ($("#btnAdd").val() == 'Update') {
            SaveRecord();
            $("#btnAdd").val('Add');
            $("#btnCancel").hide();
            $("#Hid").val(0);
            BindData();
            $("#ddlType").prop("disabled", false);
            $("#TxtStyle").prop("disabled", false);
        }
        else {
            //if (ValidateQty(0, 1) == false)
            //    return;

            if (document.getElementById("txtfileupload1").files.length == 0
                    && document.getElementById("txtfileupload1").files.length == 0
                    && document.getElementById("txtfileupload1").files.length == 0) {
                alert("Select Sktech");
                return;
            }

            SaveRecord();
            // addMoreRows();
        }
     


    });
    $("#btnSave").click(function () {
        if (ValidateQty(1, 3) == false)
            return;

        if ($("#ddlIncharge").find("option:selected").val() == "0") {
            alert('Select Incharge');
            return;
        }

        if ($("#ddlQA").find("option:selected").val() == "0") {
            alert('Select QA');
            return;
        }
        SaveRecord();


    });
    $("#BtnPrint").click(function () {
        printpage();
    });
    $('#BtnExcel').click(function () {
        var Buyer = $("#DDLBuyers").find('option:selected').val();
        if (Buyer == 0) {
            alert('Please select Buyer To Export report !');
            return;
        }

        BindPrintData();

        setTimeout(function () {
            ExportToExcel();
        }, 500);

    });


    $("#txtfileupload1").change(function () {
        readURL(this, "img1");
    });

    $("#txtfileupload2").change(function () {
        readURL(this, "img2");
    });

    $("#txtfileupload3").change(function () {
        readURL(this, "img3");
    });


});

function readURL(input, Name) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#' + Name).attr('src', e.target.result);
        }

        reader.readAsDataURL(input.files[0]); // convert to base64 string
    }
}


function DeleteRow(id) {
    
    $("#DvConfirm").dialog({
        title: "Warning !",
        width: 200,
        height: 130,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Yes": function () {

                var Hid = $("#Hid" + id).val();

                $.ajax({
                    type: 'POST',
                    url: URL + "/DeleteRecord",
                    data: "{ID:" + JSON.stringify(Hid) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert("Record Delete Sucessfully !");
                        BindData();
                    }
                });


                $(this).dialog("close");
            },
            "No": function () {
                $(this).dialog("close");
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


}

function OnLoadMethod(ApiPort, UserName) {
    $("#HUserName").val(UserName);
    URL2 = ApiPort;
    BindDropdown("#ddlPremises", 1);
}
function BindDropdown(Ctrl) {
    //var Fabric_Yarn_Ledger = GetParameter(Type); NewModal: JSON.stringify(Fabric_Yarn_Ledger)      

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Premises/BindPremises",
            data: { Fillter: "Prod" },
            success: function (data) {

                $(Ctrl).find('option').remove();
                $(Ctrl).append($("<option></option>").attr("value", "0").text("-Select-"));

                $.each(data, function (key, item) {
                    $(Ctrl).append($("<option></option>").attr("value", item.CompCode).text(item.N_CompCode));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindData() {

    var DDate = $("#txtDDate").val();
    var compcode = $("#ddlPremises").find("option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(compcode), DDate: JSON.stringify(DDate) },
            dataType: "json",
            async: false,
            success: function (response) {

                var rowCount = 0;

                $("#tblDefect_and_Solution").find("tr:gt(2)").remove();

                $.each(response.d, function () {

                    rowCount++;
                    if (this.MailFlag == 'Y') {
                        $("#btnAdd").hide();
                    } else
                        $("#btnAdd").show();

                    var recRow = '  <tr id="rowCount' + rowCount + '" style="vertical-align: top;" >';
                    recRow = recRow + '<td class="InHead" rowspan=2> ' + rowCount + '</td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase"> <Label id="dfdfd' + rowCount + '" name="StyleNo">' + this.Compcode + ' </label>  <br/> <input type="hidden" id="Hid' + rowCount + '" value="' + this.id + '" /> <Label id="LblType' + rowCount + '" name="LineNo">' + this.DType + ' </label>  </td>  ';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase" rowspan=2> <Label id="Lblfabric' + rowCount + '" name="fabric">' + this.fabric + ' </label> <br/><br/>  <Label id="LblOperation' + rowCount + '" name="Operation">' + this.Operation + ' </label></td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase" rowspan=2> <Label id="LblProblem' + rowCount + '" name="KeyNumber">' + this.Problem + ' </label></td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase" rowspan=2> <Label id="LblOrSolution' + rowCount + '" name="OrSolution">' + this.OrSolution + ' </label></td>';
                    recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" rowspan=2 > <Label id="LblSolution' + rowCount + '" name="KP"  >' + this.Solution + ' </label> </td>';

                    var URL = "";
                    if (this.Url != "")
                        URL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url + "\");'><img id='Img1_" + rowCount + "' src='/GIMS_DOCUMENTS/TechnicalSheet/" + this.Url + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" rowspan=2>' + URL + ' </td>';

                    URL = "";
                    if (this.Url2 != "")
                        URL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url2 + "\");'><img id='Img2_" + rowCount + "' src='/GIMS_DOCUMENTS/TechnicalSheet/" + this.Url2 + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" rowspan=2>' + URL + ' </td>';

                    URL = "";
                    if (this.Url3 != "")
                        URL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url3 + "\");'><img id='Img3_" + rowCount + "' src='/GIMS_DOCUMENTS/TechnicalSheet/" + this.Url3 + "' style='max-height: 200px;max-width: 200px;'  /></a>";
               //     recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" rowspan=2 >' + URL + ' </td>';

       
                    recRow = recRow + '<td class="InHead" rowspan=2 >';
                    if (this.MailFlag != 'Y') {
                        recRow = recRow + '<img src="../../../../images/Edit1.png" style="width:20px;height:20px" id="Del' + rowCount + '" onClick="RowEditRecord(' + rowCount + ')" title="Edit Record"/>'
                        recRow = recRow + '<img src="../../../../images/Delete.png" style="width:20px;height:20px;padding-left:5px;" id="Del' + rowCount + '" onClick="DeleteRow(' + rowCount + ')" title="Delete  Record"/>'
                    }

                    recRow = recRow + '</td>';
                    recRow = recRow + ' </tr>';


                    recRow = recRow + '  <tr id="rowCount' + rowCount + '" style="vertical-align: top;" >';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase"> ' + this.DDate + ' <br/> <Label id="LblStyle' + rowCount + '" name="StyleNo"> ' + this.Style + ' </label> </td> ';
                    recRow = recRow + ' </tr>';

                    $('#tblDefect_and_Solution').append(recRow);
                });

              

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (character == '.')
        return false;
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

function SaveRecord() {

    var UserName = $("#HUserName").val();
    var DDate = $("#txtDDate").val();
    var Compcode = $("#ddlPremises").find("option:selected").val()
    var DType = $("#ddlType").find("option:selected").text()
    var Style = $("#TxtStyle").val();
    var Problem = $("#TxtProblem").val();
    var Solution = $("#TxtSolution").val();

    var Fabric = $("#TxtFabric").val();
    var OrSolution = $("#TxtOrSolution").val();
    var C_Operation = $("#TxtC_Operation").val();

    var id = $("#Hid").val();

    $.ajax({
        type: 'POST',
        url: URL + "/SaveRecord",
        data: "{DDate:" + JSON.stringify(DDate) + ",Compcode:" + JSON.stringify(Compcode) + ",DType:" + JSON.stringify(DType)
            + ",Style:" + JSON.stringify(Style) + ",Problem:" + JSON.stringify(Problem) + ",Solution:" + JSON.stringify(Solution)
            + ",EnteredBy:" + JSON.stringify(UserName) + ",id:" + JSON.stringify(id) + ",Fabric:" + JSON.stringify(Fabric)
            + ",OrSolution:" + JSON.stringify(OrSolution) + ",C_Operation:" + JSON.stringify(C_Operation) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) >= 1) {

                if (document.getElementById("txtfileupload1").files.length != 0)
                    UploadFile(response.d, 1);
                if (document.getElementById("txtfileupload2").files.length != 0)
                    UploadFile(response.d, 2);
                if (document.getElementById("txtfileupload3").files.length != 0)
                    UploadFile(response.d, 3);
 
                //   }


                alert("Record saved Sucessfully !");
                ResetControl();

            }
            else {
                alert("Some Error occur !");
            }
        }
    });
}

function UploadFile(ID, Type) {
    var fileUpload = $("#txtfileupload" + Type).get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);
    //var ID_ = $("#Htxtid").val();

    $.ajax({
        url: "Handler.ashx?id=" + ID + "&Type=" + Type,
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            // alert(result);
            BindData();
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}

function Validate() {

    var DDate = $("#txtDDate").val();
    if (DDate == "") {
        alert('Select Date !');
        return false;
    }

    var Compcode = $("#ddlPremises").find("option:selected").val()
    if (Compcode == "" || Compcode == "0") {
        alert('Select Premises !');
        return false;
    }

    var Style = $("#TxtStyle").val();

    if (Style == "") {
        alert('Please Enter Style !');
        return false;
    }

}
function BindPrintData() {

    var DDate = $("#txtDDate").val();
    var compcode = $("#ddlPremises").find("option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: URL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            data: { Compcode: JSON.stringify(compcode), DDate: JSON.stringify(DDate) },
            dataType: "json",
            async: false,
            success: function (response) {

                var rowCount = 1;

                $("#DvExcel").html('');
                var recRow = '';

                $.each(response.d, function () {
                
                    var recRow = ' <table style="box-shadow: 1px 1px 5px #CCC; border-radius: 2px; border: 1px solid #CCC; width: 750px;font-family: Calibri" class="auto-style1">';
                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td colspan="4" style="text-align:center" class="auto-style13"> ';
                    recRow = recRow + '    <div>  ';
                    recRow = recRow + '        <H2>TECHNICAL SHEET</H2>  ';
                    recRow = recRow + '    </div>  ';
                    recRow = recRow + ' </td> </tr>  ';



                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  > <Label> STYLE </Label> </td> ';
                    recRow = recRow + '     <td  >  ' + this.Style + ' </td> ';
                    recRow = recRow + "    <td Rowspan='11' >  <img src='/GIMS_DOCUMENTS/TechnicalSheet/" + this.Url + "' style='width:150px;height:200px;' /> </td> ";
                    if (this.Url2 != "")
                        recRow = recRow + "    <td Rowspan='11' >  <img src='/GIMS_DOCUMENTS/TechnicalSheet/" + this.Url2 + "' style='width:150px;height:200px;'  /> </td> ";
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td Colspan=2 ><br/> </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  > <Label> FABRIC </Label> </td> ';
                    recRow = recRow + '     <td  >  ' + this.fabric + ' </td> ';
                    //recRow = recRow + '     <td  >   </td> ';
                    //recRow = recRow + '     <td  >   </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td Colspan=4 ><br/> </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  colspan="2" > <Label> CRITICAL OPERATION : </Label> </td> ';
                    
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  > </td> ';
                    recRow = recRow + '     <td  >  ' + this.Operation + ' </td> ';      
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td Colspan=2 ><br/> </td> ';
                    recRow = recRow + '  </tr>  ';


                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  colspan="2" > <Label> PROBLEM : </Label> </td> ';                    
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  > </td> ';
                    recRow = recRow + '     <td  >  ' + this.Problem + ' </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td Colspan=2 ><br/> </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  colspan="2" > <Label> ORDINARY METHORD : </Label> </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  > </td> ';
                    recRow = recRow + '     <td  Colspan ="3">  ' + this.OrSolution + ' </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td Colspan=4 ><br/> </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  colspan="2" > <Label> IMPROVED METHORD: </Label> </td> ';
                    recRow = recRow + '  </tr>  ';

                    recRow = recRow + ' <tr> ';
                    recRow = recRow + '     <td  > </td> ';
                    recRow = recRow + '     <td  Colspan ="3">  ' + this.Solution + ' </td> ';
                    recRow = recRow + '  </tr>   </table> <div   class="PageBreakAfter"> </div>';



                    $('#DvExcel').append(recRow);

                    rowCount = rowCount+1

                });
                    //     $('#tblPrintInspectData').append(recRow);
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function OpenImage(Url) {

    var page = "";
    page = "/GIMS_DOCUMENTS/DefectSolution/" + Url;

    var $dialog = $('<div></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="780px" height="100%"></iframe>')
                   .dialog({
                       autoOpen: false,
                       modal: true,
                       height: 570,
                       width: 800,
                       title: ""
                   });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function printpage() {
    $("#BtnPrint").hide();
    $("#BtnExcel").hide();
    var ReportName = "Technical Sheet"
    var panel = document.getElementById("dvPrint_Table");
    var printWindow = window.open('', '', 'height=650,width=700,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 15mm;  }');
    printWindow.document.write(' .InHead {      padding-left: 3px;   }    .PageBreakAfter {  page-break-after: always;}');
    printWindow.document.write(' .InHeadright {   text-align: right;        padding-right: 3px;    }');
    printWindow.document.write(' @media screen {  .myButtons {  visibility: visible;        }    }');
    printWindow.document.write('@media print {    .myButtons {  visibility: hidden; }    }   .TblClass td{    padding-left:5px;   padding-right:5px;}');
    printWindow.document.write('</style><title>' + ReportName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    // printWindow.document.close();
  
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    $("#BtnPrint").show();
    // $("#BtnExcel").show();
    return false;
}

function RowEditRecord(RowNo) {

    $("#btnAdd").val('Update');
    $("#HSelRow").val(RowNo);
    $("#btnCancel").show();
    $("#btnAdd").css('width', '50px');

    var Hid = $('#Hid' + RowNo).val();
    var LblType = $('#LblType' + RowNo).text();
    var LblProblem = $('#LblProblem' + RowNo).html();
    var LblStyle = $('#LblStyle' + RowNo).text();
    var LblSolution = $('#LblSolution' + RowNo).html();

    var fabric = $('#Lblfabric' + RowNo).text();
    var Operation = $('#LblOperation' + RowNo).text();
    var OrSolution = $('#LblOrSolution' + RowNo).text();

    $("#ddlType").prop("disabled", true);
    $("#TxtStyle").prop("disabled", true);

    $("#ddlType option").filter(function (index) { return $(this).text().trim() === LblType.trim(); }).attr('selected', 'selected');
    var regex = /<br\s*[\/]?>/gi;
    $('#TxtStyle').val(LblStyle.trim());
    $('#TxtProblem').val(LblProblem.trim().replace(/<br>\\*/g, "\n"));
    $('#TxtSolution').val(LblSolution.trim().replace(/<br>\\*/g, "\n"));
    $('#Hid').val(Hid);

    $('#TxtFabric').val(fabric.trim());
    $('#TxtC_Operation').val(Operation.trim());
    $('#TxtOrSolution').val(OrSolution.trim());

    $('#img1').attr('src', $('#Img1_' + RowNo).attr('src'));
    $('#img2').attr('src', $('#Img2_' + RowNo).attr('src'));
    $('#img3').attr('src', $('#Img3_' + RowNo).attr('src'));

}

function ResetControl() {

    $('#TxtStyle').val('');
    $('#TxtProblem').val('');
    $('#TxtSolution').val('');

    $('#TxtFabric').val('');
    $('#TxtOrSolution').val('');
    $('#TxtC_Operation').val('');

    $('#img1').attr('src', '');
    $('#img2').attr('src', '');
    $('#img3').attr('src', '');

    $('#txtfileupload1').val('');
    $('#txtfileupload2').val('');
}

function ExportToExcel() {
    //var TableHtml = "<html xmlns='http://www.w3.org/1999/xhtml>";
    //TableHtml += "<head></head>";
    //TableHtml += "<Body>";
    //TableHtml += $('#DvExcel').html()
    //TableHtml += "</Body>";
    //TableHtml += "</html>";
    //window.open('data:application/vnd.ms-excel;filename=exportData.xlsx;' + encodeURIComponent(TableHtml));


    window.open('data:application/vnd.ms-excel;filename=ABD; ,' + encodeURIComponent($('#dvPrint_Table').html()));
}
function GetReAuditBal() {
    var TotalAuditQty = 0;
    var TotalPULLAuditQty = 0;
    var TotalSPEC = 0;
    var TotProdQty = $("#ddlKeyNumber").find('option:selected').val();
    var Style = $("#ddlStyle").find('option:selected').text();

    var rowCount = $('#tblDefect_and_Solution tr').length - 1;

    for (var row = 1; row < rowCount; row++) {
        var MatchStyle = $("#LblStyleNo" + row).text();
        var FailResult = $("#LblFail" + row).text();
        if (Style.trim() === MatchStyle.trim()) {
            if (FailResult.trim() == 'FAIL'.trim()) {
                TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
                TotalPULLAuditQty += parseFloat($("#LblPullAudit" + row).text());
                TotalSPEC += parseFloat($("#LblSpec" + row).text());
            }
        }
    }

    $("#TxtAuditQty").val(TotalAuditQty);
    $("#TxtAuditQty").attr('title', TotalAuditQty);
    $("#TxtPullAudit").val(TotalPULLAuditQty);
    $("#TxtSpec").val(TotalSPEC);
}
function ValidateQty(Cond, AddUpdate) {
    var ReAudit = $("#DDLReaudit").find('option:selected').val();
    if (ReAudit == 1) {
        if (AddUpdate == 1)
            var OldAuditQty = $("#TxtAuditQty").attr("title");
        var CurrAuditQty = $("#TxtAuditQty").val();
        if (parseFloat(OldAuditQty) < parseFloat(CurrAuditQty)) {
            alert('Re Audit Qty can`t be more than Failed Qty !');
            return false;
        }
        else {
            return true;
        }
    }


    var SelRow = $("#HSelRow").val();

    var TotalAuditQty = 0;
    var rowCount = $('#tblDefect_and_Solution tr').length - 1;

    var KeyNumber = $("#ddlKeyNumber").find("option:selected").text();

    for (var row = 1; row < rowCount; row++) {
        var LblKeyNumber = $("#LblKeyNumber" + row).text();
        var Reaudit = $("#LblReAudit" + row).text();
        if (Reaudit.trim() != 'RE AUDIT'.trim() && (KeyNumber == LblKeyNumber || Cond == 1)) {
            if (AddUpdate == 0 && SelRow == row)
                continue;

            TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
        }
    }

    var CurrAuduitQty = parseFloat($("#TxtAuditQty").val() == "" ? "0" : $("#TxtAuditQty").val());

    var AlreadyQty = (parseFloat(TotalAuditQty) + parseFloat(CurrAuduitQty));

    if (Cond == 0) {
        var ProdQty = $("#ddlKeyNumber").find("option:selected").val();
        if (AlreadyQty > parseFloat(ProdQty)) {
            alert('Production Qty (' + ProdQty + ') not match with Audit Qty (' + AlreadyQty + ')')
            return false;
        }
    }

    if (Cond == 1) {
        var ProdQty = $("#ddlLineNo").find("option:selected").attr("title");
        if (parseFloat(TotalAuditQty) != parseFloat(ProdQty)) {
            alert('Production Qty (' + ProdQty + ') not match with Audit Qty (' + TotalAuditQty + ')')
            return false;
        }
    }

}
