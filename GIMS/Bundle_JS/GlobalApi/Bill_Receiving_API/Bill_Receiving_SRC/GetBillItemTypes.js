const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetBillItemTypes() {
    let res = await fetch(`${APIURL}/Receive_Bill/GetBillTypeItems`)
    let data = await res.json()
    return data
}