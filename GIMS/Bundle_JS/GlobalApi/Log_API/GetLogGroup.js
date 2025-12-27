

import {APIURL} from "../../helper/helper.js"

export async function GetLogGroup() {
    let res = await fetch(`${APIURL}/LogHistory/GetLogGroup`)
    let data = await res.json()

    return data
}