import { APIURL } from "../../Helper/helper.js";

export async function Get_Print_Api() {
    let data = await fetch(`${APIURL}/Print?active=1
`)
    let res = await data.json()
    return res
}