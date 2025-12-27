import { apiOrigin } from "../helper/apiUrl"


export  default async function getStyleDetails(styleType=0, fromDate=new Date().toISOString(), toDate=new Date().toISOString()){
  
  let res =await fetch(`${apiOrigin}/Production/GetProductionStyleListData?compcode=&FromDate=${fromDate}&ToDate=${toDate}&Type=${styleType}&Desc=`)
  if(!res.ok) throw Error ("Failed to load styles")
  let data = res.json()
  return data
}