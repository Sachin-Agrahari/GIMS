var URL = "UploadDocNew.aspx";
$(document).ready(function () {

    BindDatatable();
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
    $("#btnadd").click(function () {

        var DDlDocType = $("#DllDocType").find("option:selected").val();
        if (DDlDocType == 0) {
            alert("Please Select Document Type")
            return;

        };
        var title = $('input[name=email]').val();
        if (title == 0) {
            alert("Please Enter title")
            return;
        };
        Insertdata();

        //  $("#Appdiv").load(location.href + " #Appdiv");

        $("#InsertTable").hide();
        $("#btnaddmore").show();
        $("#btnadd").show();

    });
    $("#btnupdate").click(function () {

        var DDlDocType = $("#DllDocType").find("option:selected").val();
        if (DDlDocType == 0) {
            alert("Please Select Document Type")
            return;

        };
        var title = $('input[name=email]').val();
        if (title == 0) {
            alert("Please Enter title")
            return;
        };
        Insertdata()
        $("#InsertTable").hide();
    });
    BindDocType();

});
function OnLoadCallEditMethod(KeyNo, StyleNo, MatType, MID, PrintID, ColorID, QualityID, AccType, Size, Prccess, StyleName) {

    $("#DllStyle").text(StyleNo);
    $("#DllKeynumber").text(KeyNo);
    $("#LblStyle").text(StyleName);

    $("#HMatType").val(MatType)
    $("#HMID").val(MID)
    $("#HPrintID ").val(PrintID)
    $("#HColorID ").val(ColorID)
    $("#HQualityID").val(QualityID)
    $("#HAccType ").val(AccType)
    $("#HSize  ").val(Size)
    $("#HPrccess  ").val(Prccess)

    if (MatType == "") {

        $("#StyleSpecepic").hide();
    } else {

        $("#StyleSpecepic").show();

    }

}
function Insertdata() {


    var StyleID = $("#DllStyle").text();
    var Keynumber = $("#DllKeynumber").text();
    var DDlDocType = $("#DllDocType").find("option:selected").text();
    var title = $('#txttitle').val();
    var fileUpload = $("#txtfileupload").val();
    var upload = fileUpload;
    var ID_ = $("#Htxtid").val();

    var upload = fileUpload.split('.');
    var upload1 = upload[1];


    var JMatType = $("#HMatType").val()
    var JMID = $("#HMID").val()
    var JPrintID = $("#HPrintID").val()
    var JColorID = $("#HColorID").val()
    var JQualityID = $("#HQualityID").val()
    var JAccType = $("#HAccType").val()
    var JSize = $("#HSize").val()
    var JPrccess = $("#HPrccess").val()

    var JStyleSpefic = "";

    var check = $("#chkStyleSpecifc").prop('checked') == true;
    if (check == true) {

        JStyleSpefic = 1;

    } else {

        JStyleSpefic = 0;
    }

    $.ajax({

        type: 'POST',
        contentType: 'application/json; charset=utf-8',
        url: URL + "/InesrtMainData",
        data: "{'StyleID':'" + StyleID + "','Keynumber':'" + Keynumber + "','DocumntType':'" + DDlDocType + "','title':'" + title + "','UploadFile':'" + upload1 + "','ID':'"
            + ID_ + "','MatType':'" + JMatType + "','MID':'" + JMID + "','PrintID':'" + JPrintID + "','ColorID':'" + JColorID + "','QualityID':'" + JQualityID
            + "','AccType':'" + JAccType + "','Size':'" + JSize + "','Prccess':'" + JPrccess + "' ,'StyleSpefic':'" + JStyleSpefic + "'}",
        async: false,
        success: function (response) {

            alert("Record saved successfully");
            UploadFile();
            $('#txttitle').val('');
            $('#txtfileupload').val('');
            BindDatatable();
        },
        error: function () {

            alert("some problem in saving data");
        }
    });
}
function BindDatatable() {

    var JStyleID = $("#DllStyle").text();
    var JKey_number = $("#DllKeynumber").text();

    var JMatType = $("#HMatType").val()
    var JMID = $("#HMID").val()
    var JPrintID = $("#HPrintID ").val()
    var JColorID = $("#HColorID ").val()
    var JQualityID = $("#HQualityID").val()
    var JAccType = $("#HAccType ").val()
    var JSize = $("#HSize  ").val()
    var JPrccess = $("#HPrccess  ").val()


    $('#Appdiv').find('div').remove();


    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        //  data: "{'Key_number':'" + JKey_number + "','StyleID':'" + JStyleID + "'}",
        data: {
            Key_number: JSON.stringify(JKey_number), StyleID: JSON.stringify(JStyleID), MatType: JSON.stringify(JMatType), MID: JSON.stringify(JMID)
            , PrintID: JSON.stringify(JPrintID), ColorID: JSON.stringify(JColorID), QualityID: JSON.stringify(JQualityID), AccType: JSON.stringify(JAccType)
            , Size: JSON.stringify(JSize), Prccess: JSON.stringify(JPrccess),
        },
        dataType: "json",
        async: false,

        success: function (response) {
            var id = 0;
            var ApdStr = 0;
            var CHkDuP = "";
            $.each(response.d, function () {

                id++;
                ApdStr = ""
                if (CHkDuP != this.DocumentType) {
                    ApdStr = "<div class='Row'><div class='Cell'><label style='width:268px'><H4 class='box-title' id='lblDoctype_" + id + "'>" + this.DocumentType + "</H4></label></div></div>"
                    CHkDuP = this.DocumentType
                }

                ApdStr += " <div class='Row'> "
                ApdStr += "     <div class='titleP CellDetail CellDetailP_W'><label id='lbltitle_" + id + "'>" + this.DocumentTitle + "</label></div> "
                ApdStr += "     <div class='CellDetail FileRightPaD'> <a href='Uploadfile/" + this.DocPath + "' target='_blank'  id='upload_" + id + "' onclick='Uploadlink(" + id + ")'>" + this.DocPath + "</a></div> "
                ApdStr += "     <div class='CellDetail FileRightPaD' > <a href='#' onclick='Editi(" + id + ")'>Edit<input type='hidden' id='ID_" + id + "' value='" + this.ID + "'/></a></p></div>"
                ApdStr += " </div>"

                $('#Appdiv').append(ApdStr);
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}
function Editi(id) {

    var lbltitle = $("#lbltitle_" + id + "").text();

    var lblDoctype = $("#lblDoctype_" + id + "").text();

    var ID_ = $("#ID_" + id + "").val();

    $("#Htxtid").val(ID_);

    $("#txttitle").val(lbltitle);

    $("#DllDocType").val(lblDoctype).attr("selected", "selected");

    $("#InsertTable").show();
    $("#btnupdate").show();
    $("#btnadd").hide();
}
function UpdateData() {


    var StyleID = $("#DllStyle").text();
    var Keynumber = $("#DllKeynumber").text();

    var DDlDocType = $("#DllDocType").find("option:selected").text();
    var title = $('#txttitle').val();
    var ID_ = $("#Htxtid").val();
    var files = $("#txtfileupload").get(0).files;
    var upload = files[0].name;


    $.ajax({

        type: 'POST',
        contentType: 'application/json; charset=utf-8',

        url: URL + "/Update",
        data: "{'StyleID':'" + StyleID + "','Keynumber':'" + Keynumber + "','DocumntType':'" + DDlDocType + "','title':'" + title + "','UploadFile':'" + upload + "','ID':'" + ID_ + "'}",
        async: false,
        success: function (response) {
            alert("Record saved successfully");
            UploadFile();
            $('#txttitle').val('');
            $('#txtfileupload').val('');
            BindDatatable();

        },
        error: function () {

            alert("some problem in saving data");
        }
    });
}
function UploadFile() {
    var fileUpload = $("#txtfileupload").get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);
    var ID_ = $("#Htxtid").val();

    $.ajax({
        url: "Handler.ashx?id=" + ID_ + "",
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            // alert(result);
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}
function BindDocType() {

    $('#DllDocType').find('option').remove();
    $.ajax(
    {

        type: "GET",
        url: URL + "/BindDocumentType",
        contentType: "application/json; charset=utf-8",
        async: false,
        data: {},
        dataType: "json",
        success: function (response) {
            $('#DllDocType').append($("<option></option>").attr("value", "0").text("-Select-"));
            $.each(response.d, function () {
                $('#DllDocType').append($("<option></option>").attr("value", this.NAMEID).text(this.NAME));
            });
        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

