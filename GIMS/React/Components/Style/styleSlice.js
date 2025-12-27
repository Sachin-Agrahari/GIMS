import { createSlice } from "@reduxjs/toolkit"

const initialState = {
  styleArr: [],
  description: "",
  descFilters: [],
  styleType: 0,
  styleFromDate: "",
  styleToDate: "",
  buyerFilters:[],
  unitFilter: []
}

const styleSlice = createSlice({
  name: "style",
  initialState,
  reducers:{
    setStyleData(state,action){
      state.styleArr = action.payload
    },
    setStyleDescription(state,action){
      state.description = action.payload
    },
    setDescFilters(state,action){
      state.descFilters = action.payload  
    },
    setBuyerFilters(state,action){
      state.buyerFilters = action.payload  
    },
    setUnitFilters(state,action){
      state.unitFilter = action.payload  
    },
    setStyleType(state,action){
      state.styleType = action.payload
    },
    setStyleDate: {
      prepare(fromDate, toDate){
       return{
        payload: {fromDate,toDate}
       }
      },
      reducer(state,action){
        state.styleFromDate = action.payload.fromDate
        state.styleToDate = action.payload.toDate
      }
    }
    // pre(state,action)=>{
      
    //   // if(!action.payload) return state.styleArr
    //   state.styleArr = state.styleArr.filter(el=>el.DESCRIPTION === action.payload)
    // }
  }
})

export const {setStyleData,setStyleDescription,setDescFilters, setStyleType, setStyleDate, setUnitFilters,setBuyerFilters} = styleSlice.actions

export default styleSlice.reducer 