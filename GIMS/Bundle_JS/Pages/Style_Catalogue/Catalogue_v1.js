
import { APIURL} from "/Bundle_JS/Helper/helper.js"
import dropDownCombo from "/Bundle_JS/utils//DropDownCombo/dropDownCombo.js"
import { IMG_URL } from "../../Helper/helper.js";
import { GetStyleReport, GetFabricReport } from "../../GlobalApi/Style_Catalogue_Api/ALL_STYLE_CATALOGUE_API.js";


//Node for mobile sibdeBar 
let mobileCatalogueSideBarOpenBtn = document.getElementById("mobile-menu-open-btn")
let mobileCatalogueSideBarCloseBtn = document.getElementById("mobile-menu-close-btn")


// Node Selection for sidebar toggling
let sideBarNav = document.getElementById("side-bar_nav")
let sideMenuHoldBtn = document.getElementById("side-menu-hold-btn")
let holdOpenedIcon = document.getElementById("hold-opened-icon")
let holdClosedIcon = document.getElementById("hold-closed-icon")
let openedNavMenu = document.getElementById("opened-nav-menu")
let closedNavMenu = document.getElementById("closed-nav-menu")
let catalogueItemsSection = document.getElementById("catalogue-items_section")
let catalogueActionContainer = document.getElementById("catalogue-action-container")
let catalogueFilterTitle = document.getElementById("catalogue-filter-title")


let addNotifictionBtn = document.getElementById("addInNotfBtn")
let previewSelectedBtn = document.getElementById("previewSelectedItem")


// zoomed img nodes
let zoomedImgContainer = document.getElementById("zoomed-img-container")
let zoomedImg = document.getElementById("zoomed-img")
let zoomedImgCloseBtn = document.getElementById("close-zoomed-image")
let zoomedStyleDetailContainer = document.getElementById("zoomed-style-detail-container")

let selectedStylePreviewContainer = document.getElementById("selectedPreviewContainer")
let selectedStylePrevCloseBtn = document.getElementById("selectedPrevCloseBtn")
let selectedStyleIframe = document.getElementById("selectedStylePreview")
let printableIframe = document.getElementById("printable-iframe")

// declaring states to save local data 
let menuBarHoldState = true
let today = new Date()
let statusType = 0
let fetchedData = []
let catalogueCategory = "Style"

let filteredArr = []

let selectedDropDownBuyer = []
let selectedDropDownDesc = []
let selectedDropDownUnit = []

let catalogueFromDate = new Intl.DateTimeFormat('en-GB', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
}).format(today).split(" ").join("-")
let catalogueToDate = new Intl.DateTimeFormat('en-GB', {
    year: 'numeric',
    month: 'short',
    day: 'numeric',
}).format(today).split(" ").join("-")

function dataExtractor(data, dataKey) {
    if (!data.length) return []
    let onlyData = data.reduce((acc, curr) => {
        if (acc[curr?.[dataKey]]) {
            acc[curr?.[dataKey]] = acc[curr?.[dataKey]]++
        } else {
            acc[curr?.[dataKey]] = 0
        }
        return acc
    }, {})
    let allData = Object.keys(onlyData).map((el => {
        return {
            value: el,
            label: el
        }
    }))

    return allData
}
function datePickerRange() {
    var dateFormat = 'dd/mm/yy',
        from = $("#from-date-filter")
            .datepicker({
                dateFormat: 'dd/M/yy',
                defaultDate: "+1w",
                changeMonth: true,
                numberOfMonths: 1
            })
            .on("change", function () {
                catalogueFromDate = this.value
                to.datepicker("option", "minDate", getDate(this));
                gettingProdStyleDetail()

            }),
        to = $("#to-date-filter").datepicker({
            dateFormat: 'dd/M/yy',
            defaultDate: "+1w",
            changeMonth: true,
            numberOfMonths: 1
        })
            .on("change", function () {
                catalogueToDate = this.value
                from.datepicker("option", "maxDate", getDate(this));
                gettingProdStyleDetail()

            });

    function getDate(element) {
        var date;
        try {
            date = $.datepicker.parseDate(dateFormat, element.value);
        } catch (error) {
            date = null;
        }
        return date;
    }
}

