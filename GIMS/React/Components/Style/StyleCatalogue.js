import {  useSelector } from "react-redux"
import { useEffect, useState } from "react"
import StyleCatalogueItem from "./StyleCatalogueItem"

export default function StyleCatalogue() {

  const [allStyles, setAllStyles] = useState([])
  const { descFilters: styleDescriptionFilteredValues, styleArr: styleDatas,  buyerFilters, unitFilter } = useSelector((state) => state.style)
  const premises = allStyles.reduce((acc, curr) => {
    if (!acc.map(el => el.N_CompCode).includes(curr.N_CompCode)) {
      return [...acc, { N_CompCode: curr.N_CompCode }]
    } else {
      return acc
    }
  }, [])

  useEffect(() => {
      setAllStyles(() => {
       return styleDatas.reduce((acc, curr) => {
          if (!styleDescriptionFilteredValues.length) {
            acc.push(curr)
          }
          if (styleDescriptionFilteredValues.map(filteredValues => filteredValues.value).includes(curr.DESCRIPTION)) {
            acc.push(curr)
          }
          return acc
        }, []).reduce((acc, curr) => {
          if (!buyerFilters.length) {
            acc.push(curr)
          }
          if (buyerFilters.map(filteredValues => filteredValues.value).includes(curr.BuyerAlias)) {
            acc.push(curr)
          }
          return acc
        }, []).reduce((acc, curr) => {
          if (!unitFilter.length) {
            acc.push(curr)
          }
          if (unitFilter.map(filteredValues => filteredValues.value).includes(curr.N_CompCode)) {
            acc.push(curr)
          }
          return acc
        }, [])
        

      })
    

  }, [styleDatas, styleDescriptionFilteredValues, buyerFilters, unitFilter])

  return <>
    <div className="flex justify-end ">
      <button type="button" onClick={() => window.print()} className="bg-[#086083ed] text-white m-1 px-4 py-1 rounded-[5px] text-sm font-semibold">Print</button>
    </div>
    <div className="divide-y-[1px] divide-[#27005D] transition-all duration-500  h-screen">
      {premises.map((premise, i) => {

        return (<div key={i} >
          <h2 className="text-center mt-1 mb-1 py-1 text-lg font-sans  shadow-stone-500/50 font-bold pt-3" key={premise.id}>{premise.N_CompCode}</h2>
          <div className="grid grid-cols-3 font-sans  md:grid-cols-3 lg:grid-cols-4 xl:grid-cols-6 gap-4  justify-evenly px-2  py-4 pb-16  text-[#374151]">
            {
              allStyles.map((style, i) => {
                if (style.N_CompCode.includes(premise.N_CompCode)) {
                  return <StyleCatalogueItem style={style} />

                }
              })
            }
          </div>
        </div>)
      })}
    </div>
  </>




}


// export async function loader() {

//   let styleData = await getStyleDetails()
//   return styleData
// }

