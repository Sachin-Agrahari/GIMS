var URL = "Default.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    $('#TxtDateOn').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    BindItem(1);
    BindType(2);
    BindSize(3);
    BindBrand(4);
    BindPremises(5);
    BindHTMLGrid(0);
    $("#Btnshow").click(function () {
        HighLightButton(1);
        BindHTMLGrid(0);
    });

    $("#DDLItem").change(function () {
        HighLightButton(0);

        $("#DDLtype option").filter(function (index) { return $(this).val() === '0' }).attr('selected', 'selected');
        $("#DDLSize option").filter(function (index) { return $(this).val() === '0' }).attr('selected', 'selected');
        $("#DDLBrand option").filter(function (index) { return $(this).val() === '0' }).attr('selected', 'selected');
        $("#DDLPremises option").filter(function (index) { return $(this).val() === '' }).attr('selected', 'selected');


        BindType(2);
        BindSize(3);
        BindBrand(4);
        BindPremises(5);
        // BindHTMLGrid(0);
    });

    $("#DDLtype").change(function () {
        HighLightButton(0);
        $("#DDLSize option").filter(function (index) { return $(this).val() === '0' }).attr('selected', 'selected');
        $("#DDLBrand option").filter(function (index) { return $(this).val() === '0' }).attr('selected', 'selected');
        $("#DDLPremises option").filter(function (index) { return $(this).val() === '' }).attr('selected', 'selected');

        BindSize(3);
        BindBrand(4);
        BindPremises(5);
        //BindHTMLGrid(0);
    });
    $("#DDLSize").change(function () {
        HighLightButton(0);
        $("#DDLBrand option").filter(function (index) { return $(this).val() === '0' }).attr('selected', 'selected');
        $("#DDLPremises option").filter(function (index) { return $(this).val() === '' }).attr('selected', 'selected');

        BindBrand(4);
        BindPremises(5);
        // BindHTMLGrid(0);
    });

    $("#DDLBrand").change(function () {
        HighLightButton(0);
        $("#DDLPremises option").filter(function (index) { return $(this).val() === '' }).attr('selected', 'selected');

        BindPremises(5);
        // BindHTMLGrid(0);
    });


    $("#DDLPremises").change(function () {
        HighLightButton(0);
        // BindHTMLGrid(0);
    });

    $('#TxtDateOn').change(function () {
        HighLightButton(0);
    });


});


