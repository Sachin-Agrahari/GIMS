"use strict"
import { dropdownPicker } from "../../utils/dropdownPicker.js"
import { globalSearchBar } from "../../utils/globalSearchBar.js"
import customHelperObject from "../../Helper/customExports.js"
import { GetStyleDetails, GetStyleLinks } from "../../GlobalApi/Style_Detail_API/All_Style_APi.js"
import { IMG_URL, APIURL } from "../../Helper/helper.js";


// import DropDownSelector from "../../utils/dropDownSelector.js"
// import { ajaxModal} from "../../utils/modalFunction.js"


let styleSearchParent = document.getElementById("style-search")
let largeViewImgContainer = document.querySelector(".large-view-img")
let largeViewImage = document.getElementById("large-view-img-src")
let detailImages = document.querySelectorAll(".detail-img img")
let closeLargeImg = document.getElementById("close-large")
const detailFirstImg = document.querySelector(".detail-first-img");
const detailSecondImg = document.querySelector(".detail-second-img");

const detailContainerParent = document.getElementById("detail-container")
let styleLinkContainer = document.getElementById("style_link_parentContainer")

let style_iframe_container = document.getElementById("style-iframe-container")
let style_iframe = document.getElementById("style-iframe")
let iframe_close_btn = document.getElementById("iframe-close")
let iframe_open_btn = document.getElementById("iframe-popup")

let userSession;
let keyNum = 0
let GStyleID =0

let pageUrl = "";
let pageHeight = 0;
let pageWidth = 0;

//adding events on images
detailImages.forEach((img) => {
    img.addEventListener("click", function () {
        largeImages(this.src)
    })
})



//listening event and adding src to large image
function largeImages(srcUrl) {
    largeViewImgContainer.style.display = "block"
    largeViewImgContainer.classList.add("fade-in")
    largeViewImgContainer.classList.remove("fade-out")
    largeViewImage.src = srcUrl

    closeLargeImg.addEventListener("click", () => {
        largeViewImgContainer.classList.add("fade-out")
        setTimeout(() => {
            largeViewImgContainer.style.display = "none"
        }, 200)

    })
    window.addEventListener("keyup", function (e) {
        if (e.key == "Escape") {
            largeViewImgContainer.classList.add("fade-out")
            setTimeout(() => {
                largeViewImgContainer.style.display = "none"
            }, 200)
        }
    })

}

// passing id to globalSearchBar



// selection dom element from global search 

let styleSearchBtn = document.querySelector("#style-search-btn")
let styleSearchOptions = document.querySelectorAll(".style-search-drop li")
let styleSearchSelectorValue = document.getElementById("styleSearchSelector")


dropdownPicker(styleSearchBtn, styleSearchOptions, styleSearchSelectorValue)
export default function fetchingStyleDetails(value, sessionUser) {
    //let urlParam = new URLSearchParams(window.location.search)
    //let keyNum = urlParam.get("KeyNumber")
    userSession = sessionUser
    renderingData(value)
    styleSearchParent ? globalSearchBar(styleSearchParent, "style", (value) => renderingData(value), sessionUser) : ""


}


function renderingData(keyNum) {

    styleDetailRender(keyNum)
}
function styleDetailRender(val) {
    let loading = `
  <div class="loader-parent">
    <div class="loader"></div>
  </div>
  
  `
    detailContainerParent.innerHTML = loading
    let allVal = !val ? "" : val

    GetStyleDetails(allVal).then(data => {

        showingStyleDetails(data)
    })


}

// passingDetailValue()





function checkPl(amnt, element) {
    let nums = parseFloat(amnt)


    if (nums > 100) {
        element.style.color = "#FF033E "
        element.style.fontWeight = "700 "
    }
    if (nums > 0) {
        element.style.color = "#008000 "
        element.style.fontWeight = "700 "
    } else if (nums < 0) {
        element.style.color = "#FF033E "
        element.style.fontWeight = "700 "
    }
    else {
        element.style.color = "grey "
        element.style.fontWeight = "700 "
    }


}


// for style details container



