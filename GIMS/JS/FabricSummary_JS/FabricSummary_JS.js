var URL = "ProdBillPassing.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
$(document).ready(function () {
    Report('17-0561');
});
function OnLoadCallEditMethod(CompCode, Company, Factory, Username, Compname, Mode, DeletePer) {
  
}
function Report(KeyNo) {

    $.ajax({
        type: 'POST',
        url: "MarchentUC.ascx/GetFabricStatus",
        data: "{KeyNo:" + JSON.stringify(KeyNo) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            $("#dv_Fabric").append(response.d);
        }
    });

}
