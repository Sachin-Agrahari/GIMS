import { APIURL } from "../../../Helper/helper.js";

export async function GetStyleReport(FromDate, ToDate, Type, keyNumber = "", fabric, print, color, quality) {
    
    console.log(`${APIURL}/Production/GetProductionStyleListData?compcode=&FromDate=${FromDate}&ToDate=${ToDate}&Type=${Type}&Desc=&key_number=${keyNumber}`)

    let res = await fetch(`${APIURL}/Production/GetProductionStyleListData?compcode=&FromDate=${FromDate}&ToDate=${ToDate}&Type=${Type}&Desc=&key_number=${keyNumber}`)
    let data = await res.json()

    return data
}