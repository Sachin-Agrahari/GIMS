const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetBillReceivingNo(compCode, userName) {
    let res = await fetch(`${APIURL}/Receive_Bill/GetReceive_BillNo?CompCode=${compCode}&UserName=${userName}`)
    let data = await res.json()
    return data
}