"use strict"

import { GetStitchAlterReason, GetStitchProdDetails, GetStitchStyle } from "../../../GlobalApi/DHU_API/ALLDHUAPI.js"
import { GetPremiseLines } from "../../../GlobalApi/PREMISE_LINE_API/Get_Premise_Lines.js"
import { GetPremise } from "../../../GlobalApi/PremiseApi/Get_Premise.js"
//import { CurrentDate } from "../../../Helper/helper.js"
import { DropDownSelector } from "../../../utils/mainUtil.js"
// import {DropDownSelector} from "../../../utils/DropDownSelector.js"
// import DropDownSelector from "../../../utils/dropDownSelector.js"




// Chart.register(ChartDataLabels);


// main container which contains all elements

// let statMainContainer = document.querySelector(".stat-main-container")
let topBarContainer = document.querySelector(".top-bar-container")
let centerStat = document.querySelector(".center-stat-container")
let defectIframeContainer = document.querySelector(".defect-iframe-parent-container")
let defectIframe = document.getElementById("defect-iframe")
let defect_iframe_close_btn = document.getElementById("iframe-close")

let SelectDate = "";
let SelectCompCode = "";
let SelectLine = "";
let SelectStyleID = 0;
let SelectUser = "";
let SelectDisable = null;
let SelectdLineId = ""
let RefreshInterval = 2
let CurrentTimer = RefreshInterval
// for fetching stats of line
let refreshTimer;
let timerHtml;





// showing the data into the data block of the center container


