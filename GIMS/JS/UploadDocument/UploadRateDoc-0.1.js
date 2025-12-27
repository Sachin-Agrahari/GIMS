var URL = "UploadRateDoc.aspx";

$(document).ready(function () {

    $('#txttitle').val('');
    $('#txtfileupload').val('');
    $("#btnupdate").hide();
    $("#btnaddmore").click(function () {
        $("#InsertTable").show();
        $("#btnadd").show();
        $("#btnupdate").hide();
        $("#txttitle").val('');
        //
    })

    $('#DllDocType').change(function () {
        ChangeDocType();
    })

    $("#btnadd").click(function () {
        var DllVendor = $("#DllVendor").find("option:selected").val();
        if (DllVendor == 0) {
            alert("Please Select Vendor")
            return;
        };
        var Rate = $('#txtRate').val();
        if (Rate == '') {
            alert("Please Enter Rate")
            return;
        };
        Insertdata();

        $("#InsertTable").hide();
        $("#btnaddmore").show();
        $("#btnadd").show();
    });

    $("#btnupdate").click(function () {

        var DllVendor = $("#DllVendor").find("option:selected").val();
        if (DllVendor == 0) {
            alert("Please Select Vendor")
            return;
        };
        var Rate = $('#txtRate').val();
        if (Rate == '') {
            alert("Please Enter Rate")
            return;
        };
        UpdateData()
        $("#InsertTable").hide();
    });


});

function ChangeDocType() {
    var DDlDocType = $("#DllDocType").find("option:selected").val();
    if (DDlDocType == 6) {
        $("#lblTitle").text("Po No.");
    }
    else
        $("#lblTitle").text("Title:");
}

function BindVendor() {

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindVendor",
        contentType: "application/json; charset=utf-8",

        dataType: "json",
        success: function (response) {
            var DataSource = response.d;
            ///    var idDetails = jQuery("#GridOrderStatus").getDataIDs();


            $(".Vendor").igCombo({
                dataSource: DataSource,
                width: 150,
                height: 28,
                dropDownWidth: 250,
                dropDownHeight: 300,
                textKey: "DataValue",
                valueKey: "DataId",
                filteringType: "local",
                filteringCondition: "contains",
                highlightMatchesMode: "contains",
                placeHolder: "Please select Wash Type",
                dropDownOrientation: "bottom",
                // headerTemplate: "<div class='dropDownHeaderFooter'><label style='font-weight: bold;'><input type='checkbox' id='ChkDDlCheckAll' onchange='CheckedAllItems(this,\"" + Ctrl + "\");' /> Select All</label></div>",
                footerTemplate: "<div class='dropDownHeaderFooter'>Items Count: {0} / {3}</div>",
                itemTemplate: "{{if ${DataValue} == '' }}&nbsp;{{else}}${DataValue}{{/if}}",
                multiSelection: {
                    enabled: false,
                    showCheckboxes: false,
                },

            });

            //$(document).delegate(".Vendor", "igcomboselectionchanged", function (evt, ui) {
            //    var ctl = evt.currentTarget.id.toString().split("-");
            //    ValiDateCellQty(ctl[1]);
            //});

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });

}

function OnLoadCallEditMethod(RequestId, LoginUser, MatType) {
    $("#HMatType").val(MatType);
    $("#HRequestId").val(RequestId);
    BindVendor();
    BindDatatable();
    //$("#DllStyle").text(StyleNo);

    //$("#DllKeynumber").text(KeyNo);
    //$("#LblStyle").text(StyleName);

    $("#HLoginUser").val(LoginUser);
    //$("#HFillter").val(Fillter);

    //$("#HMatType").val(MatType);
    //$("#HMID").val(MID);
    //$("#HPrintID ").val(PrintID);
    //$("#HColorID ").val(ColorID);
    //$("#HQualityID").val(QualityID);
    //$("#HAccType ").val(AccType);
    //$("#HSize  ").val(Size);
    //$("#HPrccess  ").val(Prccess);

    //if (MatType == "") {
    //    $("#StyleSpecepic").hide();
    //} else {
    //    $("#StyleSpecepic").show();
    //}

}

function GetSelectedItemfromDropDownSingle(Dropdown) {
    var items = $("#" + Dropdown).igCombo('selectedItems');

    var checkedItems = "";
    var checkedText = "";
    if (items != null) {
        $.each(items, function (index) {
            checkedItems += items[index].data.DataId;
            checkedText += items[index].data.DataValue.trim();
        });
        $("#" + Dropdown).attr('title', checkedText);
    }
    return checkedItems;
}

