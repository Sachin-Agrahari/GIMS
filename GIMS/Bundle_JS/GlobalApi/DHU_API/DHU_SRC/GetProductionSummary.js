import { APIURL } from "../../../Helper/helper.js"

export async function GetProductionSummary(date,compCode) {


 let res = await fetch(`${APIURL}/ProdDashboard/GetProductionSummary?Date=${date}&CompCode=${compCode}`)
  let data =  await res.json()

   return data
   
} 
