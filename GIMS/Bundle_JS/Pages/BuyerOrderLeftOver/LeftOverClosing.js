import { APIURL } from "/Bundle_JS/Helper/helper.js"
export function LeftOverFabricMainGrid(username = "developer", ViewAll, MatType, ShippedOnly) {
    $("#leftOver_fabric_grid").jqGrid({
        datatype: "json",
        url: `${APIURL}/BuyerOrder/GetStyleLeftOverClosing?UserID=${username}&ViewAll=${ViewAll}&MatType=${MatType}&ShippedOnly=${ShippedOnly}`,
        colModel: [
            { label: 'Premises', name: 'ProdPremises', index: "ProdPremises", width: 90, sortable: false },
            { label: 'Buyer', name: 'Buyer', index: 'Buyer', sortable: false, width: 130 },
            {
                label: 'Style', name: 'Style', index: 'Style', sortable: false, width: 100, formatter: function (cellVal, options, rowObject) {
                    return `<span> ${rowObject ?.FR_StyleNO} <br> <br> ${rowObject ?.KEY_NUMBER} </span>`
                }
            },
            {
                label: '<div class="pd-title"><span class="th-first-span">PD Merchant</span><br/> <span>Prod Merchant</span></div>', name: '', index: '', sortable: false, width: 100, formatter: function (cellVal, options, rowObject) {
                    return `<span> ${rowObject ?.PDMerchant} <br> <br> ${rowObject ?.ProdMerchant} </span>`
                }
            },
            { label: 'Description', name: 'Descr', index: 'Descr', width: 80, sortable: false },
            { label: 'Last <br>Shipped <br> Date', name: 'Final_Ship_Date', index: 'Final_Ship_Date', width: 90, sortable: false, formatter: 'date', formatoptions: { srcformat: 'Y-m-d', newformat: 'd-M-Y' }, },
            { label: 'Order <br> Qty', name: 'OrderQty', index: 'OrderQty', align: "end", sortable: false, width: 70, },
            { label: "Shipped <br> Qty", name: "ShippedQty", index: "ShippedQty", align: "end", sortable: false, width: 70, },
            {
                label: "Shipped <br>%", name: "", index: "ShipPer", sortable: false, width: 70, align: "end", formatter: function (cellVal, options, rowObject) {
                    return `${Math.trunc(rowObject.ShipPer)} %`
                }
            },
            { label: "Cancelled <br> Qty", name: "CancelQty", index: "CancelQty", align: "end", sortable: false, hidden: true, width: 70, },
            { label: "Item", name: "item", index: "item", align: "start", sortable: false, width: 250, },
            //{ label: "Fabric", name: "Ordered_Qty", index: "Ordered_Qty",  align: "end", sortable: false, width: 130, },
            //{ label: "Print Colour", name: "AvQty", index: "AvQty",  align: "end", sortable: false, width: 110, },
            //{ label: "Quality", name: "Remark", index: "Remark",  align: "center", sortable: false, width: 110, },
            { label: "Process", name: "Process", index: "Process", width: 60, },
            { label: "UOM", name: "Uom", index: "Uom", width: 50, },
            { label: "Store", name: "Qty_In_Stock", index: "Qty_In_Stock", width: 60, align: "end", },
            { label: "Reusable", name: "Transfer_Qty", index: "Transfer_Qty", width: 60, align: "end", },
            {
                label: "", name: "", index: "", formatter: function (cellVal, options, rowObject) {
                    return `<span style="cursor: pointer; text-decoration: underline" onclick="handleRowLink('${rowObject ?.KEY_NUMBER}','${MatType}')">Click <br> To Update</span>`
                }, width: 90, align: "center",
            },

        ],
        loadonce: true,
        width: 1500,
        height: window.innerHeight - 150,
        rowNum: 50,
        autowidth: false,
        gridview: true,
        cmTemplate: { sortable: false },

        shrinkToFit: false,
        loadComplete: function () {
            var idDetails = jQuery("#leftOver_fabric_grid").getDataIDs();
            if (idDetails.length == 0) {
                window.parent.closeLeftOverDashboard()
            }
        }
    })
        .jqGrid("setGroupHeaders", {
            useColSpanStyle: true,
            groupHeaders: [
                { startColumnName: "Qty_In_Stock", numberOfColumns: 2, titleText: "Qty" }
            ]
        }
        );
    //.setGridWidth(Math.round($(window).width() - 50, true)).


}


$('#leftOver_fabric_grid').css('display', 'block');



function handleRowLink(keyNumber, MatType) {
    window.open(`/BuyerOrder/BuyerOrderLeftOver?KeyNumber=${keyNumber}&MatType=${MatType}`, "_blank", "width=1130, height=800, top=100, left=400")
}



window.handleRowLink = handleRowLink
