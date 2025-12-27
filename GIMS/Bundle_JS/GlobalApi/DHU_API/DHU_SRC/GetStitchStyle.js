import { APIURL } from "../../../Helper/helper.js"

export async function GetStitchStyle(SelectCompCode,LineID,SelectDate) {

  let data = await fetch(`${APIURL}/stitch/GetStitchStyle?ProdDate=${SelectDate}&CompCode=${SelectCompCode}&LineID=${LineID}`)
  let  res = await data.json()
  

  return res
}
