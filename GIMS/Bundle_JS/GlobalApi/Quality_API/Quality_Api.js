import { APIURL } from "../../Helper/helper.js";

export async function Get_Quality_Api(fabricId=0) {
    let data = await fetch(`${APIURL}/Quality?Fabric=${fabricId}
`)
    let res = await data.json()
    return res
}