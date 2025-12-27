import { APIURL } from "../../Helper/helper.js"

export let styleDetailApi = async function(value){
  
  try{
    let data = await fetch(`${APIURL}/BuyerOrder/GetFR_KeyStyleCost?KEY_NUMBER=${value}`)
    let res = await data.json()
    return res
  }catch(e){
    console.log(e)
  }
}

