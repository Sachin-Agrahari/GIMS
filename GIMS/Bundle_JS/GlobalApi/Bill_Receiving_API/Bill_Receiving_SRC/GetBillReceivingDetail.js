const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)


export async function GetBillReceivingDetail(compCode, grnNo) {
    let res = await fetch(`${APIURL}/Receive_Bill/GetReceive_BillDetail?CompCode=${compCode}&GrnNo=${grnNo}`)
    let data = await res.json()
  
    return data
}