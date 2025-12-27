import { APIURL } from "/Bundle_JS/Helper/helper.js"
export function BindGrid(KeyNumber, MatType) {
     

    $("#buyerOrderBOM_grid").jqGrid({
        datatype: "json",
        url: `${APIURL}/BOM/StyleBOMList?Key_number=${KeyNumber}&MatType=${MatType}`,
        colModel: [
            { label: 'Style', name: 'StyleNo', index: "StyleNo", width: 120, sortable: false },
            { label: 'Key#', name: 'Key_number', index: 'Key_number', sortable: false, width: 60 },
            { label: 'Item', name: 'Item', index: 'Item', sortable: false, width: 250 },

            { label: 'Consumption', name: 'Matavg', index: 'Matavg', align: 'right', width: 80, sortable: false },
            { label: 'Required<br/>Qty', name: 'Required_QTY', index: 'Required_QTY', align: 'right', width: 60, sortable: false },
            { label: 'Requisition<br/>Qty', name: 'Requisition_Qty', index: 'Requisition_Qty', align: 'right', width: 60, sortable: false },
            { label: 'PO<br/>Qty', name: 'PO_Qty', index: 'PO_Qty', width: 60, align: 'right', sortable: false },
            { label: 'Grn<br/>Qty', name: 'Grn_Qty', index: 'Grn_Qty', width: 60, align: 'right', sortable: false },
            { label: 'Issue<br/>Qty', name: 'Issue_Qty', index: 'Issue_Qty', width: 60, align: 'right', sortable: false },
            { label: 'Available<br/>Qty', name: 'Available_Qty', index: 'Available_Qty', width: 60, align: 'right', sortable: false },
            {
                label: '', name: 'Transfer_Style', index: 'Transfer_Style', width: 150, align: 'right', sortable: false
                , formatter: function (cellVal, options, rowObject) {
                    return `<select  class="w-100" type="text" id="ddlStyle-${options.rowId}" value="0" style="text-align: right;width: 150px;"  > </select> `
                }
            },
            {
                label: 'Transfer<br/>Qty', name: 'Transfer_Qty', index: 'Transfer_Qty', width: 60, align: 'right', sortable: false
                , formatter: function (cellVal, options, rowObject) {
                    return `<input class="w-100" type="text" id="txtTransfer-${options.rowId}" value="0" style="text-align: right;width: 50px;" onblur="validate(${options.rowId})">`
                }
            },
            { label: "Accessory", name: "Accessory", index: "Accessory", width: 60, hidden: true },
            { label: "Type", name: "Type", index: "Type", width: 60, hidden: true },
            { label: "Size", name: "Size", index: "Size", width: 60, hidden: true },
            { label: "ColourId", name: "ColourId", index: "ColourId", width: 60, hidden: true },
            { label: "StyleId", name: "StyleId", index: "StyleId", width: 60, hidden: true },
            { label: "Import", name: "Import", index: "Import", width: 60, hidden: true },

        ],
        loadonce: true,
        width: 1600,
        height: window.innerHeight - 150,
        rowNum: 50,
        autowidth: true,
        gridview: true,
        cmTemplate: { sortable: false },
        shrinkToFit: false,
        loadComplete: function () {
            var idDetails = jQuery("#buyerOrderBOM_grid").getDataIDs();

            for (var j = 0; j < idDetails.length; j++) {
                var RowNo = idDetails[j];
                var KeyNo = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Key_number');
                var Style = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'StyleId');
                var Accessory = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Accessory');
                var Type = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Type');
                var Size = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Size');
                var Colour = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'ColourId');
                var Import = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Import');

                getStyleList(RowNo, KeyNo, Style, Accessory, Type, Size, Colour, Import);

            }

        }
    });
    //.setGridWidth(Math.round($(window).width() - 50, true)).
}


async function getStyleList(RowNo, KeyNo, Style, Accessory, Type, Size, Colour) {
    let res = await fetch(`${APIURL}/BOM/GetStyleListRequisitionTobeMade?Key_number=${KeyNo}&MatType=A&Accessory=${Accessory}&Type=${Type}&Size=${Size}&Colour=${Colour}&Import=${Import}`);
    let data = await res.json();
    console.log(data);
    $("#ddlStyle-" + RowNo).find("option").remove();
    $("#ddlStyle-" + RowNo).append(`<option value=''></option>`);
    // $("#ddlStyle-" + RowNo).append(`<option value='Resuable'>Resuable</option>`); 
    data.forEach(el => {
        $("#ddlStyle-" + RowNo).append(`<option title='${el.Available_Qty}' value='${el.StyleId}'>${el.StyleNo} (${el.Key_number}) : ${el.Available_Qty}</option>`);
    })
}

function validate(rowId) {
    let TransferQty = parseInt($(`#txtTransfer-${rowId}`).val())
    let rowData = $("#buyerOrderBOM_grid").jqGrid("getRowData", rowId)
    let Available_Qty = Number(rowData ?.Available_Qty);

    if (Available_Qty < TransferQty) {
        alert("Please enter valid Quantity");
        $(`#txtTransfer-${rowId}`).val("0");
    }

}

//$('#buyerOrderBOM_grid').css('display', 'block');

$("#btnSave").click(function () {
    
    var GridJdata = new Array();
    var idDetails = jQuery("#buyerOrderBOM_grid").getDataIDs();
    for (var j = 0; j < idDetails.length; j++) {
        var RowNo = idDetails[j];
        var KeyNo = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Key_number');
        var StyleId = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'StyleId');
        var Accessory = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Accessory');
        var Type = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Type');
        var Size = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Size');
        var Colour = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'ColourId');
        var Import = $('#buyerOrderBOM_grid').jqGrid('getCell', RowNo, 'Import');

        var Style = $("#ddlStyle-" + RowNo).find("option:selected").val();
        var Transfer = $("#txtTransfer-" + RowNo).val();

        if (Transfer > 0 && Style > 0) {
            GridJdata[Arrindex] = {
                "Key_number": KeyNo
                , "StyleId": StyleId
                , "Accessory": Accessory
                , "Type": Type
                , "Size": Size
                , "ColourId": Colour
                , "Import": Import
                , "TransferStyleId": Style
                , "BOQty": Transfer
            }

            Arrindex += 1;
        }


        //getStyleList(RowNo, KeyNo, Style, Accessory, Type, Size, Colour, Import);
    }

    if (GridJdata.length > 0) {

        $.ajax({
            type: 'POST',
            url: "/BuyerOrder/BuyerOrderMatSplitSave",
            data: "{objBom:" + JSON.stringify(GridJdata) + "}",
            contentType: 'application/json; charset=utf-8',
            dataType: 'json',
            success: function (r) { 

            }
        });

    }


  //alert("test");
});


window.validate = validate
