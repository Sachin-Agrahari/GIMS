import { APIURL } from "../../Helper/helper.js"


export function FabricReuseApi(type, User, MatType,  purchaseType = "", fabAccId = "", printTypeId = "", colorId = "", sizeId = "", process="Process", uom = "",) {
    let url = ""
    if (type == 1) {
        url += `${APIURL}/Requisition_Data/GetRequisitionDataResuable?UserName=${User}&MatType=${MatType}`
    }
    if (type == 2) {
        url += `${APIURL}/Requisition_Data/GetDataResuable?MatType=A&purchaseType=${purchaseType}&FabAccId=${fabAccId}&PrintTypeId=${printTypeId}&ColourId=${colorId}&QualitySizeId=${sizeId}&Process=${process}&UOMID=${uom}`
    }

    return url
}