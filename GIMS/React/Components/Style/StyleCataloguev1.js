import { useLoaderData, useLocation, useNavigation, useParams } from "react-router-dom"
import getStyleDetails from "../../API/styleApi"
import { useDispatch, useSelector } from "react-redux"
import { useEffect, useState } from "react"
import { setStyleData } from "./styleSlice"







export default function StyleCatalogue() {

  const [allStyles, setAllStyles] = useState([])
  const [descFilterStyle, setDescFilterStyle] = useState([])
  const [buyerFilterStyle, setBuyerFilterStyle] = useState([])
  const [unitFilterStyle, setUnitFilterStyle] = useState([])
  // const styleData = useLoaderData()
  // const isLoading = useNavigation()
  const dispatch = useDispatch()
  // const styleDatas = useSelector((state) => state.style.styleArr)
  const { descFilters: styleDescriptionFilteredValues, styleType, styleArr : styleDatas, styleFromDate, styleToDate,buyerFilters,unitFilter} = useSelector((state) => state.style)

  const premises = allStyles.reduce((acc, curr) => {
    if (!acc.map(el => el.N_CompCode).includes(curr.N_CompCode)) {
      return [...acc, { N_CompCode: curr.N_CompCode }]
    } else {
      return acc
    }
  }, [])
  

  useEffect(() => {
    async function fetchingStyleData() {
      let styleData = await getStyleDetails(styleType,styleFromDate,styleToDate)
      dispatch(setStyleData(styleData))
    }
    fetchingStyleData()
  }, [dispatch,styleType,styleFromDate,styleToDate])



  let allData = () => {
    if(!descFilterStyle.length && !unitFilterStyle.length && !buyerFilterStyle.length){
      return setAllStyles(styleDatas)
    }

    if(unitFilterStyle.length > 0){
      return setAllStyles(unitFilterStyle)
    }

    if(buyerFilterStyle.length > 0){
      return setAllStyles(buyerFilterStyle)
    }

    if(descFilterStyle.length > 0){
     return setAllStyles(descFilterStyle)
    }
    
  }



  
  useEffect(()=>{

    if(buyerFilterStyle.length > 0){

      setDescFilterStyle(() => buyerFilterStyle.reduce((acc, curr) => {
        if (styleDescriptionFilteredValues.map(filteredValues => filteredValues.value).includes(curr.DESCRIPTION)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }
    if(unitFilterStyle.length > 0){

      setDescFilterStyle(() => unitFilterStyle.reduce((acc, curr) => {
        if (styleDescriptionFilteredValues.map(filteredValues => filteredValues.value).includes(curr.DESCRIPTION)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }
    if(!buyerFilterStyle.length && !unitFilterStyle.length){
      setDescFilterStyle(() => styleDatas.reduce((acc, curr) => {
        if (styleDescriptionFilteredValues.map(filteredValues => filteredValues.value).includes(curr.DESCRIPTION)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }
  },[descFilterStyle,buyerFilterStyle,unitFilterStyle,styleDatas])




  useEffect(()=>{

    if(descFilterStyle.length > 0){
      setBuyerFilterStyle(() => descFilterStyle.reduce((acc, curr) => {
        if (buyerFilters.map(filteredValues => filteredValues.value).includes(curr.BuyerAlias)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }
    if(unitFilterStyle.length > 0){

      setBuyerFilterStyle(() => unitFilterStyle.reduce((acc, curr) => {
        if (buyerFilters.map(filteredValues => filteredValues.value).includes(curr.BuyerAlias)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }

    if(!unitFilter.length && !descFilterStyle.length){
      setBuyerFilterStyle(() => styleDatas.reduce((acc, curr) => {
        if (buyerFilters.map(filteredValues => filteredValues.value).includes(curr.BuyerAlias)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }

  },[buyerFilterStyle,unitFilterStyle,descFilterStyle,styleDatas])




  useEffect(()=>{
    if(buyerFilterStyle.length > 0){
      setUnitFilterStyle(() => buyerFilterStyle.reduce((acc, curr) => {
        if (unitFilter.map(filteredValues => filteredValues.value).includes(curr.N_CompCode)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }
    if(descFilterStyle.length > 0){
      setUnitFilterStyle(() => descFilterStyle.reduce((acc, curr) => {
        if (unitFilter.map(filteredValues => filteredValues.value).includes(curr.N_CompCode)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }

    if(!descFilterStyle.length || !buyerFilterStyle.length){
      setUnitFilterStyle(() => styleDatas.reduce((acc, curr) => {
        if (unitFilter.map(filteredValues => filteredValues.value).includes(curr.N_CompCode)) {
          acc.push(curr)
        }
        return acc
      }, []))
    }

  },[descFilterStyle.length,unitFilterStyle.length,styleDatas])






  return <>
    <div className="flex justify-end ">
      <button type="button" onClick={() => window.print()} className="bg-[#086083ed] text-white m-1 px-4 py-1 rounded-[5px] text-sm font-semibold">Print</button>
    </div>
    <div className="divide-y-[1px] divide-[#27005D] transition-all duration-500 ">
      {premises.map((premise, i) => {

        return (<div key={i} >
          <h2 className="text-center mt-1 mb-1 py-1 text-lg font-sans  shadow-stone-500/50 font-bold pt-3" key={premise.id}>{premise.N_CompCode}</h2>
          <div className="grid grid-cols-3 font-sans  md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-6 gap-4  justify-evenly px-2  py-4 pb-16  text-[#374151]">
            {
              allData.map((style, i) => {
                if (style.N_CompCode.includes(premise.N_CompCode)) {
                  return <div key={i} className="flex flex-col justify-center align-center shadow-xl  rounded-md border-stone-200 border  h-30 ">
                    <span className=" text-[#086083ed] text-[14px] bg-ky-5  font-bold px-2  py-1 tracking-wide ">{style.StyleNo}</span>
                    <div className="flex justify-center   py-5 px-3">
                      <img loading="lazy" className="h-[12rem] rounded-lg shadow-lg  object-fill" src={`http://192.168.41.4:236//ImageGenerator/getBOMimg2.aspx?Key_number=${style.Key_Number}&Style=${style.Style}&Default=1`} />
                    </div>
                    <div className=" py-1 px-2 rounded-md  shadow-[#e7e5e4]-500/50 ">
                      <div className="flex justify-between items-center text-[.72rem]  font-semibold my-1 antialiased subpixel-antialiased">
                        <span className=" bg-[#086083ed]  text-white px-2  rounded-full tracking-wider shadow-md">
                          {style.DESCRIPTION}
                        </span>
                        <span className="text-[12px]">
                          {style.N_CompCode}
                        </span>
                      </div>
                      <div className="flex justify-between text-[.71rem] my-1 text-slate-600  ">
                        <span>{style.StyleDesc}</span>
                        <span>
                          {style.BuyerAlias}
                        </span>
                      </div>
                    </div>
                  </div>

                }
              })
            }
          </div>
          {/* <div>
                      {style.BuyerAlias}
                    </div> */}
        </div>)




      })}
    </div>
  </>




}


// export async function loader() {

//   let styleData = await getStyleDetails()
//   return styleData
// }

