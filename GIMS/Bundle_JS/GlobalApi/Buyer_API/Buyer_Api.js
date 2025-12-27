import { APIURL } from "../../Helper/helper.js";

export  async function Get_Buyer_Api() {
    let data = await fetch(`${APIURL}/Buyer/1`)
    let res = await data.json()

    return res
}