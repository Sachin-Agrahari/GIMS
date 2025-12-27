
import { IMG_URL, APIURL } from "../../../Helper/helper.js";

import { dataExtractor, loaderHTML, toastNotification } from "../Catalogue.js";
import dropDownCombo from "/Bundle_JS/utils//DropDownCombo/dropDownCombo.js"

//node selection
let catalogueItemsSection = document.getElementById("catalogue-items-box")

//zoomedImage
let zoomedImgContainer = document.getElementById("zoomed-img-container")
let zoomedImg = document.getElementById("zoomed-img")
let zoomedImgCloseBtn = document.getElementById("close-zoomed-image")
let zoomedStyleDetailContainer = document.getElementById("zoomed-style-detail-container")

let selectedStylePreviewContainer = document.getElementById("selectedPreviewContainer")
let selectedStylePrevCloseBtn = document.getElementById("selectedPrevCloseBtn")
let selectedStyleIframe = document.getElementById("selectedStylePreview")




let addNotifictionBtn = document.getElementById("addInNotfBtn")

//let filteredArr = []
let fetchedData = []
let statusType = 0



export function creatingStyleCatalogueItems(data, statType) {
   
    fetchedData = [...data]
    statusType = statType
    let allPremises = dataExtractor(data, "N_CompCode")
    catalogueItemsSection.innerHTML = allPremises.map(el => {
        let itemHtml = `<div class="catalogue-rows">`
        itemHtml += `<h6 class="catalogue-row_title">${el.value}</h6>`
        data.forEach(item => {
            if (item?.N_CompCode === el.value) {
                itemHtml += `
                <div class="catalogue-item" data-buyer="${item?.BuyerAlias}" data-style="${item?.Style}" data-qty="${parseInt(item?.StyleDesc.split("(Qty")[1])} " data-key="${item?.Key_Number} ">
                    <div class="d-flex justify-content-between px-1">
                    ${item?.Premises ? `<span class="catalogue_item-styleNo">${item?.Premises}</span>` : ""}
                    <span class="catalogue_item-styleNo" style="text-decoration: underline;" onclick="handleWindowOpen('${item ?.Key_Number}')">${item?.StyleNo || item?.Process}</span>
                    <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-key="${item?.Key_Number}" data-style="${item?.Style}">
                </div>
                    <div class="catalogue_item-img-container" data-buyer="${item?.BuyerAlias}" data-style="${item?.Style}" data-qty="${parseInt(item?.StyleDesc.split("(Qty")[1])} " data-key="${item?.Key_Number} ">
                    <img
                    class="catalogue_item-img"
                        loading="lazy"
                        src="${IMG_URL}ImageGenerator/getBOMimg2.aspx?Key_number=${item.Key_Number}&Style=${item.Style}&Default=1"
                    />
                    </div>
                    <div class="catalogue-item_info">
                     <div class="catalogue-item_sub-info1">
                           ${item?.DESCRIPTION ? `<span class="catalogue-item_desc-tag"> ${item?.DESCRIPTION} </span>` : ""}
                            <span>${item.N_CompCode}</span >
                        </div>
                        <div class="catalogue-item_sub-info2">
                            <span>${item.StyleDesc}</span>
                            <span>${item.BuyerAlias}</span >
                        </div>                      
                     </div>
              </div>`
            }
        })
        itemHtml += `</div >`
        return itemHtml
    }).join("")

    setTimeout(() => {
        handleZoomImg()
        handleCheckBox()
    }, 200)

    initialLoad()
}







function handleZoomImg() {
    $(zoomedImgCloseBtn).click(function () {
        zoomedImgContainer.classList.add("d-none")
    })
    $(".catalogue_item-img-container").on("click", function () {
            let url = `/StyleDetail/GarmentImageLarge?StyleId=${this.getAttribute('data-style')}&KeyNumber=${this.getAttribute('data-key')}#`
            selectedStylePreviewContainer.style.display = "flex"
            selectedStyleIframe.src = url
            selectedStyleIframe.style.width = `100%`
            selectedStyleIframe.style.maxWidth  = `800px`
            selectedStyleIframe.style.height = `95%`

            $(selectedStylePrevCloseBtn).on("click", function () {
                selectedStylePreviewContainer.style.display = "none"
                selectedStyleIframe.src = ""
            })
        //if (statusType == 0) {
        //} else {
        //    let clickedImg = this.querySelector(".catalogue_item-img")
        //    zoomedImg.src = clickedImg.src
        //    zoomedImgContainer.classList.remove("d-none")
        //    zoomedStyleDetailContainer.innerHTML = `
        //        <div><span>Buyer:</span> ${this.getAttribute('data-buyer')} </div>
        //        <div><span>Style:</span> ${this.getAttribute('data-style')} </div>
        //        <div><span>Quantity:</span> ${this.getAttribute('data-qty') > 0 ? this.getAttribute('data-qty') : 0 } </div>
        //        <div><span>ExFact. Date:</span> 31-May-2024</div>    
        //    `
        //}
    })


}
function handleCheckBox() {
    let checkCount = 0;
    let allCheckBoxes = document.querySelectorAll(".style-catalogue-item-checkbox")

    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            if (this.checked) {
                checkCount = checkCount + 1
            }
            else {
                checkCount = checkCount - 1
            }
            (statusType == 2) ? addNotifictionBtn.innerText = "Remove Notification" : addNotifictionBtn.innerText = "Add notification";
            checkCount > 0 ? $(addNotifictionBtn).show() : $(addNotifictionBtn).hide()
        })
    })
    $(addNotifictionBtn).hide()
}


function initialLoad() {
    $(".date-range").show()
    $("#printable-iframe").hide()
    $("#previewSelectedItem").hide()
    $("#exportExcelBtn").hide()
    $(".style-filter").show()
    $(".fabric-filter").hide()
    $(".fab-types").hide()
    $(".select-all-fabric").hide()
    $("#material_breakup_container").hide()

}

addNotifictionBtn.addEventListener("click", function () {
    let allCheckedBoxes = document.querySelectorAll(`input[name="style-item-checkbox"]:checked`)
    allCheckedBoxes.forEach(item => {
        let keyNum = item.getAttribute("data-key")
        if (statusType == 2) {
            fetch(`${APIURL}/BuyerOrder/NotificationStyle?Key_Number=${keyNum}&val=0`).
                then(res => res.json())
                .then(data => {

                    let newData = fetchedData.filter(el => el.Key_Number !== keyNum)
                    toastNotification("Notification Removed")
                    creatingStyleCatalogueItems(newData, statusType)
                }).catch(err => {
                    console.log(err)
                    toastNotification("Failed to  remove  notification")
                })


        } else {

            fetch(`${APIURL}/BuyerOrder/NotificationStyle?Key_Number=${keyNum}&val=1`)
                .then(res => res.json())
                .then(data => {
                    toastNotification("Notification Added")
                }).catch(err => {
                    toastNotification("Failed to  remove  notification")
                })

        }

    })

})



function handleWindowOpen(keyNumber) {
    console.log(keyNumber)
    window.open(`/BuyerOrder/StyleDetail?Key_number=${keyNumber}`, "_blank", "width=1800,height=900,top=100,left=100")

}


window.handleWindowOpen = handleWindowOpen

