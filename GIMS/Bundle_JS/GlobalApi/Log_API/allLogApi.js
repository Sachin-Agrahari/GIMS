const dateNow = Date.now()
const { GetLogGroup } = await import(`./GetLogGroup.js?v=${dateNow}`)
const { GetLogSubGroup } = await import(`./GetLogSubGroup.js?v=${dateNow}`)
const { BuyerOrderLog } = await import(`/Bundle_JS/globalapi/buyerorderapi/buyer_order_src/buyerorderlog.js?v=${dateNow}`)


export { GetLogGroup, GetLogSubGroup, BuyerOrderLog}