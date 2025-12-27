import { fetchingStyleIdApi } from "./FetchingStyleIdApi.js"
import { fetchingLine } from "./LineApi.js"

let mainContainer = document.getElementById("multipleParentWindowContainer")
let timerDataBox = document.getElementById("timerDataBox")
let timerInputBox = document.getElementById("timerInputBox")
let timerInput = document.getElementById("timerInput")
let selectLineLayout = document.getElementById("selectLineLayout")
let pageTopbar = document.querySelector(".page-topbar")


let allLines = []
let selectedLineValuesLength = 0
let defaultTimer = 0
let selectcompcode = ""
let selectdate = ""
let selectLine = ""
let selectedLineValues = []

let selectedLines = []


$(selectLineLayout).select2()
export default function fetchingDataCompCode(compcode, date, line) {
    selectcompcode = compcode
    selectdate = date
    selectLine = line

    fetchingLine(compcode).then(res => {
        let defaultValue = res[0]
        allLines.push(...res)
        res.forEach(el => {

            let options = document.createElement("option")
            options.value = el.id
            options.innerText = el.lineNo
            selectLineLayout.appendChild(options)
        })

        $(selectLineLayout).val(defaultValue.id).trigger('change')
    })
}




$(selectLineLayout).on("change", function (e) {
    selectedLineValues = $(selectLineLayout).val();

    selectedLineValuesLength = selectedLineValues ?.length || 8
  setMultiLayout(selectedLineValuesLength)

});


function setMultiLayout(dataLength, refreshTimeInterval) {
    mainContainer.innerHTML = ""
    selectedLines = []
    let fetchedStyleData = []
    Array.from({ length: dataLength }, (_, i) => {
        let iframDiv = document.createElement("div")
        let iframeWindow = document.createElement("iframe")
        iframeWindow.setAttribute("name", "frame_" + i)

        if (dataLength > 8) {
            document.body.style.overflowY = "scroll"
        } else {

            document.body.style.overflowY = "hidden"
        }
        let passSelectedLine = "";
        if (dataLength == 1) {
            iframeWindow.src = `/Stitch/ProdDashBoard?refreshTime=${refreshTimeInterval || defaultTimer}&Line=${allLines[i]["lineNo"]}&CompCode=${selectcompcode}&Date=${selectdate}`
            iframDiv.classList.add(`col-lg-${12}`)
            iframeWindow.style.height = "93dvh"
        } else {
            passSelectedLine = allLines.find(el => el.id == selectedLineValues[i]) || allLines[i]

            fetchingStyleIdApi(selectcompcode, passSelectedLine["id"], selectdate)
                .then(res => fetchedStyleData.push({
                    id: passSelectedLine["id"],
                    data: res
                }))

            setTimeout(() => {
                let styleId = fetchedStyleData.find(el => passSelectedLine["id"] == el.id)
                iframeWindow.src = `/Stitch/ProdDashBoard_small?refreshTime=${refreshTimeInterval || defaultTimer}&Line=${passSelectedLine["lineNo"]}&CompCode=${selectcompcode}&Date=${selectdate}&StyleID=${styleId ?.data[0] ?.Styleid}`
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
        // iframDiv.classList.add(`bg-dark`)
        iframDiv.style.backgroundColor = "rgba(0,0,0,0.1)"
        iframDiv.appendChild(iframeWindow)
        mainContainer.appendChild(iframDiv)


        if (dataLength > 1) {
            setTimeout(() => {
                iframeWindow.contentWindow.addEventListener("click", (e) => zoomInData(selectdate, selectcompcode, passSelectedLine["lineNo"]))
            }, 500)
        }

    })

}

function handleTimerInputBox() {
    timerDataBox.classList.replace("d-flex", "d-none")
    timerInputBox.classList.replace("d-none", "d-flex")
}

function handleTimerInputData(e) {
    setMultiLayout(selectedLineValuesLength, e.target.value)
    timerDataBox.classList.replace("d-none", "d-flex")
    timerInputBox.classList.replace("d-flex", "d-none")
}

function zoomInData(date, compcode, lineNo) {
    var url = `/Stitch/ProdDashBoard?Line=${lineNo}&CompCode=${compcode}&Date=${date}`
    let params = `scrollbars=no,resizable=yes,status=no,location=no,toolbar=no,menubar=no, width=1400,height=800,left=-1000,top=-1000`;
    window.open(url, "smallWindow_" + lineNo, params)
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