function showingStyleDetails(data) {



    if (!data) return

    let loaderParent = document.querySelector(".loader-parent")
    let loader = document.querySelector(".loader")
    loaderParent ? loaderParent.style.display = "none" : ""
    loader ? loader.style.display = "none" : ""

    let {
        BuyerID,
        Buyer,
        Cancelled_Qty,
        StyleNO,
        StyleID,
        SpecSheetID,
        Key_number,
        Description,
        OrderDate,
        UnShipped_Qty,
        Shipped_Qty,
        NetProfit,
        DelvDate,
        Plan_FromDate,
        Plan_ToDate,
        ProddMerchant_Mail,
        ProdMerchant,
        PdMerchant_Mail,
        PdMerchant,
        PREMISES,
        TotalQty,
        OrderQty,
        PlanQty,
        SMV,
        PlanDays,
        Cost_SMV,
        Cost_IE,
        Fabric_Closure_Date,
        Accessory_Closure_Date,
        Production_Closure_Date,
        IE_Closure_Date,
        Final_Closure_Date,
        Final_Ship_Date,
        CompCode,
        TBudgetPer,
        TActualPer,
        CancelledWithDate,
        DelvDateFromTo,
        CutQty,
        Sewing_Cost,
        IE_Target,
        SewingQty,
        FabricLeftOver,
        AccessortLeftOver,
        LineCount,
        Gender
    } = data

    keyNum = Key_number
    GStyleID = StyleID


    let styleDetailHtml = `
  <div class="d-flex justify-content-between">
                <span>Buyer Name :-</span>
                <span class="b-name">${Buyer || "-"}</span>
              </div>
              <div class="d-flex justify-content-between style-email-el">
                <span>Merchant:-</span>
                <span >${PdMerchant || "-"}</span>
                <span class="style-email">${PdMerchant_Mail || "-"}</span>
              </div>
              <div class="d-flex justify-content-between style-email-el">
                <span>ProdMerchant:-</span>
                <span >${ProdMerchant || "-"}</span>
                <span class="style-email">${ProddMerchant_Mail || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Brand:-</span>
                <span>FrontLine</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Style :-</span>
                <span onclick="styleLinkOpen(4)" class="b-name orderQtyCtrl"><u>FR Style</u></span>
                <span class="b-name">${StyleNO || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Key Number:-</span>
                <span>${Key_number || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Description/Gender:-</span>
                <span>${Description || "-"}/${Gender || "-"}</span>
              </div>
      
              <div class="d-flex justify-content-between">
                <span>Order Qty:-</span>
                <span onclick="styleLinkOpen(2)" class="b-name orderQtyCtrl"><u>${OrderQty || "-"} (${OrderDate ? customHelperObject.dateFormat(OrderDate) : "-"})</u></span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Un Shipped Qty:-</span>
                <span>${UnShipped_Qty || "-"}</span>
              </div>
               ${Shipped_Qty ? ` <div class="d-flex justify-content-between">
                <span>Shipped Qty:-</span>
                <span onclick="styleLinkOpen(3)" class="b-name orderQtyCtrl"><u>${Shipped_Qty || "-"}  (${Final_Ship_Date ? customHelperObject.dateFormat(Final_Ship_Date) : ""})</u></span>
           
              </div>` : ""}  
              
             ${Cancelled_Qty ? `<div class="d-flex justify-content-between">
             <span>Cancelled Qty:-</span>
             <a href="#" target="_blank">${CancelledWithDate || "-"}</a>
           </div>` : ""}  

           ${FabricLeftOver ? `<div class="d-flex justify-content-between">
                     <span>Fabric Left OVer:-</span>
                     <a href="#" target="_blank">${FabricLeftOver || "-"}</a>
                   </div>` : ""}  

           ${AccessortLeftOver ? `<div class="d-flex justify-content-between">
             <span>Accessory Left Over:-</span>
             <a href="#" target="_blank">${AccessortLeftOver || "-"}</a>
           </div>` : ""}  

               <div class="d-flex justify-content-between">
                <span>Budget/Actual:-</span>
              `
    if (TActualPer > 0) {
        styleDetailHtml += ` <span> <span class="pl">${TBudgetPer || 0}/</span>`
        if (TActualPer > TActualPer)
            styleDetailHtml += `<span style='color:#008000;font-weight: 700; '>${TActualPer || 0}</span>`
        else
            styleDetailHtml += `<span style='color:#FF033E;font-weight: 700;' >${TActualPer || 0}</span>`
        styleDetailHtml += ` </span>`
    }
    else {
        styleDetailHtml += `<span class="pl">${TBudgetPer || 0}</span>`
    }
    styleDetailHtml += `  </div>
              <div class="d-flex justify-content-between">
                <span>Profit/Loss:-</span>
                <span  onclick="styleLinkOpen(1)" class="pl">${NetProfit || 0}%</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Del. Date:-</span>
                <span>${DelvDateFromTo}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Prod. Plan Date:-</span>
                <span> ${Plan_FromDate ? customHelperObject.dateFormat(Plan_FromDate) : ""} TO ${Plan_ToDate ? customHelperObject.dateFormat(Plan_ToDate) : ""}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Prod. Premises:-</span>
                <span>${PREMISES || "-"}</span>
              </div>
              

              <div class="d-flex justify-content-between">
                <span>SMV / Lines:-</span>
                <span>${SMV || "-"} / ${LineCount || "-"}</span>
              </div>
            
              <div class="d-flex justify-content-between">
                <span>Cutting  :-</span>
                <a href="#" target="_blank">${CutQty || ""}</a>
              </div>
            
              <div class="d-flex justify-content-between">
                <span>Sewing Target/Actual :-</span>
                <a href="#" target="_blank">( ${IE_Target || ""}/${Sewing_Cost || ""} ) ${SewingQty}</a>
              </div>

            
              <div class="d-flex justify-content-between">
                <span>Fabric Closure Date:-</span>
                <span>${customHelperObject.dateFormat(Fabric_Closure_Date) || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Accessory Closure Date:-</span>
                <span>${customHelperObject.dateFormat(Accessory_Closure_Date) || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Production Closure Date:-</span>
                <span>${customHelperObject.dateFormat(Production_Closure_Date) || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>IE Closure Date:-</span>
                <span>${customHelperObject.dateFormat(IE_Closure_Date) || "-"}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Final Closure Date:-</span>
                <span>${customHelperObject.dateFormat(Final_Closure_Date) || "-"}</span>
              </div>
  `
    //< div class="d-flex justify-content-between" >
    //    <span>Estimated Cost as per IE:-</span>
    //    <span>${Cost_IE || "-"}</span>
    //      </div >
    //< div class="d-flex justify-content-between" >
    //    <span>Plan Qty:-</span>
    //    <span>${PlanQty || "-"}</span>
    //      </div >
    //<div class="d-flex justify-content-between">
    //              <span>Line Cost:-</span>
    //              <span>32,000/-</span>
    //            </div>
    //            <div class="d-flex justify-content-between">
    //              <span>Days Plan for Production:-</span>
    //              <span>${PlanDays || "-"}</span>
    //            </div>
    //< div class="d-flex justify-content-between" >
    //    <span>Estimated Cost per Line Plan:-</span>
    //    <a href="#" target="_blank">87</a>
    //      </div >

    detailContainerParent.innerHTML = ""
    detailContainerParent.innerHTML = styleDetailHtml


    detailFirstImg.src = `${IMG_URL}ImageGenerator/getBOMimgBoth.aspx?id=${SpecSheetID}`
    detailSecondImg.src = `${IMG_URL}ImageGenerator/getBOMimg2.aspx?Key_number=${Key_number}&Style=${StyleID}&Default=1`

    let pl = document.querySelectorAll(".pl")
    pl.forEach(el => {
        checkPl(el ?.innerText, el)
    })
    GetStyleLinks().then(res => showingStyleLink(res, Key_number, StyleNO, BuyerID, Buyer, StyleID, CompCode, customHelperObject.dateFormat(OrderDate)))


}



