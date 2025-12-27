import { APIURL } from "../../../Helper/helper.js";

export async function GetFabricReport(status, FromDate = "", ToDate = "", keyNumber, UserName, FabricID, PrintID, ColourID, QualityID, GroupStyle = "y", List = 0, ShipFromDate = "", ShipToDate = "", RecFromDate = "", RecToDate = "") {
    
     //let res = await fetch(`${APIURL}/FabricDetail/BindFabricStockReport?Type=${status}&fromDate=${FromDate}&toDate=${ToDate}&key_number=${keyNumber}&filterType=${filterType}`)
    console.log(`${APIURL}/FabricDetail/BindFabricStockReport?Type=${status}&fromDate=${FromDate}&toDate=${ToDate}&key_number=${keyNumber}&FabricID=${FabricID}&PrintID=${PrintID}&ColourID=${ColourID}&QualityID=${QualityID}&GroupStyle=${GroupStyle}&List=${List}&ShipFromDate=${ShipFromDate}&ShipToDate=${ShipToDate}&RecFromDate=${RecFromDate}&RecToDate=${RecToDate}`)
    let res = await fetch(`${APIURL}/FabricDetail/BindFabricStockReport?Type=${status}&fromDate=${FromDate}&toDate=${ToDate}&key_number=${keyNumber}&FabricID=${FabricID}&PrintID=${PrintID}&ColourID=${ColourID}&QualityID=${QualityID}&GroupStyle=${GroupStyle}&List=${List}&ShipFromDate=${ShipFromDate}&ShipToDate=${ShipToDate}&RecFromDate=${RecFromDate}&RecToDate=${RecToDate}`)
    let data = await res.json()
    return data
}

// new changes

export async function GetOtherData(FabricID, Premises, buyer, colourName, printName, QualityName, Process, IsShipped) {
    let URL = `/ProductionDashboard/BindDashboardOtherCatalogData?FabricID=${FabricID}&Premises=${Premises}&buyer=${buyer}&colourName=${colourName}&printName=${printName}&QualityName=${QualityName}&Process=${Process}&Status=${IsShipped}`
    //console.log("Hello Other Api Call", URL) 
    let res = await fetch(URL)
    let data = await res.json();
    return data.data
}
