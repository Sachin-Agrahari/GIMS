export async function awbPostApi(data) {
    $.ajax({
        type: 'POST',
        url: "/BillReceiving/SaveReceive_BillAWB",
        data: "{_Receive_Bill_AWB:" + JSON.stringify(data) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (r) {
            console.log("post successfully")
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
