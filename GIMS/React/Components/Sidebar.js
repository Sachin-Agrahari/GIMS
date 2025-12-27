import Select from "react-select"
import StyleCatalogueFilter from "./Style/StyleCataloguFilter";

const options = [
  { value: "style", label: "Style Catalogue" },
  { value: "fabric", label: "Fabric Catalogue" },
]

export default function Sidebar({ onMousEnter, onMouseLeave, selectedPage, setSelectedPage, isMenuOpen, isBtnSelected }) {

  function handleSelect(trigger) {
    setSelectedPage(trigger)
    // <NavLink className=" block ease-in-out duration-300 hover:text-white hover:font-semibold hover:bg-stone-700 hover:drop-shadow-xl w-4/5 px-2 py-3 mx-auto rounded-md my-2" to="style"></NavLink>
  }

  return <>
    <div className={`p-3 divide-y-[1px] divide-white w-[100%]  space-y-5   h-screen transition-all duration-[500ms] delay-[0] ease-in ${isMenuOpen ? "translate-x-[0rem]": "translate-x-[-25rem]"} `} onMouseEnter={onMousEnter}  onMouseLeave={onMouseLeave}>
      <div className="shadow-md  py-1 px-2 rounded-md bg-[#ffffff] " > 
        <span className={` ${isMenuOpen ? "block" : "hidden"} font-sans  text-[12px] md:text-[13px] lg:[text-14px]  mb-1 block tracking-wide rounded-md px-2 py-1 text-[#086083ed]  font-semibold transition-all duration-300 ease-in `}>Catalogue Category</span>
        <div className="flex">
          <Select className="text-[1px]"
            styles={{
              control: (baseStyles, state) => ({
                ...baseStyles,
                fontFamily: "sans-serif",

                fontSize: "13px",
                fontWeight: "bold",
                backgroundColor: "transparent",
                border: `none`,
                boxShadow: "none",
                outline: "none",
                borderWidth: 0,
                ":hover": {
                  border: "none",
                  outline: 0
                },

              }),
              option: (base) => ({
                ...base,
                padding: "10px 20px",
                fontSize: ".8rem ",
                fontFamily: "sans-serif"
              }),
              placeholder: (base) => ({
                ...base,
                color: "#164e63",
                fontFamily: "Segoe UI",
                fontWeight: "500 ",
                fontSize: "14px"
              }),
              menu: (base) => ({
                ...base,
                border: 0,
                borderWidth: 0,
                transition: "all 0.3s ease-in-out",
                width: "100%",
                left: 0,
                backgroundColor: "white",
                color: "#164e63",



              }),
              indicatorSeparator: (base) => ({
                ...base,
                display: "none"
              }),
              indicatorsContainer: (base) => ({
                ...base,
                backgroundColor: "transparent",
                borderRadius: "50%",
                color: "white",

              }),
              dropdownIndicator: (base) => ({
                ...base,
                color: "#4b5563",
                backgroundColor: "transparent",
                borderRadius: "50%",
                ":hover": {
                  color: "#4b5563 "
                }
              })

            }}

            theme={(theme) => ({
              ...theme,
              borderRadius: 5,
              colors: {
                ...theme.colors,
                neutral30: "black",
                primary: 'black',
              },
            })} onChange={(event) => handleSelect(event)} value={selectedPage.value} placeholder={selectedPage.label} options={options} defaultValue={selectedPage}>
          </Select>
        </div>
      </div>
      {window.location.pathname === "/style" &&
        <div className="my-5 pt-4">
          <StyleCatalogueFilter />
        </div>
      }

    </div>
  </>
}