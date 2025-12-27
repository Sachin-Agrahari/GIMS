var URL2 = "";
var PageURL = "DefaultPOPM.aspx";
var digitsOnly = /[1234567890]/g;
var integerOnly = /[0-9\.]/g;
var alphaOnly = /[A-Za-z]/g;
var usernameOnly = /[0-9A-Za-z\._-]/g;
var MailRequired_Open = 0;
function chooseImgs(e) {
    this.parentElement.querySelector(".delete-img").style.display = "block"
    let img = this.parentElement.querySelector(".preview-img")

    img.style.width = "0px"
    img.style.height = "0px"
    img.style.width = "100%"
    img.style.height = "100%"

    let f = e.target.files[0]; // FileList object
    let reader = new FileReader();
    // Closure to capture the file information.
    reader.onload = (function (theFile) {
        return function (e) {
            var binaryData = e.target.result;
            //Converting Binary Data to base 64
            var base64String = window.btoa(binaryData);
            //showing file converted to base64


        };
    })(f);
    // Read in the image file as a data URL.
    reader.readAsBinaryString(f);

    img.src = ""
    img.src = URL.createObjectURL(e.target.files[0])
}

function ImagePaster(event) {

    event.target.parentElement.querySelector(".delete-img").style.display = "block"
    let img = event.target.parentElement.querySelector(".preview-img")

    // fileInput.files = e.clipboardData.files;
    // console.log(event)
    // let img = this.querySelector("img")

    img.style.width = "0px"
    img.style.height = "0px"
    img.style.width = "100%"
    img.style.height = "100%"


    let items = (event.clipboardData || event.originalEvent.clipboardData).items;


    // will give you the mime types
    // find pasted image among pasted items
    let blob = null;
    for (let i = 0; i < items.length; i++) {
        if (items[i].type.indexOf("image") === 0) {
            blob = items[i].getAsFile();
            let file = new File([blob], `${blob.name}`, { type: "image/jpeg", lastModified: new Date().getTime() }, 'utf-8');
            let container = new DataTransfer();
            container.items.add(file);
            event.target.parentElement.querySelector(".drag-inp").files = container.files;
        }
    }
    // load image if there is a pasted image
    if (blob !== null) {

        let reader = new FileReader();
        reader.onload = function (event) {

            if (img.src !== "") {
                img.src = ""
                img.src = event.target.result
            } else {

                img.src = event.target.result
            }


        };
        reader.readAsDataURL(blob);
    }
    console.log(txtfileupload1)
}

function deleteImg(event) {
    event.target.parentElement.querySelector(".preview-img").src = "#"
    event.target.parentElement.querySelector(".preview-img").style.height = "0px"
    event.target.parentElement.querySelector(".preview-img").style.width = "0px"
    event.target.parentElement.querySelector(".delete-img").style.display = "none"
}


function dragOver(event) {
    let daragInp = event.target.parentElement.querySelector(".drag-inp")
    daragInp.classList.add("newDrag")
}

function dropped(event) {
    event.target.parentElement.querySelector(".delete-img").style.display = "block"
    let daragInp = event.target.parentElement.querySelector(".drag-inp")
    daragInp.classList.remove("newDrag")

}

function dragNdrop(event) {

    let img = event.target.parentElement.querySelector(".preview-img")
    img.style.width = "0px"
    img.style.height = "0px"
    img.style.width = "100%"
    img.style.height = "100%"

    var fileName = URL.createObjectURL(event.target.files[0]);


    let f = event.target.files[0]; // FileList object
    let reader = new FileReader();
    // Closure to capture the file information.
    reader.onload = (function (theFile) {
        return function (e) {
            var binaryData = e.target.result;
            //Converting Binary Data to base 64
            var base64String = window.btoa(binaryData);
            //showing file converted to base64
            // fileAdd = base64String;

        };
    })(f);
    // Read in the image file as a data URL.
    reader.readAsBinaryString(f);

    img.src = ""
    img.src = fileName

}

