import {APIURL} from "../../helper/helper.js"
export async function GetLogSubGroup(groupId) {
    let res = await fetch(`${APIURL}/LogHistory/GetLogGroup?GroupID=${groupId}`)
    let data = await res.json()

    return data
}