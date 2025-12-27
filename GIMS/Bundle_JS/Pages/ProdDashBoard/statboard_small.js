///  
///  
"use strict"

 
import { fetchingStat } from "./GetProdDataApi.js" 
// main container which contains all elements

// let statMainContainer = document.querySelector(".stat-main-container")
let centerStat = document.querySelector(".center-stat-container")

let SelectDate = "";
let SelectCompCode = "";
let SelectLine = "";
let SelectStyleID = 0;
let SelectUser = "";
let SelectDisable = null;
let SelectdLineId = ""

// for fetching stats of line
let refreshTimer;
let timerHtml;
let styleNum = ""
let refreshTimeInterval = 0
let CurrentTimer = refreshTimeInterval



// showing the data into the data block of the center container


export default function topBar(Compcode, LineNo, Date, StyleID, disable, User,refreshTime) {
  
  SelectDate = Date;
  SelectCompCode = Compcode;
  SelectLine = LineNo;
  SelectStyleID = StyleID != undefined || StyleID != null ? StyleID : "0";
  SelectDisable = disable;
  SelectUser = User
  SelectdLineId = ""
  refreshTimeInterval = refreshTime
       

  fetchingStat(SelectCompCode, SelectDate, SelectLine, Number(SelectStyleID)).then(data => {
    renderingStat(data) 
  })

  dataRefreshController()

}

