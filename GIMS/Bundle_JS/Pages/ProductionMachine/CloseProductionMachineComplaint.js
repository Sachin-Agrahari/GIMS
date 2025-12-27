import { APIURL } from "../../Helper/helper.js"

const imgUploadBtn = document.getElementById("imgUpBtn")
const imgUploadInput = document.getElementById("machineImageInput")
const previewImg = document.getElementById("machinePreviewImg")
const previewText = document.getElementById("previewText")
const complaint_close_form = document.getElementById("complaint_close-form")

const submitBtn = document.getElementById("submitBtn")

const machineName = document.getElementById("machineNameInput")
const machineModel = document.getElementById("machineModelNumberInput")
const machineProblem = document.getElementById("machineRemarksInput")
const machineSolution = document.getElementById("machineSolutionInput")
const machineStatusDDL = document.getElementById("machineStatusDDL")

let selectedId = ""
let sessionUserName = ""

imgUploadBtn.addEventListener("click", function () {
    jQuery(imgUploadInput).trigger("click");
    console.log(imgUploadInput.files)
})

imgUploadInput.addEventListener("change", () => {
    const reader = new FileReader()
    let files = imgUploadInput.files
    reader.onload = async (event) => {
        previewImg.src = event.target.result
    }  

    reader.readAsDataURL(files[0])
    $(previewImg).show()
    $(previewText).hide()
})

submitBtn.addEventListener("click", () => {

    handleEditedTicketDetails(machineStatusDDL.value,machineSolution.value)
})

//$("#machineClosingDtInput").datepicker("option", "showAnim", "fadeIn")

$(previewImg).hide()



$("#machineRepairingDtInput").datepicker({ defaultDate : +1})





function handleDetailsOfSelectedComplaint(id, userName) {
    selectedId = id
    sessionUserName = userName
    fetch(`${APIURL}/MachineProd/GetMachineProblemList?id=${id}`)
        .then(res => res.json())
        .then(data => {
            let modifiedDate = new Intl.DateTimeFormat("en-GB", {
                day: "numeric",
                month: "short",
                year: "numeric"
            }).format(new Date(data[0] ?.Entrydt))
            machineName.value = data[0]?.MachineType	
            machineModel.value = data[0]?.MachineCode	
            machineProblem.value = data[0] ?.Problem	
            $("#ticket_date").html(modifiedDate.replaceAll(" ", "-"))
        })


}



function handleEditedTicketDetails(status, remark) {
    if (!status || !remark) {
        alert("Enter valid status or remark")
        return
    }

    fetch(`${APIURL}/MachineProd/UpdateStatus_machine?id=${selectedId}&UpdateBy=${sessionUserName}&Status=${status.trim()}&Remark=${remark.trim()}`)
        .then(res => {
            res.json()
            if (res.status == 200) {
                window.top.document.getElementById("iframeContainer").innerHTML = ""

            }
        })
        .then(data => console.log(data))
        
}
window.parent.handleDetailsOfSelectedComplaint = handleDetailsOfSelectedComplaint