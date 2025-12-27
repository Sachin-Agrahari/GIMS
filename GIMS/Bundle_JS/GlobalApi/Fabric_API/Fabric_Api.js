import { APIURL } from "../../Helper/helper.js";

export async function Get_Fabric_Api() {
    
    let data = await fetch(`${APIURL}/Fabric`)
    let res = await data.json()
    return res
}