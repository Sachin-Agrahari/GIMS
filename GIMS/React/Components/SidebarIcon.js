import { faBoxesStacked, faCalendarDays, faFilter, faLayerGroup, faShirt } from '@fortawesome/free-solid-svg-icons'
import { FontAwesomeIcon } from '@fortawesome/react-fontawesome'
import React, { useEffect } from 'react'

export default function SidebarIcon({ isMenuOpen,setMenuIsOpen }) {
  useEffect(()=>{
      console.log("sidebar")
  },[])

  return (
    <div onMouseOver={()=>setMenuIsOpen(true)}  className={`flex flex-col space-y-3 md:space-y-8 items-center absolute top-0 transition-all duration-[580ms] delay-0 left-[50%] w-[100%]  text-md md:text-xl  h-screen ${isMenuOpen ? "translate-x-[-25rem]": "translate-x-[-50%]"}`}>
      <FontAwesomeIcon icon={faLayerGroup} className=' shadow-md  bg-white m-2 p-2 rounded-md text-[#086083ed]/100' />
      <FontAwesomeIcon icon={faCalendarDays} className=' shadow-md  bg-white m-2 p-2 rounded-md text-[#086083ed]/100' />
      <FontAwesomeIcon icon={faFilter} className=' shadow-md  bg-white m-2 p-2 rounded-md text-[#086083ed]/100' />
      <FontAwesomeIcon icon={faShirt} className=' shadow-md  bg-white m-2 p-2 rounded-md text-[#086083ed]/100' />
      <FontAwesomeIcon icon={faBoxesStacked}  className=' shadow-md  bg-white m-2 p-2 rounded-md text-[#086083ed]/100'/>
    </div>
  )
}
