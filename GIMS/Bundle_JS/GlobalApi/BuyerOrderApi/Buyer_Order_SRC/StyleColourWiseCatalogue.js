import {APIURL} from "../../../Helper/helper.js"

export async function GetStyleColourWiseList(keyNumber) {
    
    let res = await fetch(`${APIURL}/BuyerOrder/GetStyleColourWiseList?KEY_NUMBER=${keyNumber}`)
    let data = await res.json()

    return data
}

