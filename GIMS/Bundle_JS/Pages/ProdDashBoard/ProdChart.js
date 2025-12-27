import { APIURL } from "../../Helper/helper.js"

export let fetchingChartData = async function (SelectCompCode,SelectDate,SelectLine,SelectStyleID="") {
  

  try {
    let data = await fetch(`${APIURL}//Stitch/GetAlterReasonCount?compcode=${SelectCompCode}&FromDate=${SelectDate}&ToDate=${SelectDate}&LineNo=${SelectLine}&StyleId=${SelectStyleID}`)
    let res = data.json()
    
    return res
  } catch
  {
    ((e) =>
      console.log(e.message)
    )
  }
}