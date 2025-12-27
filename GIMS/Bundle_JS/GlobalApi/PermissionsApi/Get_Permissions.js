import { APIURL } from "../../Helper/helper.js";

export let GetPermissions = async function (usrname,pagename) {

    let data = await fetch(`${APIURL}/User/GetPermissions?UserName=${usrname}&PageName=${pagename}`)
  let res = data.json();
   return res
}

