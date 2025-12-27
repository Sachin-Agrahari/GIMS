<%@ Page Language="C#" AutoEventWireup="true" Inherits="SampleOrder_ImageUploader" Codebehind="ImageUploader.aspx.cs" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <script src="/JS/CommnUserControl/jquery-ui-1.9.2.custom.js" type="text/javascript"></script>
    <link href="/JS/CommnUserControl/jquery-ui-1.9.2.custom.css" rel="stylesheet" />
    <link href="/JS/CommnUserControl/ui.jqgrid.css" rel="stylesheet" />
    <script src="/JS/CommnUserControl/jquery-1.7.2.js"></script>
    <script>
        var URL = "ImageUploader.aspx";
        $(document).ready(function () {
            $("#BtnSave").click(function () {
                CountCtrl = 0;
                UploadFile();
            });
        });
        function OnLoadCallMethod(RefID, Type) {
            $("#HRef_ID").val(RefID);
            $("#HType").val(Type);
            BindImages(RefID, Type);
        }
        var CountCtrl = 0;
        function UploadFile() {
            var RefID = $("#HRef_ID").val();
            var Type = $("#HType").val();
            var Title = "";

            var GridJdata = new Array();
            var j = 0;

            $('.upload').each(function () {
                CountCtrl += 1;
                var Desc = $('#DDLDesc' + CountCtrl).find('option:selected').val();
                //var MainPic = ($('input[type=radio][name=MainDesc]:checked') == true ? 1 : 0);
                var MainPic = ($('#Chkmain' + CountCtrl).prop('checked') == true ? 1 : 0);

                var test = new FormData();
                var FileUpload = this.files;
                var id = this.title;
                var Uploderid = this.id.split('-');

              //  alert($("#txtfileupload-" + Uploderid[1]).attr("datatitle"));
                var DeleteFlag = 0;
                if (FileUpload.length != 0) {
                    test.append(FileUpload[0].name, FileUpload[0]);
                    SaveImage(test, RefID, id, Uploderid[1], Desc, MainPic, DeleteFlag);
                }
                else
                    SaveImage(test, RefID, id, Uploderid[1], Desc, MainPic, DeleteFlag);

                j++;
            });

            if (j > 0) {
                alert("File Uploaded Successfully");
            }

        }


        function SaveImage(test, RefID, Title, Uploderid, Desc, MainPic, DeleteFlag) {
            var RefID = $("#HRef_ID").val();
            var Type = $("#HType").val();

            $.ajax({
                url: "BoughtSample/UploadDocument/Handler.ashx?RefNo=" + RefID + "&RefID=" + Title + "&Type=" + Type + "&Uploderid="
                    + Uploderid + "&Desc=" + Desc + "&MainPic=" + MainPic + "&DeleteFlag=" + DeleteFlag,
                type: "POST",
                contentType: false,
                processData: false,
                data: test,
                success: function (result) {
                    //alert(result)
                },
                error: function (err) {
                    alert(err.statusText);
                }
            });

        }

        function DeleteClick(id) {
            $("#GetImg" + id).addClass("blurimg");
            $("#txtfileupload-" + id).attr("datatitle", "1");
        }

        function BindImages() {
            var RefID = $("#HRef_ID").val();
            var Type = $("#HType").val();

            $("#dv_Image").empty();
            var src = "";
            $.ajax({
                type: "GET",
                url: URL + "/BindImage",
                contentType: "application/json; charset=utf-8",
                data: { RefID: JSON.stringify(RefID), Type: JSON.stringify(Type) },
                dataType: "json",
                async: false,
                success: function (response) {
                    var i = 1;
                    var width = 0;
                    $.each(response.d, function () {


                        src += ' <div style="border: 1px solid black;float:left;width:150px;height:175px;" > ';
                        src += '<select id="DDLDesc' + i + '" class="CDesc" style="vertical-align:top;width:80%" title="Select Description!"><option value="0">-Select-</option></select> ';
                        src += '<input type="radio" id="Chkmain' + i + '" name="MainDesc" class="CMain" title="Select Main Image to Save !" /> ';
                        src += ' <img src="../../../images/Delete.png" class="btnDelete" id="imgDelete-' + i + '" OnClick="DeleteClick(' + i + ');" />';
                        src += ' <img id="GetImg' + i + '" class="CMain" style="width:150px;height:154px" title="1"   ';
                        src += '  src="BoughtSample/UploadDocument/ImageHanderView.ashx?Tbid=' + this.Pic1 + '"  ondblclick="return UploadImag(' + i + ',this);"/>';
                        src += ' <input type="file" id="txtfileupload-' + i + '"  name="txtfileupload' + i + '" data-title="0" title=' + this.Pic1 + '';
                        src += ' value="BoughtSample/UploadDocument/ImageHanderView.ashx?Tbid=' + this.Pic1 + '" class="upload"';
                        src += ' style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
                        src += ' </div> ';

                        BindDescription(i, this.Description);

                        i++;
                        //alert(this.Pic1);class="zoomin frame"
                    });


                    src += ' <div style="border: 1px solid black;float:left;width:150px;height:175px" > <center>';
                    src += '<select id="DDLDesc' + i + '" class="CDesc" style="vertical-align:top;width:80%" title="Select Description!"><option value="0">-Select-</option></select> ';
                    src += '<input type="radio" id="Chkmain' + i + '" name="MainDesc" class="CMain" title="Select Main Image to Save !" /> ';
                    src += ' <img id="GetImg' + i + '"  src="/images/Expand.jpg"  title="0"  Style="margin-top: 48px;" onclick="return UploadImag(' + i + ',this);"/>';
                    src += ' <input type="file" id="txtfileupload-' + i + '" class="upload" data-title="0" title="0" ';
                    src += ' style="width: 189px;display:none;" accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
                    src += '</center> </div>';

                    $("#dv_Image").append(src);
                    width = (i + 1) * 155;
                    $('#dv_Image').attr('Style', 'width:' + width + 'px;');
                    BindDescription(i, '');
                },
                failure: function (errMsg) {
                    $('#errorMessage').text(errMsg);
                }
            });
        }
        function UploadImag(PicNo, Ctrl) {
            $('#txtfileupload-' + PicNo).trigger('click');
        }

        function UploadImag1(PicNo, Ctrl) {

            if (Ctrl.files && Ctrl.files[0]) {
                var reader = new FileReader();

                reader.onload = function (e) {

                    $('#GetImg' + PicNo).attr('src', e.target.result);
                    $('#GetImg' + PicNo).removeAttr('Style');
                    $('#GetImg' + PicNo).attr('Style', 'width:150px;height:150px');
                }

                reader.readAsDataURL(Ctrl.files[0]);

                if ($('#GetImg' + PicNo).attr('title') == "0") {
                    $('#GetImg' + PicNo).attr('title', '1');
                    var i = PicNo + 1;

                    var src = ' <div style="border: 1px solid black;float:left;width:150px;height:170px" > <center>';
                    src += '<select id="DDLDesc' + i + '" class="CDesc" style="vertical-align:top;width:80%" title="Select Description"><option value="0">-Select-</option></select> ';
                    src += '<input type="radio" id="Chkmain' + i + '" name="MainDesc" title="Select Main Image to Save !" /> ';
                    src += ' <img  id="GetImg' + i + '"  src="/images/Expand.jpg"  title="0"  Style="margin-top: 48px;" onclick="return UploadImag(' + i + ',this);"/>';
                    src += ' <input type="file" id="txtfileupload-' + i + '" class="upload" data-title="0" title="0"  style="width: 189px;display:none;"';
                    src += ' accept=".png, .jpg, .jpeg,.pdf" onchange="UploadImag1(' + i + ',this);" /> ';
                    src += ' </center></div>';

                    $("#dv_Image").append(src);
                    var width = (i + 1) * 155;
                    $('#dv_Image').attr('Style', 'width:' + width + 'px;');


                    var Main = $('#dv_Image').width();
                    BindDescription(i, '');

                    var leftx = $("#GetImg" + i).offset();
                    $('#dv_mainCtrl').animate({ scrollLeft: (Main + 500) }, 800);


                }
            }

        }
        function BindDescription(Rowno, Description) {
            var StyleId = $("#HRef_ID").val();
            $.ajax(
                {
                    type: "GET",
                    url: URL + "/BindDesc",
                    contentType: "application/json; charset=utf-8",
                    data: { StyleId: JSON.stringify(StyleId) },
                    dataType: "json",
                    async: true,
                    success: function (response) {
                        $('#DDLDesc' + Rowno).find('option').remove();
                        $.each(response.d, function () {
                            if (Description == this.Desc)
                                $('#DDLDesc' + Rowno).append($("<option selected='selected' ></option>").attr("value", this.Desc).text(this.Desc));
                            else
                                $('#DDLDesc' + Rowno).append($("<option></option>").attr("value", this.Desc).text(this.Desc));

                        });
                    },
                    failure: function (errMsg) {
                        $('#errorMessage').text(errMsg);
                    }
                });
        }

    </script>

    <style>
        .btnDelete {
            width: 20px;
            position: absolute;
            margin-top: 20px;
            margin-left: -20px;
        }

        .blurimg {
            -webkit-filter: blur(5px); /* Safari 6.0 - 9.0 */
            filter: blur(2px);
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <input type="hidden" id="HRef_ID" />
        <input type="hidden" id="HType" />
        <div>
            <table style="width: 850px; height: 200px;">
                <tr>
                    <td align="right" style="padding-right: 4px">
                        <input type="button" id="BtnSave" value="Save"  class="btnNew" />
                    </td>
                </tr>
                <tr>
                    <td align="center">
                        <div id="dv_mainCtrl" style="max-width: 850px; max-height: 201px; overflow-x: auto;">
                            <div id="dv_Image">
                            </div>
                        </div>
                    </td>
                </tr>
            </table>
        </div>
    </form>
</body>
</html>
