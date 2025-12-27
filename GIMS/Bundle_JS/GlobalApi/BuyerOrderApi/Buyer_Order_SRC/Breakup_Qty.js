import {APIURL} from "../../../Helper/helper.js"

export async function GetBuyerOrderBreakUpQty(keyNumber) {
    console.log(keyNumber)
    let res = await fetch(`${APIURL}/BuyerOrder/GetStyleQtyDataList?KEY_NUMBER=${keyNumber}`)
    let data = await res.json()

    return data
}

