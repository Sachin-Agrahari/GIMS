import { GetProductionSummary, GetStitchAlterReason } from "../../../GlobalApi/DHU_API/ALLDHUAPI.js";
import { GetPremise } from "../../../GlobalApi/PremiseApi/Get_Premise.js";

let groupColumn = document.getElementById("groupColumn")
let groupEff = document.getElementById("groupEff")
//let groupPlan = document.getElementById("groupPlan")
let groupOut = document.getElementById("groupOut")
let groupDhu = document.getElementById("groupDhu")
let groupEffPer = document.querySelector(".group-eff-percent-badge") 


let unitColumn = document.getElementById("unitColumn")
let unitTitle = document.getElementById("unit-title")
let unitEff = document.getElementById("unitEff")
let unitOut = document.getElementById("unitOut")
let unitDhu = document.getElementById("unitDhu")
let unitSelect = document.getElementById("unit-select-dropdown")
let unitEffPer = document.querySelector(".unit-eff-percent-badge")


export async function renderData(compCode, date, isAdmin, disableSelect, timeInterval = 15) {
  let unitSelectDisable = !disableSelect ? 1 : 0
  let onlyUnitColumn = isAdmin ? true : false

  if (!onlyUnitColumn) {
    unitColumn.classList.replace("col-6", "col-12")
    groupColumn.classList.add("d-none")
  }

  getSummary(compCode,date)
  changeCompCode(compCode,date, unitSelectDisable)

  passingDateIntoChart(compCode,date,'unitChart',`TOP ALTER REASON OF ${$(unitSelect).find("option:selected").text()}` )
  passingDateIntoChart("",date,'groupChart',`TOP ALTER REASON OF GROUP` )

  setInterval(() => {
    getSummary(compCode,date)
  }, 1000 * (60 * timeInterval))

}



async function getSummary(compCode,date){
  await GetProductionSummary(date, compCode).then(data => {
    getGroupColumnData(data)
    getUnitColumnData(compCode,date,data)
  })
}

 function getGroupColumnData(data) {
 
     let { DHU, Eff, ProdQty, PlanQty, Eff_Per, Group_ProdVar } = data
  groupDhu.innerHTML = `${DHU.toFixed(2)}%`
  groupEff.innerHTML = `${Eff}%`
     groupOut.innerHTML = `${ProdQty} / ${PlanQty}`
   //  groupPlan.innerHTML = `${ProdQty} / ${PlanQty}`


  if (Eff_Per == 0) {
    groupEffPer.classList.add("d-none")
  } else {

    groupEffPer.classList.remove("d-none")
  }
     if (Group_ProdVar < 0) {
      groupEffPer.innerHTML = ` <i class="fa-solid fa-arrow-down"></i> <span class="fw-bold">${Math.abs(Group_ProdVar)}</span>`
    groupEffPer.classList.add("red")
  }
     if (Group_ProdVar > 0) {
      groupEffPer.innerHTML = ` <i class="fa-solid fa-arrow-up"></i> <span class="fw-bold">${Math.abs(Group_ProdVar)}</span>`
    groupEffPer.classList.add("green")
  }

}

 function getUnitColumnData(compCode, date,data) {
     let { UnitEff, UnitDHU, UnitProdQty, UnitPlanQty, UnitEff_Per, Unit_ProdVar } = data
  unitTitle.textContent = `UNIT `
  unitDhu.innerHTML = `${UnitDHU.toFixed(2)}%`
  unitEff.innerHTML = `${UnitEff}%`
  unitOut.innerText = `${UnitProdQty} / ${UnitPlanQty}`

  if (UnitEff_Per == 0) {
    unitEffPer.classList.add("d-none")
  } else {
    unitEffPer.classList.remove("d-none")
  }


     if (Unit_ProdVar < 0) {
    unitEffPer.classList.add("red")
      unitEffPer.innerHTML = `<i class="fa-solid fa-arrow-down"></i> <span class="fw-bold">${Math.abs(Unit_ProdVar)}</span>`
  }
     if (Unit_ProdVar > 0) {
      unitEffPer.innerHTML = `<i class="fa-solid fa-arrow-up"></i> <span class="fw-bold">${Math.abs(Unit_ProdVar)}</span>`
    unitEffPer.classList.add("green")
  }
  
  passingDateIntoChart(compCode,date,'unitChart',`TOP ALTER REASON OF ${$(unitSelect).find("option:selected").text()}` )

}

