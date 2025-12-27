import {FormatDate} from "../../../utils/FormatDate.js"
import { GetDefectList } from "../../../GlobalApi/DHU_API/ALLDHUAPI.js";


export default function DefectList(compCode, lineNo, fromDate, toDate, timeSlot, styleId) {

  let fromDates = FormatDate(fromDate).replaceAll(" ", "-");
  let toDates = FormatDate(toDate).replaceAll(" ", "-");
  
  
  GetDefectList(compCode,lineNo,fromDates,toDates,timeSlot,styleId)
  .then((data)=>defectListView(data))
  
  
  // fetch(`${APIURL}/Stitch/GetDefectList?compcode=${compCode}&LineNo=${lineNo}
  // &FromDate=${fromDates}&ToDate=${toDates}&TimeSlot=${timeSlot}&StyleId=${styleId}`)
  //   .then(res => res.json())
  //   .then(data => defectListView(data))
}


function defectListView(defectData) {

  let mainContainer = document.getElementById("defectListMainContainer")
  let card = ""
  // card += `<span style="font-size: 4rem; text-align:end; display:block; width:90dvw; padding: 0px 20px !important; cursor: pointer;" id="closeBtn"><i class="fa-solid fa-xmark"></i></span>`
  card += ` <div class="defectListItemContainer"  style="overflow-y: ${defectData.length <= 6 ? "none" : "scroll"};   height: ${defectData.length <= 6 ? "60%" : "80%"}; padding: 0px 10px !important; position: relative; top: 50%;  left: 50%; width: 93%; transform: translate(-50%, ${defectData.length <= 6 ? "-75%" : "-50%"});border-radius: 5px ">`
  let defectValue = ""
  defectData.forEach(el => {
    card += `
    <div onclick="zoomInData(event)"  class="defectItems defectListContainer">
      <div style="border-right: 2px solid #d1d5db; width:50%" >
      <div style="font-size: .8rem;  font-weight: bold;text-align:center ">
        <div style="color:black; margin-bottom: .5rem;"> <span style="color:red">Alter</span> <br> ${el["AlterReason"]}</div>
      </div>
      
      <div   class="imageContainer left-image" style="width: 100%;  display: flex; justify-content: center; align-items: center; position:relative">
      <div style="position: absolute; left: 0%; top:0%; z-index: 100; background-color: transparent; width: 100%; height: 100%; display:"none"></div>  
      ${el.AlterFileName == "" ?
        `<img class="alterImage" style="object-fit:cover; width: 90%; height: 13rem" src="../DefectList/5842.jpg" alt="styleImg"/>` :
        `<img  class="alterImage"   style="object-fit:cover; width: 90%; height: 13rem; border-radius: 10px; box-shadow: rgba(0, 0, 0, 0.1) 0px 4px 12px;" src="${`http://192.168.41.4:89/GIMS_DOCUMENTS/StitchGarmentImage/Alter/${el.AlterFileName}`}" alt="styleImg"/>`
      }  
      </div>
      </div>    
      <div style="width:50% ">
      <div style="font-size: .8rem;  font-weight: bold;text-align:center ">
        <div style="color:black; margin-bottom: .5rem;"><span style="color: green">Alter Pass</span> <br> ${el["AlterReason"]} </div>
      </div>
      <div  class="imageContainer"  style=" width: 100%;  display: flex; justify-content: center; align-items: center; position:relative">
      <div style="position: absolute; left: 0%; top:0%; z-index: 100; background-color: transparent; width: 100%; height: 100%; display:"none"></div>  
      
      ${el.AlterPassFileName == "" ?
        `<img class="alterImage"   style="object-fit:cover; width: 90%; height: 13rem; border-radius: 10px; box-shadow: rgba(0, 0, 0, 0.1) 0px 4px 12px;" src="./noImage.png" alt="styleImg"/>`
        :
        `<img class="alterImage" style="object-fit:cover; width: 90%; height: 13rem; border-radius: 10px; box-shadow: rgba(0, 0, 0, 0.1) 0px 4px 12px;" src="${`http://192.168.41.4:89/GIMS_DOCUMENTS/StitchGarmentImage/AlterPass/${el.AlterPassFileName}`}" alt="styleImg"/>`
      }  
      </div>
      </div>    
    </div>            
  `
    defectValue = el["AlterReason"]
    // zoomerImage(`http://192.168.41.4:89/GIMS_DOCUMENTS/StitchGarmentImage/Alter/${el.AlterFileName}`)
  })

  card += `</div>`
  mainContainer.innerHTML += card
  
}

function zoomInData(e) {
  let selectedItem = !e.target.classList.contains("defectItems") ? e.target.closest(".defectItems") : e.target
  let overlayDiv = document.createElement("div")
  let closeZoomBtn = document.createElement("div")
  let zoomedItemContainer = document.createElement("div")
  let parentWindow = window.parent.document.getElementById("defect-iframe")

  zoomedItemContainer.classList.add("defectListContainer")
  overlayDiv.classList.add("backgroundOverlay")

  zoomedItemContainer.innerHTML = selectedItem.innerHTML
  overlayDiv.appendChild(closeZoomBtn)
  overlayDiv.appendChild(zoomedItemContainer)

  parentWindow.style.height = "95dvh"
  closeZoomBtn.style.fontSize = "1.3rem"
  closeZoomBtn.style.display = "flex"
  closeZoomBtn.style.justifyContent = "flex-end"
  closeZoomBtn.style.alignItems = "flex-end"
  closeZoomBtn.style.marginRight = "2rem"
  closeZoomBtn.style.color = "white"
  closeZoomBtn.innerHTML = `<span><i class="fa-solid fa-xmark"></i></span>`

  closeZoomBtn.addEventListener("click", () => {
    parentWindow.style.height = ` ${selectedItem.parentElement.children.length <= 3 ? "55dvh" : "95dvh"}`
    document.body.removeChild(overlayDiv)
   
  })
  document.body.appendChild(overlayDiv)
 
  zoomerImage(zoomedItemContainer)

}

function zoomerImage(selectedItem) {
 let allZoomedDivs= [...selectedItem.children]
 allZoomedDivs.forEach(el =>{
  let imgDiv =el.children[1]
  let imgTarget = imgDiv.children[0]
  let imgSrc=imgDiv.children[1].src
  
  // imgTarget.style.display = "block"
  
  magnifyImg({
    src: imgSrc,
    target: imgTarget,
    zoom: 2,
    
    // MagnifyDom: imgDiv,
   MagnifyDomStyles: {
    "border-radius": "50%",
    "border":"2px solid white"
   }, 
   overflow: false
  })
})



//  let allImageContainer = document.querySelectorAll(".imageContainer")
//  allImageContainer.forEach(el => {

//  })

  

  //  $(parentEl).zoom({
  //   magnify: 2.5
  //  });
  // $(document).ready(function () {
  // });
}






window.zoomInData = zoomInData
