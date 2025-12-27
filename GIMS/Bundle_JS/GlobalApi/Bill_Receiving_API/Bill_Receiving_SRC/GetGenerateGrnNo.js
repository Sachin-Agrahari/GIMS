const dateNow = Date.now()

const { APIURL } = await import(`../../../Helper/helper.js?v=${dateNow}`)

export async function GetGenerateGrnNo(premiseCode,date){
 //t res = await fetch(`${LOCAL_API_URL}/Receive_Bill/GenerateGrnNo?Compcode=GG236&Date=2024-04-10`,{
    let res = await fetch(`${APIURL}/Receive_Bill/GenerateGrnNo?Compcode=${premiseCode}&Date=${date}`)
    let data = await res.json()
    console.log(data)
 return data
}