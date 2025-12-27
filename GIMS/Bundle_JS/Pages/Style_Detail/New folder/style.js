"use strict"
import  dropdownPicker  from "../../utils/dropdownPicker.js"

import { styleDetailApi } from "./styleDetailApi.js"

import { globalSearchBar} from "../../utils/globalSearchBar.js"
import { getStyleLinkApi } from "./getStyleLinkApi.js"
// import DropDownSelector from "../../utils/dropDownSelector.js"
// import { ajaxModal} from "../../utils/modalFunction.js"


let styleSearchParent = document.getElementById("style-search")
// let styleSearchBtn = document.querySelector(".search-btn")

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

 styleSearchParent ? globalSearchBar(styleSearchParent, "style",(value)=>fetchingStyleDetails(value)) : ""

// selection dom element from global search 

let styleSearchBtn = document.querySelector("#style-search-btn")
let styleSearchOptions = document.querySelectorAll(".style-search-drop li")
let styleSearchSelectorValue = document.getElementById("styleSearchSelector")

console.log(styleSearchBtn)
dropdownPicker(styleSearchBtn, styleSearchOptions, styleSearchSelectorValue)
// DropDownSelector()


// checkPl(pl.innerText)




export default function fetchingStyleDetails(value) {
  console.log(value)
 // localStorage.setItem("lastStyle", value)
  styleDetailRender(value)
}

//function passingDetailValue() {
//  let localStorageStyleValue = localStorage.getItem("lastStyle")
//  styleDetailRender(localStorageStyleValue)
//}





function styleDetailRender( val) {
  let loading = `
  <div class="loader-parent">
    <div class="loader"></div>
  </div>
  
  `
  detailContainerParent ? detailContainerParent.innerHTML = loading : ""
  let allVal = !val ? "" : val

  styleDetailApi(allVal).then(data => showingStyleDetails(data)).catch((e)=> detailContainerParent.innerHTML = "Sorry Data Fetching Failed. Please Reload" )
  

}

//passingDetailValue()


//formatting date
function dateFormat(date) {

  let options = {
    year: "numeric",
    month: "short",
    day: "numeric",
  };

  let newDate = new Date(Date.parse(date))
  let newFormattedDate = new Intl.DateTimeFormat("en-GB", options).format(newDate)
  return newFormattedDate

}