$(document).ready(function () {

    let previewImgBox = document.querySelectorAll(".preview-Img-box")
    // let previewImg = previewImgBox.querySelector("img")
    let imgpaste = document.querySelector(".imgpaste")
    let dragInp = document.querySelector(".drag-inp")
    let chooseImgBtn = document.querySelectorAll(".choose-img")
    let dragElement = null

    previewImgBox.forEach((el) => {

        el.addEventListener("dragover", function () {
            let daragInp = this.querySelector(".drag-inp")
            daragInp.classList.add("newDrag")
            dragInp.addEventListener("change", dragNdrop)
        })

        el.addEventListener("drop", function (e) {
            let dragInp = this.querySelector(".drag-inp")
            dragInp.classList.remove("newDrag")

        })
    })

    chooseImgBtn.forEach((el, i) => {
        el.addEventListener("click", function () {
            this.parentElement.querySelector(".drag-inp").click()
            this.parentElement.querySelector(".drag-inp").addEventListener("change", chooseImgs)
        })
    })


    $("#ddlFilterStatus").change(function () {
        BindData();
    });

    $("#btnSaveFollowUp").click(function () {
        SaveFolllowUpRecord();
    });

    $("#txtFromDate").change(function () {
        BindData();
    });
    $("#txtToDate").change(function () {
        BindData();
    });
    $("#ddlUser").change(function () {
        BindData();
    });
    $("#ddlPremises").change(function () {
        BindData();
    });
    $("#ddlShowAssign").change(function () {
        BindData();
    });
    $("#btnView").click(function () {
        var Premises = $("#ddlPremises").find('option:selected').val();
        var Date = $("#txtDDate").val();
        //if (Premises == 0) {
        //    alert('Please select Premises !');
        //    return;
        //}
        if (Date == '') {
            alert('Please select Date !');
            return;
        }

        BindPrintData();
        printpage();
        //setTimeout(function () {
        //    ExportToExcel();
        //}, 500);

        //$("#DvBuyerSelPopup").dialog({
        //    title: "Choose Buyer",
        //    width: 350,
        //    height: 100,
        //    resizable: false,
        //    modal: true,
        //    autoOpen: true,
        //    position: ['center', 'center'],
        //}).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
    });

    $("#BtnDone").click(function () {

        var Buyer = $("#DDLBuyers").find('option:selected').val();
        if (Buyer == 0) {
            alert('Please select Buyer To view report !');
            return;
        }

        //  $("#DvBuyerSelPopup").dialog('close');

        BindPrintData();

        $("#dvPrint_Table").dialog({
            title: "Inspection Report",
            width: 950,
            height: 600,
            resizable: false,
            modal: true,
            autoOpen: true,
            position: ['center', 'center'],
        }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");


    });

    $("#btnCancel").click(function () {

        $("#btnAdd").val('Add');
        $("#Hid").val(0);

        $("#btnCancel").hide();
        $("#btnAdd").css('width', '75px');

        $("#ddlType").prop("disabled", false);
        $("#TxtStyle").prop("disabled", false);
        ResetControl();
    });

    $("#btnAdd").click(function () {

        if ($("#btnAdd").val() == 'Update') {
            if (MailRequired_Open == "1") {
                showPopup();
            }
        }
        else {
            if (Validate() == false)
                return;


            if ($("#btnAdd").val() == 'Update') {
                SaveRecord();
                $("#btnAdd").val('Add');
                $("#btnCancel").hide();
                $("#Hid").val(0);
                BindData();
                $("#ddlType").prop("disabled", false);
                $("#TxtStyle").prop("disabled", false);
            }
            else {


                var Compcode = $("#ddlPremises").find("option:selected").val()
                if (Compcode == "" || Compcode == "0") {
                    alert('Select Premises !');
                    return false;
                }


                //if (ValidateQty(0, 1) == false)
                //    return;
                if (document.getElementById("txtfileupload1").files.length == 0
                    && document.getElementById("txtfileupload1").files.length == 0
                    && document.getElementById("txtfileupload1").files.length == 0) {
                    alert("Select Sktech");
                    return;
                }
                SaveRecord();
                // addMoreRows();
            }
        // ResetControl();
        }

     


    });
    $("#btnSave").click(function () {
        if (ValidateQty(1, 3) == false)
            return;

        if ($("#ddlIncharge").find("option:selected").val() == "0") {
            alert('Select Incharge');
            return;
        }

        if ($("#ddlQA").find("option:selected").val() == "0") {
            alert('Select QA');
            return;
        }
        SaveRecord();


    });
    $("#BtnPrint").click(function () {
        printpage();
    });
    $('#BtnExcel').click(function () {
        //var Buyer = $("#DDLBuyers").find('option:selected').val();
        //if (Buyer == 0) {
        //    alert('Please select Buyer To Export report !');
        //    return;
        //}
        BindPrintData();
        setTimeout(function () {
            ExportToExcel();
        }, 500);

    });

    //$("#txtfileupload1").change(function () {
    //   // readURL(this, "img1");
    //});

    //$("#txtfileupload2").change(function () {
    //   // readURL(this, "img2");
    //});

    //$("#txtfileupload3").change(function () {
    //  //  readURL(this, "img3");
    //});


});

function readURL(input, Name) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();

        reader.onload = function (e) {
            $('#' + Name).attr('src', e.target.result);
        }

        reader.readAsDataURL(input.files[0]); // convert to base64 string
    }
}

function OnLoadMethod(ApiPort, UserName, LastCompCode, LastCallType, MailRequired) {
    MailRequired_Open = MailRequired;

    $('.textDate').datepicker({
        dateFormat: 'dd-M-yy',
        maxDate: 0
    }).datepicker("setDate", "0");

    $('#txtTargetDate').datepicker({
        dateFormat: 'dd-M-yy',
    }).datepicker("setDate", "0");
    BindUser();
    $("input[type=radio][name=calltype]").click(function () {
        $('#ddlType').empty();
        if ($("input[type=radio][name=calltype]:checked").val() == "ERP") {
            $('#ddlType').append("<option value='GIMS'>GIMS</option>");
            $('#ddlType').append("<option value='PADS'>PADS</option >");
            $('#ddlType').append("<option value='VFM'>VFM</option>");
        }
        else {
            $('#ddlType').append("<option value='Computer'>Computer</option>");
            $('#ddlType').append("<option value='Email'>Email</option >");
            $('#ddlType').append("<option value='Network'>Network</option >");
            $('#ddlType').append("<option value='NMS'>NMS</option >");
        }

        $('#ddlShowAssign').empty();
        $('#ddlShowAssign').append("<option value=''></option>");
        if ($("input[type=radio][name=calltype]:checked").val() == "ERP") {
            $('#ddlShowAssign').append("<option value='PAWAN'>PAWAN</option>");
            $('#ddlShowAssign').append("<option value='DEEPAK'>DEEPAK</option >");
            $('#ddlShowAssign').append("<option value='KUMAR ANIL'>ANIL</option>");
            $('#ddlShowAssign').append("<option value='AMANARORA'>AMANARORA</option>");
            $('#ddlShowAssign').append("<option value='SHYAM'>SHYAM</option>");
            $('#ddlShowAssign').append("<option value='I2K2'>OTHER</option>");
        }
        else {
            $('#ddlShowAssign').append("<option value='MANJEET'>MANJEET</option>");
            $('#ddlShowAssign').append("<option value='SUBHENDU'>SUBHENDU</option >");
        }
        BindData()
    });

    $("#HUserName").val(UserName);
    URL2 = ApiPort;
    BindDropdown("#ddlPremises", LastCompCode);
    $("input[name=calltype][value=" + LastCallType + "]").prop('checked', true);

    $('#ddlType').empty();
    if (LastCallType == "ERP") {
        $('#ddlType').append("<option value='GIMS'>GIMS</option>");
        $('#ddlType').append("<option value='PADS'>PADS</option >");
        $('#ddlType').append("<option value='VFM'>VFM</option>");
    }
    else {
        $('#ddlType').append("<option value='Computer'>Computer</option>");
        $('#ddlType').append("<option value='Email'>Email</option >");
        $('#ddlType').append("<option value='Network'>Network</option >");
        $('#ddlType').append("<option value='NMS'>NMS</option >");
    }

    BindData()

    if (UserName.toUpperCase() == "DEVELOPER" || UserName.toUpperCase() == "KUMAR ANIL" || UserName.toUpperCase() == "JITENDER KUMAR") {
        $("#ddlPriority").show();
        $("#ddlTaskPriority").append('<option value="SUPPORT">SUPPORT</option>');
    }
    else {
        $("#ddlPriority").hide();
        $("#ddlTaskPriority option[value='SUPPORT']").remove();
    }
    if (UserName.toUpperCase() == "DEVELOPER") {
        $("#ddlStatus").append('<option value="InProgress (24Hr)">InProgress (24Hr)</option>');
        $("#ddlStatus").append('<option value="InProgress (48Hr)">InProgress (48Hr)</option>');
    }

}


