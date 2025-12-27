import {APIURL} from "../../../Helper/helper.js"

export async function BuyerOrderLog(fromDate, toDate, ReportType, SubGroup, BuyerID, StyleId, KeyNumber) {
    console.log(`${APIURL}/BuyerOrder/GetLogHistory?FromDate=${fromDate}&ToDate=${toDate}&ReportType=${ReportType}&SubGroup=${SubGroup}&BuyerId=${BuyerID}&StyleId=${StyleId}&KeyNumber=${KeyNumber}`)
    SubGroup = SubGroup == null ? "" : SubGroup;
    let res = await fetch(`${APIURL}/BuyerOrder/GetLogHistory?FromDate=${fromDate}&ToDate=${toDate}&ReportType=${ReportType}&SubGroup=${SubGroup}&BuyerId=${BuyerID}&StyleId=${StyleId}&KeyNumber=${KeyNumber}`)
    let data = await res.json()
    return data
}