import { APIURL } from "../../Helper/helper.js"

export let fetchingStat = async function (SelectCompCode,SelectDate,SelectLine,SelectStyleID="") {


  try {
    let data = await fetch(`${APIURL}/stitch/GridProductionStatus?ProdDate=${SelectDate}&CompCode=${SelectCompCode}&Line_no=${SelectLine}&StyleID=${SelectStyleID}`)
    let res = data.json()
    return res
    
  } catch {
    (e) => e.message
  }
}
