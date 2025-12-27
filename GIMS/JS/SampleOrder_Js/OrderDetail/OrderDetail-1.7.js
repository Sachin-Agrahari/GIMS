var URL = "OrderDetail.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var GCurrStyle = "";
var GRow = "";
$(document).ready(function () {
    $("#HCountPageload").val(0);
    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "-30");


    $('#TxtTodate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    $('#TxtFromDate').change(function () {
        $("#HCountPageload").val(0);
        BindGrid($("#TxtUniversalSearch").val());
    });

    //$('#TxtUniversalSearch').bind('input', function () {
    //    $("#HCountPageload").val(0);
    //    BindGrid($("#TxtUniversalSearch").val());
    //});
    $("#TxtUniversalSearch").keypress(function (e) {
        $("#HCountPageload").val(0);
        if (e.which == 13) {
            BindGrid($("#TxtUniversalSearch").val());
            return false;
        }
    });

    $('#TxtTodate').change(function () {
        $("#HCountPageload").val(0);
        BindGrid($("#TxtUniversalSearch").val());
    });
    $("#BtnExcel").click(function () {
        ExcelExport($("#TxtUniversalSearch").val());
    });
    $("#BtnViewSketch").click(function () {
        var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
        var SelStyleId = "";
        for (var j = 0; j < idDetails.length; j++) {
            var CurrRow = j + 1;
            var KEY_NUMBER = $("#GrdOrderDetail").jqGrid('getCell', idDetails[j], 'KEY_NUMBER');
            SelStyleId += KEY_NUMBER + ",";
        }

        document.cookie = "SelStyleId=" + SelStyleId + "";
        window.open("Sketch/OrderSketch.aspx", null, "left=200,height=600,width=1000,status=yes,toolbar=no,menubar=no,location=no,scrollbars=1");

    });
    //$("#DDLHead").change(function () {
    //    var Head = $("#DDLHead option:selected").val();
    //    if (Head == 0)
    //        window.location.href = '../BoughtSample/SampleBuyerOrder.aspx?BoughtOwn=0';
    //    else if (Head == 1)
    //        window.location.href = '../DesignSample/DesignSample.aspx?BoughtOwn=1';
    //    else if (Head == 2)
    //        window.location.href = 'OrderDetail.aspx';
    //    else if (Head == 3)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx';
    //    else if (Head == 4)
    //        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx?DesignType=1';

    //});

    $("#DDLSubHead").change(function () {
        BindGrid('');
    });

    $("#DDLSketch").change(function () {
        BindGrid($("#TxtUniversalSearch").val());
    });

    $("#TxtFileupload").change(function () {
        var fileUpload = $("#TxtFileupload").get(0);

        var file = fileUpload.files;
        var FileArr = new FormData();
        if (file.length != 0) {
            FileArr.append(file[0].name, file[0]);
            SaveImage(FileArr, GCurrStyle);
        }
    });

    var Head = $("#DDLHead").find('option:selected').val();
    var Head = $("#DDLHead option:selected").val();
    if (Head == 0)
        window.location.href = '../BoughtSample/SampleBuyerOrder.aspx?BoughtOwn=0';
    else if (Head == 1)
        window.location.href = '../DesignSample/DesignSample.aspx?BoughtOwn=1';
    else if (Head == 3)
        window.location.href = '../SampleChallanRec/SampleChallanRec.aspx';
    else if (Head == 4)
        window.location.href = '../DesignSampleRec/DesignSampleRec.aspx';
    else if (Head == 5)
        window.location.href = '/SampleOrder/FabricDevelopment/FabricDesign.aspx';

    BindGrid('');

    $("#DivaddStyleImage").dialog({
        autoOpen: false,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 480,
        width: 900,
        title: "Style Image"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");


});

function OnLoadCallEditMethod(CompCode, LoginName, IPAddress, BoughtOwn) {
    $("#HCompcode").val(CompCode);
    $("#HLoginName").val(LoginName);
    $("#HIPAddress").val(IPAddress);
    $("#HBoughtOwn").val(BoughtOwn);
}

