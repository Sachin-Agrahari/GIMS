"use strict"

import { sideMenuApi } from "./SideMenuApi.js"

let openIcon = document.querySelector(".openIcon")
let closeIcon = document.querySelector(".closeIcon")
let sidebarMenu = document.querySelector(".sidebar")
let hour = document.querySelector(".hours");
let minutes = document.querySelector(".minutes")

function timer() {
  setInterval(() => {
      let times = new Date()
      let hrs = times.getHours();
      let mins = times.getMinutes()
      hour.innerHTML = hrs

      if (mins <= 9) {
          mins = String(mins).padStart(2, 0)
      }
      minutes.innerHTML = mins      
  }, 1000)
}

timer()

function toggleSidebar() {
    [openIcon, closeIcon].forEach((el) => {
        el.addEventListener("click", () => {
            sidebarMenu.classList.toggle("hideBar")
        })
    })
}

toggleSidebar()

function passingData() {

  sideMenuApi().then(data => {
    sideList(data)
  })
}
// for rendring side list

function counterFunction(data, subMenuList = undefined, types, menuId = undefined) {
  if (types === "first") {
    menuSidebar(data)
  } else if (types === "second") {
    creatingFirstLevel(data, subMenuList, menuId)
    sideBarOpening()
  } else if (types === "third") {
    secondLevelMenu(data, subMenuList)
  } else if (types === "fourth") {
    thirdLevelMenu(data, subMenuList)
  }else if(types === "fifth"){
    setTimeout(()=>{
      fourthLevelMenu(data,subMenuList)
    },1000)
  }
}

function sideList(data) {
  data.forEach((el, i) => {
    let typ = "first"
    counterFunction(el, undefined, typ)
  })
}


function menuSidebar(el) {
  let typ = "second"

  let sideUl = document.querySelector(".side-ul")
  let menuNames = el.Menu_Name
  let menuUrl = el.URL
  let menuId = el.ID
  let menuSubMenuList = el.SubMenu
  // let newMenu_Names = [el.Menu_Name].map(el=> el.replaceAll("& "," ")).join("").slice(0,4)

  let firstDiv = document.createElement("div")
  firstDiv.setAttribute("class", `${menuSubMenuList.length > 0 ? "side-link-container sample-section" : ""}`)
  let firstStrongTitle = document.createElement("strong")
  firstStrongTitle.innerText = `${menuSubMenuList.length > 0 ? menuNames : ""}`
  firstStrongTitle.setAttribute("class", "fs-7")
  let sideChildrenDiv = document.createElement("div")
  sideChildrenDiv.setAttribute("class", "sample-section-inner")
  let createSideUl = document.createElement("ul")

  createSideUl.setAttribute("class", "p-0")
  createSideUl.setAttribute("id", `${menuId}`)


  firstDiv.appendChild(firstStrongTitle)
  firstDiv.appendChild(sideChildrenDiv)
  sideChildrenDiv.appendChild(createSideUl)

  let liHtml = ` <li  class="side-li home-main"> `          

    var imageName = menuNames;

        if(imageName == "TIME & ACTION(TNA)")
            imageName = "TIME_ACTION(TNA)";

  if (menuSubMenuList.length > 0) {
    liHtml += ` <span  class="position-relative menuNames">
                      <img src="/Bundle_JS/icons/pic/${imageName}.png" alt="" />    
                      <span class="badges">${menuNames}</span>
                </span> 
                <div class=" ${menuSubMenuList.length > 0 ? "side-link-container sample-section" : ""}">
                    <strong class="fs-7" id="sample-title"> ${menuSubMenuList.length > 0 ? menuNames : ""} </strong>
                    <div class="sample-section-inner">
                        <ul class="p-0" id="${menuId}" class="sample-section-inner-ul"></ul>
                    </div> 
                </div> `
  }
  else{
    liHtml += ` <a href="${menuUrl}" target="_blank"  class="position-relative   menuNames">
                    <img src="/Bundle_JS/icons/pic/${imageName}.png" alt="" />  
                    <span class="badges">${menuNames}</span>
                </a>  `
  }

  liHtml += ` </li> `

  sideUl.insertAdjacentHTML("beforeend", liHtml)
  counterFunction(el, menuSubMenuList, typ, menuId)

}
// for creating menulist items
function creatingFirstLevel(data, menuSubMenuList, menuId) {
  let typ = "third"

  let allSubMenus = menuSubMenuList


  allSubMenus.forEach((el, i) => {
    let sideUlMenuList = document.getElementById(`${menuId}`)

    if (el.Parent_Id === menuId) {
      if (el.URL) {
        let pLink = document.createElement("a")
        pLink.setAttribute("href", el?.URL)
        pLink.setAttribute("target", "_blank")
        let lis = document.createElement("li")
        lis.setAttribute("id", el.ID)
        lis.innerText = el.Menu_Name
        pLink.appendChild(lis)
        sideUlMenuList.insertAdjacentElement("beforeend",pLink)
      } else {
        let pLink = document.createElement("li")
        pLink.setAttribute("id", el.ID)
        pLink.setAttribute("class", "side-bar-submenu-li")

        pLink.innerHTML = `<span class="d-flex justify-content-between"> <span> ${el.Menu_Name} </span>  <span class="up-arrow">&#11167;</span></span>`

        sideUlMenuList.insertAdjacentElement("beforeend",pLink)
      }

    }
    if(el.SubMenu.length>0){
      counterFunction(el, el.SubMenu, typ)

    }
  })

}
// for nested submenu of items