function Insertdata() {

    var Vendor = GetSelectedItemfromDropDownSingle('DllVendor');;
    var Rate = $('#txtRate').val();
    var fileUpload = $("#txtfileupload").val();
    var upload = fileUpload;
    var ID_ = $("#Htxtid").val();
    var MatType = $("#HMatType").val();
     
    if ($("#txtfileupload").get(0).files.length == 0) {
        alert("Attach Document");
        return;
    }


    var upload = fileUpload.split('.');
    var upload1 = upload[1];

    var RequestId = $("#HRequestId").val();
    var LoginUser = $("#HLoginUser").val();
    var Remark = $("#txtRemark").val();

    var UOM = 0;

    $.ajax({
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: URL + "/InsertMainData",
        data: "{'RequestId':'" + RequestId + "','Vendor':'" + Vendor + "','Rate':'" + Rate
            + "','UOM':'" + UOM + "','UploadFile':'" + upload1 + "','LoginUser':'" + LoginUser
            + "',Remark:'" + Remark + "',MatType:'" + MatType + "'}",
        async: false,
        success: function (response) {

            if (response.d == "0")
                alert("Try after some time.");
            else {
                alert("Record saved successfully");
                UploadFile(response.d);
                // $('#txttitle').val('');
                //  $('#txtfileupload').val('');
                BindDatatable();
            }

        },
        error: function () {
            alert("some problem in saving data");
        }
    });

}

