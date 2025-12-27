import { APIURL } from "../../../Helper/helper.js"

export async function GetDefectList(compCode,lineNo,fromDate,toDate,timeSlot, styleId) {

 let res = await fetch(`${APIURL}/Stitch/GetDefectList?compcode=${compCode}&LineNo=${lineNo}
  &FromDate=${fromDate}&ToDate=${toDate}&TimeSlot=${timeSlot}&StyleId=${styleId}`)
  let data =   res.json()
   return data
   
} 

