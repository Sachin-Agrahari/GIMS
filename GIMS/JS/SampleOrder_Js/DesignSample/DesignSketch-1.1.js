var URL = "Default.aspx";
var imageID;
$(document).ready(function () {
    Customizecode();
    BindDatatable();
    NanoEvent();
});
function OnLoadCallMethod(RefNo) {  
    $("#HDirect").val(RefNo);

}
function BindDatatable() {

    var AllrefNos=  window.opener.document.getElementById("HAllViewKeyCompcode").value;
  
    $("#nanoGallery2").empty();
    var FDate = $("#TxtFromDate").val();
    var TDate = $("#TxtToDate").val();
    var Buyers = $("#txtBuyer").val();
    var Styles = $("#txtStyle").val();
    var Fabrics = $("#txtFabric").val();
    var UniversalSearch = $("#TxtUniversalSearch").val();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: { FDate: JSON.stringify(FDate), TDate: JSON.stringify(TDate), Buyers: JSON.stringify(Buyers), Styles: JSON.stringify(Styles), Fabrics: JSON.stringify(Fabrics), UniversalSearch: JSON.stringify(UniversalSearch), AllrefNos: JSON.stringify(AllrefNos) },
        dataType: "json",
        async: false,

        success: function (response) {
            var src1 = "";
            var TableSrc = "";
            var RowId = 1;
            imageID = 0;
            $.each(response.d, function () {

                if (this.Pic1 != '') {
                    TableSrc = "<table style='width:100%;text-align:left'>";

                    TableSrc += "<tr><td style='width:100%;text-align:left'>Buyer : ";
                    TableSrc += this.Buyer + "</td>";
                    TableSrc += "</tr>";

                    TableSrc += "<tr><td style='width:100%;text-align:left'>Style : ";
                    TableSrc += this.Style + "</td>";
                    TableSrc += "</tr>";

                    TableSrc += "<tr><td style='width:100%;text-align:left'>Desc : ";
                    TableSrc += this.DescName + " </td>";
                    TableSrc += "</tr>";

                    TableSrc += "<tr><td style='width:100%;text-align:left'>Fabric : ";
                    TableSrc += this.Fabric + "</td>";
                    TableSrc += "</tr>";

                    TableSrc += "<tr><td style='width:100%;text-align:left;min-width:80px'>Purchased By : ";
                    TableSrc += this.PurchaseBy + "</td>";
                    TableSrc += "</tr>";

                    TableSrc += "</table>";
                    src1 += '<a href="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1&t=' + new Date().getTime() + '" data-ngthumb="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1&t=' + new Date().getTime() + '" data-ngdesc="' + TableSrc + '">' + this.Ref_no + '</a>';
                    if ($("#HDirect").val() == this.Ref_no) {
                        imageID = RowId;
                    }
                    RowId++;
                }

                //if (this.Pic2 != '') {
                //    TableSrc = "<table style='width:100px;text-align:left'>";

                //    TableSrc += "<tr><td style='width:100px;text-align:left'>Buyer</td>";
                //    TableSrc += "<td>" + this.Buyer + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:100px;text-align:left'>Brand</td>";
                //    TableSrc += "<td>" + this.Style + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:100px;text-align:left'>Desc</td>";
                //    TableSrc += "<td>" + this.DescName + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:100px;text-align:left'>Fabric</td>";
                //    TableSrc += "<td>" + this.Fabric + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:100px;text-align:left'>Purchase By</td>";
                //    TableSrc += "<td>" + this.PurchaseBy + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "</table>";
                //    src1 += '<a href="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=2&t=' + new Date().getTime() + '" data-ngthumb="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=2&t=' + new Date().getTime() + '" data-ngdesc="' + TableSrc + '">' + this.Ref_no + '</a>';
                //}

                //if (this.Pic3 != '') {
                //    TableSrc = "<table>";

                //    TableSrc += "<tr><td style='width:120px;text-align:left'>Buyer</td>";
                //    TableSrc += "<td>" + this.Buyer + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:120px;text-align:left'>Brand</td>";
                //    TableSrc += "<td>" + this.Style + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:120px;text-align:left'>Desc</td>";
                //    TableSrc += "<td>" + this.DescName + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:120px;text-align:left'>Fabric</td>";
                //    TableSrc += "<td>" + this.Fabric + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "<tr><td style='width:120px;text-align:left'>Purchase By</td>";
                //    TableSrc += "<td>" + this.PurchaseBy + "</td>";
                //    TableSrc += "</tr>";

                //    TableSrc += "</table>";
                //    src1 += '<a href="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=3&t=' + new Date().getTime() + '" data-ngthumb="../../UploadDocument/ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=3&t=' + new Date().getTime() + '" data-ngdesc="' + TableSrc + '">' + this.Ref_no + '</a>';
                //}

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
        window.open("Default.aspx?Ref_No=" + $("#HDirect").val() + "#nanogallery/nanoGallery2/0/" + imageID, "_Self");  
        $("#HDirect").val("");
    }

}