//category dropdownlist
function catalogueCategoryDropDown() {
    let items = [
        {
            label: "Fabric",
            textVal: "Fabric"
        },
        {
            label: "Style",
            textVal: "Style"
        },
    ]
    dropDownCombo("catalogue-category", {
        localData: items,
        valueKey: "label",
        textKey: "textVal",
        dropDownWidth: 210,
        dropDownHeight: 50,
        displayedValue: "Style",
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "white"
        
    }, (value) => {
        catalogueCategory = value
        if (value == "Style") {
            $(".fabric-filter").hide()
            $(".style-filter").show()
            catalogueFilterTitle.innerText = "Style Filters"
            $(previewSelectedBtn).hide()
            statusFilterDropDown()
            gettingProdStyleDetail()
        } else {
            $(".style-filter").hide()
            catalogueFilterTitle.innerText = "Fabric Filters"
            $(previewSelectedBtn).show()
            gettingProdFabricDetail()
           
        }
        })
}


//-----section for style category------
// for style category filters
function statusFilterDropDown() {
    const statusOptions = [
        { value: 0, label: "Production" },
        { value: 1, label: "Delv. Date" },
        { value: 2, label: "Notification Date" },
    ]
    dropDownCombo("status-filter", {
        localData: statusOptions,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: 110,
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "white"

    }, (value, text) => {
        statusType = value
        gettingProdStyleDetail()
    })
}


function buyerFilterDropDown() {
    debugger
    let fieldToAppend = catalogueCategory !== "Style" ? "buyername" : "BuyerAlias"
    let allBuyers = dataExtractor(fetchedData, fieldToAppend)
    dropDownCombo("buyer-filter", {
        localData: allBuyers,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: window.innerWidth < 1920 ? 150 :  280,
        resultListOverFlow: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        checkboxes: true,
        placeholder: "Select Buyer..."

    }, (selectedDataArr) => {
        selectedDropDownBuyer = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })
}



function unitFilterDropDown() {
    let fieldToAppend = catalogueCategory !== "Style" ? "Premises" : "N_CompCode"

    let allUnits = dataExtractor(fetchedData, fieldToAppend)
    dropDownCombo("unit-filter", {
        localData: allUnits,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: window.innerWidth < 1920 ? 150 : 280,
        resultListOverFlow: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        placeholder: "Select Unit...",
        checkboxes: true
    }, (selectedDataArr) => {
        selectedDropDownUnit = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })
}


function descFilterDropDown() {
    //console.log()
    let allDesc = dataExtractor(fetchedData, "DESCRIPTION")
    dropDownCombo("desc-filter", {
        localData: allDesc,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        resultListOverFlow: window.innerWidth < 1920 ? true : false,
        dropDownHeight: window.innerWidth < 1920 ? 130 : 285,
        checkboxes: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        placeholder: "Select Desc..."
    }, (selectedDataArr) => {
        selectedDropDownDesc = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })
}

// getting style detail 
 function gettingProdStyleDetail() {
    loaderHTML()
    GetStyleReport(catalogueFromDate, catalogueToDate, statusType)
        .then(data => {
            fetchedData = [...data]
        }).then(() => {
            buyerFilterDropDown()
            unitFilterDropDown()
            descFilterDropDown()
            creatingCatalogueItems(fetchedData)
        })
    
}