function BindItem(CtrlIndex) {
    var Item = $("#DDLItem").find("Option:selected").val();
    var Type = $("#DDLtype").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Brand = $("#DDLBrand").find("Option:selected").val();
    var Premises = $("#DDLPremises").find("Option:selected").val();
    var Date = $('#TxtDateOn').val();


    $("#DDLItem").find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownItem",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), Item: JSON.stringify(Item), Type: JSON.stringify(Type), Size: JSON.stringify(Size), Brand: JSON.stringify(Brand), Premises: JSON.stringify(Premises), Date: JSON.stringify(Date) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#DDLItem").append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLItem").append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindType(CtrlIndex) {
    var Item = $("#DDLItem").find("Option:selected").val();
    var Type = $("#DDLtype").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Brand = $("#DDLBrand").find("Option:selected").val();
    var Premises = $("#DDLPremises").find("Option:selected").val();
    var Date = $('#TxtDateOn').val();


    $("#DDLtype").find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownItem",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), Item: JSON.stringify(Item), Type: JSON.stringify(Type), Size: JSON.stringify(Size), Brand: JSON.stringify(Brand), Premises: JSON.stringify(Premises), Date: JSON.stringify(Date) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#DDLtype").append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLtype").append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindSize(CtrlIndex) {
    var Item = $("#DDLItem").find("Option:selected").val();
    var Type = $("#DDLtype").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Brand = $("#DDLBrand").find("Option:selected").val();
    var Premises = $("#DDLPremises").find("Option:selected").val();
    var Date = $('#TxtDateOn').val();


    $("#DDLSize").find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownItem",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), Item: JSON.stringify(Item), Type: JSON.stringify(Type), Size: JSON.stringify(Size), Brand: JSON.stringify(Brand), Premises: JSON.stringify(Premises), Date: JSON.stringify(Date) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#DDLSize").append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLSize").append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindBrand(CtrlIndex) {
    var Item = $("#DDLItem").find("Option:selected").val();
    var Type = $("#DDLtype").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Brand = $("#DDLBrand").find("Option:selected").val();
    var Premises = $("#DDLPremises").find("Option:selected").val();
    var Date = $('#TxtDateOn').val();


    $("#DDLBrand").find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownItem",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), Item: JSON.stringify(Item), Type: JSON.stringify(Type), Size: JSON.stringify(Size), Brand: JSON.stringify(Brand), Premises: JSON.stringify(Premises), Date: JSON.stringify(Date) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#DDLBrand").append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLBrand").append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function BindPremises(CtrlIndex) {
    var Item = $("#DDLItem").find("Option:selected").val();
    var Type = $("#DDLtype").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var Brand = $("#DDLBrand").find("Option:selected").val();
    var Premises = $("#DDLPremises").find("Option:selected").val();
    var Date = $('#TxtDateOn').val();


    $("#DDLPremises").find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownItem",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), Item: JSON.stringify(Item), Type: JSON.stringify(Type), Size: JSON.stringify(Size), Brand: JSON.stringify(Brand), Premises: JSON.stringify(Premises), Date: JSON.stringify(Date) },
        dataType: "json",
        async: false,
        success: function (response) {

            $("#DDLPremises").append($("<option selected='true'></option>").attr("value", "").text("-Select-"));
            $.each(response.d, function () {
                $("#DDLPremises").append($("<option onclick='DrpDownSelect(this);'></option>").attr("value", this.DataId).text(this.DataValue));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function BindHTMLGrid(CtrlIndex) {
    var Item = $("#DDLItem").find("Option:selected").val();
    var Type = $("#DDLtype").find("Option:selected").val();
    var Size = $("#DDLSize").find("Option:selected").val();
    var StockType = $("#DDLStockType").find("Option:selected").val();
    var Brand = $("#DDLBrand").find("Option:selected").val();
    var Premises = $("#DDLPremises").find("Option:selected").val();
    var Date = $('#TxtDateOn').val();


    $("#DvHtmlTable").empty();
    $("#Dv_PrintTable").empty();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindGrid",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex), Item: JSON.stringify(Item), Type: JSON.stringify(Type), Size: JSON.stringify(Size), Brand: JSON.stringify(Brand), Premises: JSON.stringify(Premises), Date: JSON.stringify(Date),StockType:JSON.stringify(StockType) },
        dataType: "json",
        async: false,
        success: function (response) {

           //$("#DvHtmlTable").append("<table id='Tblmain'  border='0' cellspacing='0' cellpadding='3'  class='cell-border tblGD' bordercolor='#7e7e7e' style='font: normal 11px Arial, Helvetica, sans-serif; border-collapse: collapse;width:100% '> ");
            $("#DvHtmlTable").append(response.d);
            $('.tblGD').DataTable({
                "scrollY": "400px",
                "scrollCollapse": true,
                "paging": false,
                "scrollX": true,
                //fixedColumns: {
                //    leftColumns: 3,
                //    rightColumns: 1
                //}
            });
            
            $("#Dv_PrintTable").append(response.d.replace('tblGD', ''));


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

  

    //$('#Tblmain').DataTable({

    //    "bPaginate": false,
    //    "bFilter": false,
    //    "bSort": false,
    //    "bInfo": false,     
    //    "sScrollY": "500px",
    //    "bScrollCollapse": true,
    //});
}

function HighLightButton(Type) {
    if (Type == 0)
        $("#Btnshow").removeClass("Button").addClass("HighlightButton");
    else
        $("#Btnshow").removeClass("HighlightButton").addClass("Button");
}