export default function topBar(Compcode, LineNo, Date, StyleID, disable, User) {




  SelectDate = Date;
  SelectCompCode = Compcode;
  SelectLine = LineNo;
    SelectStyleID = 0;//StyleID;
  SelectDisable = disable;
  SelectUser = User
  SelectdLineId = ""


  // console.log(SelectUser)

  // <div class="col-lg-1 col-xl-1 col-xxl-1 col-md-2 col-sm-2 text-center d-none d-sm-none d-lg-flex  justify-content-center align-items-center" id="operator-detail">Operator: </div>

  // <div class="col-lg-1 col-xl-1 col-xxl-1 col-md-2 col-sm-2 text-center d-none d-sm-none d-lg-flex justify-content-center align-items-center"  id="smv-detail"></div>

  let html = `
  
 
  <div class="row  d-none">

    <div class="col-lg-3 col-md-3 col-sm-3">
      <div class="logo-wrapper">
        <img src="/images/richa-group-logo.png" alt="">
      </div>
    </div>
    <div class="col-lg-4 col-md-4 col-sm-4"></div>
    
    
  </div>

  <div class="row stat-line-info ">

    <div class=" col-xl-1 col-xxl-1 col-lg-1 col-md-2 col-sm-2 text-start d-flex align-items-center justify-content-start">
        <input type="text" class="stat-date text-start" id="span-date" value="${dateFetch(true)}" readonly /> 
    </div>  

    <div class=" col-xl-3 col-xxl-3 col-lg-3 col-md-3 col-sm-3">
        <div class="row d-flex justify-content-center align-items-center" id="unit-ul-box" id="unit-ul-select">
        <label class=" col-xl-3 col-xxl-3 col-lg-3 col-md-3 col-sm-3">Unit : </label>
          <select
          id="unit-ul"
          class="col-xl-8 col-xxl-8  col-lg-8 col-md-8 col-sm-8"
          name="unit"  
          ${!SelectDisable && `disabled`}
          > 
        </select>
      </div>
    </div>
    
    <div class="col-xl-2 col-xxl-2 col-lg-2 col-md-2 col-sm-2">
      <div class="row d-flex justify-content-center align-items-center" id="line-ul-box">
        <label class="col-xl-4 col-xxl-4 col-lg-4 col-md-3 col-sm-3">Line:</label>
        <select
        id="line-ul"
        class="col-xl-4 col-xxl-4 col-lg-8 col-md-8 col-sm-8"
        name="line"  
        > 
        </select>
      </div>    
    </div>


      <div class="col-lg-3 col-md-3 col-sm-3 col-xl-3 col-xxl-3">
        <div class="row d-flex align-items-center  ">
          <label class="col-xl-2 col-xxl-2 col-lg-2 col-md-3 col-sm-3 ">Style:</label>
          <span class="col-xl-10 col-xxl-10 col-lg-10 col-md-8 col-sm-9" id="style-ID-changer">  
            <select
              id="style-ul"
              class="col-xxl-12 col-xl-12 col-lg-12 col-md-12 col-sm-12"
              name="line"  
            > 
            </select>
          </span>
        </div>
      </div>

      <div class="col-xxl-2 col-xl-2 col-lg-2 col-md-2 col-sm-2 text-center d-none justify-content-center align-items-center" id="buyer-detail" >Buyer:</div>


      <div class="col-xxl-1 col-xl-1 col-lg-1 col-md-1 col-sm-1 d-none d-flex align-items-center">
        <div class="col-xxl-12 col-xl-12 col-lg-12 col-md-12 col-sm-12  text-start my-1 d-none" id="timerInputBox"><input onblur="handleTimerInputData(event)" class="border-0 rounded-1 outline-0 col-lg-6 col-md-6 col-sm-6  px-3" placeholder="Timer"/></div>  
          <div class="col-xxl-12 col-xl-12 col-lg-12 col-md-12 col-sm-12  d-flex align-items-center justify-content-between" id="timerDataBox">
            <div class="col-xxl-8 col-xl-8 col-lg-8 col-md-11 col-sm-11 text-center   fw-bold " style="font-size:.8rem"  id="refreshTimerItem"></div>
              <div onclick="handleTimerInputBox()" class="col-xxl-4 col-xl-4 col-lg-4 col-md-1 col-sm-1 text-center  cursor-pointer" style="cursor: pointer">
               <i class="fa-regular fa-clock"></i>
              </div>
            </div>
      </div>




  </div>

  <div class="d-none d-sm-none small-layout-top-bar  d-md-none d-lg-none d-xl-none d-xxl-none">
  <div class=" col-1 col-lg-1 col-md-2 col-sm-2 text-start d-flex align-items-center justify-content-start">
  <input type="text" class="stat-date text-start" id="span-date" value="${dateFetch(true)}" readonly /> 
  </div>  
  <div id="small_style_title"> </div>
  <div>Line: <span>${SelectLine}</span> </div>
  </div>


  `
  topBarContainer.innerHTML = html

  let unitUl = document.getElementById("unit-ul")
  let lineUl = document.getElementById("line-ul")

  GetPremise().then(data => DropDownSelector(unitUl,
    data,
    {
      persist: true,
      preload: true,
      maxItems: 1,
      valueField: "CompCode",
      labelField: "N_CompCode",
      searchEnable: false,
      dropDownWidth: "10%",
      selectedClass: "optnSelected",
      activeClass: "optnActive"
    },
    Compcode,
    "",
    (value, text) => {

      passingUnitCodeToLine(value)
    },
  ))

  GetPremiseLines(SelectCompCode).then(res => {
    DropDownSelector(lineUl,
      res,
      {
        persist: true,
        preload: true,
        maxItems: 1,
        valueField: "id",
        labelField: "lineNo",
        searchEnable: false,
        dropDownWidth: "10%",
        selectedClass: "optnSelected",
        activeClass: "optnActive"

      },
      "",
      SelectLine,
      (value, text) => {
        SelectdLineId = value
        changingLine(text)
      },
    )
  })

  dateChanger()
  timerHtmlController()

}

