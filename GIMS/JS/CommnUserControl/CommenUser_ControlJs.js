$(document).ready(function () {

    BindPremises();
    
    $("#td_open").hide();
    $("#btn_open").click(function () {
     $("#td_open").show();
    })
})
//BindCommanuser_Control
function BindCommonuserGrid() {
    $("#CommonUser_Grid").jqGrid("clearGridData");
    jQuery("#CommonUser_Grid").jqGrid({
        url: 'Default.aspx?ExtType=GetNewBatchInfo',
        datatype: "json",
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        colNames: ['Buyer Name', 'Style', 'Key Number','Bo Order Qty </br> With Extra%','Cutting Order Qty', 'Current Qty','Bal Qty'],
        colModel: [
                    { name: 'BuyerName', index: 'BuyerName', width: 100, stype: 'text' },               	   
               	    { name: 'Style', index: 'Style', width: 180, editable: false, search:true },
               	    { name: 'KeyNumber', index: 'KeyNumber', width: 150, editable: false },
                    { name: 'OrderQty', index: 'OrderQty', width: 120, align: "center",sortable: true, editable: false },
                    { name: 'CuttingOrderQty', index: 'CuttingOrderQty', align: "center", width: 100, editable: false },
                    { name: 'CurrentQty', index: 'CurrentQty', align: "center", width: 100, editable: false },
                    { name: 'BalQty', index: 'BalQty', align: "center", width: 100, editable: false },
                   ],
        rowNum: 50,
        mtype: 'GET',
        loadonce: true,
        sortname: 'BatchId',
        viewrecords: false,
        sortorder: 'desc',
        width: 568,
        height: 'Auto'
    });
    //Hide Columns
    //jQuery("#CommonUser_Grid").jqGrid('hideCol', ["BatchId"]);
    jQuery("#jqGridCommonUser_Grid").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });

}
//Bind Premises
function BindPremises() {
    $.ajax(
    {
        type: "GET",
        url: "CommanUser.aspx/Premises",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        success: function (response) {
            $.each(response.d, function () {
                $("select[name='DDL_Premises']").append($("<option></option>").attr("value", this.Id).text(this.Premise));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}
