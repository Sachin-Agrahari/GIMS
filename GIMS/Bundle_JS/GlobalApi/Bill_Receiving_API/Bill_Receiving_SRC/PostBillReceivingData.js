export async function postBillRecevingData(invoiceData, awbData, mode, grnDt, grnNo) {

    //fetch("/BillReceiving/SaveReceive_Bill", {
    //    method: "POST",     
    //    headers: {
    //        "Content-Type": "application/json",
    //    },
    //    body: "{ _Receive_Bill:" + JSON.stringify(invoiceData) + "," + "_Receive_Bill_AWB:" + JSON.stringify(awbData) + ",mode : " + JSON.stringify(mode)
    //        + ",grnDt : " + JSON.stringify(grnDt) + ",grnNo : " + JSON.stringify(grnNo) + "}"
    //}).then(res => console.log(JSON.parse(res.json())))
    //    .catch(err => console.log(err))

    $.ajax({
        type: 'POST',
        url: "/BillReceiving/SaveReceive_Bill",
        data: "{ _Receive_Bill:" + JSON.stringify(invoiceData) + "," + "_Receive_Bill_AWB:" + JSON.stringify(awbData) + ",mode : " + JSON.stringify(mode)
            + ",grnDt : " + JSON.stringify(grnDt) + ",grnNo : " + JSON.stringify(grnNo) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            var ret = r.json;
            alert(ret)
             
            if (ret == "Record Saved") {
                window.location.reload();
            }
            //PlanListGrid();

        },
        error: function (err) {
            console.log(err)
        },
        fail: function () {
            console.log("fail")
        }
    });
}
