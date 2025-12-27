import { GetStitchLine, GetStitchStyle } from "../../../GlobalApi/DHU_API/ALLDHUAPI.js"
import { GetPremiseLines } from "../../../GlobalApi/PREMISE_LINE_API/Get_Premise_Lines.js"


// import { fetchingLine } from "../../ProdDashBoard/LineApi.js"

let mainContainer = document.getElementById("multipleParentWindowContainer")
let timerDataBox = document.getElementById("timerDataBox")
let timerInputBox = document.getElementById("timerInputBox")
let timerInput = document.getElementById("timerInput")
let selectLineLayout = document.getElementById("selectLineLayout")
let pageTopbar = document.querySelector(".page-topbar")
let refreshTimerItem = document.getElementById("refreshTimerItem")


let allLines = []
let selectedLineValuesLength = 0
let defaultTimer = 0
let selectcompcode = ""
let selectdate = ""
let selectLine = ""
let selectedLineValues = []
let CurrentTimer = 0
let selectedLines = []
let timerHtml = ""

$(selectLineLayout).select2()
export default function fetchingDataCompCode(compcode, date, line) {
    selectcompcode = compcode
    selectdate = date
    selectLine = line
    

    GetStitchLine().then(data => {

        let defaultValue = data[0]
        allLines.push(...data)
        data.forEach(el => {

            let options = document.createElement("option")
            options.value = el.Line
            options.innerText = el.LineAlias
            selectLineLayout.appendChild(options)
        })

        $(selectLineLayout).val(defaultValue.Line).trigger('change')

    })

    // GetPremiseLines(compcode).then(res => {
    //   let defaultValue = res[0]
    //   allLines.push(...res)
    //   res.forEach(el => {

    //     let options = document.createElement("option")
    //     options.value = el.id
    //     options.innerText = el.lineNo
    //     selectLineLayout.appendChild(options)
    //   })

    //   $(selectLineLayout).val(defaultValue.id).trigger('change')
    // })
}




$(selectLineLayout).on("change", function (e) {
    selectedLineValues = $(selectLineLayout).val();
    selectedLineValuesLength = selectedLineValues ?.length || 1
    setMultiLayout(selectedLineValuesLength, $(timerInput).val());
});


function setMultiLayout(dataLength, refreshTimeInterval) {
    mainContainer.innerHTML = ""
    selectedLines = []
    let fetchedStyleData = []
    Array.from({ length: dataLength }, (_, i) => {
        let iframDiv = document.createElement("div")
        let iframeWindow = document.createElement("iframe")

        if (dataLength > 8) {
            document.body.style.overflowY = "scroll"
        } else {

            document.body.style.overflowY = "hidden"
        }

        let passSelectedLine = ""

        if (dataLength == 1) {
            //iframeWindow.src = `./DHU_dashboard.html?refreshTime=${refreshTimeInterval || defaultTimer}&lineNum=${allLines[i]["lineNo"]}&compcode=${selectcompcode}&date=${selectdate}`
            iframeWindow.src = `/Stitch/ProdDashBoard?refreshTime=${refreshTimeInterval || defaultTimer}&Line=${allLines[i]["Line_no"]}&CompCode=${selectcompcode}&Date=${selectdate}`
            iframDiv.classList.add(`col-lg-${12}`)
            iframeWindow.style.height = "93dvh"
        } else {

            passSelectedLine = allLines.find(el => el.Line == selectedLineValues[i]) || allLines[i]
            let newLineNum = passSelectedLine["Line_no"].split(" ")


            //GetStitchStyle(selectcompcode, passSelectedLine["Line_no"], selectdate)
            //    .then(res => fetchedStyleData.push({
            //        id: passSelectedLine["Line_no"],
            //        data: res
            //    }))

            setTimeout(() => {
                //let styleId = fetchedStyleData.find(el => passSelectedLine["Line"] == el.id)
                //console.log(styleId)
                //        iframeWindow.src = `./DHU_dashboard_small.html?refreshTime=${refreshTimeInterval || defaultTimer}&lineNum=${newLineNum[0]}&compcode=${selectcompcode}&date=${selectdate}&styleId=${styleId?.data[0]?.Styleid}`
                iframeWindow.src = `/Stitch/ProdDashBoard_small?refreshTime=${refreshTimeInterval || defaultTimer}&Line=${passSelectedLine["Line_no"]}&CompCode=${selectcompcode}&Date=${selectdate}&StyleID=0`//${styleId ?.data[0] ?.Styleid}`
            }, 300)
        }


        if (dataLength == 2) {
            if (window.innerWidth == 1536) {
                iframDiv.classList.add(`col-lg-${6}`)
                iframeWindow.style.height = "93dvh"
            }
            iframDiv.classList.add(`col-lg-${6}`)
            iframeWindow.style.height = "94dvh"
        }

        if (dataLength > 2 && dataLength <= 4) {
            iframDiv.classList.add(`col-lg-${6}`)
            iframDiv.classList.add(`m-0`)
            iframDiv.classList.add(`p-0`)

        }
        if (dataLength >= 5 && dataLength <= 6) {
            iframDiv.classList.add(`col-lg-${4}`)
            iframDiv.classList.add(`m-0`)
            iframDiv.classList.add(`p-0`)
        }
        if (dataLength > 6) {
            iframDiv.classList.add(`col-lg-${3}`)
            iframDiv.classList.add(`m-0`)
            iframDiv.classList.add(`p-0`)

        }

        iframDiv.classList.add(`rounded`)
        iframDiv.classList.add(`shadow-lg`)
        iframDiv.style.backgroundColor = "rgba(0,0,0,0.1)"
        iframDiv.appendChild(iframeWindow)
        mainContainer.appendChild(iframDiv)


        if (dataLength >= 2) {
            setTimeout(() => {
                iframeWindow.contentWindow.addEventListener("click", () => zoomInData(selectdate, selectcompcode, passSelectedLine["Line_no"]))
            }, 500)
        }

    })
    timerHtmlController(refreshTimeInterval)

}
// function setMultiLayout(dataLength, refreshTimeInterval) {
//   mainContainer.innerHTML = ""
//   selectedLines = []
//   let fetchedStyleData = []
//   Array.from({ length: dataLength }, (_, i) => {
//     let iframDiv = document.createElement("div")
//     let iframeWindow = document.createElement("iframe")