function showingStyleLink(data, keyNum, styleNum, buyerId, buyer, styleId, compCode, OrderDate) {


    styleLinkContainer ? styleLinkContainer.innerHTML = "" : ""

    let allData = [...data]
    let groupVal = ""
    let groupedByInternalLinks = Object.groupBy(data, ({ ParentID }) => ParentID)


    let gettingParentsId = Object.keys(groupedByInternalLinks)

    let styleCol1 = document.getElementById("style_link_parentContainer_1")
    let styleCol2 = document.getElementById("style_link_parentContainer_2")
    let styleCol3 = document.getElementById("style_link_parentContainer_3")
    let styleCol4 = document.getElementById("style_link_parentContainer_4")

    styleCol1.innerHTML = ""
    styleCol2.innerHTML = ""
    styleCol3.innerHTML = ""
    styleCol4.innerHTML = ""
    allData.forEach((el) => {
        let act = 0;
        // let allElActive = el["menu-links"]
        act = el.Active > act ? el.Active : act;
        let styleLinkContainerHtml = ``
        //let styleLinkContainerHtml_2 = ``
        //let styleLinkContainerHtml_3 = ``
        //let styleLinkContainerHtml_4 = ``


        // allElActive.forEach((ele) => {

        // })

        if (groupVal !== undefined && groupVal !== el.Group) {
            styleLinkContainerHtml += act ? `
              <div class="col-lg-12 ${el.title === "Comparison" ? "comparison" : ""} " >
              <span> ${el.Group} </span>
              <span id="${el.Group}" class="style-link-span-second ">    
              </span>
              </div>
              `: ""
            groupVal = el.Group
        }
        else {
            return ""
        }
        if (el.Colno == 1) {
            styleCol1 ? styleCol1.innerHTML += styleLinkContainerHtml : ""
        }
        else if (el.Colno == 2) {
            styleCol2 ? styleCol2.innerHTML += styleLinkContainerHtml : ""
        }
        else if (el.Colno == 3) {
            styleCol3 ? styleCol3.innerHTML += styleLinkContainerHtml : ""
        }
        else if (el.Colno == 4) {
            styleCol4 ? styleCol4.innerHTML += styleLinkContainerHtml : ""
        }

        //styleLinkContainer ? styleLinkContainer.innerHTML += styleLinkContainerHtml : ""
        appendingStyleLinks(data, el.Group, keyNum, styleNum, buyerId, buyer, styleId, compCode, OrderDate)

    })



    setTimeout(() => {
        gettingParentsId.forEach(el => {
            if (el > 0) {
                appendinginternallinks(el, groupedByInternalLinks[el])
                gettingOtherStylesReport(keyNum, compCode)
            }
        })

    }, 1000)

}



