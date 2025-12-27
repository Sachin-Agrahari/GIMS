import { APIURL } from "../../Helper/helper.js"

export async function GetPremiseLines(SelectCompCode) {
  let data = await fetch(`${APIURL}/Line/GetLineNo?process=Sewing&Compcode=${SelectCompCode}`)
  let  res = data.json()
  return res
}
