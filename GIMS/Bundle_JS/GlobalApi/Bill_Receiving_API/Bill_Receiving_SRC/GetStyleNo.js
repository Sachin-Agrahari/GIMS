const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)
export async function GetStyleNo(buyerId){
    let res = await fetch(`${APIURL}/style?BuyerID=${buyerId}&StatusCheck=0&Status=2&activeChk=N&StyleID=0`)
    let data = await res.json()
    
    return data
}