function secondLevelMenu(data, subMenuFirst) {
  let typ = "fourth"
  let allSecondLevelMenu = [...subMenuFirst]  //children
  let allData = data.SubMenu //parent

  let firstLevelSection = document.createElement("div")
  let first_level_content = document.createElement("div")
  let first_level_content_ul = document.createElement("ul")

  firstLevelSection.setAttribute("class", "first-level-container")
  first_level_content.setAttribute("class", "first-level-content")
  first_level_content_ul.setAttribute("class", "p-0")
  firstLevelSection.appendChild(first_level_content)
  first_level_content.appendChild(first_level_content_ul)


  // allData.forEach(ele => {
  //   let elSUbs = ele.SubMenu
  // })  
    
    allSecondLevelMenu.forEach((items, i) => {
      let secondLevelSubMenu = items.SubMenu

      let elements = document.getElementById(`${items.Parent_Id}`)
      // console.log(element)
      if (data.ID === items.Parent_Id) {

        let first_level_content_li = document.createElement("li")

        let first_level_content_a = document.createElement("a")


        // first_level_content_li.innerText = `${secondLevelSubMenu.length > 0 ? `${items.Menu_Name} +` : items.Menu_Name}`
        first_level_content_li.innerHTML =`${secondLevelSubMenu.length > 0 ? `<span class ="d-flex justify-content-between"><span>${items.Menu_Name}</span><span>&#10148;</span></span>` :  `<sapn>${items.Menu_Name}</span>`}`
        first_level_content_li.setAttribute("id", items.ID)
        first_level_content_li.setAttribute("class", `${secondLevelSubMenu.length > 0 ? "thirdLevelMenu" : ""}`)
        items.URL ? first_level_content_a.setAttribute("href", items.URL) : ""

        first_level_content_a.setAttribute("target", "_blank")

        if (items.URL) {
          first_level_content_a.appendChild(first_level_content_li)
          first_level_content_ul.appendChild(first_level_content_a)

        } else {
          first_level_content_ul.appendChild(first_level_content_li)
        }

        elements.insertAdjacentElement("beforeend",firstLevelSection)
      }



      if (secondLevelSubMenu.length > 0) {
        counterFunction(items, secondLevelSubMenu, typ)
      }
    })
  }

function thirdLevelMenu(data, submenu) {
  let typ = "fifth"


  let second_level_ParentDiv = document.createElement("div");
  second_level_ParentDiv.setAttribute("class", "second-level-container")
  let second_level_Ul = document.createElement("ul")
  second_level_Ul.setAttribute("class", "p-0")
  second_level_Ul.setAttribute("class", "m-0")
  second_level_Ul.setAttribute("class", "second-level-container-ul")

  second_level_ParentDiv.appendChild(second_level_Ul)


  
  
  let newVal = [...data.SubMenu]
  let newAr = newVal.map((itm)=> itm.MType).filter((elem,inde)=> elem !=="")
  let filteredVal = newAr.filter((items,ind)=> newAr.indexOf(items) === ind)
  
  
  let newDiv='';
 
  submenu.forEach((ele,i) => {
    // console.log(ele.MType)
    
    let secondLevelListParent = document.getElementById(`${ele.Parent_Id}`)
    
    if (data.ID === ele.Parent_Id ) { 
      // console.log(ele)
      let second_level_content_li = document.createElement("li")
      let second_level_content_a = document.createElement("a")

      
      second_level_content_li.innerHTML = `${ele.SubMenu.length > 0 ? `<span class ="d-flex justify-content-between"><span>${ele.Menu_Name}</span><span>&#10148;</span></span>` :  `<sapn>${ele.Menu_Name}</span>`}`
      second_level_content_li.setAttribute("id", ele.ID)
      second_level_content_li.setAttribute("class", `${ele.SubMenu.length > 0 ? "fourthLevelMenu" : ""}`)
      ele.URL ? second_level_content_a.setAttribute("href", ele.URL) : ""
      
      second_level_content_a.setAttribute("target", "_blank")
      
      
      
    
     if(ele.MType !== "" && newDiv !== ele.MType){
      let category  = document.createElement("span")
      category.innerText = ele.MType 
      second_level_Ul.appendChild(category)
     }

     newDiv = ele.MType
      
      if (ele.URL) {
        second_level_content_a.appendChild(second_level_content_li)
        second_level_Ul.appendChild(second_level_content_a)
      } else {
        second_level_Ul.appendChild(second_level_content_li)
      }

      if (secondLevelListParent === null || secondLevelListParent === undefined) {
        return
        
      } else {
        secondLevelListParent.insertAdjacentElement("beforeend",second_level_ParentDiv)
      }

    
    }
    

    if(ele.SubMenu.length > 0){
      counterFunction(ele,ele.SubMenu, typ)
    }
  })


}

