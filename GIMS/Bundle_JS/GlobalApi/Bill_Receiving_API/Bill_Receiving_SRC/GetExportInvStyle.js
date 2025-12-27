const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)

export async function GetExportInvStyle(mExportInputInvNo){
    let res = await fetch(`${APIURL}/Production/GetExportInvStyle?InvNo=${mExportInputInvNo}`)
    let data = await res.json()
    return data
}