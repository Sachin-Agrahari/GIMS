
import {  IMG_URL } from "../../../Helper/helper.js";

import { exportToExcel } from "../../../utils/ExportExcelReport/ExportToExcel.js"
import { GetFabricReport } from "../../../GlobalApi/Style_Catalogue_Api/ALL_STYLE_CATALOGUE_API.js";
import { toastNotification } from "../Catalogue.js"


//node selection
let catalogueItemsSection = document.getElementById("catalogue-items-box")
//zoomedImage
let selectedStylePreviewContainer = document.getElementById("selectedPreviewContainer")
let selectedStylePrevCloseBtn = document.getElementById("selectedPrevCloseBtn")
let previewSelectedBtn = document.getElementById("previewSelectedItem")

let printableIframe = document.getElementById("printable-iframe")
let materialBreakupContainer = document.getElementById("material_breakup_container")
let materialBreakupContainerTableBody = document.getElementById("material_breakup_tbody")

let zoomedImgContainer = document.getElementById("zoomed-img-container")
let zoomedImg = document.getElementById("zoomed-img")
let zoomedImgCloseBtn = document.getElementById("close-zoomed-image")
let zoomedStyleDetailContainer = document.getElementById("zoomed-style-detail-container")

let excelExportBtn = $("#exportExcelBtn")
let fetchedData = []

let type = 5

export function creatingFabricCatalogueItems(data, status) {
    fetchedData = data
    type = status

    let itemHtml = `<div class="catalogue-rows my-4">`

    data.forEach(item => {
       
        itemHtml += `   
                    <div class="catalogue-item"  onclick="fabricDetailBreakup( ${item ?.DataType}, ${item ?.RowID}, ${item ?.FABRIC}, ${item ?.Colour}, ${item ?.print},${item ?.Quality},event)">
                            <div class="d-flex justify-content-between px-1">
                                ${item ?.Premises ? `<span class="catalogue_item-styleNo">${item ?.Premises}</span>` : ""}
                                 <span class="catalogue_item-styleNo">${item ?.Process}</span>
                                 <span class="catalogue_item-styleNo">${item ?.FileIndex}</span>
                                 <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-row-id="${item ?.RowID}">
                            </div>
                            <div class="catalogue_item-img-container fabric-img-container" >
                                <img
                                class="catalogue_item-img"
                                    loading="lazy"
                                    src=${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}
                                />
                           </div>
                           <div class="catalogue-fabric-info">
                                 <div class="catalogue-item-material">
                                        ${item ?.Material}
                                </div>
                                <div class="catalogue-fabric-qty">
                                    ${(item ?.Width || item ?.GSM || item ?.Act_LeftOver) ? `<div class="catalogue-fabric-sub-qty1">
                                        ${parseInt(item ?.Width) > 0 ? `<div><span>Width:</span> <span>${item ?.Width}</span> </div>` : ""}               
                                        ${parseInt(item ?.GSM) > 0 ? `<div><span>GSM:</span> <span>${item ?.GSM}</span> </div>` : ""}                 
                                        ${parseInt(item ?.Act_LeftOver) > 0 ? `<div><span style="text-decoration: underline;"> Qty Available: ${item ?.Act_LeftOver}</span> </div>` : ""}                 
                                    </div>` : ""}
                                    ${(item ?.OrderQty || item ?.Shipped_Quantity) ? `<div class="catalogue-fabric-sub-qty1">
                                        ${parseInt(item ?.OrderQty) > 0 ? `<div><span>Order Qty:</span> <span>${item ?.OrderQty || ""}</span> </div>` : ""}
                                        ${parseInt(item ?.Shipped_Quantity) > 0 ? `<div><span>Shipped Qty:</span> <span>${item ?.Shipped_Quantity || ""}</span> </div>` : ""}                 
                                   </div>` : ""}
                                   ${item ?.CancelledQty || item ?.ShortShipped ? `<div class="catalogue-fabric-sub-qty1">
                                   ${parseInt(item ?.CancelledQty) > 0 ? `<div><span>Cancelled Qty:</span> <span>${item ?.CancelledQty}</span> </div> ` : ""}   
                                   ${parseInt(item ?.ShortShipped) > 0 ? `<div><span>Short Shipped:</span> <span>${item ?.ShortShipped}</span> </div>` : ""}
                                   </div>` : ""}
                                  
                                   ${item ?.LastShippedDt ? `<div class="catalogue-fabric-sub-qty1">
                                       ${item ?.LastShippedDt ? `<div><span>Last Shipped Date:</span> <span>${item ?.LastShippedDt || ""}</span> </div>` : ""}
                                   </div>` : ""}
                                </div>
                           </div>
                           <input id="material_${item?.RowID}" type="hidden" value="${item ?.Material}">
                     </div>


          
            
`
    })

    itemHtml += `</div >`

    catalogueItemsSection.innerHTML = itemHtml


    setTimeout(() => {
        handleCheckBox()
        handleZoomImg()
    }, 200)

    initialLoad()
}

    let checkedFabricRowId = [];
