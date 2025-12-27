var URLP = "/SampleOrder/ProductionSample/OrderDetail.aspx";

$(document).ready(function () {

});

function OnLoadCallEditMethod(CompCode, LoginName, IPAddress, BoughtOwn) {
    $("#HCompcode").val(CompCode);
    $("#HLoginName").val(LoginName);
    $("#HIPAddress").val(IPAddress);
    $("#HBoughtOwn").val(BoughtOwn);
    BindPermission();

    $("#DDLHead").change(function () {
        var Head = $("#DDLHead option:selected").val();
        if (Head == 0)
            window.location.href = '/SampleOrder/BoughtSample/SampleBuyerOrder.aspx?BoughtOwn=0';
        else if (Head == 1)
            window.location.href = '/SampleOrder/DesignSample/DesignSample.aspx?BoughtOwn=1';
        else if (Head == 2)
            window.location.href = '/SampleOrder/OrderDetail.aspx';
        else if (Head == 3)
            window.location.href = '/SampleOrder/SampleChallanRec/SampleChallanRec.aspx';
        else if (Head == 4)
            window.location.href = '/SampleOrder/SampleChallanRec/SampleChallanRec.aspx?DesignType=1';
        else if (Head == 5)
            window.location.href = '/SampleOrder/FabricDevelopment/FabricDesign.aspx';
    });
    $("#DDLHead").show();
}

function BindPermission() {
    var LoginName = $("#HLoginName").val();
    var BoughtOwn = $("#HBoughtOwn").val();
    $('#DDLHead').find('option').remove();

    var MainMenu1 = 0;
    var MainMenu2 = 0;
    var MainMenu3 = 0;
    var MainMenu4 = 0;
    var MainMenu5 = 0;
    var MainMenu6 = 0;

    $.ajax(
    {
        type: "GET",
        url: URLP + "/SetPermission",
        contentType: "application/json; charset=utf-8",
        data: { LoginName: JSON.stringify(LoginName) },
        dataType: "json",
        async: false,
        success: function (response) {
            $.each(response.d, function () {
                if (this.Bought == "1") {
                    $('#DDLHead').append($("<option></option>").attr("value", "0").text("BOUGHT SAMPLE"));
                    MainMenu1 = 1;
                }
                if (this.Design == "1") {
                    $('#DDLHead').append($("<option></option>").attr("value", "1").text("DESIGN SAMPLE"));
                    MainMenu2 = 1;
                }
                if (this.Production == "1") {
                    $('#DDLHead').append($("<option></option>").attr("value", "2").text("PRODUCTION STYLE"));
                    MainMenu3 = 1;
                }
                if (this.Sample == "1") {
                    $('#DDLHead').append($("<option></option>").attr("value", "3").text("SAMPLE CHALLAN RECEIVE"));
                    MainMenu4 = 1;
                }
                if (this.DESIGNREC == "1") {
                    $('#DDLHead').append($("<option></option>").attr("value", "4").text("DESIGN SAMPLE RECEIVE"));
                    MainMenu5 = 1;
                }
                if (this.FABRICDESIGN == "1") {
                    $('#DDLHead').append($("<option></option>").attr("value", "5").text("FABRIC DESIGN"));
                    MainMenu6 = 1;
                }
            });

            $('#DDLHead option').sort(NASort).appendTo('#DDLHead');

            $('#DDLHead').val(BoughtOwn).find('option:selected');
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
    //selected='true'
}

function NASort(a, b) {
    if (a.innerHTML == 'NA') {
        return 1;
    }
    else if (b.innerHTML == 'NA') {
        return -1;
    }
    return (a.innerHTML > b.innerHTML) ? 1 : -1;
};