function appendingStyleLinks(links, grp, keyNum, styleNum, buyerId, buyer, styleId, compCode, OrderDate) {

    let allLinks = links
    let styleLinkSpan = document.getElementById(grp)
    allLinks.forEach((link) => {
        if (link.Group === grp) {

            if (!link.Active) return ""
            if (!Boolean(link.ParentID)) {
                let counterBadge = document.createElement("span")
                counterBadge.classList.add("counterBadge")
                counterBadge.innerText = link.counter
                // creating anchor links for style
                let anchorStyleElement = document.createElement("a")

                anchorStyleElement.setAttribute("class", `styleDetailLinks parentLinks`)

                anchorStyleElement.style.position = "relative"
                anchorStyleElement.style.color = "rgb(69, 97, 255)"
                link.disableLink ? anchorStyleElement.style.textDecoration = "line-through" : ""
                link.disableLink ? anchorStyleElement.style.cursor = "not-allowed" : ""
                link.disableLink ? anchorStyleElement.style.pointerEvents = "none" : ""
                link.disableLink ? anchorStyleElement.style.color = "grey" : "rgb(69, 97, 255)";

                anchorStyleElement.innerHTML = `<p style="line-height: 1px; margin: .4rem 0"><img style="height: 10px; width: 10px; object-fit: contain" src="\\images\\icon.png"> ` + link.Title + `</p>`

                anchorStyleElement.setAttribute("data-width", link.width)
                anchorStyleElement.setAttribute("data-height", link.height)
                anchorStyleElement.setAttribute("id", `parentLink-${link.ID}`)
                let styleParam = {
                    "@key": keyNum,
                    "@Key": keyNum,
                    "@StyleNo": styleNum,
                    "@BuyerID": buyerId,
                    "@Buyer": buyer,
                    "@StyleID": styleId,
                    "@CompCode": compCode,
                    "@FromDate": OrderDate,

                }
                let linkRegex = new RegExp(/(@key|@Key|@StyleNo|@BuyerID|@Buyer|@StyleID|@CompCode|@FromDate)/, "gi")
                let linkUrl = link.URL.replace(linkRegex, function (matched) {
                    return styleParam[matched]
                })


                link.counter !== undefined && !link.disableLink ? anchorStyleElement.appendChild(counterBadge) : ""
                styleLinkSpan ?.insertAdjacentElement("beforeend", anchorStyleElement)
                link.ID !== 47 && link.URL && anchorStyleElement.setAttribute("href", linkUrl)
            }
        } else {
            return null
        }

    })



}


