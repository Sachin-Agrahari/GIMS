const dateNow = Date.now();
const datetime = new Date(dateNow); 
const { GetStyleReport } = await import(`./CATALOGUE_SRC/Get_Style_Report.js?v=${dateNow}`)
const { GetFabricReport } = await import(`./CATALOGUE_SRC/Get_Fabric_Report.js?v=${dateNow}`)
const { Get_Buyer_Api } = await import(`/Bundle_JS/GlobalApi/Buyer_API/Buyer_Api.js?v=${dateNow}`)
const { Get_Desc_Api } = await import(`/Bundle_JS/GlobalApi/Desc_API/Desc_Api.js?v=${dateNow}`)
const { Get_Fabric_Api } = await import(`/Bundle_JS/GlobalApi/Fabric_API/Fabric_Api.js?v=${dateNow}`)
const { Get_Print_Api } = await import(`/Bundle_JS/GlobalApi/Print_API/Print_Api.js?v=${dateNow}`)
const { Get_Color_Api } = await import(`/Bundle_JS/GlobalApi/Color_API/Color_Api.js?v=${dateNow}`)
const { Get_Quality_Api } = await import(`/Bundle_JS/GlobalApi/Quality_API/Quality_Api.js?v=${dateNow}`)
const { GetStyleFabricData } = await import(`./CATALOGUE_SRC/StyleFabricData_Api.js?v=${dateNow}`)
// new
const { GetOtherData } = await import(`./CATALOGUE_SRC/Get_Fabric_Report.js?v=${dateNow}`)
 

const { Get_Process } = await import(`/Bundle_JS/GlobalApi/Process_API/Process_Api.js?v=${dateNow}`)

export { GetStyleReport, GetFabricReport, Get_Buyer_Api, Get_Desc_Api, Get_Fabric_Api, Get_Color_Api, Get_Print_Api, Get_Quality_Api, Get_Process, GetStyleFabricData, GetOtherData }