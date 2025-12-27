const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetCINo(vendor = 0, ItemType, fromDate, toDate, CIGRNNo=""){
    //let res = await fetch(`${APIURL}/Receive_Bill/GetCI_GRN?vendor=${vendor}&ItemType=${ItemType}&FromDate=${fromDate}&ToDate=${toDate}`)
    let res = await fetch(`${APIURL}/Receive_Bill/GetCI_GRN?vendor=${vendor}&ItemType=${ItemType}&FromDate=${fromDate}&ToDate=${toDate}&CIGRNNo=${CIGRNNo}`)
    let data = await res.json()
    return data
}