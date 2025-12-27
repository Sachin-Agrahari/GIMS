import { APIURL } from "../../Helper/helper.js"
export let sideMenuApi = async function () {
  try {

    let data = await fetch(`${APIURL}/menu/getMenuList`)
    let res = data.json()
    return res
  } catch (err) {
    console.log(err)
  }
}