import { APIURL } from "../../../Helper/helper.js";


export async function GetStitchLine(compcode,date) {
    let res = await fetch(`${APIURL}/Stitch/GetStitchLine?compcode=${compcode}&ProdDate=${date}`)
  let data = await res.json()
  return data
}
