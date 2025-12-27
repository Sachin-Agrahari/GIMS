import { APIURL } from "../../Helper/helper.js"

export async function fetchingStyleIdApi(SelectCompCode,LineID,SelectDate) {
   
  let data = await fetch(`${APIURL}/stitch/GetStitchStyle?ProdDate=${SelectDate}&CompCode=${SelectCompCode}&LineID=${LineID}`)
  let  res = data.json()
 
  return res
}
