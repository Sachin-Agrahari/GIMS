import { APIURL } from "../../Helper/helper.js";

export async function getStyleLinkApi(){
  let res = await fetch(`${APIURL}/Menu/Style_links`)
  let data = res.json()
  
  return data;
}