function fourthLevelMenu(data,submenu){

  

  let third_level_ParentDiv = document.createElement("div");
  third_level_ParentDiv.setAttribute("class", "third-level-container")
  let third_level_Ul = document.createElement("ul")
  third_level_Ul.setAttribute("class", "p-0")

  third_level_ParentDiv.appendChild(third_level_Ul)


  

  submenu.forEach(ele => {  


    if (data.ID === ele.Parent_Id) {

      let thirdLevelListParent = document.getElementById(`${ele.Parent_Id}`)
      // console.log(ele)
      let third_level_content_li = document.createElement("li")
      
      let third_level_content_a = document.createElement("a")
      
      third_level_content_li.innerHTML = `${ele.SubMenu.length > 0 ? `<span class ="d-flex justify-content-between"><span>${ele.Menu_Name}</span><span>&#10148;</span></span>` :  `<sapn>${ele.Menu_Name}</span>`}`
      third_level_content_li.setAttribute("id", ele.ID)
      third_level_content_li.setAttribute("class", `${ele.SubMenu.length > 0 ? "fourthLevelMenu" : ""}`)
      ele.URL ? third_level_content_a.setAttribute("href", ele.URL) : ""
      
      third_level_content_a.setAttribute("target", "_blank")
      
      if (ele.URL) {
        third_level_content_a.appendChild(third_level_content_li)
        third_level_Ul.appendChild(third_level_content_a)
        
      } else {
        third_level_Ul.appendChild(third_level_content_li)
      }

      thirdLevelListParent.insertAdjacentElement("beforeend",third_level_ParentDiv)
      
      
    }})

  
}

function sideBarOpening(){
  
  let sideBar = document.querySelector(".sidebar")
  let allSideImg = document.querySelectorAll(".side-li img")
  let menuNamesBadges = document.querySelectorAll(".menuNames .badges")


  
  let imgs;
  let badging;
  sideBar.addEventListener("mouseenter", function(){
    this.style.width = "auto"
    
    allSideImg.forEach(el=>{
      imgs  =  el 
      imgs.style.height = "16px"
    })
    menuNamesBadges.forEach((el)=>{
      badging = el
      badging.style.display = "block"
    })
    
    
  })
  sideBar.addEventListener("mouseleave", function(){
    this.style.width = "auto"
    

    allSideImg.forEach(el=>{
      imgs  =  el 
      imgs.style.height = "20px"
    })
    menuNamesBadges.forEach((el)=>{
      badging = el
      badging.style.display = "none"
    })
  })
}




passingData()

function clickMenu() {

  $(document).ready(function () {
    $(".first-level-container").each(function (i, ele) {

      $(ele).hide()
    })

    $(".side-bar-submenu-li").each(function (ind, el) {

      $(this).click(function (e) {

        $(".first-level-container").each(function (i, el) {
          // $(this).parent().children(".first-level-section").children().children(".first-arrow").html("&#11167;")
          // $(this).children().children("span:last-child").html("&#11167;") 
          $(this).parent().children("span").children("span:last-child").html("&#11167;")
          if (ind === i) {
            $(this).slideToggle(100, function () {
              e.stopPropagation()
               if ($(this).is(":visible")) {
                $(this).parent().children("span").children("span:last-child").html("&#11165;")
           
              }
            })
          } else {
            $(el).not(i).slideUp()


          }

        })
      })
    })
  })
}

setTimeout(() => {
  clickMenu()
}, 3500)