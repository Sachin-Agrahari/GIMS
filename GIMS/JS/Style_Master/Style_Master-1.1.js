var URL = "Style_Master.aspx";
var Pagedata = new FormData();
$(document).ready(function () {

    $(document).delegate("#DDLBuyer", "igcomboselectionchanged", function (evt, ui) {
        var BuyerId = GetSelectedValuefromDropDown('DDLBuyer');
        BindDropDown(1, 'DDLStyle', false, 200, 28, 350, 600, BuyerId);

    });
    $('#Img1').click(function () {
        $('#upload-image').trigger('click');
    });
    $('#Img2').click(function () {
        $('#upload-image1').trigger('click');
    });
    jQuery(function ($) {
        // var fileDiv = document.getElementById("upload");
        var fileInput = document.getElementById("upload-image");
        fileInput.addEventListener("change", function (e) {
            var files = this.files
            showThumbnail(files)
        }, false)

        var fileInput1 = document.getElementById("upload-image1");
        fileInput1.addEventListener("change", function (e) {
            var files = this.files
            showThumbnail1(files)
        }, false)

    });
    $('#BtnSave').click(function () {
        GetPageData();
    });
    $('#BtnSaveIEdata').click(function () {
        SaveIe_Data();
    });

    // imageZoom("Img1", "myresult");

});
function showThumbnail(files) {
    var image = document.getElementById("Img1");

    for (var i = 0; i < files.length; i++) {
        var file = files[i]
        var imageType = /image.*/
        if (!file.type.match(imageType)) {
            alert("Not an Image");
            continue;
        }

        //var image = document.createElement("img");
        // image.classList.add("")
        var thumbnail = document.getElementById("thumbnail");
        image.file = file;
        thumbnail.appendChild(image)

        var reader = new FileReader()
        reader.onload = (function (aImg) {
            return function (e) {
                aImg.src = e.target.result;
            };
        }(image))
        var ret = reader.readAsDataURL(file);
        var canvas = document.createElement("canvas");
        ctx = canvas.getContext("2d");
        image.onload = function () {
            ctx.drawImage(image, 100, 100)
        }
    }
}
function showThumbnail1(files) {

    var image1 = document.getElementById("Img2");

    for (var i = 0; i < files.length; i++) {
        var file = files[i]
        var imageType = /image.*/
        if (!file.type.match(imageType)) {
            alert("Not an Image");
            continue;
        }

        //var image = document.createElement("img");
        // image.classList.add("")
        var thumbnail = document.getElementById("thumbnail1");
        image1.file = file;
        thumbnail.appendChild(image1)

        var reader = new FileReader()
        reader.onload = (function (aImg) {
            return function (e) {
                aImg.src = e.target.result;
            };
        }(image1))
        var ret = reader.readAsDataURL(file);
        var canvas = document.createElement("canvas1");
        ctx = canvas.getContext("2d");
        image1.onload = function () {
            ctx.drawImage(image1, 100, 100)
        }
    }
}
function OnLoadCallEditMethod(LoginName, CompCode, FlagSMVGRid) {
    $('#HSMVPer').val(FlagSMVGRid);

    $('#HCompcode').val(CompCode);
    $('#HUserName').val(LoginName);

    $("#DDLStyle").igCombo({
        dataSource: null,
        width: 200,
        height: 28,
        dropDownWidth: 350,
        dropDownHeight: 600,
        textKey: "DataValue",
        valueKey: "DataId",
        virtualization: true,
        autoComplete: false,
        autoSelectFirstMatch: false,
        multiSelection: {
            enabled: false,
            showCheckboxes: false,
        },
    });

    BindGrid();
    BindDropDown(0, 'DDLBuyer', false, 200, 28, 350, 600, 0);
    BindDropDown(2, 'DvStyleCat', false, 156, 28, 350, 600, 0);
    BindDropDown(3, 'DvGroupName', false, 200, 28, 350, 600, 0);
    BindDropDown(4, 'DvSamplingMerchant', false, 200, 28, 350, 600, 0);
    BindDropDown(5, 'DvProductionMerchant', false, 200, 28, 350, 600, 0);


}
function BindGrid() {
    var CompCode = $('#HCompcode').val();

    $('#GrdStyleMaster').jqGrid('GridUnload');
    $("#GrdStyleMaster").jqGrid({
        url: URL + "/BindGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { CompCode: CompCode },
        colNames: ['Buyer', 'Style', 'Desc', '', '', '', '', '', '', '', '', '', '', '', '', '', ''],

        colModel: [
                    { name: 'Buyer', index: 'Buyer', align: 'Left', width: 200, search: true },
                    { name: 'STYLENO', index: 'STYLENO', align: 'Left', width: 200, search: true },
                    { name: 'Style_Desc', index: 'Style_Desc', align: 'Left', width: 200, search: true },
                    { name: 'LnkEdit', index: 'LnkEdit', align: 'center', width: 60, search: false, formatter: LnkEdit },
                    { name: 'LnkProcessFlow', index: 'LnkProcessFlow', align: 'center', width: 80, search: false, formatter: LnkProcessFlow },

                    { name: 'BuyerID', index: 'BuyerID', align: 'Left', width: 100, hidden: true },
                    { name: 'StyleID', index: 'StyleID', align: 'Left', width: 100, hidden: true },
                    { name: 'StyleAlias', index: 'StyleAlias', align: 'Left', width: 100, hidden: true },
                    { name: 'noOfDays', index: 'noOfDays', align: 'right', width: 60, hidden: true },
                    { name: 'ImageId', index: 'ImageId', align: 'right', width: 60, hidden: true },

                    { name: 'StyleAlias', index: 'StyleAlias', align: 'right', width: 60, hidden: true },
                    { name: 'GROUPSTYLE', index: 'GROUPSTYLE', align: 'right', width: 60, hidden: true },
                    { name: 'Category', index: 'Category', align: 'right', width: 60, hidden: true },
                    { name: 'Grpname', index: 'Grpname', align: 'right', width: 60, hidden: true },
                    { name: 'SMerchant', index: 'SMerchant', align: 'right', width: 60, hidden: true },
                    { name: 'ProdMerchant', index: 'ProdMerchant', align: 'right', width: 60, hidden: true },
                    { name: 'STDESIGN', index: 'STDESIGN', align: 'right', width: 60, hidden: true },

        ],
        pager: '#GrdStyleMasterPaging',
        rowNum: 19,
        rowList: [10, 19, 38, 60, 100, 500, 1000, 10000],
        loadonce: true,
        viewrecords: true,
        height: 445,
        width: "100%",
        ignoreCase: true,
        loadComplete: function () {

        },
        onSelectRow: function (ids, e) {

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
    });


    jQuery("#GrdStyleMaster").jqGrid('filterToolbar', { autosearch: true, stringResult: false, searchOnEnter: false, defaultSearch: "cn", });


}
function LnkEdit(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<a href="javascript:void(0);" onclick="OpenEdit(' + options.rowId + ');">Edit</a> ';

    return strRet;
}
function LnkProcessFlow(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<a href="javascript:void(0);" onclick="OpenProcessFlow(' + options.rowId + ');">Process Flow</a> ';

    return strRet;
}
function OpenEdit(RowId) {
    ROwHighLighted(RowId);

    ReBindEditDetail(RowId)
    $("#DvSMVEdit").data('SMVRowNo', RowId);
    $("#DvSMVEdit").dialog({
        autoOpen: true,
        modal: true,
        draggable: true,
        resizable: false,
        position: ['center', 'center'],
        height: 615,
        width: 600,
        title: "Edit Style"
    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "16px").css("font-family", "Calibri").css("font-weight", "bold");


    var FlagSMVGRid = $('#HSMVPer').val();
    if (FlagSMVGRid == 1) {
        $('#dvSMV').show();
    }

}
function OpenProcessFlow(RowId) {
    ROwHighLighted(RowId);

    var BuyerID = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'BuyerID');
    var StyleID = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'StyleID');


    var Buyer = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'Buyer');
    var STYLENO = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'STYLENO');

    var url = "../ProcessFlow/ProcessFlow.aspx?Buyer=" + BuyerID + "&Style=" + StyleID + "&BuyerName=" + Buyer + "&StyleNo=" + STYLENO + "";
    var myWindow = window.open(url, "", "width=550,height=630,left=400,top=100,resizable=0,scrollbars=1,status=no,toolbar=no,menubar=no,location=no,border=no");
}
function ROwHighLighted(RowId) {
    $('.ui-state-highlight').css('background', 'none');
    $('.ui-widget-content').css('background', 'white');
    $('.jqgrow ui-row-ltr').css('background', 'none');
    $('.ui-state-highlight').css('background', 'none');
    $('#GrdStyleMaster').find('#' + RowId).css('background', 'rgb(251, 236, 136) url(images/ui-bg_flat_55_fbec88_40x100.png) 50% 50% repeat-x');


}
function ReBindEditDetail(RowId) {
    var ImageId = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'ImageId');

    var BuyerID = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'BuyerID');
    var StyleID = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'StyleID');
    var Style_Desc = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'Style_Desc');
    var noOfDays = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'noOfDays');

    var StyleAlias = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'StyleAlias');
    var GROUPSTYLE = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'GROUPSTYLE');
    var Category = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'Category');
    var Grpname = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'Grpname');
    var SMerchant = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'SMerchant');
    var ProdMerchant = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'ProdMerchant');
    var STDESIGN = $('#GrdStyleMaster').jqGrid('getCell', RowId, 'STDESIGN');

    BindDropDown(1, 'DDLStyle', false, 200, 28, 350, 600, BuyerID);

    BindIEtargetGrid(RowId, StyleID);

    $('#DDLBuyer').igCombo('value', BuyerID);
    $('#DDLStyle').igCombo('value', StyleID);
    $('#TxtStyleDesc').val(Style_Desc);
    $('#TxtStyleDesign').val(STDESIGN);
    $('#TxtPCDDays').val(noOfDays);
    $('#TxtStyleAlias').val(StyleAlias);
    $('#DvStyleCat').igCombo('value', Category);
    $('#DvGroupName').igCombo('value', Grpname);
    $('#DvSamplingMerchant').igCombo('value', SMerchant);
    $('#DvProductionMerchant').igCombo('value', ProdMerchant);

    $('#upload-image').val("");
    $('#upload-image1').val("");
    $('#Img1').attr('src', "");
    $('#Img2').attr('src', "");

    var imgurl = "../../../ImageGenerator/getBOMimg.aspx?id=" + ImageId;
    var imgurl1 = "../../../ImageGenerator/getBOMimg2.aspx?id=" + ImageId;

    $('#Img1').attr('src', imgurl);
    $('#Img2').attr('src', imgurl1);

    $('#Img1').error(function () {
        $('#Img1').attr('src', '../../../images/NoImageAvailable.jpg');
    });
    $('#Img2').error(function () {
        $('#Img2').attr('src', '../../../images/NoImageAvailable.jpg');
    });

    var fileInput = document.getElementById("upload-image");
    var file = fileInput.files;

    var fileInput1 = document.getElementById("upload-image1");
    var file1 = fileInput1.files;

    // if (ImageId != "0") {

    var image = document.getElementById("Img1");
    var thumbnail = document.getElementById("thumbnail");
    image.file = file;
    thumbnail.appendChild(image);

    var reader = new FileReader();
    reader.onload = (function (aImg) {
        return function (e) {
            aImg.src = e.target.result;
        };
    }(image))


    var image1 = document.getElementById("Img2");
    var thumbnail1 = document.getElementById("thumbnail1");
    image1.file = file1;
    thumbnail1.appendChild(image1);

    var reader1 = new FileReader();
    reader1.onload = (function (aImg1) {
        return function (e) {
            aImg1.src = e.target.result;
        };
    }(image1))

    //}

}
function BindDropDown(Type, Ctrl, _CheckBox, _width, _height, _dropDownWidth, _dropDownHeight, BuyerId) {
    var _display = "display:none";
    if (_CheckBox) {
        _display = "";
    }

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDropDown",
        contentType: "application/json; charset=utf-8",
        data: {
            Type: JSON.stringify(Type), BuyerId: JSON.stringify(BuyerId)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var sou = response.d;

            $("#" + Ctrl).igCombo({
                dataSource: sou,
                width: _width,
                height: _height,
                dropDownWidth: _dropDownWidth,
                dropDownHeight: _dropDownHeight,
                textKey: "DataValue",
                valueKey: "DataId",
                virtualization: true,
                autoComplete: false,
                headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold; " + _display + "' ><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "<div>${DataValue}</div>",
                placeHolder: "Please select a Item",
                filterExprUrlKey: 'contains',
                highlightMatchesMode: "contains",
                filteringCondition: "contains",
                autoSelectFirstMatch: false,
                multiSelection: {
                    enabled: _CheckBox,
                    showCheckboxes: _CheckBox,
                },


            });


        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function GetSelectedValuefromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });

        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems.replace(/,\s*$/, "");;

}
function GetSelectedTextfromDropDown(Dropdown) {

    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId + ",";
            checkedText += items[index].data.DataValue.trim() + ",";
        });

        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedText.replace(/,\s*$/, "");;

}
function GetPageData() {

    Pagedata = new FormData();

    var GettingFileName = "";
    var fileUpload1 = $("#Img1").get(0);
    var files1 = fileUpload1.file;
    var Extn1 = "";

    if (typeof files1 !== 'undefined') {
        if (files1.name !== undefined) {

            Extn1 = files1.name.replace(/^.*\./, '');
            Extn1 = Extn1.toUpperCase();

            if (Extn1 === 'JPG' || Extn1 === 'JPEG') {

            }
            else {
                alert('File is not compatible ! select (jpg/jpeg) type of file.');
                return;
            }
            GettingFileName = "files1." + Extn1;
            Pagedata.append(GettingFileName, files1, "files1");
        }

    }
    var fileUpload2 = $("#Img2").get(0);
    var files2 = fileUpload2.file;
    if (typeof files2 !== 'undefined') {
        if (files2.name !== undefined) {

            var Extn2 = files2.name.replace(/^.*\./, '');
            Extn2 = Extn2.toUpperCase();
            if (Extn2 === 'JPG' || Extn2 === 'JPEG') {

            }
            else {
                alert('File is not compatible ! select (jpg/jpeg) type of file.');
                return;
            }
            GettingFileName = "files2." + Extn2;
            Pagedata.append(GettingFileName, files2, "files2");
        }
    }

    $SaveRecord();


}
function $SaveRecord() {


    var Buyer = GetSelectedValuefromDropDown('DDLBuyer');
    var Style = GetSelectedValuefromDropDown('DDLStyle');
    var StyleDesc = $('#TxtStyleDesc').val();
    var StyleDesign = $('#TxtStyleDesign').val();
    var StyleAlias = $('#TxtStyleAlias').val();
    var StyleCat = GetSelectedValuefromDropDown('DvStyleCat');
    var PCDDays = $('#TxtPCDDays').val();
    var GroupName = GetSelectedValuefromDropDown('DvGroupName');
    var SamplingMerchant = GetSelectedValuefromDropDown('DvSamplingMerchant');
    var ProductionMerchant = GetSelectedValuefromDropDown('DvProductionMerchant');

    $.ajax({
        url: "Style_MasterHandler.ashx?Buyer=" + Buyer + "&Style=" + Style + "&StyleDesc=" + StyleDesc +
            "&StyleDesign=" + StyleDesign + "&StyleAlias=" + StyleAlias + "&StyleCat=" + StyleCat + "&PCDDays=" + PCDDays +
            "&GroupName=" + GroupName + "&SamplingMerchant=" + SamplingMerchant + "&ProductionMerchant=" + ProductionMerchant + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: Pagedata,
        success: function (result) {
            Pagedata = new FormData();
            if (result > 0) {
                alert('Record Saved successfully ! ');
                window.location.reload();
            }
            else {
                alert('Some error occur to file attachment please try again !');
                return;
            }


        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function BindIEtargetGrid(RowId, StyleID) {

    $('#GrdIETarget').jqGrid('GridUnload');
    $("#GrdIETarget").jqGrid({
        url: URL + "/BindIEtargetGrid",
        mtype: 'POST',
        datatype: 'json',
        serializeGridData: function (getData) {

            return JSON.stringify(getData);
        },
        ajaxGridOptions: { contentType: "application/json" },
        postData: { Style: StyleID },
        colNames: ['Date', 'Qty UP To', 'IE Target', 'Add New', ' Delete Row', '', ''],
        colModel: [

                    { name: 'IEDate', index: 'IEDate', align: 'center', width: 60, formatter: TextIeDate },
                    { name: 'Qty_Up_to', index: 'Qty_Up_to', align: 'center', width: 80, formatter: TextQty_Up_To },
                    { name: 'IE_Target', index: 'IE_Target', align: 'center', width: 60, formatter: TextIE_Target },
                    { name: 'AddNew', index: 'AddNew', align: 'center', width: 60, formatter: ImgAddNew },
                    { name: 'DeleteRow', index: 'DeleteRow', align: 'center', width: 60, formatter: ImgDeleteROw },
                    { name: 'Rownumber', index: 'Rownumber', align: 'left', hidden: true },
                    { name: 'UniqueId', index: 'UniqueId', align: 'center', hidden: true },

        ],
        height: 150,
        width: 560,
        rowNum: 40000,
        rowList: [40, 80, 120, 300, 1000, 10000],
        sortorder: 'desc',
        emptyrecords: 'Record Not Found',
        viewrecords: true,
        loadonce: true,
        cmTemplate: { sortable: false },
        loadComplete: function () {

            $('.DateText').datepicker({
                dateFormat: 'dd-M-yy',
            });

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
    });

}
function TextIeDate(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtIEDate-' + options.rowId + '" value="' + rowObject.IEDate + '" class="DateText">';

    return strRet;
}
function TextQty_Up_To(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtQty_Up_To-' + options.rowId + '" value="' + rowObject.Qty_Up_to + '" class="NText" >';

    return strRet;
}
function TextIE_Target(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = '<input type="text" id="TxtIE_Target-' + options.rowId + '" value="' + rowObject.IE_Target + '" class="NText">';

    return strRet;
}
function ImgAddNew(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = ' <img src="../../../images/AddImange.jpg" id="ImgAddRow-' + options.rowId + '" alt="Add Row" class="GIcon" onclick="ReBindGrid(' + options.rowId + ',0);" />';
    return strRet;
}
function ImgDeleteROw(cellvalue, options, rowObject) {
    var strRet = '';
    strRet = ' <img src="../../../images/Delete.png" id="ImgAddRow-' + options.rowId + '" alt="Add Row" class="GIcon" onclick="ReBindGrid(' + options.rowId + ',1);" />';

    return strRet;
}
function ReBindGrid(RowNO, DelFlag) {

    var Reccount = 0;
    var mydata = GetDataForGrid(RowNO, DelFlag);
    jQuery("#GrdIETarget").jqGrid("clearGridData");

    for (var i = 0; i < mydata.length; i++) {
        Reccount += 1;
        jQuery("#GrdIETarget").jqGrid('addRowData', Reccount, mydata[i]);
    }
    $('.DateText').datepicker({
        dateFormat: 'dd-M-yy',
    });
}
function GetDataForGrid(CurrRowNO, DelFlag) {

    var GridJdata = new Array();
    var LastIndex = 0;
    var idDetails = jQuery("#GrdIETarget").getDataIDs();


    if (idDetails.length > 0) {

        for (var j = 0; j < idDetails.length; j++) {
            var RowNo = idDetails[j];
            if (DelFlag == 1 && CurrRowNO == RowNo) {
                continue;
            }

            var UniqueId = $('#GrdIETarget').jqGrid('getCell', RowNo, 'UniqueId');

            GridJdata[j] = {

                "IEDate": $('#TxtIEDate-' + RowNo).val()
                , "Qty_Up_to": $('#TxtQty_Up_To-' + RowNo).val()
                , "IE_Target": $('#TxtIE_Target-' + RowNo).val()
                 , "UniqueId": UniqueId
            }
        }
    }

    if (DelFlag == 0) {
        LastIndex = idDetails.length;
        GridJdata[LastIndex] = {
            "IEDate": ''
            , "Qty_Up_to": 0
             , "IE_Target": 0
                , "UniqueId": 0
        }
    }


    return GridJdata;

}
function SaveIe_Data() {
    var GridMaindata = GetDataForGrid(0, 1);
    var Style = GetSelectedValuefromDropDown('DDLStyle');
    var SMVRowNo = $("#DvSMVEdit").data('SMVRowNo');

    $.ajax({
        type: 'POST',
        url: URL + "/_SaveIEData",
        data: "{GridMaindata:" + JSON.stringify(GridMaindata) +
              ",Style:" + JSON.stringify(Style) +
             "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            var MainRet = parseInt(response.d);
            if (MainRet > 0) {
                alert('Record Saved Successfully !');
                BindIEtargetGrid(SMVRowNo, Style);

                return;
            }
            else {
                alert('Something wrong ,Please try again!');
            }
        },
        error: function (textStatus, errorThrown) {
            alertWithoutNotice('Something going wrong  !');
        }

    });
}
function imageZoom(imgID, resultID) {
    var img, lens, result, cx, cy;
    img = document.getElementById(imgID);
    result = document.getElementById(resultID);
    /* Create lens: */
    lens = document.createElement("DIV");
    lens.setAttribute("class", "img-zoom-lens");
    /* Insert lens: */
    img.parentElement.insertBefore(lens, img);
    /* Calculate the ratio between result DIV and lens: */
    cx = result.offsetWidth / lens.offsetWidth;
    cy = result.offsetHeight / lens.offsetHeight;
    /* Set background properties for the result DIV */
    result.style.backgroundImage = "url('" + img.src + "')";
    result.style.backgroundSize = (img.width * cx) + "px " + (img.height * cy) + "px";
    /* Execute a function when someone moves the cursor over the image, or the lens: */
    lens.addEventListener("mousemove", moveLens);
    img.addEventListener("mousemove", moveLens);
    /* And also for touch screens: */
    lens.addEventListener("touchmove", moveLens);
    img.addEventListener("touchmove", moveLens);
    function moveLens(e) {
        var pos, x, y;
        /* Prevent any other actions that may occur when moving over the image */
        e.preventDefault();
        /* Get the cursor's x and y positions: */
        pos = getCursorPos(e);
        /* Calculate the position of the lens: */
        x = pos.x - (lens.offsetWidth / 2);
        y = pos.y - (lens.offsetHeight / 2);
        /* Prevent the lens from being positioned outside the image: */
        if (x > img.width - lens.offsetWidth) { x = img.width - lens.offsetWidth; }
        if (x < 0) { x = 0; }
        if (y > img.height - lens.offsetHeight) { y = img.height - lens.offsetHeight; }
        if (y < 0) { y = 0; }
        /* Set the position of the lens: */
        lens.style.left = x + "px";
        lens.style.top = y + "px";
        /* Display what the lens "sees": */
        result.style.backgroundPosition = "-" + (x * cx) + "px -" + (y * cy) + "px";
    }
    function getCursorPos(e) {
        var a, x = 0, y = 0;
        e = e || window.event;
        /* Get the x and y positions of the image: */
        a = img.getBoundingClientRect();
        /* Calculate the cursor's x and y coordinates, relative to the image: */
        x = e.pageX - a.left;
        y = e.pageY - a.top;
        /* Consider any page scrolling: */
        x = x - window.pageXOffset;
        y = y - window.pageYOffset;
        return { x: x, y: y };
    }
}
function CheckedAllItems(Ctrl, CtrlDDL) {
    if ($(Ctrl).prop('checked')) {
        $("#" + CtrlDDL).igCombo("selectAll");
    }
    else {
        $("#" + CtrlDDL).igCombo("deselectAll");
    }
}