function renderingStat(value) {

  // centerStat.innerHTML = `<h1 class="d-flex justify-content-center align-items-center">Loading.....</h1>`

 

  let allVal =  [...value]
   
 
  let planEff = 0
  let actualEff = 0
  let planQty = 0
  let smv = 0
  let pass = 0
  let totalAlterPass = 0
  let totalAlterPcs = 0
  let totalReject = 0
  let totaldhu = 0
  let buyer = ""
  let operator = 0
  let keyNum = ""
  let styleId = 0
 
  let cuttinInHand = 0

  let html = ""


  allVal.forEach((el, i) => {
    
    const { PlanEff, ActualEff, TotalPass, PlanQty, TotalAlterPass, TotalAlterPCS, TotalDHU, TotalReject, Buyer, Operator, SMV, StyleID, KEY_NUMBER, STYLENO, CuttingInHand } = el

    planEff = PlanEff > planEff ? PlanEff : planEff
    actualEff = ActualEff > actualEff ? ActualEff : actualEff
    planQty = PlanQty > planQty ? PlanQty : planQty
    totalAlterPass = TotalAlterPass > totalAlterPass ? TotalAlterPass : totalAlterPass
    totalAlterPcs = TotalAlterPCS > totalAlterPcs ? TotalAlterPCS : totalAlterPcs
    totalReject = TotalReject > totalReject ? TotalReject : totalReject
    totaldhu = TotalDHU > totaldhu ? TotalDHU : totaldhu
    smv = SMV > smv ? SMV : smv
    buyer = Buyer !== "" && Buyer !== null ? Buyer : buyer
    styleNum = STYLENO !== "" && STYLENO !== null ? STYLENO : styleNum
    keyNum = KEY_NUMBER !== "" && KEY_NUMBER !== null ? KEY_NUMBER : keyNum
    operator = Operator > operator ? Operator : operator
    pass = TotalPass > pass ? TotalPass : pass
    styleId = StyleID != null ? StyleID : styleId
    cuttinInHand = CuttingInHand != null ? CuttingInHand : cuttinInHand


    // const { Actual, TragetEff, TragetActual, StyleID, Style, Operator, DHU, Target, Alter, Repair, Reject, H1_Pass, H1_Alter, H2_Pass, H2_Alter, H3_Pass, H3_Alter, H4_Pass, H4_Alter, H5_Pass, H5_Alter, H6_Pass, H6_Alter, H7_Pass, H7_Alter, H8_Pass, H8_Alter, H9_Pass, H9_Alter, H10_Pass, H10_Alter, H11_Pass, H11_Alter, H12_Pass, H12_Alter } = el

 
      html = `

  <div class="row ">    
          <div class="col-lg-6 col-md-6 col-sm-6 col-6 text-center " >Style   : <span> ${styleNum}</span></div>
          <div class="col-lg-6 col-md-6 col-sm-6 col-6 text-center">Line    : <span>${SelectLine}</span> </div>      
  </div>
<div class="row">
  <div class="center-stat-container">
    <div class="row p-0 alter-data-row">
      <div class="col-lg-4 col-md-4 col-sm-4 col-4">
        <div class="stat-block single-block ">
          <span class="stat-title">TARGET EFFICIENCY</span>
          <div class="stat-num single-unit"><span>${planEff}%</span></div>
        </div>
      </div>
      <div class="col-lg-4 col-md-4 col-sm-4 col-4">
        <div class="stat-block single-block ">
          <span class="stat-title">ACTUAL EFFICIENCY</span>
          <div class="stat-num single-unit"><span>${actualEff.toFixed(0)}%</span></div>
          
        </div>
      </div>
      <div class="col-lg-4 col-md-4 col-sm-4 col-4">
        <div class="d-flex flex-column gap-1 stat-block" style="background-color: transparent; border: none">
          <div class="stat-block _small">
            <span class="stat-title" style="color: rgb(4, 96, 208)"
              >ACTUAL </span
            >
            <div class="stat-num short-num small "><span>${pass}</span></div>
          </div>
          <div class="stat-block _small">
            <span class="stat-title"  style="color: rgb(4, 96, 208)"
              >PLANNED</span
            >
            <div class="stat-num short-num small"><span>${planQty}</span></div>
          </div>
        </div>
      </div>
      
    </div>
    <div class="row p-0 mt-1 alter-data-row">
      <div class="col-lg-4 col-md-4 col-sm-4 col-4">
        <div class="stat-block single-block">
          <span class="stat-title">DHU</span>
          <div class="stat-num single-unit"><span>${totaldhu.toFixed(2)}%</span></div>
        </div>
      </div>
      <div class="col-lg-4 col-md-4 col-sm-4 col-4">
        <div class="d-flex flex-column gap-1 stat-block " style="background-color: transparent; border:none">
          <div class="stat-block _small" style="color: 
          #ff4a4a;">
            <span class="stat-title" 
              >DEFECTIVE   <span class="d-none d-sm-none d-md-inline d-lg-inline d-xl-inline d-xxl-inline">(ALTER)</span> </span
            >
            <div class="stat-num short-num"><span>${totalAlterPcs}</span></div>
          </div>
          <div class="stat-block _small" style="color: #94ea94;">
            <span class="stat-title"
              >REPAIRED <span class="d-none d-sm-none d-md-inline d-lg-inline d-xl-inline d-xxl-inline">(ALTER PASS)</span> </span
            >
            <div class="stat-num short-num"><span>${totalAlterPass}</span></div>
          </div>
        </div>
      </div>
      <div class="col-lg-4 col-md-4 col-sm-4 col-4">
        <div class="stat-block single-block"  >
          <div class="rejected-stat-container">
            <div class=" d-flex"> 
              <div class="w-75">
                <span class="stat-title">REJECTED</span>
                <div class="stat-num" style="color: 
                #ff4a4a; height:80%"><span>${totalReject}</span></div>
              </div>
              <div class="rejected-stat-img-container" >
                  <div class="stat-img-container   ">
                  <img onclick="zoomImage(event)" src=${`http://192.168.41.4:236//ImageGenerator/getBOMimg2.aspx?Key_number=${keyNum}&Style=${styleId}&Default=1`} alt="styleImg"/>
                  </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      
    </div>
    
 
  </div>
  </div>

    `
    centerStat.innerHTML = html
  })



}
 

function dataRefreshController() {
     
    console.log(refreshTimeInterval)
  if(refreshTimeInterval <= 0){
    return 
  } else{
     console.log("page refreshed")
   clearInterval(refreshTimer)
   refreshTimer = setInterval(() => {
     topBar(SelectCompCode, SelectLine, SelectDate, SelectStyleID, SelectDisable, SelectUser ,refreshTimeInterval)
   }, 1000 * (60 * refreshTimeInterval))
  }

}



function zoomImage(e) {
  let zoomedImage = document.createElement("img")
  let overlay = document.createElement("div")
  let closeBtn = document.createElement("div")

  closeBtn.style.display = "flex"
  closeBtn.style.justifyContent = "flex-end"

  closeBtn.innerHTML = `<i style="color:white; font-size: 2rem; margin-right: 2rem; display: block" class="fa-solid fa-xmark"></i>`

  overlay.style.backgroundColor = "rgba(0,0,0,0.7)"
  overlay.style.backdropFilter = "blur(10px)"
  overlay.style.position = "fixed"
  overlay.style.height = "100dvh"
  overlay.style.width = "100dvw"
  overlay.style.top = "50%"
  overlay.style.left = "0%"
  overlay.style.transform = "translate(0%,-50%)"
  overlay.style.zIndex = 220

  zoomedImage.src = e.target.src

  zoomedImage.style.height = "95dvh"
  zoomedImage.style.width = "95dvw"
  zoomedImage.style.position = "fixed"
  zoomedImage.style.top = "50%"
  zoomedImage.style.left = "50%"
  zoomedImage.style.transform = "translate(-50%,-50%)"
  zoomedImage.style.objectFit = "contain"
  zoomedImage.style.zIndex = 200

  overlay.appendChild(closeBtn)
  overlay.appendChild(zoomedImage)
  document.body.appendChild(overlay)
  closeBtn.addEventListener("click", function () {
    document.body.removeChild(overlay)
  })
}
 
 
window.zoomImage = zoomImage

