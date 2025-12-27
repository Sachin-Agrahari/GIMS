import { Outlet, useNavigate } from "react-router-dom";
import Sidebar from "../Components/Sidebar";
import { useEffect, useState } from "react";
import { faArrowRight, faL, faPause, faStop } from "@fortawesome/free-solid-svg-icons";
import { FontAwesomeIcon } from "@fortawesome/react-fontawesome";
import SidebarIcon from "../Components/SidebarIcon";
import { motion } from "framer-motion";
import { setStyleData } from "../Components/Style/styleSlice";
import { useDispatch, useSelector } from "react-redux";
import getStyleDetails from "../API/styleApi";



const options = [
  { value: "style", label: "Style Catalogue" },
  { value: "fabric", label: "Fabric Catalogue" },
]


export default function AppLayout() {
  const [isMenuOpen, setMenuIsOpen] = useState(true)
  const [isBtnSelected, setIsBtnSelected] = useState(true)
  const [selectedPage, setSelectedPage] = useState(options[0])
  const navigate = useNavigate()
  const dispatch = useDispatch()
  const {styleType,styleFromDate,styleToDate} = useSelector((state)=>state.style)
  useEffect(function () {
    navigate(`${selectedPage.value}`)
  }, [selectedPage.value])


  useEffect(() => {
    async function fetchingStyleData() {
      let styleData = await getStyleDetails(styleType, styleFromDate, styleToDate)
      dispatch(setStyleData(styleData))
    }
    fetchingStyleData()
  }, [dispatch,styleType, styleFromDate, styleToDate])

  function handleHold(){
    setIsBtnSelected(bool => !bool)
    setMenuIsOpen(bool => !bool)
  }



  function handleOpen() {
    setMenuIsOpen(true)
  }

  function handleClose() {
    setMenuIsOpen(false)
  }

  return <div className="flex flex-row overflow-hidden">
    <div className={`relative  border-[.2rem] transition-all duration-[150ms] delay-0 ease-in bg-[#086083ed]/100 border-[#ffffff]  border-t-0 border-l-0 border-b-0    ${isMenuOpen ? "w-[15%]" : "w-[4%]"} h-screen`} >
      {/* <span onClick={handleHold} className={`block transition-all duration-300 ease-in h-auto bg-white absolute cursor-pointer right-[-15px] z-10  ${isMenuOpen ? "top-[1%] md:top-[1%] " : "top-[1%] md:top-[1%]"}  text-[#086083ed] shadow-md shadow-[#000]/20  text-sm md:text-md rounded-full w-max px-3 py-[9px] flex items-center justify-center`}>
      <FontAwesomeIcon icon={faStop} />
      </span> */}
      <span onClick={handleHold} className={` block transition-all duration-300 ease-in h-auto bg-white absolute  right-[-15px] z-10  ${isMenuOpen ? "top-[11%] md:top-[10%] " : "top-[10.5%] md:top-[13%]"}  text-[#086083ed] shadow-md shadow-[#000]/20  text-sm md:text-xl rounded-full w-max px-2 py-[7px] flex items-center justify-center`}>
        <FontAwesomeIcon icon={faArrowRight} />
      </span>
      <Sidebar isMenuOpen={isMenuOpen} onMouseLeave={ !isBtnSelected ?  handleClose : ()=>{}} selectedPage={selectedPage} setSelectedPage={setSelectedPage}  />
      <SidebarIcon isMenuOpen={isMenuOpen} setMenuIsOpen={setMenuIsOpen}  />
    </div>

    <div className="bg-white overflow-y-scroll h-screen scroll-0 grow-[1] shrink-[50]  transition-all duration-200 ease-in ">
      <Outlet />
    </div>

  </div>
}