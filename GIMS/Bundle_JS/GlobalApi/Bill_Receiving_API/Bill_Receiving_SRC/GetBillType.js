const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetBillType(){
    let res = await fetch(`${APIURL}/Receive_Bill/GetBillType`)
    let data = await res.json()
    return data
}