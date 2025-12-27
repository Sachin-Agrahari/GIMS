import { APIURL } from "../../../Helper/helper.js";

export async function GetStyleFabricData(compcode = "", FromDate = "", ToDate = "", Type = 0, Des = "", keyNumber) {
    
    //let res = await fetch(`${APIURL}/FabricDetail/BindFabricStockReport?Type=${status}&fromDate=${FromDate}&toDate=${ToDate}&key_number=${keyNumber}&filterType=${filterType}`)
    console.log(`${APIURL}/Production/GetProductionStyleFabricListData?compcode=${compcode}&FromDate=${FromDate}&ToDate=${ToDate}&Type=${Type}&Desc=${Des}&key_number=${keyNumber}`)
    let res = await fetch(`${APIURL}/Production/GetProductionStyleFabricListData?compcode=${compcode}&FromDate=${FromDate}&ToDate=${ToDate}&Type=${Type}&Desc=${Des}&key_number=${keyNumber}`)
    let data = await res.json()
    return data
}