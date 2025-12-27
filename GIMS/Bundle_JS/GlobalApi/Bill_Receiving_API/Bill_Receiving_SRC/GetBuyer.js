const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetBuyer(buyerId){
    let res = await fetch(`${APIURL}/Buyer/1`)
    let data = await res.json()
    return data
}