function handleCheckBox() {
    let checkCount = 0;
    let allCheckBoxes = document.querySelectorAll(".style-catalogue-item-checkbox")

    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            if (this.checked) {
                checkCount = checkCount + 1
                    checkedFabricRowId.push(this.getAttribute("data-row-id"))
             
            } else {
                checkCount = checkCount - 1
                checkedFabricRowId = checkedFabricRowId.filter(el => el !== this.getAttribute("data-row-id"))
            }
            let checkedData = fetchedData.filter(rowData => {
                if (checkedFabricRowId.find(el => el == rowData.RowID)) {
                    return rowData
                }
            })
            if (checkCount > 0) {
                $("#previewSelectedItem").show()
                $(".select-all-fabric").show()

            } else {
                $("#previewSelectedItem").hide()
            }
            console.log(checkedData)
            gettingPrintableData(checkedData)
        })
    })
}

function handleZoomImg() {
    $(zoomedImgCloseBtn).click(function () {
        zoomedImgContainer.classList.add("d-none")
    })
    $(".catalogue_item-img-container").on("click", function (e) {
       
            let clickedImg = this.querySelector(".catalogue_item-img")
            zoomedImg.src = clickedImg.src
        zoomedImgContainer.classList.remove("d-none")
        zoomedStyleDetailContainer.style.display = "none"
 
    })
}




previewSelectedBtn.addEventListener("click", function () {
    selectedStylePreviewContainer.style.display = "block"
    printableIframe.style.display = "block"
})
selectedStylePrevCloseBtn.addEventListener("click", function () {
    selectedStylePreviewContainer.style.display = "none"

})



$("#select-all-fabric-chk").on("change", function () {
    let allCheckBoxes = document.querySelectorAll(".style-catalogue-item-checkbox")

    if (this.checked) {

        allCheckBoxes.forEach(el => {
            if (checkedFabricRowId.find(id => id != el.getAttribute("data-row-id"))) {
                checkedFabricRowId.push(el.getAttribute("data-row-id"))

            }
                el.checked = true
        } )
    
        $("#previewSelectedItem").show()
        gettingPrintableData(fetchedData)
    } else {
        allCheckBoxes.forEach(el => el.checked = false)
        checkedFabricRowId = []
        $("#previewSelectedItem").hide()

        gettingPrintableData([])
    }
})


function initialLoad() {
    $("#fab_sub-filter1").hide()
    $(".date-range").hide()
    //$("#fab_sub-conditional-box").hide()
    $("#addInNotfBtn").hide()
    $("#fabric_filter-check").prop("checked", false);
    //$("#fab_sub-filter1").hide()
    $(".style-filter").hide()
    $(".fabric-filter").show()
    $(".fab-types").show()
    $(".fabric-date").hide()
    $("#exportExcelBtn").show()
 
}

document.getElementById("exportExcelBtn").addEventListener("click", function (e) {
    exportToExcel(e,"", fetchedData, `FabricReport${new Date()}`)
})



window.fabricDetailBreakup = fabricDetailBreakup

function fabricDetailBreakup(dataType, rowId, fabricId, colorId, printId, qualityId, event) {
    if (event.target.classList.contains("catalogue_item-img")) {
        return
    }
    toastNotification("Fabric detail is loading...", 2500)
    GetFabricReport(dataType, "", "", "", "", fabricId, printId, colorId, qualityId, "n")
        .then(data => fabricDetailBreakTable(data, rowId))
}


function fabricDetailBreakTable(data, rowId) {
    materialBreakupContainer.style.display = "block";
    let fabricMaterial = $(`#material_${rowId}`).val()
    $(".material_breakup_title").html(fabricMaterial)

    materialBreakupContainerTableBody.innerHTML = data.map(item => {
      
        return `<tr>
                        <td class="materila_breakup_img_td">
                            <img
                                class="material_breakup_img"
                                    loading="lazy"
                                    src=${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}
                                />        
                        </td>   
                        <td>${item ?.buyername}</td>
                        <td> <span style="text-decoration: underline; color: #2491c6;" onclick="handleWindowOpen('${item ?.KEY_NUMBER}')">${item ?.Style}</span></td>
                        <td>${item ?.KEY_NUMBER}</td>
                        <td>${item ?.Premises}</td>
                        <td>${item ?.RackNo} ${item ?.BinNo}</td>
                        <td>${item ?.Width}</td>
                        <td>${item ?.GSM}</td>
                        <td>${item ?.Act_LeftOver}</td>
               </tr>`
    }).join("")

}


function handleWindowOpen(keyNumber) {
    
    window.open(`/BuyerOrder/StyleDetail?Key_number=${keyNumber}`, "_blank", "width=1800,height=900,top=100,left=100")
}

$("#material_breakup_close-btn").click(function () {
    materialBreakupContainer.style.display = "none";
    materialBreakupContainerTableBody.innerHTML = ""

})

window.handleWindowOpen = handleWindowOpen