var URL = "OrderSketch.aspx";
var imageID;
$(document).ready(function () {
    Customizecode();

    BindDatatable();
    NanoEvent();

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


function OnLoadCallMethod(RefNo) {
    $("#HDirect").val(RefNo);
}

function BindDatatable() {

    $("#nanoGallery2").empty();
    // deleteCookie("SelStyleId");
    // var SelStyleId = getCookie("SelStyleId");
    // SelStyleId: JSON.stringify(SelStyleId)
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: {},
        dataType: "json",
        async: false,

        success: function (response) {
            var src1 = "";
            var TableSrc = "";
            var RowId = 1;
            imageID = 0;
            $.each(response.d, function () {
                //if (this.Pic != '')
                //    TableSrc = "<table style='width:100%;text-align:left' onclick='return UploadImag(" + this.StyleId + ");'>";
                //else
                    TableSrc = "<table style='width:100%;text-align:left' onclick='return UploadImag(" + this.StyleId + ");'>";
                TableSrc += "<tr><td style='width:100%;text-align:left'>Order No : ";
                TableSrc += this.key_Number + "</td>";
                TableSrc += "</tr>";

                TableSrc += "<tr><td style='width:100%;text-align:left'>Buyer : ";
                TableSrc += this.Buyer + "</td>";
                TableSrc += "</tr>";
                TableSrc += "<tr><td style='width:100%;text-align:left'>Brand : ";
                TableSrc += this.Brand + "</td>";
                TableSrc += "</tr>";


                TableSrc += "<tr><td style='width:100%;text-align:left'  onclick='UploadImag('/" + this.StyleId + "'/);'>Style : ";
                TableSrc += this.Style + "</td>";
                TableSrc += "</tr>";

                TableSrc += "<tr><td style='width:100%;text-align:left'>Order Date : ";
                TableSrc += this.Order_date + "</td>";
                TableSrc += "</tr>";

                TableSrc += "<tr><td style='width:100%;text-align:left'>Del. Date : ";
                TableSrc += this.ExFactDate + "</td>";
                TableSrc += "</tr>";


                TableSrc += "</table>";
                src1 += '<a href="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&OrderNo=' + this.key_Number + '&t=' + new Date().getTime() + '" data-ngthumb="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&OrderNo=' + this.key_Number + '&t=' + new Date().getTime() + '" data-ngdesc="' + TableSrc + '">' + this.key_Number + '</a>';


                if ($("#HDirect").val() == this.key_Number) {
                    imageID = RowId;
                }
                RowId++;
            });
            $("#nanoGallery2").append(src1);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function Customizecode() {
    BindMaterial();

    var text = "";
    var Values = "";
    $('.cType:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);;
    $("#txtBuyer").val(text);
    $('#txtBuyer').prop('title', text);
    $('#DDLMBuyer').prop('title', text);
    $("#DDLMBuyer").click(function () {
        $('#DDL_Buyer').slideDown('fast');
    });
    $("#txtBuyer").click(function () {
        $('#DDL_Buyer').slideDown('fast');
    });
    $("#DDLBuyer").mouseleave(function () {
        $('#DDL_Buyer').slideUp('fast');
    });

    var text = "";
    var Values = "";
    $('.cStyle:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);;
    $("#txtStyle").val(text);
    $('#txtStyle').prop('title', text);
    $('#DDLMStyle').prop('title', text);
    $("#DDLMStyle").click(function () {
        $('#DDL_Style').slideDown('fast');
    });
    $("#txtStyle").click(function () {
        $('#DDL_Style').slideDown('fast');
    });
    $("#DDLStyle").mouseleave(function () {
        $('#DDL_Style').slideUp('fast');
    });

    var text = "";
    var Values = "";
    $('.cFabric:checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);;
    $("#txtFabric").val(text);
    $('#txtFabric').prop('title', text);
    $('#DDLMFabric').prop('title', text);
    $("#DDLMFabric").click(function () {
        $('#DDL_Fabric').slideDown('fast');
    });
    $("#txtFabric").click(function () {
        $('#DDL_Fabric').slideDown('fast');
    });
    $("#DDLFabric").mouseleave(function () {
        $('#DDL_Fabric').slideUp('fast');
    });

    $('#TxtFromDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "01-Sep-2016");

    $('#TxtToDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");

    BindMaterial("DDLBuyer", 1, 'cBuyer', 'txtBuyer');
    BindMaterial("DDLStyle", 2, 'cStyle', 'txtStyle');
    BindMaterial("DDLFabric", 3, 'cFabric', 'txtFabric');

    $("#BtnExecute").click(function () {
        jQuery("#nanoGallery2").nanoGallery("destroy");
        BindDatatable();
        NanoEvent();

    });
}

function BindMaterial(Ctrl, CtrlIndex, classname, txtCtrl) {

    $("#" + Ctrl).empty();
    var Bindstr = "";
    var loop = 1;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDownControl",
        contentType: "application/json; charset=utf-8",
        data: { BindType: JSON.stringify(CtrlIndex) },
        dataType: "json",
        async: false,
        success: function (response) {
            //" + classname + ",this
            Bindstr = "<input id=" + Ctrl + loop + " onchange='CheckedAll(\"" + classname + "\",\"" + Ctrl + "\",\"" + txtCtrl + "\");' type='checkbox' />   Select All<br />";

            $.each(response.d, function () {
                loop += 1;
                Bindstr += "<input id=" + Ctrl + loop + " type='checkbox' value='" + this.DataId + "'  class='" + classname + "' onchange='ChangeItem(\"" + classname + "\",\"" + Ctrl + "\",\"" + txtCtrl + "\");' /> " + this.DataValue + "<br />";
            });

            $("#" + Ctrl).append(Bindstr);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function CheckedAll(ClassName, ctrl, txtCtrl) {

    if ($('#' + ctrl + '1').is(':checked')) {

        $("." + ClassName).prop("checked", true);
    }
    else {
        $("." + ClassName).prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.' + ClassName + ':checked').each(function () {

        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';
    });

    var NewValue = Values.substring(0, Values.length - 1);
    $("#" + txtCtrl).val(NewValue);
}
function ChangeItem(ClassName, ctrl, txtCtrl) {

    var Checkedref = $("." + ClassName + ":checked").length;

    var AllRefNo = $("." + ClassName).length;

    if (Checkedref == AllRefNo) {
        $('#' + ctrl + '1').prop("checked", true);
    }
    else {
        $('#' + ctrl + '1').prop("checked", false);
    }

    var text = "";
    var Values = "";
    $('.' + ClassName + ':checked').each(function () {
        text += $(this)[0].nextSibling.nodeValue.trim() + ',';
        Values += $(this).val() + ',';

    });
    var NewValue = Values.substring(0, Values.length - 1);;

    $("#" + txtCtrl).val(NewValue);



}

function NanoEvent() {

    jQuery("#nanoGallery2").nanoGallery({
        fnThumbnailInit: null,
        fnThumbnailHoverInit: null,
        fnThumbnailHoverResize: null,
        thumbnailWidth: 160, thumbnailHeight: 160,
        itemsBaseURL: 'demonstration',
        thumbnailHoverEffect: [{ 'name': 'scaleLabelOverImage', 'duration': 300 }, { 'name': 'borderLighter' }],
        colorScheme: 'clean',
        locationHash: true,
        thumbnailLabel: { display: true, position: 'overImageOnTop', align: 'center' },
        viewerDisplayLogo: true
    });
    
    if ($("#HDirect").val() != "" && imageID != 0) {
        // document.cookie = "SelStyleId=" + $("#HDirect").val() + "";
        window.open("OrderSketch.aspx?KEY_NUMBER=" + $("#HDirect").val() + "#nanogallery/nanoGallery2/0/" + imageID, "_Self");
        $("#HDirect").val("");
    }
}

function getCookie(cname) {
    var name = cname + "=";
    var ca = document.cookie.split(';');
    for (var i = 0; i < ca.length; i++) {
        var c = ca[i];
        while (c.charAt(0) == ' ') {
            c = c.substring(1);
        }
        if (c.indexOf(name) == 0) {
            return c.substring(name.length, c.length);
        }
    }
    return "";
}
function deleteCookie(c_name) {

    document.cookie = encodeURIComponent(c_name) + "=deleted; expires=" + new Date(0).toUTCString();
}
function UploadImag(CurrStyle) {

    BindGridStyleWise(CurrStyle, CurrStyle);
    //$("#TxtFileupload").trigger('click');

    //$("#TxtFileupload").change(function () {
    //    var fileUpload = $("#TxtFileupload").get(0);

    //    var file = fileUpload.files;
    //    var FileArr = new FormData();
    //    if (file.length != 0) {
    //        FileArr.append(file[0].name, file[0]);
    //        SaveImage(FileArr, CurrStyle);
    //    }

    //});
}
function BindGridStyleWise(StyleID, CStyle) {

    $("#DivStyle").dialog({
        // title: "Search Requisition Number",
        width: 1000,
        height: 300,
        resizable: false,
        modal: true,
        autoOpen: false,
        position: ['center', 'center'],
      
        //   show: 'blind',
        //  hide: 'blind',
    });
    $('#DivStyle').dialog('open');
    $('#DivStyle').parent().appendTo($("form:first"))

    $('#JqGridStyleWise').jqGrid('GridUnload')
    $("#JqGridStyleWise").jqGrid({
        url: URL + "/GridStyle",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {
            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { StyleID: StyleID, CustomStyle: CStyle },
        colNames: ['Premises', 'Key Number', 'Style',
            'Buyer/Marchent', 'Brand', 'Order Date', 'Ex-Fact Date', 'Order Qty', 'Shipped Qty', 'Shipped Status'],
        colModel: [                   
                        { name: 'Premises', index: 'Premises', align: 'left', width: 60, search: false, hidden: true },
                        { name: 'Key_NUmber', index: 'Key_NUmber', align: 'left', width: 70, search: false },
                        { name: 'StyleNO', index: 'StyleNO', align: 'left', width: 80, search: false },
                        { name: 'BuyerName', index: 'BuyerName', align: 'left', width: 120, search: false },
                        { name: 'BrandName', index: 'BrandName', align: 'left', width: 60, search: false },
                        { name: 'ORDER_DATE', index: 'ORDER_DATE', align: 'left', width: 80, search: false },
                        { name: 'FIRST_DELIVERY_DATE', index: 'FIRST_DELIVERY_DATE', align: 'right', width: 60, search: false },
                        { name: 'OrderQty', index: 'OrderQty', align: 'right', width: 60, search: false },
                        { name: 'ShippedQty', index: 'ShippedQty', align: 'right', width: 60, search: false },                        
                        { name: 'ShippedStatus', index: 'ShippedStatus', align: 'left', width: 60, search: false },
                        
        ],
        pager: '#JqGridStyleWisePagging',
        height: 180,
        width: 950,
        rowNum: 20,
        rowList: [30, 60, 90, 100, 130, 160, 190, 200],
        sortorder: 'desc',        
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        gridview: true,      
        jsonReader: {
            page: function (obj) { return 1; },
            total: function (obj) { return 1; },
            records: function (obj) { return obj.d.length; },
            root: function (obj) { return obj.d; },
            repeatitems: false,
        },
        loadComplete: function (data) {
          
        },



    });
    $("#JqGridStyleWise").jqGrid('filterToolbar', { autosearch: true, reloadAfterSubmit: false, stringResult: true, searchOnEnter: false, });
}
function SaveImage(FileArr, CurrStyle) {

    $.ajax({
        url: "../UploadDocument/Handler.ashx?Style=" + CurrStyle + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: FileArr,
        success: function (result) {
            //jQuery("#nanoGallery2").nanoGallery("destroy");
            //BindDatatable();
            window.open("OrderSketch.aspx", "_Self");

        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
