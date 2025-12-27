import { useLoaderData } from "react-router-dom"
import { getFabricReport } from "../../API/fabricApi"
// import { apiOrigin } from "../helper/APIURL"




export default function FabricCatlog() {


  const fabricsReport = useLoaderData()


  return <div className="grid grid-cols-1 gap-6 px-3 py-3 md:grid-cols-4 lg:grid-cols-5 xl:grid-cols-5">
    {fabricsReport.map(fabric => {
      
      
      return <div className="drop-shadow-xl bg-[#ecfdf5]  p-2">
        <div className="flex justify-between">
          <span className="block text-sm">{fabric.Process}</span>
          <span className="block text-sm">{fabric.Premises}</span>
        </div>
        {/* <img src={`data:image/png;base64,${apiOrigin}/FabricDetail/GetFabricImageByte?imgId=${fabric.ImgID}`} alt="" /> */}
        <h3 className="text-sm">{fabric.Material}</h3>
      </div>
    })}
  </div>

}


export async function loader() {
  let data = await getFabricReport()
  return data
}

