const APIURL = "http://192.168.41.148/Vgems_WebApi/Api"


export async function getFabricReport(){
  const res = await fetch(`${APIURL}/FabricDetail/BindFabricStockReport`)
  if(!res.ok) throw Error("Data Loading Failed")
  let data = res.json()
return data
}
