import { APIURL } from "../../../Helper/helper.js"


export let GetStitchAlterReason = async function (SelectCompCode,SelectDate,SelectLine,SelectStyleID="") {
  try {
      let data = await fetch(`${APIURL}//Stitch/GetAlterReasonGraph?compcode=${SelectCompCode}&FromDate=${SelectDate}&ToDate=${SelectDate}&LineNo=${SelectLine}&StyleId=${SelectStyleID}`)
    let res = data.json()
    
    return res
  } catch
  {
    ((e) =>
      console.log(e.message)
    )
  }
}