function gettingOtherStylesReport(keyNum) {
    fetch(`${APIURL}/BuyerOrder/GetStyleQtyDataList?KEY_NUMBER=${keyNum}`)
        .then(res => res.json())
        .then(data => appendinginternallinks(47, data))
}


function appendinginternallinks(linkid, internallinks) {

    let allinternallinks = [...internallinks]
    let ul = document.createElement("ul")
    ul.setAttribute("class", "comparison-internal-links")
    let ids = document.getElementById(`parentLink-${linkid}`)


    allinternallinks.map((el) => {

        if (el["ParentID"] == linkid) {
            let a = document.createElement("a")
            a.setAttribute("class", "styleDetailLinks")
            a.setAttribute("id", el.ID)
            a.innerText = el ?.['Title'] 
            a.setAttribute("href", `${el.URL}`)
            a.setAttribute("data-width", el.width)
            a.setAttribute("data-height", el.height)
            ul.insertAdjacentElement("beforeend", a)
        } else {
            let a = document.createElement("a")
            let url = `/Reports/ReportGetData.aspx?ReportName=Style_FabAcc_Report&KeyNo=${el ?.Key_number}&StyleNo=${el ?.StyleNO}&compcode=GGMAN&RecordType=N`
            a.setAttribute("class", "styleDetailLinks")
            a.setAttribute("id", el.ID)
            a.innerText = el ?.['StyleNO']
            a.setAttribute("href", url)
            a.setAttribute("data-width", 1200)
            a.setAttribute("data-height", 700)
            ul.insertAdjacentElement("beforeend", a)

        }
    })
    ids.appendChild(ul)
    styleModalLinks()
}



function styleModalLinks() {
    let styleLinkAnchors = document.querySelectorAll(".styleDetailLinks")
    let styleLinkAnchorsArr = [...styleLinkAnchors]
    styleLinkAnchorsArr.forEach((el) => {
        el.addEventListener("click", function (e) {
            if (!this.href) return
            e.preventDefault()
            iframeRender(this.href, this.getAttribute("data-width"), this.getAttribute("data-height"))

        })
    })
}




function iframeRender(url, width, height) {
    pageUrl = url,
        pageWidth = width,
        pageHeight = height

    style_iframe.src = "\\Bundle_JS\\Pages\\Style_Detail\\loader.html"
    style_iframe_container.style.display = "block"
    style_iframe_container.style.resize = "both"

    style_iframe.src = url
    style_iframe.style.width = `${width}px`
    style_iframe.style.height = `${height}px`
    iframe_close_btn.addEventListener("click", () => {
        style_iframe_container.style.display = "none"
        style_iframe.src = "\\Bundle_JS\\Pages\\Style_Detail\\loader.html"
    })
}

function styleLinkOpen(type) {

    if (type == 1) {
        iframeRender(`/ExportOrder/Report/Budgeting/BudgetComparison.aspx?KeyNumber=${keyNum}&NReport=1&shipped=1`, 1250, 600)
    }
    else if (type == 2) {
        iframeRender(`/BuyerOrder/BuyerOrderQtyBreakup?KeyNumber=${keyNum}`, 600, 400)
    }
    else if (type == 3) {
        iframeRender(`/TandAapproval/PopUp/OtherDetail.aspx?Key_Number=${keyNum}&Department=DISCOUNT`, 800, 600)
    }
    else if (type == 4) {
        iframeRender(`/BuyerOrder/FR_Report?StyleID=${GStyleID}`, 1050, 600)
    }

}


function handlePopupWindow() {
    $(iframe_open_btn).click(function () {
        style_iframe_container.style.display = "none"
        window.open(pageUrl, "_blank", `width=${pageWidth},height=${pageHeight},left=200,top=200`)
    })
}


window.styleLinkOpen = styleLinkOpen
handlePopupWindow()