function BindDatatable() {

    var RequestId = $("#HRequestId").val();
    var MatType = $("#HMatType").val();
    //  $('#Appdiv').find('div').remove();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        //  data: "{'Key_number':'" + JKey_number + "','StyleID':'" + JStyleID + "'}",
        data: {
            RequestId: JSON.stringify(RequestId), MatType: JSON.stringify(MatType)
        },
        dataType: "json",
        async: false,
        success: function (response) {
            var id = 0;
            var ApdStr = 0;
            var Item = "";
            $('#tblData').empty();
            ApdStr = " <tr class='Heading'> ";
            // ApdStr += " <td></td> ";
            ApdStr += "     <td>Vendor  </td> ";
            ApdStr += "     <td style='width: 80px;'>  Rate   </td>  ";
            ApdStr += "     <td style='width: 70px;'>UOM </td>  ";
            ApdStr += "     <td>Remark </td>  ";
            ApdStr += "     <td>Upload Document  </td>  ";
            ApdStr += "     <td>Edit </td>  ";
            ApdStr += " </tr>  ";

            $.each(response.d, function () {

                $("#DllKeynumber").text(this.Key_number);
                $("#LblStyle").text(this.Styleno);
                $("#lblUOM").text(this.UOM);
                $("#txtOrderQty").text(this.OrderQty);
                $("#lblDoctype").text(this.Item);
                id++;
                //  ApdStr = ""
                if (Item != this.Item) {
                    // ApdStr = "<div class='Row'><div class='Cell'><label style='width:268px'><H4 class='box-title' id='lblDoctype_" + id + "'>" + this.Item + "</H4></label></div></div>"
                    Item = this.Item
                }

                if (this.rate != '0' && this.rate != '') {
                    //if (id == 1) {
                    //    ApdStr += " <div class='Row'> "
                    //    ApdStr += "     <div class='titleP CellDetail CellDetailP_W'> Vendor </div> "
                    //    ApdStr += "     <div class='titleP CellDetail CellDetailP_W'> Rate  </div> "
                    //    ApdStr += "     <div class='titleP CellDetail CellDetailP_W'> UOM   </div> "
                    //    ApdStr += "     <div class='CellDetail FileRightPaD'> Document </div> "
                    //    ApdStr += "     <div class='CellDetail FileRightPaD' > Edit </div>"
                    //    ApdStr += "     <div class='CellDetail FileRightPaD'> Remark </div> "
                    //    ApdStr += " </div>"
                    //}

                    //ApdStr += " <div class='Row'> "
                    //ApdStr += "     <div class='titleP CellDetail CellDetailP_W'><label id='lblVendor_" + id + "'>" + this.VendorName + "</label> <input id='hdVendor_" + id + "' type='hidden' value='" + this.Vendor + "' /> </div> "
                    //ApdStr += "     <div class='titleP CellDetail CellDetailP_W'><label id='lblrate_" + id + "'>" + this.rate + "</label>   </div> "
                    //ApdStr += "     <div class='titleP CellDetail CellDetailP_W'><label id='lblUOM_" + id + "'>" + this.UOM + "</label>   </div> "
                    //ApdStr += "     <div class='CellDetail FileRightPaD'> <a href='Uploadfile/" + this.Key_number + "/" + this.DocPath + "' target='_blank'  id='upload_" + id + "' onclick='Uploadlink(" + id + ")'>" + this.DocPath + "</a></div> "
                    //ApdStr += "     <div class='CellDetail FileRightPaD' > <a href='#' onclick='Edit(" + id + "," + this.DocumentTypeID + ")'>Edit<input type='hidden' id='ID_" + id + "' value='" + this.ID + "'/></a></p></div>"
                    //ApdStr += "     <div class='CellDetail FileRightPaD'> <label  id='txtRemark_" + id + "' >" + this.Remark + "</label></div> "
                    //ApdStr += " </div>"

                    ApdStr += " <tr class='Row'> "
                    // ApdStr += "     <td></td> ";
                    ApdStr += "     <td class='CellDetail '><label id='lblVendor_" + id + "'>" + this.VendorName + "</label> <input id='hdVendor_" + id + "' type='hidden' value='" + this.Vendor + "' /> </td> "
                    ApdStr += "     <td class='CellDetail '><label id='lblrate_" + id + "'>" + this.rate + "</label>   </td> "
                    ApdStr += "     <td class='CellDetail '><label id='lblUOM_" + id + "'>" + this.UOM + "</label>   </td> "
                    ApdStr += "     <td class='CellDetail '> <label  id='txtRemark_" + id + "' >" + this.Remark + "</label></td> "
                    ApdStr += "     <td class='CellDetail '> <a href='/GIMS_DOCUMENTS/ItemRate/" + this.DocPath + "' target='_blank'  id='upload_" + id + "' onclick='Uploadlink(" + id + ")'>" + this.DocPath + "</a></td> "

                    ApdStr += "     <td class='CellDetail ' > <a href='#' onclick='Edit(" + id + "," + this.DocumentTypeID + ")'>Edit<input type='hidden' id='ID_" + id + "' value='" + this.ID + "'/></a></p></td>"

                    ApdStr += " </tr>"

                }
            });

            $('#tblData').append(ApdStr);
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function Edit(id, DocumentTypeID) {

    var rate = $("#lblrate_" + id + "").text();
    var Vendor = $("#hdVendor_" + id + "").val();

    // var lblDoctype = $("#lblDoctype_" + id + "").text();
    var Remark = $("#txtRemark_" + id + "").text();

    var ID_ = $("#ID_" + id + "").val();

    $("#Htxtid").val(ID_);

    $("#txtRate").val(rate);
    $("#txtRemark").val(Remark);
    $("#DllVendor").igCombo("value", Vendor);

    $("#InsertTable").show();
    $("#btnupdate").show();
    $("#btnadd").hide();

}

function UpdateData() {

    var Vendor = GetSelectedItemfromDropDownSingle('DllVendor');;
    var Rate = $('#txtRate').val();
    var fileUpload = $("#txtfileupload").val();
    var upload = fileUpload;
    var ID_ = $("#Htxtid").val();
     

    if ($("#txtfileupload").get(0).files.length == 0) {
        alert("Attach Document");
        return;
    }

    var MatType = $("#HMatType").val();
    var upload = fileUpload.split('.');
    var upload1 = upload[1];

    var RequestId = $("#HRequestId").val();
    var LoginUser = $("#HLoginUser").val();
    var Remark = $("#txtRemark").val();
    var UOM = 0;

    $.ajax({
        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: URL + "/Update",
        data: "{'RequestId':'" + RequestId + "','id':'" + ID_ + "','Vendor':'" + Vendor + "','Rate':'" + Rate + "','UOM':'" + UOM
            + "','UploadFile':'" + upload1 + "','LoginUser':'" + LoginUser + "',Remark:'" + Remark + "',MatType:'" + MatType + "'}",
        //data: "{'StyleID':'" + StyleID + "','Keynumber':'" + Keynumber + "','DocumntType':'" + DDlDocType + "','title':'" + title
        //    + "','UploadFile':'" + upload + "','ID':'" + ID_ + "'}",
        async: false,
        success: function (response) {
            alert("Record saved successfully");
            BindDatatable()
            UploadFile(ID_);
            //  $('#txttitle').val('');
            // $('#txtfileupload').val('');
        },
        error: function () {
            alert("some problem in saving data");
        }
    });

}

function UploadFile(ID) {
    var RequestId = $("#HRequestId").val();
    var fileUpload = $("#txtfileupload").get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);
    //var ID_ = $("#Htxtid").val();

    $.ajax({
        url: "Handler.ashx?id=" + ID + "&RequestId=" + RequestId,
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            // alert(result);
            BindDatatable();
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}


