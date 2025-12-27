import React from "react";

export default function StyleCatalogueItem({ style }) {
  return (
    <div
      id={style["$id"]}
      key={style["$id"]}
      className="flex flex-col justify-center align-center shadow-xl  rounded-md border-stone-200 border h-30 "
    >
      <span className=" text-[#086083ed] text-[14px]   font-bold px-2  py-1 tracking-wide ">
        {style.StyleNo}
      </span>
      <div className="flex justify-center   py-5 px-3">
        <img
          loading="lazy"
          className="h-[12rem] rounded-lg shadow-lg  object-fill"
          src={`http://192.168.41.4:236//ImageGenerator/getBOMimg2.aspx?Key_number=${style.Key_Number}&Style=${style.Style}&Default=1`}
        />
      </div>
      <div className=" py-1 px-2 rounded-md  shadow-[#e7e5e4]-500/50 ">
        <div className="flex justify-between items-center text-[.72rem]  font-semibold my-1  subpixel-antialiased">
          <span className=" bg-[#086083ed]  text-white px-2  rounded-full tracking-wider shadow-md">
            {style.DESCRIPTION}
          </span>
          <span className="text-[12px]">{style.N_CompCode}</span>
        </div>
        <div className="flex justify-between text-[.71rem] my-1 text-slate-600  ">
          <span>{style.StyleDesc}</span>
          <span>{style.BuyerAlias}</span>
        </div>
      </div>
    </div>
  );
}