async function changeCompCode(compCode,date, unitSelectDisable) {
  Boolean(unitSelectDisable) || unitSelect.setAttribute("disabled", "disabled")
  await GetPremise().then(el => {
    unitSelect.innerHTML = el.map(el => {
      return `<option value='${el.CompCode}'>${el.N_CompCode}</option>`
    }).join("")
  })
  unitSelect.addEventListener("change", (e) => {
    let chartContainers = document.querySelectorAll(".chart-container")
   
    chartContainers[1].innerHTML = ""
    let newCanvas = document.createElement("canvas")
     newCanvas.setAttribute("id", "unitChart")
     chartContainers[1].appendChild(newCanvas)
    getSummary(e.target.value, date)
  })

  $(`#unit-select-dropdown option[value='${compCode}']`).attr('selected', 'selected');
}

function passingDateIntoChart(compCode="",date,elId,title){
  GetStitchAlterReason(compCode, date,'',0).then(el => {
    let topNineUnitGraphData = el.slice(0, 5)
    // GetChart(`unitChart`, topNineUnitGraphData,`TOP ALTER REASON OF ${$(unitSelect).find("option:selected").text()}`)
    GetChart(`${elId}`, topNineUnitGraphData,`${title}`)
  })  
}

function GetChart(el, datas, title) {
  if (!datas) return
  let chartObj = {}
  chartObj = drawChart(el, title)
  chartObj.data.labels = datas.map((el) => `${el.Defects}  (${el.Times})`);
  chartObj.data.datasets[0].data = datas.map((el) => el.Times);
  chartObj.update()
}

function drawChart(el, title) {
  let ctx = document.getElementById(el);
  Chart.defaults.global.defaultFontStyle = '600';
  let defectChart = {}
  defectChart = new Chart(ctx, {

    type: "bar",
    devicePixelRatio: 1,
    data: {
      labels: [],
      datasets: [
        {
          backgroundColor: "#2a86ff",
          borderColor: "none",
          data: [],

        },
      ],
    },

    options: {

      // responsive: true,
      title: {
        display: true,
        text: `${title}`,
        fontSize: 15,
        fontColor: "black",
        textAlign: "end"


      },
      legend: {
        display: false,
        labels: {
          fontColor: '#333'
        }
      },
      hover: {
        animationDuration: 0,
      },

      animation: {
        "duration": 600,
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
                ctx.fillText(newLabel[i], bar._model.x, (bar._model.y + (i * 13)) - `${(newLabel.length <= 2 && 1) || (newLabel.length == 3 && 13) || (newLabel.length == 4 && 23) || (newLabel.length == 5 && 30)}`);
              }
            });
          })
        }
      },
      devicePixelRatio: 2,
      layout: {
        padding: {
          left: 0,
          right: 0,
          top: 5,
          bottom: 0,
        },
      },
      scales: {
        xAxes: [
          {
            barThickness: 40,
            maxBarThickness: 40,
            gridLines: {
              display: false,
              color: "#e2e8f0",
            },
            ticks: {
              display: true,
              beginAtZero: true,
              fontSize: 15,
              fontStyle: "bold",
              fontColor: "white",
              padding: -45,
              z: 40,
              callback: (val) => {
                let formattedData = val.replaceAll("  ", " ").split(" ")
                return `${formattedData[formattedData.length - 1]}`
              },
            }
          },
        ],
        yAxes: [
          {
            gridLines: {
              display: false,
              color: "#e2e8f0",
            },
            ticks: {
              beginAtZero: true,
              fontColor: "black",
              fontSize: 13,
              mirror: true,
              z: 20,
              padding: 8,
              fontStyle: "bold",

              autoSkip: false,

            },
          },
        ],
      },
      tooltips: {
        enabled: true,
      },
      maintainAspectRatio: false,
    },
  });
  return defectChart
}