//controlling the filter data``
function filterController() {

    filteredArr = fetchedData.reduce((acc, curr) => {
    
        if (!selectedDropDownBuyer.length) {
            acc.push(curr)
        }
        if (selectedDropDownBuyer.length && (selectedDropDownBuyer.find(el => {
            if (catalogueCategory == "Style") {
                return el.value == curr?.BuyerAlias
            } else {
                return el.value == curr?.buyername
            }
        }  ))) {
            acc.push(curr)
        }
        return acc
    }, []).reduce((acc, curr) => {
        if (!selectedDropDownDesc.length) {
            acc.push(curr)
        }
        if (selectedDropDownDesc.length && (selectedDropDownDesc.find(el => el.value === curr.DESCRIPTION))) {
            acc.push(curr)
        }
        return acc
    }, []).reduce((acc, curr) => {
        if (!selectedDropDownUnit.length) {
            acc.push(curr)
        }
        if (selectedDropDownUnit.length && (selectedDropDownUnit.find(el => {
            if (catalogueCategory == "Style") {
                return el.value === curr ?.N_CompCode
            } else {
                return el.value === curr?.Premises

            }
        }))) {
            acc.push(curr)
        }
        return acc
    }, [])


}

// image zooming hand
function handleZoomImg() {

    

    $(zoomedImgCloseBtn).click(function () {
        zoomedImgContainer.classList.add("d-none")
    })

    if (catalogueCategory !== "Style") {
        previewSelectedBtn.addEventListener("click", function () {
            printableIframe.style.display = "block"

            selectedStylePreviewContainer.style.display = "flex"

        })
        $(selectedStylePrevCloseBtn).on("click", function () {
            printableIframe.style.display = "none"
            selectedStylePreviewContainer.style.display = "none"
            selectedStyleIframe.src = ""

        })
        return
    }
    let items = document.querySelectorAll(".catalogue-item")
    //let items = document.querySelectorAll(".catalogue-item")


    $(".catalogue_item-img-container").on("click", function () {
       
        if (statusType == 0) {
            let url = `/StyleDetail/GarmentImageLarge?StyleId=${this.getAttribute('data-style')}&KeyNumber=${this.getAttribute('data-key')}#`
            selectedStylePreviewContainer.style.display = "flex"
            selectedStyleIframe.src = url
            selectedStyleIframe.style.width = `50%`
            selectedStyleIframe.style.height = `100%`

            $(selectedStylePrevCloseBtn).on("click", function () {
                selectedStylePreviewContainer.style.display = "none"
                selectedStyleIframe.src = ""

            })

        } else {
            let clickedImg = this.querySelector(".catalogue_item-img")
            zoomedImg.src = clickedImg.src
            zoomedImgContainer.classList.remove("d-none")
            zoomedStyleDetailContainer.innerHTML = `
                <div><span>Buyer:</span> ${this.getAttribute('data-buyer')} </div>
                <div><span>Style:</span> ${this.getAttribute('data-style')} </div>
                <div><span>Quantity:</span> ${this.getAttribute('data-qty')} </div>
                <div><span>ExFact. Date:</span> 31-May-2024</div>    
            `
        }
    })


}

