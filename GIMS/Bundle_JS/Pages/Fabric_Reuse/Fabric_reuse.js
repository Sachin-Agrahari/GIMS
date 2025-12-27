
import { FabricReuseApi } from "../../GlobalApi/Fabric_Reuse_API/Fabric_Reuse_Api.js";
let fabricSubIframeContainer = document.querySelector(".fabric-reuse-sub-iframe-container")
let fabricSubIframeContainerCloseBtn = document.getElementById("fabric-reuse-sub-iframe-close-btn")
let fabricSubIframe = document.getElementById("fabric-reuse-sub-iframe")

export function fabricMainGrid(User, MatType) {
    $("#fabric_reuse-main-grid").jqGrid({
        datatype: "json",
        url: FabricReuseApi(1, User, MatType),
        colModel: [
            { label: 'Requsition No.', name: 'Req_no', index: "Req_no", resizable: false, width: 80 },
            { label: 'Requsition Date', name: 'Req_date', index: 'Req_date', search: false, resizable: false, formatter: "date", formatoptions: { srcformat: 'Y-m-d', newformat: 'd-M-Y' } },//, formatter: 'date', formatoptions: { srcformat: 'd-M-Y', newformat: 'd-M-Y'}},
            { label: 'Merchant', name: 'Merchant', index: 'Merchant', resizable: false, },
            { label: 'PDMerchant', name: 'PDMerchant', index: 'PDMerchant', resizable: false, },
            { label: 'Buyer', name: 'Buyer', index: 'Buyer', resizable: false, width: 100 },
            { label: 'Style', name: 'STYLENO', index: 'STYLENO', resizable: false },
            { label: 'Key Number', name: 'Key_Number', index: 'Key_Number', resizable: false, width: 90 },
            //{ label: "Material", name: "Material", index: "Material", resizable: false, width: 550, search: true },
            { label: "Quantity", name: "Quantity", index: "Quantity", resizable: false, width: 90, align: "end", search: false },
            { label: "UOM", name: "UOM", index: "UOM", resizable: false, width: 50, align: "end", search: false, hidden: true },
            { label: "Units", name: "UNITS", index: "UNITS", resizable: false, width: 50, search: false, hidden: true },
            { label: "AccessoryID", name: "AccessoryID", index: "AccessoryID", resizable: false, hidden: true },
            { label: "AccTypeID", name: "AccTypeID", index: "AccTypeID", resizable: false, hidden: true },
            { label: "SizeID", name: "SizeID", index: "SizeID", resizable: false, hidden: true },
            { label: "ColourID", name: "ColourID", index: "ColourID", resizable: false, hidden: true },
            { label: "MerchantID", name: "MerchantID", index: "MerchantID", resizable: false, hidden: true },
            { label: "ProdMerchantID", name: "ProdMerchantID", index: "ProdMerchantID", resizable: false, hidden: true },
            { label: "Import", name: "Import", index: "Import", resizable: false, hidden: true },
            {
                label: "", name: "", index: "", resizable: false, search: false, formatter: (cellvalue, options, rowObject) => {
                    return `<div class="fabric-main-show-btn" onclick="handleMainGridClick(${options.rowId})">Show</div>`
                }, width: 50
            },
            { label: "CompCode", name: "CompCode", index: "CompCode", resizable: false, hidden: true },
        ],
        loadonce: true,
        height: window.innerHeight - 100,
        rowNum: 50,
        autowidth: true,
        forceFit: true,
        pager: "#fabric_reuse-main-pager",

    });

    $("#fabric_reuse-main-grid").jqGrid('filterToolbar', {
        autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn"
    });

}

function handleMainGridClick(rowId) {

    let data = jQuery('#fabric_reuse-main-grid').getRowData(rowId)
    fabricSubIframeContainer.style.display = "flex";
    fabricSubIframe.src = `/Requsition/RequisitionStock_Resuable?ReqNo=${data ?.Req_no}&Compcode=${data ?.CompCode}`
  //  fabricSubIframe.src = `/Requsition/DataResuable?FabAccId=${data ?.AccessoryID}&PrintTypeId=${data ?.AccTypeID}&ColourId=${data ?.ColourID}&QualitySizeId=${data ?.SizeID}&UOM=${data ?.UOM}&purchaseType=${data ?.Import}`
}

fabricSubIframeContainerCloseBtn.addEventListener("click", function () {
    fabricSubIframeContainer.style.display = "none";
    fabricSubIframe.src = ""

})

fabricMainGrid

window.handleMainGridClick = handleMainGridClick