//     if (dataLength > 8) {
//       document.body.style.overflowY = "scroll"
//     } else {

//       document.body.style.overflowY = "hidden"
//     }

//     let passSelectedLine = ""

//     if (dataLength == 1) {
//       iframeWindow.src = `./DHU_dashboard.html?refreshTime=${refreshTimeInterval || defaultTimer}&lineNum=${allLines[i]["lineNo"]}&compcode=${selectcompcode}&date=${selectdate}`
//       iframDiv.classList.add(`col-lg-${12}`)
//       iframeWindow.style.height = "93dvh"
//     } else {
//       passSelectedLine = allLines.find(el => el.id == selectedLineValues[i]) || allLines[i]


//       GetStitchStyle(selectcompcode, passSelectedLine["id"], selectdate)
//         .then(res => fetchedStyleData.push({
//           id: passSelectedLine["id"],
//           data: res
//         }))

//       setTimeout(() => {
//         let styleId = fetchedStyleData.find(el => passSelectedLine["id"] == el.id)
//         iframeWindow.src = `./DHU_dashboard_small.html?refreshTime=${refreshTimeInterval || defaultTimer}&lineNum=${passSelectedLine["lineNo"]}&compcode=${selectcompcode}&date=${selectdate}&styleId=${styleId?.data[0]?.Styleid}`
//       }, 300)
//     }


//     if (dataLength == 2) {
//       if (window.innerWidth == 1536) {
//         iframDiv.classList.add(`col-lg-${6}`)
//         iframeWindow.style.height = "93dvh"
//       }
//       iframDiv.classList.add(`col-lg-${6}`)
//       iframeWindow.style.height = "94dvh"
//     }

//     if (dataLength > 2 && dataLength <= 4) {
//       iframDiv.classList.add(`col-lg-${6}`)
//       iframDiv.classList.add(`m-0`)
//       iframDiv.classList.add(`p-0`)

//     }
//     if (dataLength >= 5 && dataLength <= 6) {
//       iframDiv.classList.add(`col-lg-${4}`)
//       iframDiv.classList.add(`m-0`)
//       iframDiv.classList.add(`p-0`)
//     }
//     if (dataLength > 6) {
//       iframDiv.classList.add(`col-lg-${3}`)
//       iframDiv.classList.add(`m-0`)
//       iframDiv.classList.add(`p-0`)

//     }

//     iframDiv.classList.add(`rounded`)
//     iframDiv.classList.add(`shadow-lg`)
//     iframDiv.style.backgroundColor = "rgba(0,0,0,0.1)"
//     iframDiv.appendChild(iframeWindow)
//     mainContainer.appendChild(iframDiv)


//     if (dataLength >= 2) {
//       setTimeout(() => {
//         iframeWindow.contentWindow.addEventListener("click", () => zoomInData(selectdate, selectcompcode, passSelectedLine["lineNo"]))
//       }, 500)
//     }

//   })
//   timerHtmlController(refreshTimeInterval)

// }

function handleTimerInputBox() {
    timerDataBox.classList.replace("d-flex", "d-none")
    timerInputBox.classList.replace("d-none", "d-flex")
}

function handleTimerInputData(e) {
    // console.log(e.target.value, "this")
    if (e.target.value == "") {
        timerDataBox.classList.replace("d-none", "d-flex")
        timerInputBox.classList.replace("d-flex", "d-none")
        return
    }
    setMultiLayout(selectedLineValuesLength, e.target.value)
    timerDataBox.classList.replace("d-none", "d-flex")
    timerInputBox.classList.replace("d-flex", "d-none")


}

function timerHtmlController(value) {

    if (!value) return

    CurrentTimer = (60 * value)
    clearInterval(timerHtml)
    timerHtml = setInterval(() => {
        if (CurrentTimer <= 0) {
            CurrentTimer = (60 * value)
        } else {
            CurrentTimer--
            refreshTimerItem.innerHTML = `<span>Refresh Interval ${Math.floor(CurrentTimer / 60) < 10 ? "0" + Math.floor(CurrentTimer / 60) : Math.floor(CurrentTimer / 60)}: ${Math.floor(CurrentTimer % 60) < 10 ? "0" + Math.floor(CurrentTimer % 60) : Math.floor(CurrentTimer % 60)} </span>`
        }
    }, 1000)
}

function zoomInData(date, compcode, lineNo) {
    var url = `/Stitch/ProdDashBoard?Line=${lineNo}&CompCode=${compcode}&Date=${date}`
    let params = `scrollbars=no,resizable=yes,status=no,location=no,toolbar=no,menubar=no,
  width=1400,height=800,left=-1000,top=-1000`;
    window.open(url, "smallWindow" + lineNo, params)
}


window.addEventListener("scroll", function (e) {
    if (this.window.scrollY > pageTopbar.offsetHeight) {
        pageTopbar.style.position = "sticky"
        pageTopbar.style.top = "0%"
    } else {
        pageTopbar.style.position = "relative"
    }
})


setMultiLayout()
timerDataBox.addEventListener("click", handleTimerInputBox)
timerInput.addEventListener("blur", handleTimerInputData)
