var URL = "PackingReport.aspx";
$(document).ready(function () {


    $('#txtdate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $("#Btnshow").click(function () {
        BindReport();
    });
    $('#DDLPremises').change(function () {
        var Compname = $('#DDLPremises').find('option:selected').attr('title');

        $("#LblCompanyName").text(Compname);

    });
    $("#BtnPrint").click(function () {
        printData();
    });

});
function OnLoadMethod(Compname, RepDate, Compcode) {
    $("#HCompcode").val(Compcode);
    $("#LblCompanyName").text(Compname);
    $("#LblDate").text(RepDate);
    BindPremises();
    BindReport();
}
function BindReport() {
    var TblRow = "";
    var TotOrderQty = 0;
    var TotPreQty = 0;
    var TotTodayQty = 0;
    var TotTotalQty = 0;
    var TotBalQty = 0;
    var SelPremises = $('#DDLPremises').find('option:selected').val();
    var Date = $("#txtdate").val();

    var Seltype = $("input[name='RdDatatype']:checked").val();
    $('#TblPacking tr:gt(1)').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindReport",
        contentType: "application/json; charset=utf-8",
        data: { SelPremises: JSON.stringify(SelPremises), Date: JSON.stringify(Date), Seltype: JSON.stringify(Seltype) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {

                TblRow += '<tr>'
                TblRow += '<td style="width:130px;font-weight: normal;  text-align: Left;font-size: 12px;vertical-align: top; font-family: Tahoma; ">' + this.BuyerName + '</td>';
                TblRow += '<td style="width:130px;font-weight: normal;  text-align: Left;font-size: 12px;vertical-align: top; font-family: Tahoma; ">' + this.STYLENO + '</td>';
                TblRow += '<td style="width:140px;font-weight: normal;  text-align: Left;font-size: 12px;vertical-align: top; font-family: Tahoma; ">' + this.Colour + '</td>';
                TblRow += '<td style="width:130px;font-weight: normal;  text-align: Left;font-size: 12px;vertical-align: top; font-weight: normal; font-family: Tahoma; ">' + this.Item + '</td>';
                TblRow += '<td  style="width:60px;text-align: right;font-size: 12px; vertical-align: top;font-weight: normal; font-family: Tahoma;">' + this.OrderQty + '</td>';
                TblRow += '<td  style="width:60px;text-align: right;font-size: 12px; vertical-align: top;font-weight: normal; font-family: Tahoma;">' + this.PreQty + '</td>';
                TblRow += '<td  style="width:60px;text-align: right;font-size: 12px; vertical-align: top;font-weight: normal; font-family: Tahoma;">' + this.TodayQty + '</td>';
                TblRow += '<td  style="width:60px;text-align: right;font-size: 12px; vertical-align: top;font-weight: normal; font-family: Tahoma;">' + this.TotalQty + '</td>';
                TblRow += '<td  style="width:60px;text-align: right;font-size: 12px; vertical-align: top;font-weight: normal; font-family: Tahoma;">' + this.BalQty + '</td>';
                TblRow += '<td  style="width:100px;text-align: Left;font-size: 12px;vertical-align: top; font-weight: normal; font-family: Tahoma;">' + this.Remark + '</td>';

                TblRow += '</tr>'
                TotOrderQty += parseInt((this.OrderQty === "" ? "0" : this.OrderQty));
                TotPreQty += parseInt((this.PreQty === "" ? "0" : this.PreQty));
                TotTodayQty += parseInt((this.TodayQty === "" ? "0" : this.TodayQty));
                TotTotalQty += parseInt((this.TotalQty === "" ? "0" : this.TotalQty));
                TotBalQty += parseInt((this.BalQty === "" ? "0" : this.BalQty));
            });


            TblRow += '<tr>'
            TblRow += '<td  style="Font-weight:bold;font-size:12px;color:black; text-align: Left;font-size: 12px;vertical-align: top;  font-family: Tahoma;">Grand Total</td>';
            TblRow += '<td style="text-align: Left;font-size: 12px;vertical-align: top; font-weight: normal; font-family: Tahoma;"></td>';
            TblRow += '<td style="text-align: Left;font-size: 12px;vertical-align: top; font-weight: normal; font-family: Tahoma;"></td>';
            TblRow += '<td style="text-align: Left;font-size: 12px;vertical-align: top; font-weight: normal; font-family: Tahoma;"></td>';
            TblRow += '<td style="Font-weight:bold;font-size:12px;color:black;text-align: right;font-size: 12px; vertical-align: top;font-family: Tahoma;">' + TotOrderQty + '</td>';
            TblRow += '<td style="Font-weight:bold;font-size:12px;color:black;text-align: right;font-size: 12px; vertical-align: top;font-family: Tahoma;">' + TotPreQty + '</td>';
            TblRow += '<td style="Font-weight:bold;font-size:12px;color:black;text-align: right;font-size: 12px; vertical-align: top;font-family: Tahoma;">' + TotTodayQty + '</td>';
            TblRow += '<td style="Font-weight:bold;font-size:12px;color:black;text-align: right;font-size: 12px; vertical-align: top;font-family: Tahoma;">' + TotTotalQty + '</td>';
            TblRow += '<td style="Font-weight:bold;font-size:12px;color:black;text-align: right;font-size: 12px; vertical-align: top;font-family: Tahoma;">' + TotBalQty + '</td>';
            TblRow += '<td></td>';

            TblRow += '</tr>'


            $('#TblPacking').append(TblRow);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
function BindPremises() {

    $('#DDLPremises').find('option').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindPremises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: true, // Back Space problem load error page when false it
        success: function (response) {
            var cCompcode = $("#HCompcode").val();

            $('#DDLPremises').append($("<option selected='true'></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                if (cCompcode !== this.CompCode)
                    $('#DDLPremises').append($("<option title='" + this.COMPANY + "'></option>").attr("value", this.CompCode).text(this.PREMISES));
                else
                    $('#DDLPremises').append($("<option title='" + this.COMPANY + "' selected='selected'></option>").attr("value", this.CompCode).text(this.PREMISES));

            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function printData() {

    var divToPrint = document.getElementById("PrintTable");
    newWin = window.open("");
    newWin.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head></head>');
    newWin.document.write('<style> #PrintTable { page-break-inside: auto; }  thead {display: table-header-group;}      </style>');
    newWin.document.write(divToPrint.outerHTML);
    newWin.document.write('</html>');
    newWin.print();
    //  newWin.close();



}
