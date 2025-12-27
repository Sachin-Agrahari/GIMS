import { APIURL } from "../../Helper/helper.js";

export async function Get_Desc_Api() {
    let data = await fetch(`${APIURL}/ExportOrderDetail/GetDescription?Buyer=`)
    let res = await data.json()

    return res
}