import { APIURL } from "../../Helper/helper.js";

export async function Get_Color_Api() {
    let data = await fetch(`${APIURL}/Colour?active=1
`)
    let res = await data.json()
    return res
}