function ExcelExport(Universalsearch) {

    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();

    var Selbuyer = $("#HSelBuyer").val();
    var SelBrand = $("#HSelBrand").val();
    var SelStyle = $("#HSelStyle").val();
    var SelMerchant = $("#HSelMerchant").val();
    var Status = $("#DDLSubHead option:selected").val();
    var SketchStatus = $("#DDLSketch option:selected").val();

    $.ajax({
        type: 'POST',
        url: URL + "/ExcelExport",
        contentType: 'application/json; charset=utf-8',
        data: {
            Universalsearch: Universalsearch, FromDate: FromDate, ToDate: ToDate, Selbuyer: Selbuyer
            , SelBrand: SelBrand, SelStyle: SelStyle, SelMerchant: SelMerchant, Status: Status, SketchStatus: SketchStatus
        },
        data: "{Universalsearch:" + JSON.stringify(Universalsearch) + ",FromDate:" + JSON.stringify(FromDate) + ",ToDate:" + JSON.stringify(ToDate)
            + ",Selbuyer:" + JSON.stringify(Selbuyer) +
          ",SelBrand:" + JSON.stringify(SelBrand) + ",SelStyle:" + JSON.stringify(SelStyle) + ",SelMerchant:" + JSON.stringify(SelMerchant)
          + ",Status:" + JSON.stringify(Status)
          + ",SketchStatus:" + JSON.stringify(SketchStatus) + "}",

        dataType: 'json',
        async: false,
        success: function (response) {
            window.open('data:application/vnd.ms-excel,' + encodeURIComponent(response.d));
        }
    });



}
function BindGrid(Universalsearch) {
    var FromDate = $('#TxtFromDate').val();
    var ToDate = $('#TxtTodate').val();

    var Selbuyer = $("#HSelBuyer").val();
    var SelBrand = $("#HSelBrand").val();
    var SelStyle = $("#HSelStyle").val();
    var SelMerchant = $("#HSelMerchant").val();
    var Status = $("#DDLSubHead option:selected").val();
    var SketchStatus = $("#DDLSketch option:selected").val();

    var DateHeader = (Status == 0 ? 'Ex-Fact Date' : 'Shipped Date');

    $('#GrdOrderDetail').jqGrid('GridUnload')
    $("#GrdOrderDetail").jqGrid({
        url: URL + "/BindOrderDetail",
        mtype: 'POST',
        datatype: 'json',
        loadonce: true,
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: {
            Universalsearch: Universalsearch, FromDate: FromDate, ToDate: ToDate, Selbuyer: Selbuyer
            , SelBrand: SelBrand, SelStyle: SelStyle, SelMerchant: SelMerchant, Status: Status, SketchStatus: SketchStatus
        },

        colNames: ['Premises', 'Key Number', 'Order Date', 'Buyer', 'Brand', 'Style', 'Desc.', 'Prod. Mer.', DateHeader, '', '', ''],
        colModel: [
                    { name: 'N_CompCode', index: 'N_CompCode', align: 'left', width: 50, search: true },
                    { name: 'KEY_NUMBER', index: 'KEY_NUMBER', align: 'left', width: 50, search: true },
                    { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 50, search: true },
                    { name: 'Buyer', index: 'Buyer', align: 'left', width: 50, search: true },
                    { name: 'brand', index: 'brand', align: 'left', width: 50, search: true },
                    { name: 'Style', index: 'Style', align: 'left', width: 50, search: true },
                    { name: 'DESCRIPTION', index: 'DESCRIPTION', align: 'left', width: 50, search: true },
                    { name: 'prodMerchandiser', index: 'prodMerchandiser', align: 'left', width: 50, search: true },
                    { name: 'Final_Ship_Date', index: 'Final_Ship_Date', align: 'left', width: 50, search: true },
                    { name: 'StyleID', index: 'StyleID', align: 'left', hidden: true },
                    { name: 'ImgID', index: 'ImgID', align: 'left', search: false, width: 20, formatter: image, },
                    { name: 'ImageStyle', index: 'ImageStyle', align: 'left', hidden: true },
        ],
        pager: '#GrdOrderDetailpaging',
        height: 380,
        width: 1000,
        rowNum: 2000,
        rowList: [2000, 4000, 6000, ],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        multiSearch: true,
        gridview: true,
        ignoreCase: true,

        cmTemplate: { sortable: false },
        loadComplete: function () {
            var CountPageload = $("#HCountPageload").val();
            if (CountPageload == 1)
                return;
            CreateTreeView();


        },
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        afterEditCell: function (id, name, val, IRow, ICol) {
            saverow = IRow;
            savecol = ICol;

        },
        ondblClickRow: function (rowid) {
            var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
            var currKEY_NUMBER = $('#GrdOrderDetail').jqGrid('getCell', rowid, 'KEY_NUMBER');


            var SelStyleId = currKEY_NUMBER;//"";
            //for (var j = 0; j < idDetails.length; j++) {
            //    var CurrRow = j + 1;
            //    var KEY_NUMBER = $("#GrdOrderDetail").jqGrid('getCell', idDetails[j], 'KEY_NUMBER');
            //    SelStyleId += KEY_NUMBER + ",";
            //}

            document.cookie = "SelStyleId=" + SelStyleId + "";



            url = "Sketch/OrderSketch.aspx?KEY_NUMBER=" + currKEY_NUMBER + "";
            window.open(url, 'popup_window', 'width=800,height=600,left=200,top=50,resizable=no,scrollbars=yes,status=no,toolbar=no,menubar=no,location=no');
        }

    });
    jQuery("#GrdOrderDetail").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, defaultSearch: "cn" });
}
function image(cellvalue, options, rowObject) {
    var SketchStatus = $("#DDLSketch option:selected").val();

    // alert(rowObject.ImageStyle);

    if (rowObject.ImageStyle == 0)
        //return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="UploadImag(' + rowObject.StyleID + ',' + options.rowId + ')">Upload</a> ';
        return '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenStylePopup(' + rowObject.StyleID + ',' + options.rowId + ')">Upload</a> ';
    else {
        var strRet = '';
        strRet = '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="OpenStylePopup(' + rowObject.StyleID + ',' + options.rowId + ')">Edit</a> ';
      //  strRet += '<a href="javascript:void(0);" id="lnk' + options.rowId + '" onClick="DeleteImag(' + rowObject.StyleID + ',' + options.rowId + ')">Delete</a>';

        return strRet;
    }


    //if  (SketchStatus == 2)
    //    return '<a href="#" onClick="UploadImag(' + rowObject.StyleID + ')">Upload</a> ';
    //else if (SketchStatus == 1)
    //    return '<a href="#" onClick="DeleteImag(' + rowObject.StyleID + ')">Delete</a>';
    //else
    //return '';
}
function DeleteImag(CurrStyle, CurrRow) {
    var r = confirm("Do you want to delete image !");
    if (r == true) {
        $.ajax({
            type: "GET",
            url: URL + "/DeleteStyle",
            contentType: "application/json; charset=utf-8",
            data: { StyleID: JSON.stringify(CurrStyle) },
            dataType: "json",
            async: false,
            success: function (response) {
                alert(response.d);
                $("#lnk" + CurrRow).text('Upload');
                $("#lnk" + CurrRow).attr('onClick', 'UploadImag(' + CurrStyle + ',' + CurrRow + ')');
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
    } else {

    }

}
function OpenStylePopup(CurrStyle, CurrRow) {


    var KEY_NUMBER = $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'KEY_NUMBER');
    var Buyer = $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'Buyer');
    var Style = $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'Style');
    var DESCRIPTION = $('#GrdOrderDetail').jqGrid('getCell', CurrRow, 'DESCRIPTION');
    var Itemname = Buyer + ' ' + Style + ' ' + KEY_NUMBER + ' ' + DESCRIPTION;

    var page = "/SampleOrder/ImageUploader.aspx?RefID=" + CurrStyle + "&Type=B";

    var $dialog = $('<div></div>')
                   .html('<iframe style="border: 0px; " src="' + page + '" width="100%" height="250px"></iframe>')
                   .dialog({
                       autoOpen: true,
                       modal: true,
                       height: 320,
                       width: "900px",
                       title: Itemname
                   }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


}
function SaveImage(FileArr, CurrStyle) {

    $.ajax({
        url: "UploadDocument/Handler.ashx?Style=" + CurrStyle + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: FileArr,
        success: function (result) {
            //jQuery("#nanoGallery2").nanoGallery("destroy");
            //BindDatatable();
            // window.open("Sketch/OrderSketch.aspx", "_Self");
            $("#lnk" + GRow).text('Delete');
            $("#lnk" + GRow).attr('onClick', 'DeleteImag(' + CurrStyle + ',' + GRow + ')');
            GCurrStyle = "";
            GRow = "";
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function SelTreeChange() {
    $("#HCountPageload").val(1);
    var Selbuyer = "";
    var Selbrand = "";
    var SelStyle = "";
    var SelMerchant = "";

    var CTBuyer = $(".CTBuyer:checked").length;
    var AllBuyer = $(".CTBuyer").length;

    if (CTBuyer == AllBuyer) {
        $(".CAllBuyer").prop("checked", true);
    }
    else {
        $(".CAllBuyer").prop("checked", false);
    }

    var CTBrand = $(".CTBrand:checked").length;
    var AllBrand = $(".CTBrand").length;

    if (CTBrand == AllBrand) {
        $(".CAllBrand").prop("checked", true);
    }
    else {
        $(".CAllBrand").prop("checked", false);
    }

    var CTStyle = $(".CTStyle:checked").length;
    var AllStyle = $(".CTStyle").length;

    if (CTStyle == AllStyle) {
        $(".CAllStyle").prop("checked", true);
    }
    else {
        $(".CAllStyle").prop("checked", false);
    }

    var CTMerchant = $(".CTMerchant:checked").length;
    var AllMerchant = $(".CTMerchant").length;

    if (CTMerchant == AllMerchant) {
        $(".CAllMerchant").prop("checked", true);
    }
    else {
        $(".CAllMerchant").prop("checked", false);
    }


    $('.CTBuyer:checked').each(function () {
        Selbuyer += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var Selbuyer = Selbuyer.substring(0, Selbuyer.length - 1);
    $("#HSelBuyer").val(Selbuyer);


    $('.CTBrand:checked').each(function () {
        Selbrand += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var Selbrand = Selbrand.substring(0, Selbrand.length - 1);
    $("#HSelBrand").val(Selbrand);

    $('.CTStyle:checked').each(function () {
        SelStyle += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var SelStyle = SelStyle.substring(0, SelStyle.length - 1);
    $("#HSelStyle").val(SelStyle);

    $('.CTMerchant:checked').each(function () {
        SelMerchant += $(this)[0].nextSibling.nodeValue.trim() + ',';
    });
    var SelStyle = SelMerchant.substring(0, SelMerchant.length - 1);
    $("#HSelMerchant").val(SelMerchant);
    BindGrid('');


}
function CreateTreeView() {

    CountPageload = 1;

    var idDetails = jQuery("#GrdOrderDetail").getDataIDs();
    var oldBuyer = "";
    var oldBrand = "";
    var oldStyle = "";
    var oldprodMerchandiser = "";
    $("#ULBuyer").empty();
    $("#ULBrand").empty();
    $("#ULStyle").empty();
    $("#ULMerchant").empty();

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyerAll"><input type="checkbox" onchange="SelAllBuyer();" class="CAllBuyer" value="All" checked="Checked">ALL</div></li>'
    $("#ULBuyer").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrandAll"><input type="checkbox" onchange="SelAllBrand();" class="CAllBrand" value="All" checked="Checked">ALL</div></li>'
    $("#ULBrand").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyleAll"><input type="checkbox" onchange="SelAllStyle();" class="CAllStyle" value="All" checked="Checked">ALL</div></li>'
    $("#ULStyle").append(str);

    var str = '<li data-position="1" style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchantAll"><input type="checkbox" onchange="SelAllMerchant();" class="CAllMerchant" value="All" checked="Checked">ALL</div></li>'
    $("#ULMerchant").append(str);

    for (var j = 0; j < idDetails.length; j++) {
        var Buyer = $("#GrdOrderDetail").jqGrid('getCell', idDetails[j], 'Buyer');
        var divContent = $('#ULBuyer').text();


        if (Buyer != "" && oldBuyer != Buyer && divContent.indexOf(Buyer) == -1) {
            var str = '<li data-position=' + Buyer + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBuyer"><input type="checkbox" onchange="SelTreeChange();" class="CTBuyer" value=' + Buyer + ' checked="Checked">' + Buyer + '</div></li>'
            $("#ULBuyer").append(str);
            oldBuyer = Buyer;
        }
        var Brand = $("#GrdOrderDetail").jqGrid('getCell', idDetails[j], 'brand');
        var divContent = $('#ULBrand').text();

        if (Brand != "" && oldBuyer != Brand && divContent.indexOf(Brand) == -1) {
            var str = '<li data-position=' + Brand + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvBrand"><input type="checkbox" onchange="SelTreeChange();" class="CTBrand" checked="Checked">' + Brand + '</div></li>'
            $("#ULBrand").append(str);
            oldBrand = Brand;
        }

        var Style = $("#GrdOrderDetail").jqGrid('getCell', idDetails[j], 'Style');
        var divContent = $('#ULStyle').text();

        if (Style != "" && oldStyle != Style && divContent.indexOf(Style) == -1) {
            var str = '<li  data-position=' + Style + ' style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvStyle"><input type="checkbox" onchange="SelTreeChange();" class="CTStyle" checked="Checked">' + Style + '</div></li>'
            $("#ULStyle").append(str);
            oldStyle = Style;
        }

        var prodMerchandiser = $("#GrdOrderDetail").jqGrid('getCell', idDetails[j], 'prodMerchandiser');
        var divContent = $('#ULMerchant').text();
        if (prodMerchandiser != "" && oldprodMerchandiser.trim().toUpperCase() != prodMerchandiser.trim().toUpperCase() && divContent.indexOf(prodMerchandiser) == -1) {
            var str = '<li data-position=' + prodMerchandiser + '  style="padding-left: 20px;font-size: 11px;white-space: -moz-pre-space;" class="tf-child-false"><div id="DvMerchant"><input type="checkbox" onchange="SelTreeChange();" class="CTMerchant" checked="Checked">' + prodMerchandiser + '  ' + '  </div></li>'
            $("#ULMerchant").append(str);
            oldprodMerchandiser = prodMerchandiser;
        }

    }

    $(".Buyerlist li").sort(sort_li).appendTo('.Buyerlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }

    $(".Brandlist li").sort(sort_li).appendTo('.Brandlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }


    $(".Stylelist li").sort(sort_li).appendTo('.Stylelist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }
    $(".Merchantlist li").sort(sort_li).appendTo('.Merchantlist');
    function sort_li(a, b) {
        return ($(b).data('position')) < ($(a).data('position')) ? 1 : -1;
    }



}
function SelAllBuyer() {
    $(".CTBuyer").prop('checked', $(".CAllBuyer").prop('checked'));
    SelTreeChange();
}
function SelAllBrand() {
    $(".CTBrand").prop('checked', $(".CAllBrand").prop('checked'));
    SelTreeChange();
}
function SelAllStyle() {
    $(".CTStyle").prop('checked', $(".CAllStyle").prop('checked'));
    SelTreeChange();
}
function SelAllMerchant() {
    $(".CTMerchant").prop('checked', $(".CAllMerchant").prop('checked'));
    SelTreeChange();
}
