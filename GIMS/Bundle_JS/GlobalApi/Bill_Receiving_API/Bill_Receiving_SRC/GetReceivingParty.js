const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetReceivingParty(){
    let res = await fetch(`${APIURL}/PTY_MT/GetRecTypeParty`)
    let data = await res.json()
    return data
}