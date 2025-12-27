import { APIURL } from "../../helper/helper.js"

export async function GetGrnNoBetweenDate(compcode, fromDate, toDate) { 

    let res = await fetch(`${APIURL}/FabricPoints/GetGrnNoBetweenDate?compcode=${compcode}&fromDate=${fromDate}&toDate=${toDate}`)
    let data = await res.json()

    return data
}