import { APIURL} from "../../Helper/helper.js"
const iframeContainer = document.getElementById("iframeContainer")

let filterStatus = ""
let fromDate = ""
let toDate = ""

let sessionUserName = ""


async function fetchingSubmittedComplaints(status = "", fromDt = "", toDt = "") {
    console.log(sessionUserName,"from fetch")

    let res = await fetch(`${APIURL}/MachineProd/GetMachineProblemList?id=0&username=AC07207&status=${status}&fromDate=${fromDt}&toDate=${toDt}`)
    let data = await res.json()
    return data
}
function renderJqGrid(fetchedData) {
    $("#ticketListGrid").jqGrid({
        datatype: "local",
        data: fetchedData,
        height: 700,
        width: 1790,
        colModel: [
            { label: 'Ticket ID', name: 'id', width: 35,align:'right', key: true },
            {
                label: '', name: '', width: 45, formatter: (rowId, options, obj) => {
                    return ` <div style="height:60px; width:60px; margin: 5px auto"><img alt="machine_img" src="data:image/jpg;base64,${obj.Imagedata}" style="height:100%; width:100%;object-fit:fill" /></div>`
                }
            },
            { label: 'Machine Code', name: 'MachineCode', width: 55, key: true },
            { label: 'Ticket Opening Date', name: 'Entrydt', width: 80, sorttype: 'date', formatter: 'date', formatoptions: { srcformat: 'ISO8601Long', newformat: 'm.d.Y' }},
            { label: 'Status', name: 'Status', width: 50 },
            { label: 'Machine Name', name: 'MachineType', width: 150 },
            { label: 'Machine Model', name: 'ModelNo', width: 80 },
            { label: 'Assigned Enginner', name: 'engineer_name', width: 80 },
            { label: 'Reason', name: 'Style', width: 150 },
            { label: 'Problem	', name: 'Problem', width: 150 },
            { label: 'Repaired Date', name: 'repaired_dt', width: 50, formatter: 'date', formatoptions: { newformat: 'd-M-Y' } },
            {
                label: '', width: 53, name: '', formatter: (rowId, options, obj) => {
                    
                    return `<button onclick="handleCloseComplaintForm(${obj.id})" type="button" class="d-block bg-primary text-white px-2 py-1 mx-1 rounded-1" style="border:0; outline:none;margin: 0 auto; font-size:.72rem">Edit Ticket</button>`
                }
            },
        ],
        viewrecords: true, // show the current page, data rang and total records on the toolbar

    });
    
}



export async function mainFuntion(username) {
  
    sessionUserName = username
    let data = await fetchingSubmittedComplaints()
    renderJqGrid(data)
}

function handleRerenderOfJqGrid(data) {
    jQuery('#ticketListGrid').jqGrid('clearGridData');
    jQuery('#ticketListGrid').jqGrid('setGridParam', { data: data });
    jQuery('#ticketListGrid').trigger('reloadGrid')
}






function handleCloseComplaintForm(id) {

    iframeContainer.innerHTML = `
    <div class="position-absolute  justify-content-between align-items-center top-0  h-100 w-100 " style="left:0% !important;display:flex; z-index:200;backdrop-filter: blur(5px);background-color:rgba(63, 63, 70, .5)" id="modalOverlay">
            <i class="fa-solid fa-circle-xmark fs-2 text-white"  style="position:absolute; top:1%; right:.5%" id="closeFrame"></i>
        <iframe src="/ProductionMachine/CloseProductionMachineComplaint" style="width:50%; height:62%; margin: 0 auto; border-radius:10px" />
    </div>
`
    $("#closeFrame").on("click", function () {
        iframeContainer.innerHTML = ""
    })
    setTimeout(() => {
        handleDetailsOfSelectedComplaint(id, sessionUserName)
    }, 100)
}



$("#fromDt").datepicker({ dateFormat: 'dd-mm-yy' }).on("change", async function () {
    fromDate = this.value
   let filteredData = await fetchingSubmittedComplaints(filterStatus, fromDate, toDate)
    handleRerenderOfJqGrid(filteredData)
})
$("#toDt").datepicker({ dateFormat: 'dd-mm-yy' }).on("change", async function () {
    toDate = this.value
    let filteredData = await fetchingSubmittedComplaints(filterStatus, fromDate, toDate)
    handleRerenderOfJqGrid(filteredData)
})
$("#ticket_status").on("change",async function () {
    filterStatus = this.value
    let filteredData = await fetchingSubmittedComplaints(filterStatus, fromDate, toDate)
    handleRerenderOfJqGrid(filteredData)
 })



window.handleCloseComplaintForm = handleCloseComplaintForm