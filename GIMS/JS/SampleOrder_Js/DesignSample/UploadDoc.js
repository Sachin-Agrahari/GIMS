var URL = "UploadDocNew.aspx";
$(document).ready(function () {


    $("#btnupdate").hide();
    $("#btnaddmore").click(function () {
        $("#InsertTable").show();
        $("#btnadd").show();
        $("#btnupdate").hide();
        $("#txttitle").val('');

    })

    $("#btnadd").click(function () {
        UploadFile();
    });

});
function OnLoadCallEditMethod(RefNo) {

    $("#HRefNo").val(RefNo);

    BindDatatable(RefNo);

}
function BindDatatable(RefNo) {

    $('#Appdiv').find('div').remove();

    $.ajax(
    {
        type: "GET",
        url: URL + "/BindDatatable",
        contentType: "application/json; charset=utf-8",
        data: { Refno: JSON.stringify(RefNo) },
        dataType: "json",
        async: false,

        success: function (response) {
            var src1 = "";
            var src2 = "";
            var RowId = 1;
            $.each(response.d, function () {
                if (this.Pic1 == '') {
                    $("#LblRefNo").text(this.Ref_no);
                    $("#txtfileupload1").show();
                    $("#txtfileupload2").hide();
                    $("#txtfileupload3").hide();
                    src2 = '<img id="GetImge2' + RowId + '" src="ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=2"  style="width:200px;height:200px"  ondblclick="UploadImag(2,this);" />';
                    $("#IdPic2").append(src2);

                    src3 = '<img id="GetImg3' + RowId + '" src="ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=3"  style="width:200px;height:200px"   ondblclick="UploadImag(3,this);" />';
                    $("#IdPic3").append(src3);

                }

               else if (this.Pic2 == '') {
                    $("#LblRefNo").text(this.Ref_no);
                    $("#txtfileupload2").show();          
                    $("#txtfileupload1").hide();    
                    $("#txtfileupload3").hide();
                    src1 = '<img id="GetImge1' + RowId + '" src="ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1"  style="width:200px;height:200px"  ondblclick="UploadImag(1,this);"  />';
                    $("#IdPic1").append(src1);


                    src3 = '<img id="GetImg3' + RowId + '" src="ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=3"  style="width:200px;height:200px"   ondblclick="UploadImag(3,this);" />';
                    $("#IdPic3").append(src3);
                }

               else if (this.Pic3 == '') {
                    $("#LblRefNo").text(this.Ref_no);                
                    $("#txtfileupload3").show();             
                    $("#txtfileupload1").hide();
                    $("#txtfileupload2").hide();
                

                    src1 = '<img id="GetImge1' + RowId + '" src="ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=1"  style="width:200px;height:200px"  ondblclick="UploadImag(1,this);"  />';
                    $("#IdPic1").append(src1);

                    src2 = '<img id="GetImge2' + RowId + '" src="ImageHanderView.ashx?Tbid=' + this.Id + '&RefNo=' + this.Ref_no + '&PicNo=2"  style="width:200px;height:200px"  ondblclick="UploadImag(2,this);" />';
                    $("#IdPic2").append(src2);
                
                }
            });

        },
        failure: function (errMsg) {
            $('#errorMessage').text(errMsg);
        }
    });
}

function UploadFile() {
    var fileUpload1 = $("#txtfileupload1").get(0);
    var files1 = fileUpload1.files;

    var fileUpload2 = $("#txtfileupload2").get(0);
    var files2 = fileUpload2.files;

    var fileUpload3 = $("#txtfileupload3").get(0);
    var files3 = fileUpload3.files;


    var test = new FormData();

    if (files1.length != 0) {
        test.append(files1[0].name, files1[0]);
    }

    if (files2.length != 0) {
        test.append(files2[0].name, files2[0]);
    }
    if (files3.length != 0) {
        test.append(files3[0].name, files3[0]);
    }

    var RefNo = $("#HRefNo").val();


    $.ajax({
        url: "Handler.ashx?RefNo=" + RefNo + "",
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

function UploadImag(PicNo, Ctrl) {
    if (PicNo == 1) {
        $("#txtfileupload1").show();
        $("#GetImge11").hide();
    }

    if (PicNo == 2) {
        $("#txtfileupload2").show();
        $("#GetImge21").hide();
    }
    if (PicNo == 3) {
        $("#txtfileupload3").show();
        $("#GetImg31").hide();
    }

}