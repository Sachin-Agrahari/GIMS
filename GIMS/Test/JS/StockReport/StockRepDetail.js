var URL = "StockReportDetail.aspx";
$(document).ready(function () {
    BindReport();

  
});


function BindReport() {
    $("#TblStocKDet").empty();
    // $("#TblStockReport").find("tr:gt(0)").remove();
    var KeyNo = 0;
    var Buyer = 0;
    var Style = 0;
    var Fabric = 0;
    var Print = 0;
    var Color = 0;
    var Quality = 0;

    var StrTable = "";
    var SubTable = "";
    var RowNo = 0;
    $.ajax(
    {
        type: "GET",
        url: URL + "/BindStock",
        contentType: "application/json; charset=utf-8",

        data: { Key_Number: JSON.stringify(KeyNo), Buyer: JSON.stringify(Buyer), Style: JSON.stringify(Style), Fabric: JSON.stringify(Fabric), Print: JSON.stringify(Print), Color: JSON.stringify(Color), Quality: JSON.stringify(Quality) },
        dataType: "json",
        async: false,
        success: function (response) {
            var CheckImgId = "";
            var RowSpan = 1;

            var img ="";
            var i=0;
            var str = '<table width="1000px" class="table">';

            $.each(response.d, function () 
            {
                if(img !=  this.ImgID)
                {
                    if(i != 0 )
                    {
                        str += '</table></td></tr>';
                    }

                    i++;

                    str += '<tr> <td>';                
                    str += '<img src="ImageHander.ashx?ImgID=' + this.ImgID + ' "  style="width:100px;height:100px"></img>';
                    str += '</td> <td>';

                    str += '<table width="100%" ';
                    str += '<tr style="border-bottom:1px solid ;"><td >';
                    str += '<table width="100%" ><tr><td>Style: ' + this.STYLE + '<td><td style="Padding:Left:50px">Key Number :' + this.Key_Number + '<td><td style="Padding:Left:50px;width:100px">  Qty:' + this.Act_LeftOver + '<td><td style="Padding:Left:50px"> Rack No :' + this.RackNo + '<td><td style="Padding:Left:50px">  Bin No :' + this.BinNo + '<td></tr></table>';
                  //  str += ' Style: ' + this.STYLE + '</Br> Key Number :' + this.Key_Number + '   Qty:' + this.Act_LeftOver + '   Rack No :' + this.RackNo + '</Br> Bin No :' + this.BinNo + ' ';
                    str += '</td></tr>';
                }
                else
                {
                    str += '<tr style="border-bottom:1px solid ;"><td>';
                    str += '<table width="100%"><tr><td>Style: ' + this.STYLE + '<td><td style="Padding:Left:50px">Key Number :' + this.Key_Number + '<td><td style="Padding:Left:50px;width:100px">  Qty:' + this.Act_LeftOver + '<td><td style="Padding:Left:50px"> Rack No :' + this.RackNo + '<td><td style="Padding:Left:50px">  Bin No :' + this.BinNo + '<td></tr></table>';
                    //str += ' Style: ' + this.STYLE + '<span style="padding-Left:50px">Key Number :' + this.Key_Number + '</span> <span style="padding-Left:50px;padding-right:50px;">  Qty:' + this.Act_LeftOver + '</span> <span style="padding-right:50px">    Rack No :' + this.RackNo + '</span> <span style="padding-right:0px"> Bin No :' + this.BinNo + ' </span>'; str += "</td></tr>";
                }

                img =  this.ImgID;
            });

            //$.each(response.d, function () {
            //    RowNo += 1;


            //    StrTable += '<tr>';
            //    StrTable += '<td style="width:100px;height:150px" colspan=' + RowSpan + '><img src="ImageHander.ashx?ImgID=' + this.ImgID + ' "  style="width:100px;height:100px"></img></td>';
            //    StrTable += '<td> <table>';
            //    if (CheckImgId != this.ImgID) {                                       
            //        StrTable += '<tr><td>Style: ' + this.STYLE + '</Br> Key Number :' + this.Key_Number + '</Br>Qty:' + this.Act_LeftOver + '</Br> Rack No :' + this.RackNo + '</Br> Bin No :' + this.BinNo + ' </td></tr>';
            //       // CheckImgId = this.ImgID;
            //    } else {
            //        StrTable += '</Table>';
                    
            //    }

            //    StrTable += '</tr>';


            //});
            

            $("#TblStocKDet").append(str);
        },
        failure: function (errMsg) {
            alert(errMsg)
            $('#errorMessage').text(errMsg);
        }
    });
}