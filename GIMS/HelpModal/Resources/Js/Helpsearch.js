const srcData = [
  {
   "name": "Order & Buyer",
   "fnctn": "order_BuyerSearch();"
  },
  {
   "name": "Style & Fabric",
   "fnctn": "style_FabricSearch();"
  },
  {
   "name":"Cutting Average",
   "fnctn": "cuttingAverageSearch();"
  },
  {
   "name": "Delivery & TNA",
   "fnctn": "delivery_TnaSearch();"
  },
  {
   "name": "FOB & Payment",
   "fnctn": "fob_PaymentSearch();"
  },
  {
   "name": "Budgeted",
   "fnctn": "budgetedSearch();"
  },
  {
  	"name": "Buyer Order Window Functionality",
  	"fnctn": "BOWFSearch();"
  },
  {
  	"name": "Edit Order",
  	"fnctn": "editOrderSearch();"
  },
  {
  	"name": "Order Breakup",
  	"fnctn": "orderBreakupSearch();"
  },
  {
  	"name": "Size Breakup",
  	"fnctn": "sizeBreakupSearch();"
  },
  {
  	"name": "Summary Report",
  	"fnctn": "summaryReportSearch();"
  },
  {
  	"name": "Detail Report",
  	"fnctn": "detailReportSearch();"
  },
  {
  	"name": "Budgeting",
  	"fnctn": "budgetingSearch();"
  },
  {
  	"name": "BOM(Bill Of Material)",
  	"fnctn": "bom2Search();"
  },
  {
  	"name": "Status Updation",
  	"fnctn": "statusUpdationSearch();"
  }

]

document.getElementById('searchfield').addEventListener('keyup', function(){
  let pattern = new RegExp(this.value, 'i');
  let resultSet = srcData.filter(item => item.name.match(pattern) && this.value != '').map(item => `<li><a onclick="${item.fnctn}" href="#" >${item.name}</a></li>`).join(' ');
  document.getElementById('searchresult').innerHTML = resultSet;
});
