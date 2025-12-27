
const dateNow = Date.now()

const { GetBillType } = await import(`./Bill_Receiving_SRC/GetBillType.js?v=${dateNow}`)
const { GetBuyer } = await import (`./Bill_Receiving_SRC/GetBuyer.js?v=${dateNow}`)
const { GetCINo } = await import (`./Bill_Receiving_SRC/GetCIGRN.js?v=${dateNow}`)
const { GetExportInvNo } = await import (`./Bill_Receiving_SRC/GetExportInvNo.js?v=${dateNow}`)
const { GetExportInvStyle } = await import (`./Bill_Receiving_SRC/GetExportInvStyle.js?v=${dateNow}`)
const { GetGRNDetail } = await import (`./Bill_Receiving_SRC/GetGRNDetail.js?v=${dateNow}`)
const { GetKeyNo } = await import (`./Bill_Receiving_SRC/GetKeyNo.js?v=${dateNow}`)
const { GetReceivingParty } = await import (`./Bill_Receiving_SRC/GetReceivingParty.js?v=${dateNow}`)
const { GetStyleNo } = await import (`./Bill_Receiving_SRC/GetStyleNo.js?v=${dateNow}`)
const { GetGenerateGrnNo } = await import (`./Bill_Receiving_SRC/GetGenerateGrnNo.js?v=${dateNow}`)
const { GetBillReceivingNo } = await import (`./Bill_Receiving_SRC/GetBillReceivingNo.js?v=${dateNow}`)
const { GetBillReceivingDetail } = await import (`./Bill_Receiving_SRC/GetBillReceivingDetail.js?v=${dateNow}`)
const { awbPostApi } = await import (`./Bill_Receiving_SRC/AWB_POST_API.js?v=${dateNow}`)
const { postBillRecevingData } = await import (`./Bill_Receiving_SRC/PostBillReceivingData.js?v=${dateNow}`)
const { GetBillItemTypes } = await import (`./Bill_Receiving_SRC/GetBillItemTypes.js?v=${dateNow}`)
const { GetEditedRecvNo } = await import (`./Bill_Receiving_SRC/GetEditedRecvNo.js?v=${dateNow}`)
const { GetReceive_BillDetailAWB } = await import(`./Bill_Receiving_SRC/GetReceive_BillDetailAWB.js?v=${dateNow}`)



export {
    GetReceivingParty, GetBillType, GetExportInvNo, GetEditedRecvNo, GetExportInvStyle, GetBuyer, GetStyleNo, GetKeyNo, GetCINo, GetGRNDetail, GetGenerateGrnNo
    , GetBillReceivingNo, GetBillReceivingDetail, awbPostApi, postBillRecevingData, GetBillItemTypes, GetReceive_BillDetailAWB
}