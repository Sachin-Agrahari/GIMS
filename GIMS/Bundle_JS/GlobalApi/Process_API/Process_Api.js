import { APIURL } from "../../Helper/helper.js";

export async function Get_Process(fabricId) {
    let data = await fetch(`${APIURL}/Process/GetProcesses
`)
    let res = await data.json()
    return res
}