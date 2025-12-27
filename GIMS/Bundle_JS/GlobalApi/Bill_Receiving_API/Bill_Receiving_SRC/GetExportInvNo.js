const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)

export async function GetExportInvNo(){
    let res = await fetch(`${APIURL}/Production/GetExportInvNo`)
    let data = await res.json()
    return data
}