function DeleteRow(id) {

    $("#DvConfirm").dialog({
        title: "Warning !",
        width: 200,
        height: 130,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Yes": function () {

                var Hid = $("#Hid" + id).val();

                $.ajax({
                    type: 'POST',
                    url: PageURL + "/DeleteRecord",
                    data: "{ID:" + JSON.stringify(Hid) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        alert("Record Delete Sucessfully !");
                        BindData();
                    }
                });


                $(this).dialog("close");
            },
            "No": function () {
                $(this).dialog("close");
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}


function DeleteFollowupRecord(id) {

    $("#DvConfirm").dialog({
        title: "Warning !",
        width: 200,
        height: 200,
        resizable: false,
        modal: true,
        autoOpen: true,
        buttons: {
            "Yes": function () {


                $.ajax({
                    type: 'POST',
                    url: PageURL + "/DeleteFollowupRecord",
                    data: "{ID:" + JSON.stringify(id) + "}",
                    contentType: 'application/json; charset=utf-8',
                    dataType: 'json',
                    success: function (response) {
                        BindFollowUp();
                    }
                });


                $(this).dialog("close");
            },
            "No": function () {
                $(this).dialog("close");
            }
        }, position: ['center', 'center']

    }).prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("font-size", "16px").css("font-family", "Calibri").css("padding-left", "7px").css("font-weight", "bold");

}


function BindUser() {
    //var Fabric_Yarn_Ledger = GetParameter(Type); NewModal: JSON.stringify(Fabric_Yarn_Ledger)      

    $.ajax(
        {
            type: "GET",
            url: PageURL + "/BindUser",

            contentType: "application/json; charset=utf-8",
            data: {},
            dataType: "json",
            async: false,
            success: function (response) {
                $("#ddlUser").find('option').remove();
                $("#ddlUser").append($("<option selected='selected' ></option>").attr("value", "").text(""));
                $.each(response.d, function () {
                    $('#ddlUser').append($("<option></option>").attr("value", this.EnteredBy).text(this.EnteredBy));

                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });

}

function BindDropdown(Ctrl, LastCompCode) {
    //var Fabric_Yarn_Ledger = GetParameter(Type); NewModal: JSON.stringify(Fabric_Yarn_Ledger)      

    $.ajax(
        {
            type: "GET",
            url: URL2 + "/Premises/BindPremises",
            data: { Fillter: "Prod" },
            success: function (data) {

                $(Ctrl).find('option').remove();
                $(Ctrl).append($("<option></option>").attr("value", "0").text("-Select-"));

                $.each(data, function (key, item) {
                    if (item.CompCode == LastCompCode) {
                        $(Ctrl).append($("<option selected='selected'></option>").attr("value", item.CompCode).text(item.N_CompCode));
                    }
                    //else if (item.CompCode == "GG236")
                    //    $(Ctrl).append($("<option selected='selected'></option>").attr("value", item.CompCode).text(item.N_CompCode));
                    else
                        $(Ctrl).append($("<option></option>").attr("value", item.CompCode).text(item.N_CompCode));
                });
            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function BindData() {

    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    var compcode = $("#ddlPremises").find("option:selected").val();
    if (compcode === undefined)
        compcode = '0';
    var calltype = $("input[type=radio][name=calltype]:checked").val()
    var FilterStatus = $("#ddlFilterStatus").find("option:selected").val();
    var ShowAssign = $("#ddlShowAssign").find("option:selected").val();
    var User = $("#ddlUser").find("option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: PageURL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            data: {
                Compcode: JSON.stringify(compcode), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate)
                , FilterStatus: JSON.stringify(FilterStatus), CallType: JSON.stringify(calltype), ShowAssign: JSON.stringify(ShowAssign), User: JSON.stringify(User)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                var rowCount = 0;

                $("#tblDefect_and_Solution").find("tr:gt(2)").remove();
                //   $('#tblDefect_and_Solution').append("<div>");
                $.each(response.d, function () {

                    rowCount++;
                    //if (this.MailFlag == 'Y') {
                    //    $("#btnAdd").hide();
                    //} else
                    //    $("#btnAdd").show();

                    var recRow = '  <tr id="rowCount' + rowCount + '" style="vertical-align: top;" >';
                    recRow = recRow + '<td class="InHead" rowspan=2> ' + rowCount + '</td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase"> <Label id="dfdfd' + rowCount + '" name="StyleNo">' + this.Compcode + ' </label>  <br/> <input type="hidden" id="Hid' + rowCount + '" value="' + this.id + '" /> <Label id="LblType' + rowCount + '" name="LineNo">' + this.DType + ' </label>   <br/> ' + this.EnteredBy + ' </td>  ';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase" rowspan=2 title="' + this.Problem.replaceAll('<br/>', '&#013;&#010;') + '" > <Label id="LblProblem' + rowCount + '" name="KeyNumber">' + this.Problem + ' </label></td>';


                    var LinkURL = "";
                    if (this.Url != "")
                        LinkURL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url + "\");'><img id='Img1_" + rowCount + "' src='/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" rowspan=2>' + LinkURL + ' </td>';

                    LinkURL = "";
                    if (this.Url2 != "")
                        LinkURL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url2 + "\");'><img id='Img2_" + rowCount + "' src='/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url2 + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" rowspan=2>' + LinkURL + ' </td>';

                    LinkURL = "";
                    if (this.Url3 != "")
                        LinkURL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url3 + "\");'><img id='Img3_" + rowCount + "' src='/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url3 + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" rowspan=2 >' + LinkURL + ' </td>';

                    recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" rowspan=2 title="' + this.Solution.replaceAll('<br/>', '&#013;&#010;') + '" > <Label id="LblSolution' + rowCount + '" name="KP"  >' + this.Solution + ' </label> </td>';

                    if (this.ShowAssign == 1)
                        recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" rowspan=2 >  <Label id="LblTargetDate' + rowCount + '" name="KP"  >' + this.TargetDate + ' </label> <br/>  <Label id="lblPriority' + rowCount + '" name="KP"  >' + this.Priority + ' </label>  <br/><Label id="LblAssign' + rowCount + '" name="AssignNo"> ' + this.Assign + ' </label> <br/> <Label id="LblStatus' + rowCount + '"    >' + this.Status + ' </label> <br/> <Label id="LblTaskPriority' + rowCount + '"    >' + this.TaskPriority + ' </label> </td>';
                    else
                        recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" rowspan=2 >  <Label id="LblTargetDate' + rowCount + '" name="KP"  >' + this.TargetDate + ' </label> <br/>  <Label id="lblPriority' + rowCount + '" name="KP"  >' + this.Priority + ' </label>  <br/><Label id="LblStatus' + rowCount + '"    >' + this.Status + ' </label>  <br/> <Label id="LblTaskPriority' + rowCount + '"    >' + this.TaskPriority + ' </label> </td>';

                    recRow = recRow + '<td class="InHead" rowspan=2 >';
                    if (this.MailFlag != 'Y') {
                        recRow = recRow + '<img src="../../../../images/Edit1.png" style="width:20px;height:20px" id="Del' + rowCount + '" onClick="RowEditRecord(' + rowCount + ')" title="Edit Record"/>'
                        recRow = recRow + '<img src="../../../../images/Delete.png" style="width:20px;height:20px;padding-left:5px;" id="Del' + rowCount + '" onClick="DeleteRow(' + rowCount + ')" title="Delete  Record"/>'
                        //recRow = recRow + '<img src="../../../../images/Edit1.png" style="width:20px;height:20px" id="Del' + rowCount + '" onClick="OpenChatBox(' + this.id + ',' + rowCount+')" title="Follow Up"/>'
                    }
                    if (this.AllStatusChange == 1) {
                        $("#HAdmin").val(1);
                    }

                    if (this.ShowAssign == 1) {
                        $("#ddlShowAssign").show();
                    }
                    else
                        $("#ddlShowAssign").hide();

                    if (this.admin == 1) {
                        link = 'mailto:' + this.mail1 + '?subject=GIMS Support &body=PROBLEM %0D%0A ' + this.Problem.replaceAll(/"/g, '`').replaceAll(/<br ?\/?>/g, '%0D%0A');
                        recRow = recRow + '<a href="' + link + '"> <img alt="Mail" style="width: 25px;height: 25px;" src="/images/mail.jfif"  /></a> ';

                        //recRow = recRow + '<a href="mailto:email@mycompany.com?subject=Subscribe&body=Lastame%20'
                        //recRow = recRow + '  http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/' + this.Url + '%27>Mail</a>'
                        //recRow = recRow +  '%20%3A" > <img alt="Subscribe" class="center" height="50" src="subscribe.png" style="width: 137px; height: 50px; color: #4da6f7; font-size: 20px; display: block;" width="137"></a>'
                    }
                    recRow = recRow + '  <br/><br/> <input type = "button" class="btn btn-block btn-warning btn-sm" onClick="OpenChatBox(' + this.id + ',' + rowCount + ')" value="Follow Up"  />  ';
                    recRow = recRow + ' <label style="color:red;" >' + this.LastFollowUp + '</label> </td>';
                    recRow = recRow + ' </tr>';


                    recRow = recRow + '  <tr id="rowCount' + rowCount + '" style="vertical-align: top;" >';

                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase"> ' + this.DateTime + ' <input type="hidden" id="HAssign' + rowCount + '" value="' + this.Assign + '" /> <input type="hidden" id="HCategory' + rowCount + '" value="' + this.Category + '" /> <br/> <Label id="LblStyle' + rowCount + '" name="StyleNo"> ' + this.Style + ' </label> </td> ';
                    recRow = recRow + ' </tr>';

                    $('#tblDefect_and_Solution').append(recRow);


                });
                //   $('#tblDefect_and_Solution').append("</div>");


            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function restrictInput(myfield, e, restrictionType, checkdot) {
    if (!e) var e = window.event
    if (e.keyCode) code = e.keyCode;
    else if (e.which) code = e.which;
    var character = String.fromCharCode(code);
    if (character == '.')
        return false;
    // if user pressed esc... remove focus from field...
    if (code == 27) { this.blur(); return false; }

    // ignore if the user presses other keys
    // strange because code: 39 is the down key AND ' key...
    // and DEL also equals .
    if (!e.ctrlKey && code != 9 && code != 8 && code != 36 && code != 37 && code != 38 && (code != 39 || (code == 39 && character == "'")) && code != 40) {
        if (character.match(restrictionType)) {
            if (checkdot == "checkdot") {
                return !isNaN(myfield.value.toString() + character);
            } else {
                return true;
            }
        } else {
            return false;
        }
    }
}

function OpenChatBox(Prob_ID, rowCount) {
    $("#HProb_ID").val(Prob_ID);
    BindFollowUp();
    chatBox.style.display = "flex";
    chartCardTitle.innerText = $("#LblProblem" + rowCount).text().substring(0, 20).toString().toUpperCase();

}

function BindFollowUp() {
    var Prob_ID = $("#HProb_ID").val();
    let chatBoxMessageBody = document.getElementById("chartBoxMessageBody");

    $.ajax(
        {
            type: "GET",
            url: PageURL + "/BindFollowUp",
            contentType: "application/json; charset=utf-8",
            data: { Prob_ID: JSON.stringify(Prob_ID) },
            dataType: "json",
            async: false,
            success: function (response) {

                let html = "";
                $.each(response.d, function () {



                    if (this.Problem != "") {
                        html += ` <div class="direct-chat-msg">
                                  <div class="direct-chat-infos clearfix">
                                    <span class="direct-chat-name float-left">${this.EnteredBy}</span>
                                    <span class="direct-chat-timestamp float-right">${this.DDate}</span>
                                  </div>
                  
                                  <img class="direct-chat-img" src="/images/avatar-659651_640.png" alt="Message User Image">
                 
                                  <div class="direct-chat-text">
                                   ${this.Problem}
                                  </div>
                                </div>`;
                    }

                    if (this.Solution != "") {
                        html += `<div class="direct-chat-msg right">
                                  <div class="direct-chat-infos clearfix">
                                    <span class="direct-chat-name float-right" id="userName">${this.EnteredBy}</span>
                                    <span class="direct-chat-timestamp float-left">${this.DDate}</span>

                                  </div>
                  
                                  <img class="direct-chat-img"src="/images/avatar-659651_640.png" alt="Message User Image">
                  
                                  <div class="direct-chat-text">
                                    ${this.Solution}   
                                    ${this.AllowDelete === 0 ?
                                `<button class="border-0 bg-transparent msgDelete" title="Delete" onClick={DeleteFollowupRecord(${this.id})}><i class="fa-solid fa-trash"></i></button>`
                                : ``
                            }
                                              </div>                  
                            </div>`;
                    }


                });
                //${
                //    lastIndex === i
                //    ? `<button class="border-0 bg-transparent msgDelete" onClick={handleDeleteMessage(${i})}><i class="fa-solid fa-trash"></i></button>`
                //    : ""
                //}
                chatBoxMessageBody.innerHTML = html;

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function SaveFolllowUpRecord() {
    var Prob_ID = $("#HProb_ID").val();
    var Remark = $("#txtFollowUpMessage").val();
    $.ajax({
        type: 'POST',
        url: PageURL + "/SaveFolllowUpRecord",
        data: "{Prob_ID:" + JSON.stringify(Prob_ID) + ",Remark:" + JSON.stringify(Remark) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            BindFollowUp();
            BindData();
            $("#txtFollowUpMessage").val('')
        }
    });
}


function SaveRecord() {


    var UserName = $("#HUserName").val();
    var DDate = $("#txtDDate").val();
    var Compcode = $("#ddlPremises").find("option:selected").val()
    var DType = $("#ddlType").find("option:selected").text()
    var Style = $("#TxtStyle").val();
    var Problem = $("#TxtProblem").val();
    var Solution = $("#TxtSolution").val();
    var Status = $("#ddlStatus").find("option:selected").val()
    var id = $("#Hid").val();
    var calltype = $("input[type=radio][name=calltype]:checked").val()
    var TargetDate = $("#txtTargetDate").val();
    var ShowAssign = $("#ddlShowAssign").find("option:selected").val()
    var TaskPriority = $("#ddlTaskPriority").find("option:selected").val()
    var Category = $("#ddlCategory").find("option:selected").val()
    var Priority = $("#ddlPriority").find("option:selected").val()

    $.ajax({
        type: 'POST',
        url: PageURL + "/SaveRecord",
        data: "{DDate:" + JSON.stringify(DDate) + ",Compcode:" + JSON.stringify(Compcode) + ",DType:" + JSON.stringify(DType)
            + ",Style:" + JSON.stringify(Style) + ",Problem:" + JSON.stringify(Problem) + ",Solution:" + JSON.stringify(Solution)
            + ",EnteredBy:" + JSON.stringify(UserName) + ",id:" + JSON.stringify(id) + ",Status:" + JSON.stringify(Status) + ",CallType:" + JSON.stringify(calltype)
            + ",TargetDate:" + JSON.stringify(TargetDate) + ",ShowAssign:" + JSON.stringify(ShowAssign) + ",TaskPriority:" + JSON.stringify(TaskPriority)
            + ",Category:" + JSON.stringify(Category) + ",TPriority:" + JSON.stringify(Priority) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
            if (parseInt(response.d) >= 1) {

                if (document.getElementById("txtfileupload1").files.length != 0)
                    UploadFile(response.d, 1);
                if (document.getElementById("txtfileupload2").files.length != 0)
                    UploadFile(response.d, 2);
                if (document.getElementById("txtfileupload3").files.length != 0)
                    UploadFile(response.d, 3);
                //  if (document.getElementById("txtfileupload4").files.length != 0)
                //      UploadFile(response.d, 4);
                //   }

                SendMail(id, response.d, UserName);
                ResetControl();
                alert("Record saved Sucessfully !");
                //  location.reload(); 
                BindData();

            }
            else {
                alert("Some Error occur !");
            }
        }
    });
}
// SendMail(string id,string ret,string EnteredBy)
function SendMail(id, ret, EnteredBy) {
    $.ajax({
        type: 'POST',
        url: PageURL + "/SendMail",
        data: "{id:" + JSON.stringify(id) + ",ret:" + JSON.stringify(ret) + ",EnteredBy:" + JSON.stringify(EnteredBy) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (response) {
        }
    });
}

function UploadFile(ID, Type) {
    var fileUpload = $("#txtfileupload" + Type).get(0);
    var files = fileUpload.files;
    var test = new FormData();
    test.append(files[0].name, files[0]);
    //var ID_ = $("#Htxtid").val();

    $.ajax({
        url: "Handler_Main.ashx?id=" + ID + "&Type=" + Type,
        type: "POST",
        contentType: false,
        processData: false,
        data: test,
        success: function (result) {
            // alert(result);
            // BindData();
        },
        error: function (err) {
            alert(err.statusText);
        }
    });
}

function Validate() {

    var DDate = $("#txtDDate").val();
    if (DDate == "") {
        alert('Select Date !');
        return false;
    }

    var TxtProblem = $("#TxtProblem").val();
    if (TxtProblem.trim() == "") {
        alert('Enter Problem');
        return false;
    }
    var TaskPriority = $("#ddlTaskPriority").find("option:selected").val()
    if (TaskPriority.trim() == "") {
        alert('Select Department');
        return false;
    }

    var Category = $("#ddlCategory").find("option:selected").val();
    if (Category.trim() == "") {
        alert('Select Category');
        return false;
    }

    var TxtSolution = $("#TxtSolution").val();
    if (TxtSolution.trim() == "") {
        //  alert('Enter Solution');
        // return false;
    }


    var Style = $("#TxtStyle").val();

    if (Style == "") {
        // alert('Please Enter Style !');
        //  return false;
    }

}
function BindPrintData() {
    var FromDate = $("#txtFromDate").val();
    var ToDate = $("#txtToDate").val();
    var DDate_M = $("#txtDDate").val();
    var compcode = $("#ddlPremises").find("option:selected").val();
    var calltype = $("input[type=radio][name=calltype]:checked").val()
    var FilterStatus = $("#ddlFilterStatus").find("option:selected").val();
    var ShowAssign = $("#ddlShowAssign").find("option:selected").val();
    var User = $("#ddlUser").find("option:selected").val();

    $.ajax(
        {
            type: "GET",
            url: PageURL + "/BindReport",
            contentType: "application/json; charset=utf-8",
            // data: { Compcode: JSON.stringify(compcode), DDate: JSON.stringify(DDate_M) },
            data: {
                Compcode: JSON.stringify(compcode), FromDate: JSON.stringify(FromDate), ToDate: JSON.stringify(ToDate), FilterStatus: JSON.stringify(FilterStatus)
                , CallType: JSON.stringify(calltype), ShowAssign: JSON.stringify(ShowAssign), User: JSON.stringify(User)
            },
            dataType: "json",
            async: false,
            success: function (response) {

                var rowCount = 1;

                $("#tblPrintInspectData").find("tr:gt(0)").remove();
                var recRow = ''

                var recRow = '<tbody>';

                //   recRow = recRow + ' <tr style="vertical-align: top;" >  <td colspan="7">  Date : ' + DDate_M + ' </td>  </tr> ';
                var DDate = '';

                $.each(response.d, function () {

                    //$("#lbldate").text(this.DDate);


                    //if (DDate != this.DDate) {
                    //    DDate = this.DDate;
                    //    recRow = recRow + ' <tr style="vertical-align: top;" >  <td colspan="7">  Date : ' + this.DDate + ' </td>  </tr> '
                    //}
                    recRow = recRow + '  <tr id="rowCount' + rowCount + '" style="vertical-align: top;" >';
                    recRow = recRow + '<td class="InHead" > ' + rowCount + '</td>';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase"> <Label id="dfdfd' + rowCount + '" name="StyleNo">' + this.Compcode
                        + ' </label>  <input type="hidden" id="Hid' + rowCount + '" value="' + this.id + '" /> <br/> <br/> <Label id="LblType' + rowCount + '" name="LineNo">' + this.DType + ' </label> <br/> <br/> <Label id="LblStyle' + rowCount + '" name="StyleNo">  ' + this.Style + ' </label>  <br/> ' + this.EnteredBy + '  <br/> ' + this.DateTime + ' </td>  ';
                    recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase" > <Label id="LblProblem' + rowCount + '" name="KeyNumber">' + this.Problem + ' </label></td>';


                    //var LinkURL = "";
                    //if (this.Url != "")
                    //    LinkURL = " <IMG src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url + "' style='max-height: 200px;Max-width:200px;'  width='200' height='200' /> ";
                    //recRow = recRow + '<td class="InHeadright" align="center" style="width: 200px; height: 200px;">' + LinkURL + ' </td>';

                    //LinkURL = "";
                    //if (this.Url2 != "")
                    //    LinkURL = " <IMG src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url2 + "' style='max-height: 200px;Max-width:200px;'  width='200' height='200' /> ";
                    //recRow = recRow + '<td class="InHeadright" align="center" style="width: 200px; height: 200px;">' + LinkURL + ' </td>';

                    //LinkURL = "";
                    //if (this.Url3 != "")
                    //    LinkURL = " <IMG src='http://192.168.41.4:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url3 + "' style='max-height: 200px;Max-width:200px;'  width='200' height='200' /> ";
                    //recRow = recRow + '<td class="InHeadright" align="center" style="width: 200px; height: 200px;" >' + LinkURL + ' </td>';

                    var LinkURL = "";
                    if (this.Url != "")
                        LinkURL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url + "\");'><img id='Img1_" + rowCount + "' src='http://192.168.41.9:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" >' + LinkURL + ' </td>';

                    LinkURL = "";
                    if (this.Url2 != "")
                        LinkURL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url2 + "\");'><img id='Img2_" + rowCount + "' src='http://192.168.41.9:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url2 + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;" >' + LinkURL + ' </td>';

                    //LinkURL = "";
                    //if (this.Url3 != "")
                    //    LinkURL = "<a href='javascript:void(0);'  onclick='OpenImage(\"" + this.Url3 + "\");'><img id='Img3_" + rowCount + "' src='http://192.168.41.9:89/GIMS_DOCUMENTS/DefectSolutionGIMS/" + this.Url3 + "' style='max-height: 200px;max-width: 200px;'  /></a>";
                    //recRow = recRow + '<td class="InHeadright" style="text-align: left;width: 150px;"  >' + LinkURL + ' </td>';



                    //recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" > <Label id="LblSolution' + rowCount + '" name="KP"  >' + this.Solution + ' </label> </td>';
                    //recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" > <Label id="LblTargetDate' + rowCount + '" name="KP"  >' + this.TargetDate + ' </label> <br/> <Label id="LblStatus' + rowCount + '" name="KP"  >' + this.Status + ' </label></td>';

                    //if (this.ShowAssign == 1) {
                    //    recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" > <Label id="LblAssign' + rowCount + '" name="KP"  >' + this.Assign + ' </label> </td>';
                    //}
                    //else {
                    //    recRow = recRow + '<td class="InHeadright" style="text-align: left; text-transform: uppercase" > </td>';
                    //}

                    recRow = recRow + ' </tr>';
                    //recRow = recRow + '  <tr id="rowCount' + rowCount + '" style="vertical-align: top;" >';
                    //recRow = recRow + '<td class="InHead"  style="text-align: left; text-transform: uppercase">  </td> ';
                    //recRow = recRow + ' </tr>';

                    rowCount = rowCount + 1

                });

                if (response.d.length == 0)
                    recRow = recRow + ' <tr style="vertical-align: top;" >  <td colspan="7"> No Entry </td>  </tr> ';

                $('#tblPrintInspectData').append(recRow + "</tbody>");

                //     $('#tblPrintInspectData').append(recRow);

            },
            failure: function (errMsg) {
                $('#errorMessage').text(errMsg);
            }
        });
}

function OpenImage(linkUrl) {
    var page = "";
    page = "/GIMS_DOCUMENTS/DefectSolutionGIMS/" + linkUrl;
    var $dialog = $('<div></div>')
        .html('<iframe style="border: 0px; " src="' + page + '" width="780px" height="100%"></iframe>')
        .dialog({
            autoOpen: false,
            modal: true,
            height: 570,
            width: 800,
            title: ""
        });
    $dialog.dialog('open').prev(".ui-dialog-titlebar").css("background", "SkyBlue").css("padding-left", "15px").css("font-family", "Calibri");
}

function printpage() {
    $("#BtnPrint").hide();
    //   $("#BtnExcel").hide();
    var ReportName = "Report"
    var panel = document.getElementById("dvPrint_Table");
    var printWindow = window.open('', '', 'height=650,width=1200,scrollbars=1');
    printWindow.document.write('<html xmlns="http://www.w3.org/1999/xhtml" moznomarginboxes="" mozdisallowselectionprint=""><head>');
    printWindow.document.write(' <style> @page    {   size:  auto;      margin: 0mm;  }');
    printWindow.document.write(' .InHead {      padding-left: 3px;   }');
    printWindow.document.write(' .InHeadright {   text-align: right;        padding-right: 3px;    }');
    printWindow.document.write(' @media screen {  .myButtons {  visibility: visible;        }    }');
    printWindow.document.write('@media print {    .myButtons {  visibility: hidden; }    }   .TblClass td{    padding-left:5px;   padding-right:5px;}');
    printWindow.document.write('</style><title>' + ReportName + '</title>');
    printWindow.document.write('</head><body>');
    printWindow.document.write(panel.innerHTML);
    printWindow.document.write('</body></html>');
    // printWindow.document.close();
    setTimeout(function () {
        printWindow.print();
    }, 500);
    setTimeout(function () {
        printWindow.close();
    }, 500);
    $("#BtnPrint").show();
    // $("#BtnExcel").show();
    return false;
}

function RowEditRecord(RowNo) {

    $("#btnAdd").val('Update');
    $("#HSelRow").val(RowNo);
    $("#btnCancel").show();
    $("#btnAdd").css('width', '50px');

    var HAssign = $('#HAssign' + RowNo).val();
    var Hid = $('#Hid' + RowNo).val();
    var HCategory = $('#HCategory' + RowNo).val();
    var LblType = $('#LblType' + RowNo).text();
    var LblProblem = $('#LblProblem' + RowNo).html();
    var LblStyle = $('#LblStyle' + RowNo).text();
    var LblTaskPriority = $('#LblTaskPriority' + RowNo).text();
    var LblSolution = $('#LblSolution' + RowNo).html();
    var TargetDate = $('#LblTargetDate' + RowNo).html();
    var Status = $('#LblStatus' + RowNo).html();
    var Priority = $('#lblPriority' + RowNo).text();
    var admin = $("#HAdmin").val();

    $("#ddlType").prop("disabled", true);
    $("#TxtStyle").prop("disabled", true);

    $("#ddlType option").filter(function (index) { return $(this).text().trim() === LblType.trim(); }).attr('selected', 'selected');
    var regex = /<br\s*[\/]?>/gi;
    $('#TxtStyle').val(LblStyle.trim());
    $('#TxtProblem').val(LblProblem.trim().replace(/<br>\\*/g, "\n"));
    $('#TxtSolution').val(LblSolution.trim().replace(/<br>\\*/g, "\n"));
    $('#Hid').val(Hid);

    $('#img1').attr('src', $('#Img1_' + RowNo).attr('src'));
    $('#img2').attr('src', $('#Img2_' + RowNo).attr('src'));
    $('#img3').attr('src', $('#Img3_' + RowNo).attr('src'));
    $('#txtTargetDate').val(TargetDate.trim());
    $("#ddlPriority option").filter(function (index) { return $(this).text().trim() === Priority.trim(); }).attr('selected', 'selected');
    $("#ddlStatus option").filter(function (index) { return $(this).text().trim() === Status.trim(); }).attr('selected', 'selected');

    $("#ddlShowAssign option").filter(function (index) { return $(this).text().trim() === HAssign.trim(); }).attr('selected', 'selected');

    $('#ddlTaskPriority').val(LblTaskPriority.trim()).find("option:selected");

    $('#ddlCategory').val(HCategory.trim()).find("option:selected");

    //$("#ddlTaskPriority option").filter(function (index) { return $(this).val().trim() === LblTaskPriority.trim(); }).attr('selected', 'selected');

    console.warn(admin);
    if (admin == 1) {
        $("#ddlStatus").prop('disabled', false);
        //$("#ddlTaskPriority").show();
    }
    else {
        $("#ddlStatus").prop('disabled', true);
        // $("#ddlTaskPriority").hide();
    }
}


function ResetControl() {

    $('#TxtStyle').val('');
    $('#TxtProblem').val('');
    $('#TxtSolution').val('');
    $('#img1').attr('src', '/images/DropHere.jpg');
    $('#img2').attr('src', '/images/DropHere.jpg');
    $('#img3').attr('src', '/images/DropHere.jpg');

    $('.preview-img').css('width', '0px');
    $('.preview-img').css('height', '0px');

    $('.delete-img').css('display', 'none');

    document.getElementById("txtfileupload1").value = null;
    document.getElementById("txtfileupload2").value = null;
    document.getElementById("txtfileupload3").value = null;
    console.log(document.getElementById("txtfileupload1"));

    $("#ddlStatus").val("Pending").find("option:selected");
    $("#ddlShowAssign").val("").find("option:selected");
    $("#ddlTaskPriority").val("").find("option:selected");
    //  this.form.reset();
}

function ExportToExcel() {
    //var TableHtml = "<html xmlns='http://www.w3.org/1999/xhtml>";
    //TableHtml += "<head></head>";
    //TableHtml += "<Body>";
    //TableHtml += $('#DvExcel').html()
    //TableHtml += "</Body>";
    //TableHtml += "</html>";
    //window.open('data:application/vnd.ms-excel;filename=exportData.xlsx;' + encodeURIComponent(TableHtml));


    window.open('data:application/vnd.ms-excel;filename=ABD; ,' + encodeURIComponent($('#dvPrint_Table').html()));
}
function GetReAuditBal() {
    var TotalAuditQty = 0;
    var TotalPULLAuditQty = 0;
    var TotalSPEC = 0;
    var TotProdQty = $("#ddlKeyNumber").find('option:selected').val();
    var Style = $("#ddlStyle").find('option:selected').text();

    var rowCount = $('#tblDefect_and_Solution tr').length - 1;

    for (var row = 1; row < rowCount; row++) {
        var MatchStyle = $("#LblStyleNo" + row).text();
        var FailResult = $("#LblFail" + row).text();
        if (Style.trim() === MatchStyle.trim()) {
            if (FailResult.trim() == 'FAIL'.trim()) {
                TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
                TotalPULLAuditQty += parseFloat($("#LblPullAudit" + row).text());
                TotalSPEC += parseFloat($("#LblSpec" + row).text());
            }
        }
    }

    $("#TxtAuditQty").val(TotalAuditQty);
    $("#TxtAuditQty").attr('title', TotalAuditQty);
    $("#TxtPullAudit").val(TotalPULLAuditQty);
    $("#TxtSpec").val(TotalSPEC);
}

function ValidateQty(Cond, AddUpdate) {
    var ReAudit = $("#DDLReaudit").find('option:selected').val();
    if (ReAudit == 1) {
        if (AddUpdate == 1)
            var OldAuditQty = $("#TxtAuditQty").attr("title");
        var CurrAuditQty = $("#TxtAuditQty").val();
        if (parseFloat(OldAuditQty) < parseFloat(CurrAuditQty)) {
            alert('Re Audit Qty can`t be more than Failed Qty !');
            return false;
        }
        else {
            return true;
        }
    }


    var SelRow = $("#HSelRow").val();

    var TotalAuditQty = 0;
    var rowCount = $('#tblDefect_and_Solution tr').length - 1;

    var KeyNumber = $("#ddlKeyNumber").find("option:selected").text();

    for (var row = 1; row < rowCount; row++) {
        var LblKeyNumber = $("#LblKeyNumber" + row).text();
        var Reaudit = $("#LblReAudit" + row).text();
        if (Reaudit.trim() != 'RE AUDIT'.trim() && (KeyNumber == LblKeyNumber || Cond == 1)) {
            if (AddUpdate == 0 && SelRow == row)
                continue;

            TotalAuditQty += parseFloat($("#LblAuditQty" + row).text());
        }
    }

    var CurrAuduitQty = parseFloat($("#TxtAuditQty").val() == "" ? "0" : $("#TxtAuditQty").val());

    var AlreadyQty = (parseFloat(TotalAuditQty) + parseFloat(CurrAuduitQty));

    if (Cond == 0) {
        var ProdQty = $("#ddlKeyNumber").find("option:selected").val();
        if (AlreadyQty > parseFloat(ProdQty)) {
            alert('Production Qty (' + ProdQty + ') not match with Audit Qty (' + AlreadyQty + ')')
            return false;
        }
    }

    if (Cond == 1) {
        var ProdQty = $("#ddlLineNo").find("option:selected").attr("title");
        if (parseFloat(TotalAuditQty) != parseFloat(ProdQty)) {
            alert('Production Qty (' + ProdQty + ') not match with Audit Qty (' + TotalAuditQty + ')')
            return false;
        }
    }

}


function SubmitUpdateEmail() {
    var Email = $('#txtEmail').val();
    var userName = $("#HUserName").val();
    $.ajax({
        type: 'POST',
        url: PageURL + "/UpdateEmail",
        data: "{Email:" + JSON.stringify(Email) + ",UserName:" + JSON.stringify(userName) + "}",
        contentType: 'application/json; charset=utf-8',
        dataType: 'json',
        success: function (res) {
            alert('Email Updated SuccesFully !!')
        }
    })
}



function showPopup() {
    document.getElementById("DvMail").style.display = "block";
    document.getElementById("modalOverlay").style.display = "block";
}

function hidePopup() {
    document.getElementById("DvMail").style.display = "none";
    document.getElementById("modalOverlay").style.display = "none";
    window.location.reload();
}