function renderingStat(value) {

    console.log(value)
  centerStat.innerHTML = `<h1 class="d-flex justify-content-center align-items-center">Loading.....</h1>`
 // let smvDetail = document.getElementById("smv-detail")
 // let operatorDetail = document.getElementById("operator-detail")
  let buyerDetail = document.getElementById("buyer-detail")
  let styleDetail = document.getElementById("style-detail")

  let allVal = [...value]
  // console.log(allVal)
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
  let styleNum = ""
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
    styleId = StyleID > styleId ? StyleID : styleId
    cuttinInHand = CuttingInHand != null ? CuttingInHand : cuttinInHand



    // const { Actual, TragetEff, TragetActual, StyleID, Style, Operator, DHU, Target, Alter, Repair, Reject, H1_Pass, H1_Alter, H2_Pass, H2_Alter, H3_Pass, H3_Alter, H4_Pass, H4_Alter, H5_Pass, H5_Alter, H6_Pass, H6_Alter, H7_Pass, H7_Alter, H8_Pass, H8_Alter, H9_Pass, H9_Alter, H10_Pass, H10_Alter, H11_Pass, H11_Alter, H12_Pass, H12_Alter } = el


    html = `
<div class="row">
  <div class="center-stat-container">
    
    <div class="row p-0  alter-data-row">
      <div class="col-lg-2 col-md-2 col-sm-2 col-2">
        <div class="stat-block single-block">
          <span class="stat-title">OUTPUT</span>
          <div class="stat-num"><span>${pass}</span></div>
        </div>
      </div>
      <div class="col-lg-2 col-md-2 col-sm-2 col-2">
        <div class="stat-block single-block">
          <span class="stat-title">DHU</span>
          <div class="stat-num"><span>${totaldhu.toFixed(2)}%</span></div>
        </div>
      </div>
      <div class="col-lg-2 col-md-2 col-sm-2 col-2">
        <div class="stat-block _small" style="color: #ff4a4a;">
          <span class="stat-title">
            DEFECTIVE
          </span>
          <div class="stat-num short-num"><span>${totalAlterPcs}</span></div>
        </div>  
      </div>
      <div class="col-lg-2 col-md-2 col-sm-2 col-2">
        <div class="stat-block _small" style="color: #94ea94;">
          <span class="stat-title">
            REPAIRED
          </span>
        <div class="stat-num short-num"><span>${totalAlterPass}</span></div>
      </div>
      </div>
      <div class="col-lg-4 col-md-4 col-sm-4 col-4 ">
        <div class="stat-block single-block"  >
          <div class="rejected-stat-container">
            <div class=" d-flex"> 
              <div class="w-75">
                <span class="stat-title">REJECTED</span>
                <div class="stat-num  short-num" style="color: #ff4a4a; height:90%"><span>${totalReject}</span></div>
              </div>
              <div class="rejected-stat-img-container" >
                  <div class="stat-img-container  ">
                  <img onclick="zoomImage(event)" src=${`http://192.168.41.4:236//ImageGenerator/getBOMimg2.aspx?Key_number=${keyNum}&Style=${styleId}&Default=1`} alt="styleImg"/>
                  </div>
              </div>
            </div>
          </div>
        </div>
      </div>
      
    </div>
    <div class="row mt-1 p-0">
      <div class="col-lg-12 col-md-12 col-sm-12 col-12">
        <div class="stat-block single-block">
          <div class="chart-container">
            <canvas id="myChart" height="90"></canvas>
          </div>
        </div>
      </div>
    </div>
    
  <div class="row mt-1 p-0">
  <div class="table-responsive alter-table1">
  <table class="table table-bordered border-dark">
  <thead>
    <tr>
      <th class="table-heads text-start" id="hour-row">Count</th>
      <th class="table-heads text-start">Total</th>
    </tr>
  </thead>
  <tbody>
    <tr >
      <th class="plan-table-row" id="plan-row">Plan</th>
      <td class="text-end plan-table-row">${planQty}</td>
    </tr>
    <tr>
          <th class="output-table-row" id="output-row">Output</th>
           <td class="text-end output-table-row">${pass}</td>
    </tr>
    <tr>
      <th class="alter-table-row" id="alter-row">DHU</th>
      <td class="text-end alter-table-row">(${totaldhu.toFixed(0)}%) ${totalAlterPcs}</td>
    </tr>
  </tbody>
</table>
      </div>
      </div>
  </div>
  </div>

    `


    // console.log(smvDetail, buyerDetail, operatorDetail) <div class="row d-block d-sm-block d-md-block d-lg-block d-xl-block d-xxl-block">
    let buyerDet = `Buyer:  <span class="fw-bold px-2" title="${buyer}"> ${buyer.split("(")[0]}</span>`
    let smvDet = `S.M.V: ${smv}`
    let operatorDet = `Operator: ${operator}`
    let styleNumDet = `Style: <span class="fw-bold"> ${styleNum} </span>`

    buyerDetail.innerHTML = buyerDet
   // smvDetail.innerHTML = smvDet
   // operatorDetail.innerHTML = operatorDet
    // styleDetail.innerHTML = styleNumDet

    centerStat.innerHTML = html
    statTable(value)

  })


  
  GetStitchAlterReason(SelectCompCode, SelectDate, SelectLine, SelectStyleID)
    .then((re) => {
      

      GetChart(re)
    })
}




function statTable(el) {
  let hour_row = document.getElementById("hour-row")
  let plan_row = document.getElementById("plan-row")
  let output_row = document.getElementById("output-row")
  let alter_row = document.getElementById("alter-row")

  for (let i = el.length - 1; i >= 0; i--) {

    if (el[i]["Time_ID"]) {
      let th = document.createElement("th")
      th.setAttribute("class", "table-heads")
      th.innerText = el[i]["Time_ID"]
      hour_row.insertAdjacentElement("afterend", th)
    }

    //if(el[i]["PlanHourly"] === null || el[i]["PlanHourly"]){

    let tdPlan = document.createElement("td")
    tdPlan.setAttribute("class", "plan-table-row text-end")

    tdPlan.innerText = el[i]["PlanHourly"] > 0 || el[i]["PlanHourly"] != null ? el[i]["PlanHourly"] : ""
    plan_row.insertAdjacentElement("afterend", tdPlan)
    //}

    //if(el[i]["Pass"] === null || el[i]["Pass"]){

    let tdOutput = document.createElement("td")
    tdOutput.setAttribute("class", "output-table-row text-end")
    tdOutput.innerText = el[i]["Pass"] > 0 || el[i]["Pass"] != null || el[i]["Pass"] ? el[i]["Pass"] : ""
    output_row.insertAdjacentElement("afterend", tdOutput)
    // }

    // if(el[i]["AlterPCS"] === null || el[i]["AlterPCS"]){

    //let tdAlter = document.createElement("td")
    //tdAlter.setAttribute("class", "alter-table-row text-end")
    //tdAlter.innerText = el[i]["DHU"] > 0 || el[i]["DHU"] != null || el[i]["DHU"]   ? `(${el[i]["DHU"].toFixed(2)}%) ${el[i]["AlterPCS"]} ` :  ""
    //  alter_row.insertAdjacentElement("afterend", tdAlter)

    let tdAlter = document.createElement("td")
    let defectPage = document.createElement("a")
    tdAlter.style.cursor = "pointer"
    tdAlter.setAttribute("class", "alter-table-row text-end")
    tdAlter.setAttribute("data-alter-value", `${el[i]["AlterPCS"]}`)
    tdAlter.setAttribute("data-alter-slot", `${el[i]["TimeSlot"]}`)


    defectPage.innerText = el[i]["DHU"] > 0 && el[i]["DHU"] != null || el[i]["DHU"] ? `(${el[i]["DHU"].toFixed(0)}%) ${el[i]["AlterPCS"]} ` : ""
      
      defectPage.setAttribute("href", `/Stitch/DefectList/DefectList.html?CompCode=${SelectCompCode}&Line=${SelectLine}&FromDate=${SelectDate}&ToDate=${SelectDate}&TimeSlot=${el[i]["TimeSlot"]}&StyleID=${SelectStyleID}`)
    // defectPage.setAttribute("href", `../../Pages/DefectList/DefectList.html?compcode=${SelectCompCode}&LineNo=${SelectLine}&FromDate=${SelectDate}&ToDate=${SelectDate}&TimeSlot=${el[i]["TimeSlot"]}&StyleId=${SelectStyleID}`)
    defectPage.setAttribute("target", `_parent`)
    defectPage.style.color = "black"
    tdAlter.appendChild(defectPage)
    alter_row.insertAdjacentElement("afterend", tdAlter)
    defectPage.addEventListener("click", function (e) {
      e.preventDefault()
      iframeRender(this.href, `${el[i]["AlterPCS"]}`)
    })



    //}
  }
}


function iframeRender(url, defectPcLength) {

  defectIframeContainer.style.display = "block"
  // defectIframeContainer.style.resize = "both"
  defectIframe.src = url
  defectIframe.style.width = `95dvw`
  defectIframe.style.height = `${Number(defectPcLength) <= 3 ? "55dvh" : "95dvh"}`
  defect_iframe_close_btn.addEventListener("click", () => {
    defectIframeContainer.style.display = "none"
  })

}


function drawChart() {

    let ctx = document.getElementById("myChart");
    Chart.defaults.global.defaultFontStyle = '600';

    let defectChart = {}
    defectChart = new Chart(ctx, {
        type: "bar",
        devicePixelRatio: 1,
        data: {
            labels: [],
            datasets: [
                {
                    backgroundColor: "#0000ff ",
                    borderColor: "none",
                    data: [],
                    // barPercentage: .2,
                    // categoryPercentage: 1.5,
                },
            ],
        },
        // plugins: [ChartDataLabels],
        options: {
            legend: false,
            onClick: (evt) => {
                //const res = ctx.getElementsAtEventForMode(
                //    evt,
                //    'nearest',
                //    { intersect: true },
                //    true
                //);
                //// If didn't click on a bar, `res` will be an empty array
                //if (res.length === 0) {
                //    return;
                //}
                // Alerts "You clicked on A" if you click the "A" chart

                // console.log(defectChart.data.labels[res[0]?._index])
               // alert(defectChart.data.labels[res[0] ?._index])

                //const res = this.Chart.getElementsAtEvent(
                //    evt,
                //    'nearest',
                //    { intersect: true },
                //    true
                //);
                //// If didn't click on a bar, `res` will be an empty array
                //if (res.length === 0) {
                //    return;
                //}
                //iframeRender(`../DHU_Defect_List/DefectList.html?compcode=${SelectCompCode}&LineNo=${SelectLine}&FromDate=${SelectDate}&ToDate=${SelectDate}&TimeSlot=0&StyleId=${SelectStyleID}`, `3`)
                iframeRender(`/Stitch/DefectList/DefectList.html?CompCode=${SelectCompCode}&Line=${SelectLine}&FromDate=${SelectDate}&ToDate=${SelectDate}&TimeSlot=&StyleID=${SelectStyleID}`, `3`)

            },
            hover: {
                animationDuration: 0,
            },

            animation: {
                "duration": 20,
                "onComplete": function () {
                    var chartInstance = this.chart,
                        ctx = chartInstance.ctx;

                    ctx.font = Chart.helpers.fontString(Chart.defaults.global.defaultFontSize, Chart.defaults.global.defaultFontStyle, Chart.defaults.global.defaultFontFamily);
                    ctx.textAlign = 'center';
                    ctx.textBaseline = 'bottom';
                    this.data.datasets.forEach((label, i) => {
                        ctx.font = "600 1.6dvh Segoe UI";
                        var meta = chartInstance.controller.getDatasetMeta(i);
                        meta.data.forEach(function (bar, index) {
                            let prevLabel = bar._model.label.replaceAll("  ", " ")
                            let newLabel = prevLabel.split(" ")
                            for (let i = 0; i < newLabel.length - 1; i++) {

                                ctx.fillText(newLabel[i], bar._model.x, (bar._model.y + (i * 12)) - `${newLabel.length <= 2 ? 13 : newLabel.length == 3 ? 15 : 23}`);
                                // ctx.fillText("", bar._model.x, (bar._model.y + (i * 12)) - `${newLabel.length <=2 ? 15 : newLabel.length == 3 ? 27 :  40}`);

                            }
                        });
                    })

                }
            },
            devicePixelRatio: 1.5,
            layout: {
                padding: {
                    left: 0,
                    right: 0,
                    top: 43,
                    bottom: 0,
                },
            },

            scales: {
                xAxes: [
                    {
                        barThickness: 60,
                        maxBarThickness: 60,
                        gridLines: {
                            display: true,
                            color: "#e2e8f0",
                        },
                        ticks: {
                            callback: (val) => {
                                let formattedData = val.replaceAll("  ", " ").split(" ")
                                return `${formattedData[formattedData.length - 1]}`
                            },
                            display: true,
                            // autoSkip: false,
                            // maxRotation: 90,
                            // minRotation: 90,
                            padding: -50,
                            // labelOffset:40,
                            beginAtZero: false,
                            fontWeight: "bold",
                            fontSize: 12,
                            fontFamily: "Verdana",
                            fontColor: "#fff",
                            z: 40,
                            fontWeight: "800",
                        },

                    },
                ],
                yAxes: [

                    {
                        gridLines: {
                            display: true,
                            color: "#e2e8f0",
                        },

                        ticks: {

                            beginAtZero: true,
                            fontColor: "black",
                            fontSize: 13,
                            mirror: false,
                            z: 20,
                            fontWeight: "bold",
                            fontFamily: "Verdana",
                        },
                        // stacked: true
                    },
                ],
            },
            tooltips: {
                enabled: true,
            },
            maintainAspectRatio: false,

        },

    });

    // defectChart.update()

    return defectChart

}
 

function GetChart(datas) {
  console.log(datas)
  if (!datas) return
  let chart = document.querySelector("#myChart")

  // if (datas.length > 5) {
  //   chart.classList.add("chartHeightIncrement")
  // } else {
  //   chart.classList.remove("chartHeightIncrement")
  // }
  let chartObj = drawChart()
  chartObj.data.labels = datas.map((el) => `${el.Defects}  (${el.Times})`);
  chartObj.data.datasets[0].data = datas.map((el) => el.Times);// or you can iterate for multiple datasets
  // chartObj.destroy()
  chartObj.update()
}





function getData(SelectCompCode, SelectDate, SelectLine, SelectStyleID) {
    if (SelectStyleID == 0 || SelectStyleID == '' || !SelectStyleID)
        return;

    GetStitchProdDetails(SelectCompCode, SelectDate, SelectLine, SelectStyleID).then(data => {
        if (!data) return
        renderingStat(data)
    })
}

// In this function we are looping on the unit list items to listen event an to get compcode
function passingUnitCodeToLine(compCode) {
  if (SelectCompCode != compCode)
    SelectLine = ""
  SelectCompCode = compCode

  GetPremiseLines(SelectCompCode).then(res => {
    let lineUl = document.getElementById("line-ul")

    DropDownSelector(lineUl,
      res,
      {
        persist: true,
        preload: true,
        maxItems: 1,
        valueField: "id",
        labelField: "lineNo",
        searchEnable: false,
        dropDownWidth: "10%",
        selectedClass: "optnSelected",
        activeClass: "optnActive"

      },
      "",
      SelectLine,
    )

  })
    getData(SelectCompCode, SelectDate, SelectLine, SelectStyleID)

}
function changingLine(value) {
   
  SelectLine = value
  GetStitchStyle(SelectCompCode, SelectdLineId, SelectDate).then(data => {
    let styleUl = document.getElementById("style-ul")
    let selectIdSpan = document.querySelector("#style-ID-changer")

    let len = data.length

    if (len > 1) {
      selectIdSpan.classList.add("blink")
    } else {

      selectIdSpan.classList.remove("blink")
    }

    DropDownSelector(styleUl,
      data,
      {
        persist: true,
        preload: true,
        maxItems: 1,
        valueField: "Styleid",
        labelField: "StyleName",
        searchEnable: false,
        dropDownWidth: "50%",
        selectedClass: "optnSelected",
        activeClass: "optnActive"

      },
      "",
      "",
        (value) => {
            
            
                changingStyleId(value)
      },

    )
  })

  //GetStitchProdDetails(SelectCompCode, SelectDate, SelectLine, SelectStyleID).then(data => {
  //  renderingStat(data)
  //})

}
function changingStyleId(val) {
     
    if (!val || val == 0)
        return
    SelectStyleID = val;
    getData(SelectCompCode, SelectDate, SelectLine, SelectStyleID)
  //GetStitchProdDetails(SelectCompCode, SelectDate, SelectLine, SelectStyleID).then(data => {
  //  renderingStat(data)
  //})

}
function dateChanger() {
  let datePicker = document.getElementById("span-date")

  $(datePicker).datepicker({
    dateFormat: 'M dd,yy',
    onSelect: function () {
      let datePicker = document.getElementById("span-date")
        SelectDate = datePicker.value
        getData(SelectCompCode, SelectDate, SelectLine, SelectStyleID)

      //GetStitchProdDetails(SelectCompCode, SelectDate, SelectLine, SelectStyleID).then(data => { renderingStat(data) })
    },
  })

}


function dateFetch(show) {
  let monthName = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"]
  let newDate = new Date(SelectDate);
  let day = newDate.getDate()
  let month = newDate.getMonth()
  let year = newDate.getFullYear()
  if (show) {
    let newD = `${monthName[month]} ${day.toString().padStart(2, 0)},${year} `
    return newD
  }
}



function dataRefreshController() {
  clearInterval(refreshTimer)
  refreshTimer = setInterval(() => {
    if (CurrentTimer <= 0) {
      clearInterval(refreshTimer)
    } else {
      topBar(SelectCompCode, SelectLine, SelectDate, SelectStyleID, SelectDisable, SelectUser)
      console.log("data refreshed")
    }
  }, 1000 * (60 * RefreshInterval))

}

function timerHtmlController() {
  let timer = document.getElementById("refreshTimerItem")
  CurrentTimer = (60 * RefreshInterval)
  clearInterval(timerHtml)
  timerHtml = setInterval(() => {
    if (CurrentTimer <= 0) {
      CurrentTimer = (60 * RefreshInterval)
      clearInterval(timerHtml)
    } else {
      CurrentTimer--
      timer.innerHTML = `<span>${Math.floor(CurrentTimer / 60) < 10 ? "0" + Math.floor(CurrentTimer / 60) : Math.floor(CurrentTimer / 60)}: ${Math.floor(CurrentTimer % 60) < 10 ? "0" + Math.floor(CurrentTimer % 60) : Math.floor(CurrentTimer % 60)} </span>`
    }
  }, 1000)
}

function handleTimerInputBox() {
  let timerInputBox = document.getElementById("timerInputBox")
  let timerDataBox = document.getElementById("timerDataBox")
  timerInputBox.classList.replace("d-none", "d-block")
  timerDataBox.classList.replace("d-flex", "d-none")
}


function handleTimerInputData(e) {

  let timerInputBox = document.getElementById("timerInputBox")
  let timerDataBox = document.getElementById("timerDataBox")

  if (!e.target.value) {
    timerInputBox.classList.replace("d-block", "d-none")
    timerDataBox.classList.replace("d-none", "d-flex")
    return
  }
  RefreshInterval = +e.target.value

  dataRefreshController()
  timerHtmlController()
  timerInputBox.classList.replace("d-block", "d-none")
  timerDataBox.classList.replace("d-none", "d-flex")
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


dataRefreshController()
dateFetch()

window.zoomImage = zoomImage
window.handleTimerInputBox = handleTimerInputBox
window.handleTimerInputData = handleTimerInputData



