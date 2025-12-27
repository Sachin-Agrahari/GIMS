import { APIURL } from "../../../Helper/helper.js"

export let GetStitchProdDetails = async function (SelectCompCode,SelectDate,SelectLine,SelectStyleID="") {


  try {
    let data = await fetch(`${APIURL}/stitch/GridProductionStatus?ProdDate=${SelectDate}&CompCode=${SelectCompCode}&Line_no=${SelectLine}&StyleID=${SelectStyleID || 0}`)
      let res = data.json()
      console.log(`${APIURL}/stitch/GridProductionStatus?ProdDate=${SelectDate}&CompCode=${SelectCompCode}&Line_no=${SelectLine}&StyleID=${SelectStyleID || 0}`)
      return res

    
  } catch {
    (e) => e.message
  }
}
