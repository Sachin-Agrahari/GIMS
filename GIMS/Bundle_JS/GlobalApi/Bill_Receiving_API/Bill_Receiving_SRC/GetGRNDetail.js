const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetGRNDetail(ciType, ciNo){

    let res = await fetch(`${APIURL}/Receive_Bill/GetCI_GRNDetail?ItemType=${ciType}&CINO=${ciNo}`)
    let data = await res.json()
    return data
}