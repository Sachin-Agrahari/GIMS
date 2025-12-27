import { APIURL } from "../../Helper/helper.js";

export  let GetPremise = async function () {

  let data = await fetch(`${APIURL}/Premises/BindPremises`)
  let res = data.json();
   return res
}

