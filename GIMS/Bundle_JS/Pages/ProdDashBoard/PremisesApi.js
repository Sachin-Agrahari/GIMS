import { APIURL } from "../../Helper/helper.js";

export let fetchingUnit = async function () {

  let data = await fetch(`${APIURL}/Premises/BindPremises`)
  let res = data.json();
   return res
}