// handling item checkbox
function handleCheckBox() {
    let checkCount = 0;
    let checkedFabricRowId = [];
    let allCheckBoxes = document.querySelectorAll(".style-catalogue-item-checkbox")

    allCheckBoxes.forEach(el => {
        el.addEventListener("change", function () {
            if (catalogueCategory !== "Style") {
                if (this.checked) {
                    checkedFabricRowId.push(this.getAttribute("data-row-id"))
                } else {
                    checkedFabricRowId = checkedFabricRowId.filter(el => el !== this.getAttribute("data-row-id"))
                }
                let checkedData = fetchedData.filter(rowData => {
                    if (checkedFabricRowId.find(el => el == rowData.RowID)) {
                        return rowData
                    }
                })
                debugger
                gettingPrintableData(checkedData)
                return
            }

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

addNotifictionBtn.addEventListener("click", function () {
    let allCheckedBoxes = document.querySelectorAll(`input[name="style-item-checkbox"]:checked`)
    allCheckedBoxes.forEach(item => {
        let keyNum = item.getAttribute("data-key")
        if (statusType === 2) {
            fetch(`${APIURL}/BuyerOrder/NotificationStyle?Key_Number=${keyNum}&val=0`).
                then(res => res.json())
                .then(data => {
                    toastNotification("Notification Removed")
                    gettingProdStyleDetail()
                }).catch(err => {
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

//-----section for style category------

//-----section for fabric category----


function gettingProdFabricDetail() {
    loaderHTML()
    GetFabricReport().then(data => {
        fetchedData = [...data]
        return data
        }).then((data) => {
        buyerFilterDropDown()
        unitFilterDropDown()
        descFilterDropDown()
        creatingCatalogueItems(data)
        })
        .then(() => {
            let allImgContainer = document.querySelectorAll(".catalogue_item-img-container")
            allImgContainer.forEach(item => {
            item.style.height = "48%"
            })
        })
        .then(() => {
           
            fabricNameFilterDropdown()
            colorNameFilterDropdown()
            actMaterialFilterDropdown()
            qualityNameFilterDropdown()
            $(".fabric-filter").show()


        })
}

function fabricNameFilterDropdown() {

    let allFabricName = dataExtractor(fetchedData, "FabricName")
    dropDownCombo("fabric_name-filter", {
        localData: allFabricName,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: window.innerWidth < 1920 ? 150 : 280,
        resultListOverFlow: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        checkboxes: true,
        placeholder: "Select Buyer..."

    }, (selectedDataArr) => {
        selectedDropDownBuyer = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })

}

function colorNameFilterDropdown() {
    let allColorName = dataExtractor(fetchedData, "ColorName")
    dropDownCombo("color_name-filter", {
        localData: allColorName,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: window.innerWidth < 1920 ? 150 : 280,
        resultListOverFlow: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        checkboxes: true,
        placeholder: "Select Buyer..."

    }, (selectedDataArr) => {
        selectedDropDownBuyer = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })
}

function actMaterialFilterDropdown() {
    let allActMaterial = dataExtractor(fetchedData, "Act_Material")
    dropDownCombo("act_material-filter", {
        localData: allActMaterial,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: window.innerWidth < 1920 ? 150 : 280,
        resultListOverFlow: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        checkboxes: true,
        placeholder: "Select Buyer..."

    }, (selectedDataArr) => {
        selectedDropDownBuyer = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })
}

function qualityNameFilterDropdown() {
    let allQualityName = dataExtractor(fetchedData, "QUALITYName")
    dropDownCombo("quality_name-filter", {
        localData: allQualityName,
        valueKey: "value",
        textKey: "label",
        dropDownWidth: 210,
        dropDownHeight: window.innerWidth < 1920 ? 150 : 280,
        resultListOverFlow: true,
        resultListBgColor: "rgb(10 96 129)",
        resultListBgColor: "rgb(10 96 129)",
        resultListFontColor: "white",
        resultListHighLightedColor: "#fbbf24",
        checkboxes: true,
        placeholder: "Select Buyer..."

    }, (selectedDataArr) => {
        selectedDropDownBuyer = [...selectedDataArr]
        filterController()
        creatingCatalogueItems(filteredArr)
    })
}

//-----section for fabric category----



//CREATING catalogue items html 
function creatingCatalogueItems(data) {
    let childrenIframe = printableIframe.contentWindow.document.getElementById('printable')

    loaderHTML()

    let allPremises = dataExtractor(data, (catalogueCategory === "Style" ? "N_CompCode" : "Premises"))
    catalogueItemsSection.innerHTML = allPremises.map(el => {
        let itemHtml = `<div class="catalogue-rows">`
        
          itemHtml +=  `<h6 class="catalogue-row_title">${el.value }</h6>` 
        data.forEach(item => {
            if ((item ?.N_CompCode ) === el.value) {
                itemHtml += `
                <div class="catalogue-item" data-buyer="${item ?.BuyerAlias}" data-style="${item ?.Style}" data-qty="${catalogueCategory === "Style" ? parseInt(item ?.StyleDesc.split("(Qty")[1])
                        : ""} " data-key="${item ?.Key_Number} ">
                    <div class="d-flex justify-content-between px-1">
                    ${ item ?.Premises ? `<span class="catalogue_item-styleNo">${item ?.Premises}</span>` : ""}

                     
                    <span class="catalogue_item-styleNo">${item ?.StyleNo || item ?.Process}    </span>
                     ${catalogueCategory === "Style"
                        ? ` <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-key="${item ?.Key_Number}" data-style="${item ?.Style}"> `
                        : ` <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-row-id="${item ?.RowID}">`}
                </div>
                ${catalogueCategory !== "Style" ?
                        `<div>
                        <div class="catalogue-item-material">
                             ${item ?.Material}
                        </div>
                     </div>`
                        : ""}                           

                    <div class="catalogue_item-img-container" data-buyer="${item ?.BuyerAlias}" data-style="${item ?.Style}" data-qty="${catalogueCategory === "Style" ? parseInt(item ?.StyleDesc.split("(Qty")[1]) : ""
                    } " data-key="${item ?.Key_Number} ">
                    <img
                    class="catalogue_item-img"
                        loading="lazy"
                        src=${catalogueCategory === "Style"
                        ? `${IMG_URL}ImageGenerator/getBOMimg2.aspx?Key_number=${item.Key_Number}&Style=${item.Style}&Default=1`
                        : `${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}`}
                    />
                    </div>
                    <div class="catalogue-item_info">
                     ${catalogueCategory === "Style" ? `<div class="catalogue-item_sub-info1">
                           ${item ?.DESCRIPTION ? `<span class="catalogue-item_desc-tag"> ${item ?.DESCRIPTION} </span>` : "" }
                            <span>${catalogueCategory == "Style" ? item.N_CompCode : ""}</span >
                        </div>
                        <div class="catalogue-item_sub-info2">
                            <span>${ item.StyleDesc}</span>
                            <span>${catalogueCategory === "Style" ? item.BuyerAlias : ""}</span >
                        </div>`
                        : `<div class="catalogue-fabric-info">
                            <div class="catalogue-fabric-qty">
                                <div class="catalogue-fabric-sub-qty1">
                                    <div><span>Width:</span> <span>${item ?.Width}</span> </div>                  
                                    <div><span>GSM:</span> <span>${item ?.GSM}</span> </div>                  
                                </div>
                               ${ item ?.CancelledQty || item ?.ShortShipped ? `<div class="catalogue-fabric-sub-qty1">
                                   ${item ?.CancelledQty ? `<div><span>Cancelled Qty:</span> <span>${item ?.CancelledQty}</span> </div> ` : ""}   
                                   ${item ?.ShortShipped ? `<div><span>Short Shipped:</span> <span>${item ?.ShortShipped}</span> </div>` : "" }
                                </div>` : "" }
                                <div class="catalogue-fabric-sub-qty1">
                                    <div><span>Order Qty:</span> <span>${item ?.OrderQty}</span> </div>
                                    <div><span>Shipped Qty:</span> <span>${item ?.Shipped_Quantity}</span> </div>                  
                                </div>
                                <div class="catalogue-fabric-sub-qty1">
                                    <div><span>Last Shipped Date:</span> <span>${item ?.LastShippedDt}</span> </div> 
                                </div>
                            </div>
                       </diV>
                       `}                               
                     </div>
              </div>`
            } else {
                itemHtml += `
                <div class="catalogue-item" data-buyer="${item ?.BuyerAlias}" data-style="${item ?.Style}" data-qty="${catalogueCategory === "Style" ? parseInt(item ?.StyleDesc.split("(Qty")[1])
                        : ""} " data-key="${item ?.Key_Number} ">
                    <div class="d-flex justify-content-between px-1">
                    ${ item ?.Premises ? `<span class="catalogue_item-styleNo">${item ?.Premises}</span>` : ""}

                     
                    <span class="catalogue_item-styleNo">${item ?.StyleNo || item ?.Process}    </span>
                     ${catalogueCategory === "Style"
                        ? ` <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-key="${item ?.Key_Number}" data-style="${item ?.Style}"> `
                        : ` <input  class="style-catalogue-item-checkbox" name="style-item-checkbox"  type="checkbox" data-row-id="${item ?.RowID}">`}
                </div>
                ${catalogueCategory !== "Style" ?
                        `<div>
                        <div class="catalogue-item-material">
                             ${item ?.Material}
                        </div>
                     </div>`
                        : ""}                           

                    <div class="catalogue_item-img-container" data-buyer="${item ?.BuyerAlias}" data-style="${item ?.Style}" data-qty="${catalogueCategory === "Style" ? parseInt(item ?.StyleDesc.split("(Qty")[1]) : ""
                    } " data-key="${item ?.Key_Number} ">
                    <img
                    class="catalogue_item-img"
                        loading="lazy"
                        src=${catalogueCategory === "Style"
                        ? `${IMG_URL}ImageGenerator/getBOMimg2.aspx?Key_number=${item.Key_Number}&Style=${item.Style}&Default=1`
                        : `${IMG_URL}Test/ImageHander.ashx?ImgID=${item ?.ImgID}`}
                    />
                    </div>
                    <div class="catalogue-item_info">
                     ${catalogueCategory === "Style" ? `<div class="catalogue-item_sub-info1">
                           ${item ?.DESCRIPTION ? `<span class="catalogue-item_desc-tag"> ${item ?.DESCRIPTION} </span>` : "" }
                            <span>${catalogueCategory == "Style" ? item.N_CompCode : ""}</span >
                        </div>
                        <div class="catalogue-item_sub-info2">
                            <span>${ item.StyleDesc}</span>
                            <span>${catalogueCategory === "Style" ? item.BuyerAlias : ""}</span >
                        </div>`
                        : `<div class="catalogue-fabric-info">
                            <div class="catalogue-fabric-qty">
                                <div class="catalogue-fabric-sub-qty1">
                                    <div><span>Width:</span> <span>${item ?.Width}</span> </div>                  
                                    <div><span>GSM:</span> <span>${item ?.GSM}</span> </div>                  
                                </div>
                               ${ item ?.CancelledQty || item ?.ShortShipped ? `<div class="catalogue-fabric-sub-qty1">
                                   ${item ?.CancelledQty ? `<div><span>Cancelled Qty:</span> <span>${item ?.CancelledQty}</span> </div> ` : ""}   
                                   ${item ?.ShortShipped ? `<div><span>Short Shipped:</span> <span>${item ?.ShortShipped}</span> </div>` : "" }
                                </div>` : "" }
                                <div class="catalogue-fabric-sub-qty1">
                                    <div><span>Order Qty:</span> <span>${item ?.OrderQty}</span> </div>
                                    <div><span>Shipped Qty:</span> <span>${item ?.Shipped_Quantity}</span> </div>                  
                                </div>
                                <div class="catalogue-fabric-sub-qty1">
                                    <div><span>Last Shipped Date:</span> <span>${item ?.LastShippedDt}</span> </div> 
                                </div>
                            </div>
                       </diV>
                       `}                               
                     </div>
              </div>`
            }
        })
        itemHtml += `</div >`
        return itemHtml
    }).join("")

    //childrenIframe.innerHTML = catalogueItemsSection.innerHTML

    setTimeout(() => {
        handleZoomImg()
        handleCheckBox()
    }, 100)


}


//spinner
function loaderHTML(){
    catalogueItemsSection.innerHTML = `
    <div class="loader-container">
    <span class="loader"></span>
</div>
    `
}

// toast Notification

function toastNotification(text) {
   
    let toastDiv = document.createElement("div")
    toastDiv.innerText = text
    toastDiv.classList.add("toast_notification")
    document.body.append(toastDiv)
    toastDiv.classList.add("toast_opened")
    toastDiv.classList.remove("toast_closed")
    toastDiv.style.display = "block"
    setTimeout(() => {
        toastDiv.classList.remove("toast_opened")
        toastDiv.classList.add("toast_closed")
        toastDiv.style.display = "none"

    }, 2500)
    
}



previewSelectedBtn.addEventListener("click", function () {
    printableIframe.style.display = "block"
})

mobileCatalogueSideBarOpenBtn.addEventListener("click", function () {
    sideBarNav.style.transform = "translate(0%,0%)"
})

mobileCatalogueSideBarCloseBtn.addEventListener("click", function () {
    sideBarNav.style.transform = "translate(-100%,0%)"
})

sideMenuHoldBtn.addEventListener("click", function () {
    menuBarHoldState = !menuBarHoldState
    if (sideBarNav.classList.contains("opened")) {
        sideBarNav.classList.remove("opened")
        sideBarNav.classList.add("closed")
        catalogueItemsSection.style.width = "96%"
        catalogueActionContainer.style.width = "96%"
        sideMenuHoldBtn.style.top = "11%"
        sideMenuHoldBtn.style.left = "2.8%"
        openedNavMenu.classList.remove("menu-entry")
        openedNavMenu.classList.add("d-none")
        closedNavMenu.classList.add("menu-entry")
        closedNavMenu.classList.remove("d-none")
        holdClosedIcon.classList.remove("d-none")
        holdOpenedIcon.classList.add("d-none")
    }
    else {
        sideBarNav.classList.add("opened")
        sideBarNav.classList.remove("closed")
        catalogueItemsSection.style.width = "88%"
        catalogueActionContainer.style.width = "88%"

        sideMenuHoldBtn.style.top = window.innerWidth < 1920 ? "11%" : "8.2%"
        sideMenuHoldBtn.style.left = "11%"
        openedNavMenu.classList.add("menu-entry")
        closedNavMenu.classList.remove("menu-entry")
        closedNavMenu.classList.add("d-none")
        openedNavMenu.classList.remove("d-none")
        holdClosedIcon.classList.add("d-none")
        holdOpenedIcon.classList.remove("d-none")
    }

})
sideBarNav.addEventListener("mouseenter", function () {
   
    if (menuBarHoldState) return
    if (this.classList.contains("closed")) {
        this.classList.replace("closed", "opened")
        catalogueItemsSection.style.width = "88%"
        catalogueActionContainer.style.width = "88%"
        openedNavMenu.classList.add("menu-entry")
        closedNavMenu.classList.remove("menu-entry")
        closedNavMenu.classList.add("d-none")
        openedNavMenu.classList.remove("d-none")
        sideMenuHoldBtn.style.top = window.innerWidth < 1920 ? "11%" : "8.2%"
        sideMenuHoldBtn.style.left = "11%"
        holdClosedIcon.classList.add("d-none")
        holdOpenedIcon.classList.remove("d-none")
    }


})
sideBarNav.addEventListener("mouseleave", function () {
    if (menuBarHoldState) return
    if (this.classList.contains("opened")) {
        this.classList.replace("opened", "closed")
        catalogueItemsSection.style.width = "96%"
        catalogueActionContainer.style.width = "96%"
        openedNavMenu.classList.remove("menu-entry")
        openedNavMenu.classList.add("d-none")
        closedNavMenu.classList.add("menu-entry")
        closedNavMenu.classList.remove("d-none")
        sideMenuHoldBtn.style.top = "11%"
        sideMenuHoldBtn.style.left = "3.2%"
        holdClosedIcon.classList.remove("d-none")
        holdOpenedIcon.classList.add("d-none")
    }

})
window.addEventListener("DOMContentLoaded", () => {
    $(`#from-date-filter`).val(catalogueFromDate)
    $(`#to-date-filter`).val(catalogueToDate)
    catalogueCategoryDropDown()
    datePickerRange()
    //gettingProdStyleDetail()
})