function checkPl(amnt, element) {
  let nums = parseFloat(amnt)

  
  if (nums > 0) {
    element ? element.style.color = "#008000" : ""
    element ? element.style.fontWeight = "700" : ""
  } else if (nums < 0) {
    element ? element.style.color = "#FF033E" : ""
    element ? element.style.fontWeight = "700" : ""
  }
  else {

    element ? element.style.color = "grey" : ""
    element ? element.style.fontWeight = "700" : ""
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
    CompCode

  } = data





  let styleDetailHtml = `
  <div class="d-flex justify-content-between">
                <span>Buyer Name :-</span>
                <span class="b-name">${Buyer}</span>
              </div>
              <div class="d-flex justify-content-between style-email-el">
                <span>Merchant:-</span>
                <span >${PdMerchant}</span>
                <span class="style-email">${PdMerchant_Mail}</span>
              </div>
              <div class="d-flex justify-content-between style-email-el">
                <span>ProdMerchant:-</span>
                <span >${ProdMerchant}</span>
                <span class="style-email">${ProddMerchant_Mail}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Brand:-</span>
                <span>FrontLine</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Style :-</span>
                <span class="b-name">${StyleNO}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Key Number:-</span>
                <span>${Key_number}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Description:-</span>
                <span>${Description}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Order Date:-</span>
                <span>${OrderDate ? dateFormat(OrderDate) : ""}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Order Qty:-</span>
                <span class="b-name">${OrderQty}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Unship Qty:-</span>
                <span>+${UnShipped_Qty}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Shipped Qty:-</span>
                <a href="#" target="_blank">${Shipped_Qty}  (${Final_Ship_Date ? dateFormat(Final_Ship_Date) : ""})</a>
              </div>
              
             ${Cancelled_Qty ? `<div class="d-flex justify-content-between">
             <span>Cancelled Qty:-</span>
             <a href="#" target="_blank">${Cancelled_Qty}</a>
           </div>` : ""} 
              <div class="d-flex justify-content-between">
                <span>Profit/Loss:-</span>
                <span class="pl">${NetProfit}%</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Del. Date:-</span>
                <span>${DelvDate ? dateFormat(DelvDate) : ""}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Prod. Plan Date:-</span>
                <span> ${Plan_FromDate ? dateFormat(Plan_FromDate) : ""} TO ${Plan_ToDate ? dateFormat(Plan_ToDate) : ""}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Prod. Premises:-</span>
                <span>${PREMISES}</span>
              </div>
              
              <div class="d-flex justify-content-between">
                <span>Plan Qty:-</span>
                <span>${PlanQty}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>SMV:-</span>
                <span>${SMV}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Line Cost:-</span>
                <span>32,000/-</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Days Plan for Production:-</span>
                <span>${PlanDays}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Estimated Cost per SMV:-</span>
                <a href="#" target="_blank">${Cost_SMV ?? ""}</a>
              </div>
              <div class="d-flex justify-content-between">
                <span>Estimated Cost per Line Plan:-</span>
                <a href="#" target="_blank">87</a>
              </div>
              <div class="d-flex justify-content-between">
                <span>Estimated Cost as per IE:-</span>
                <span>${Cost_IE}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Fabric Closure Date:-</span>
                <span>${dateFormat(Fabric_Closure_Date)}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Accessory Closure Date:-</span>
                <span>${dateFormat(Accessory_Closure_Date)}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Production Closure Date:-</span>
                <span>${dateFormat(Production_Closure_Date)}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>IE Closure Date:-</span>
                <span>${dateFormat(IE_Closure_Date)}</span>
              </div>
              <div class="d-flex justify-content-between">
                <span>Final Closure Date:-</span>
                <span>${dateFormat(Final_Closure_Date)}</span>
              </div>
  
  `

  detailContainerParent ? detailContainerParent.innerHTML = "" : "";
  detailContainerParent ? detailContainerParent.innerHTML = styleDetailHtml : ""

  detailFirstImg ? detailFirstImg.src = `http://192.168.41.4:89//ImageGenerator/getBOMimgBoth.aspx?id=${SpecSheetID}` : ""
  detailSecondImg ? detailSecondImg.src = `http://192.168.41.4:236//ImageGenerator/getBOMimg2.aspx?Key_number=${Key_number}&Style=${StyleID}&Default=1` :""

  let pl = document.querySelector(".pl")
  checkPl(pl?.innerText, pl)
  getStyleLinkApi().then(res => showingStyleLink(res, Key_number, StyleNO, BuyerID, Buyer, StyleID, CompCode))

}



function showingStyleLink(data, keyNum, styleNum, buyerId, buyer, styleId, compCode) {

  styleLinkContainer ? styleLinkContainer.innerHTML = "" : ""

  let allData = [...data]

  let groupVal = ""


  allData.forEach((el) => {
    let act = 0;
    // let allElActive = el["menu-links"]
    act = el.Active > act ? el.Active : act;
    let styleLinkContainerHtml = ``
    // allElActive.forEach((ele) => {

    // })

    if (groupVal !== undefined && groupVal !== el.Group) {



      styleLinkContainerHtml += act ? `
      <div class="col-lg-3 ${el.title === "Comparison" ? "comparison" : ""} " >
      <span> ${el.Group} </span>
      <span id="${el.Group}" class="style-link-span-second ">    
      </span>
      </div>
      `: ""
      groupVal = el.Group
    } else {
      return ""
    }


    styleLinkContainer ?  styleLinkContainer.innerHTML += styleLinkContainerHtml : ""

    appendingStyleLinks(data, el.Group, keyNum, styleNum, buyerId, buyer, styleId, compCode)
  })


}



