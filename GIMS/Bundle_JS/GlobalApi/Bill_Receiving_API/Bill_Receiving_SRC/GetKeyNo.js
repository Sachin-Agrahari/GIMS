const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)

export async function GetKeyNo(styleId){

    let res = await fetch(`${APIURL}/ExportOrderDetail/GetExport_Order_Detail?Style=${styleId}&StatusCheck=0&Status=2&OrderType=1`)
    let data = await res.json()
    return data
}