function appendingStyleLinks(links, grp, keyNum, styleNum, buyerId, buyer, styleId, compCode) {

  let allLinks = links

  let styleLinkSpan = document.getElementById(grp)

  allLinks.forEach((link) => {
    if (link.Group === grp) {

      if (!link.Active) return ""

      let counterBadge = document.createElement("span")
      counterBadge.classList.add("counterBadge")
      counterBadge.innerText = link.counter
      // creating anchor links for style
      let anchorStyleElement = document.createElement("a")
      anchorStyleElement.setAttribute("class", "styleDetailLinks")
      anchorStyleElement.style.position = "relative"
      anchorStyleElement.style.color = "rgb(69, 97, 255)"
      link.disableLink ? anchorStyleElement.style.textDecoration = "line-through" : ""
      link.disableLink ? anchorStyleElement.style.cursor = "not-allowed" : ""
      link.disableLink ? anchorStyleElement.style.pointerEvents = "none" : ""
      link.disableLink ? anchorStyleElement.style.color = "grey" : "rgb(69, 97, 255)";

      anchorStyleElement.innerText = link.Title
      anchorStyleElement.setAttribute("id", link.ID)
      let linkId = link.ID
      let internalLinks = link["internal-links"]
      let styleParam = {
        "@Key": keyNum,
        "@StyleNo": styleNum,
        "@BuyerID": buyerId,
        "@Buyer": buyer,
        "@StyleID": styleId,
        "@CompCode": compCode

      }
      let linkRegex = new RegExp(/(@Key|@StyleNo|@BuyerID|@Buyer|@StyleID|@CompCode)/, "gi")
      let linkUrl = link.URL.replace(linkRegex, function (matched) {
        return styleParam[matched]
      })
      link.counter !== undefined && !link.disableLink ? anchorStyleElement.appendChild(counterBadge) : ""
      styleLinkSpan?.insertAdjacentElement("beforeend", anchorStyleElement)
      link.URL && anchorStyleElement.setAttribute("href", linkUrl)

    } else {
      return null
    }

  })

  styleModalLinks()
}


function styleModalLinks() {
  let styleLinkAnchors = document.querySelectorAll(".styleDetailLinks")

  let styleLinkAnchorsArr = [...styleLinkAnchors]

  styleLinkAnchorsArr.forEach((el) => {

    el.addEventListener("click", function (e) {
      if(!this.href) return
      e.preventDefault()
      iframeRender(this.href)
      
    })
  })
}

function iframeRender(url){
  style_iframe_container.style.display = "block"
  style_iframe_container.style.resize = "both"
  style_iframe.src  = url
  iframe_close_btn.addEventListener("click",()=>{
    style_iframe_container.style.display = "none"
    
 })
}

// function appendingInternalLinks(linkId, internalLinks) {
//   let allInternalLinks = [...internalLinks]
//   let ul = document.createElement("ul")

//   ul.setAttribute("class", "comparison-internal-links")

//   let ids = document.getElementById(linkId)

//   allInternalLinks.forEach((el) => {
//     if (el["parent-id"] == linkId) {
//       let a = document.createElement("a")
//       a.innerText = el.title
//       a.setAttribute("href",`${el.url}`)
//       ul.insertAdjacentElement("beforeend", a)
//       ids.insertAdjacentElement("beforeend", ul)
//     }
//   })

//   //  allInternalLinks.forEach((internalLink,i)=>{
//   //   if(internalLink["parent-id"]){
//   //     let linkParent = document.getElementById(linkId[i])
//   //     let ul = document.createElement("ul")
//   //     ul.setAttribute("class", "comparison-internal-links")

//   //     console.log(linkParent)
//   //   }
//   //  })
// }









