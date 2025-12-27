var app = angular.module('angularTable', ['angularUtils.directives.dirPagination', 'angular.filter'])
    .config(['$locationProvider', function ($locationProvider) { $locationProvider.html5Mode({ enabled: true, requireBase: false }); }]);;

app.controller('listdata', function ($scope, $http, $window, $filter, $location) {
    
    $scope.access = $location.search().hide.trim();
    $scope.FDate = $('#FDate').val();
    $scope.TDate = $('#TDate').val();
    $scope.checkboxStaff = 1;
    $scope.checkboxWorker = 0;

    $scope.EmployeeLink = function (Code, CompanyName) {
        
        var url = "../CompleteDetail/Default.aspx?Code=" + Code + "&Company=" + CompanyName + "";
        window.open(url, 'POpEmpDetail', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
    }


    $scope.$watch(function () {
        return $scope.checkboxStaff;
    }, function () {
        $scope.checkboxStaff = Number($scope.checkboxStaff);
    }, true);

    $scope.$watch(function () {
        return $scope.checkboxWorker;
    }, function () {
        $scope.checkboxWorker = Number($scope.checkboxWorker);
    }, false);

    $scope.pageSize = 10;
    $scope.users = [];
    $scope.data = {
        status: 1
    };

    $scope.checkAll = function () {
        angular.forEach($scope.users, function (user) {
            user.checked = $scope.selectAll;
        });
    };

    $('#FDate').datepicker({
        dateFormat: 'dd-M-yy',
        changeMonth: true,
        changeYear: true,
        onSelect: function (date) {
            $scope.FDate = date;
            $scope.$apply();
        }
    });

    $('#TDate').datepicker({
        dateFormat: 'dd-M-yy',
        changeMonth: true,
        changeYear: true,
        onSelect: function (date) {
            $scope.TDate = date;
            $scope.$apply();
        }
    });
    var row = ""

    function generateTable(data) {
        var html = '';

        if (typeof (data[0]) === 'undefined') {
            return null;
        }

        if (data[0].constructor === Object) {
            for (var row in data) {
                html += '<tr>\r\n';
                for (var item in data[row]) {
                    html += '<td style="border: 1px solid black !important;">' + data[row][item] + '</td>\r\n';
                }
                html += '</tr>\r\n';
            }
        }
        var el = "";
        // append to the element's content
        el += html;

        var a = window.open('', '', 'height=500, width=950');
        a.document.write('<html>');
        a.document.write('<style type="text/css" media="print"> @page {size:  auto; margin: 0mm;}html{background-color: #FFFFFF; margin: 0px;}table{margin: 0mm;font-size:16px !important;font-family:Calibri !important;}</style>');
        a.document.write('<body>');
        a.document.write('<table border="1" cellspacing="0" class="cell-border tblGD" cellpadding="3" bordercolor="#7e7e7e" style="font-size:12px;border-collapse: collapse;width:100%">');
        a.document.write('<tr style="background-color: #c0c0c0; border-bottom: solid 1px #000000;">')
        a.document.write('<th>Code')
        a.document.write('</th>')
        a.document.write('<th>Employee')
        a.document.write('</th>')
        a.document.write('<th>Location')
        a.document.write('</th>')
        a.document.write('<th>Father Name')
        a.document.write('</th>')
        a.document.write('<th>DOJ')
        a.document.write('</th>')
        a.document.write('<th>Department')
        a.document.write('</th>')
        a.document.write('<th>Designation')
        a.document.write('</th>')
        a.document.write('<th>Email ID')
        a.document.write('</th>')
        a.document.write('<th>Ext. No.')
        a.document.write('</th>')
        a.document.write('<th>Reporting To')
        a.document.write('</th>')
        a.document.write('</tr>')
        a.document.write(el);
        a.document.write('</table>');
        a.document.write('</body></html>');
        a.document.close();
        a.print();
    }

    $scope.getSelected = function () {
        var ar = $scope.users.filter(
          function (value) {
              if (value.checked == 1) {
                  return true;
              } else {
                  return false;
              }
          });
        let ar_new = ar.map(function (obj) {
            return {
                Code: obj.Code,
                EmployeeName: obj.EmployeeName,
                LOCATION_NAME: obj.LOCATION_NAME,
                FATHER_NAME: obj.FATHER_NAME,
                DOJ: obj.DOJ,
                DEPARTMENT_NAME: obj.DEPARTMENT_NAME,
                DESIGNATION_NAME: obj.DESIGNATION_NAME,
                E_MAIL: obj.E_MAIL,
                ContactExtNo: obj.ContactExtNo,
                Reporting_TO: obj.Reporting_TO
            }
        });
        console.log(ar_new);
        generateTable(ar_new);
    };
    /*$scope.$watch('Fdate', function (newValue) {
        $scope.newFdate = $filter('date')(newValue, 'dd-M-yyyy');
    });

    $scope.$watch('Tdate', function (newValue) {
        $scope.newTdate = $filter('date')(newValue, 'dd-M-yyyy');
    });*/

    $http.get("http://192.168.41.19:93/Api/Employee/?Status=" + $scope.data.status + "&Fdate&Tdate&Staff=1&Worker=0").success(function (response) {
        $scope.users = response;  //ajax request to fetch data into $scope.data
        $scope.headers = Object.keys($scope.users[0]);
    });

    $scope.showStatus = function () {
        $http.get("http://192.168.41.19:93/Api/Employee/?Status=" + $scope.data.status + "&Fdate=" + $scope.FDate + "&Tdate=" + $scope.TDate + "&Staff=" + $scope.checkboxStaff + "&Worker=" + $scope.checkboxWorker).success(function (response) {
            $scope.users = response;
            $scope.headers = Object.keys($scope.users[0]);
        });
    }

    $scope.sort = function (keyname) {
        $scope.sortKey = keyname;   //set the sortKey to the param passed
        $scope.reverse = !$scope.reverse; //if true make it false and vice versa
    }

});

app.filter('customSearch', [function () {

    return function (data, EmployeeName, DEPARTMENT_NAME, LOCATION_NAME) {
        var output = [];
        if (!!EmployeeName && !!DEPARTMENT_NAME && !!LOCATION_NAME) {
            EmployeeName = EmployeeName.toLowerCase();
            DEPARTMENT_NAME = DEPARTMENT_NAME.toLowerCase()
            LOCATION_NAME = LOCATION_NAME.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(EmployeeName) !== -1 && data[i].DEPARTMENT_NAME.toLowerCase().indexOf(DEPARTMENT_NAME) !== -1 && data[i].LOCATION_NAME.toLowerCase().indexOf(LOCATION_NAME) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!EmployeeName && !!DEPARTMENT_NAME) {
            EmployeeName = EmployeeName.toLowerCase();
            DEPARTMENT_NAME = DEPARTMENT_NAME.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(EmployeeName) !== -1 && data[i].DEPARTMENT_NAME.toLowerCase().indexOf(DEPARTMENT_NAME) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!EmployeeName && !!LOCATION_NAME) {
            EmployeeName = EmployeeName.toLowerCase();
            LOCATION_NAME = LOCATION_NAME.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(EmployeeName) !== -1 && data[i].LOCATION_NAME.toLowerCase().indexOf(LOCATION_NAME) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!DEPARTMENT_NAME && !!LOCATION_NAME) {
            DEPARTMENT_NAME = DEPARTMENT_NAME.toLowerCase();
            LOCATION_NAME = LOCATION_NAME.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(DEPARTMENT_NAME) !== -1 && data[i].LOCATION_NAME.toLowerCase().indexOf(LOCATION_NAME) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!EmployeeName) {
            EmployeeName = EmployeeName.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].EmployeeName.toLowerCase().indexOf(EmployeeName) !== -1) {
                    output.push(data[i]);
                }
            }
        } else if (!!LOCATION_NAME) {
            LOCATION_NAME = LOCATION_NAME.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].LOCATION_NAME.toLowerCase().indexOf(LOCATION_NAME) !== -1) {
                    output.push(data[i]);
                }
            }
        } else if (!!DEPARTMENT_NAME) {
            DEPARTMENT_NAME = DEPARTMENT_NAME.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(DEPARTMENT_NAME) !== -1) {
                    output.push(data[i]);
                }
            }
        } else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchtwo', [function () {

    return function (data, columnstwoa, columnstwob, columnstwoc) {
        var output = [];
        if (!!columnstwoa && !!columnstwob && !!columnstwoc) {
            columnstwoa = columnstwoa.toLowerCase();
            columnstwob = columnstwob.toLowerCase();
            columnstwoc = columnstwoc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoa) !== -1 || data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwob) !== -1 || data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnstwoa && !!columnstwob) {
            columnstwoa = columnstwoa.toLowerCase();
            columnstwob = columnstwob.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoa) !== -1 || data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwob) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnstwob && !!columnstwoc) {
            columnstwob = columnstwob.toLowerCase();
            columnstwoc = columnstwoc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwob) !== -1 || data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnstwoc && !!columnstwoa) {
            columnstwoc = columnstwoc.toLowerCase();
            columnstwoa = columnstwoa.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoc) !== -1 || data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoa) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnstwoa) {
            columnstwoa = columnstwoa.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoa) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnstwob) {
            columnstwob = columnstwob.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwob) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnstwoc) {
            columnstwoc = columnstwoc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].LOCATION_NAME.toLowerCase().indexOf(columnstwoc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchthree', [function () {

    return function (data, columnsthreea, columnsthreeb, columnsthreec) {
        var output = [];
        if (!!columnsthreea && !!columnsthreeb && !!columnsthreec) {
            columnsthreea = columnsthreea.toLowerCase();
            columnsthreeb = columnsthreeb.toLowerCase();
            columnsthreec = columnsthreec.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Code.toLowerCase().indexOf(columnsthreea) !== -1 || data[i].Code.toLowerCase().indexOf(columnsthreeb) !== -1 || data[i].Code.toLowerCase().indexOf(columnsthreec) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsthreea && !!columnsthreeb) {
            columnsthreea = columnsthreea.toLowerCase();
            columnsthreeb = columnsthreeb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Code.toLowerCase().indexOf(columnsthreea) !== -1 || data[i].Code.toLowerCase().indexOf(columnsthreeb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsthreeb && !!columnsthreec) {
            columnsthreeb = columnsthreeb.toLowerCase();
            columnsthreec = columnsthreec.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Code.toLowerCase().indexOf(columnsthreeb) !== -1 || data[i].Code.toLowerCase().indexOf(columnsthreec) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsthreec && !!columnsthreea) {
            columnsthreec = columnsthreec.toLowerCase();
            columnsthreea = columnsthreea.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Code.toLowerCase().indexOf(columnsthreec) !== -1 || data[i].Code.toLowerCase().indexOf(columnsthreea) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsthreea) {
            columnsthreea = columnsthreea.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].Code.toLowerCase().indexOf(columnsthreea) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsthreeb) {
            columnsthreeb = columnsthreeb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].Code.toLowerCase().indexOf(columnsthreeb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsthreec) {
            columnsthreec = columnsthreec.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].Code.toLowerCase().indexOf(columnsthreec) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchfour', [function () {

    return function (data, columnsfoura, columnsfourb, columnsfourc) {
        var output = [];
        if (!!columnsfoura && !!columnsfourb && !!columnsfourc) {
            columnsfoura = columnsfoura.toLowerCase();
            columnsfourb = columnsfourb.toLowerCase();
            columnsfourc = columnsfourc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfoura) !== -1 || data[i].EmployeeName.toLowerCase().indexOf(columnsfourb) !== -1 || data[i].EmployeeName.toLowerCase().indexOf(columnsfourc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsfoura && !!columnsfourb) {
            columnsfoura = columnsfoura.toLowerCase();
            columnsfourb = columnsfourb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfoura) !== -1 || data[i].EmployeeName.toLowerCase().indexOf(columnsfourb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsfourb && !!columnsfourc) {
            columnsfourb = columnsfourb.toLowerCase();
            columnsfourc = columnsfourc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfourb) !== -1 || data[i].EmployeeName.toLowerCase().indexOf(columnsfourc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsfourc && !!columnsfoura) {
            columnsfourc = columnsfourc.toLowerCase();
            columnsfoura = columnsfoura.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfourc) !== -1 || data[i].EmployeeName.toLowerCase().indexOf(columnsfoura) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsfoura) {
            columnsfoura = columnsfoura.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfoura) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsfourb) {
            columnsfourb = columnsfourb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfourb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsfourc) {
            columnsfourc = columnsfourc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].EmployeeName.toLowerCase().indexOf(columnsfourc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchfive', [function () {

    return function (data, columnsfivea, columnsfiveb, columnsfivec) {
        var output = [];
        if (!!columnsfivea && !!columnsfiveb && !!columnsfivec) {
            columnsfivea = columnsfivea.toLowerCase();
            columnsfiveb = columnsfiveb.toLowerCase();
            columnsfivec = columnsfivec.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivea) !== -1 || data[i].FATHER_NAME.toLowerCase().indexOf(columnsfiveb) !== -1 || data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivec) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsfivea && !!columnsfiveb) {
            columnsfivea = columnsfivea.toLowerCase();
            columnsfiveb = columnsfiveb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivea) !== -1 || data[i].FATHER_NAME.toLowerCase().indexOf(columnsfiveb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsfiveb && !!columnsfivec) {
            columnsfiveb = columnsfiveb.toLowerCase();
            columnsfivec = columnsfivec.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfiveb) !== -1 || data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivec) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsfivec && !!columnsfivea) {
            columnsfivec = columnsfivec.toLowerCase();
            columnsfivea = columnsfivea.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivec) !== -1 || data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivea) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsfivea) {
            columnsfivea = columnsfivea.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivea) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsfiveb) {
            columnsfiveb = columnsfiveb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfiveb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsfivec) {
            columnsfivec = columnsfivec.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].FATHER_NAME.toLowerCase().indexOf(columnsfivec) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchsix', [function () {

    return function (data, columnssixa, columnssixb, columnssixc) {
        var output = [];
        if (!!columnssixa && !!columnssixb && !!columnssixc) {
            columnssixa = columnssixa.toLowerCase();
            columnssixb = columnssixb.toLowerCase();
            columnssixc = columnssixc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DOJ.toLowerCase().indexOf(columnssixa) !== -1 || data[i].DOJ.toLowerCase().indexOf(columnssixb) !== -1 || data[i].DOJ.toLowerCase().indexOf(columnssixc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnssixa && !!columnssixb) {
            columnssixa = columnssixa.toLowerCase();
            columnssixb = columnssixb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DOJ.toLowerCase().indexOf(columnssixa) !== -1 || data[i].DOJ.toLowerCase().indexOf(columnssixb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnssixb && !!columnssixc) {
            columnssixb = columnssixb.toLowerCase();
            columnssixc = columnssixc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DOJ.toLowerCase().indexOf(columnssixb) !== -1 || data[i].DOJ.toLowerCase().indexOf(columnssixc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnssixc && !!columnssixa) {
            columnssixc = columnssixc.toLowerCase();
            columnssixa = columnssixa.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DOJ.toLowerCase().indexOf(columnssixc) !== -1 || data[i].DOJ.toLowerCase().indexOf(columnssixa) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnssixa) {
            columnssixa = columnssixa.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DOJ.toLowerCase().indexOf(columnssixa) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnssixb) {
            columnssixb = columnssixb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DOJ.toLowerCase().indexOf(columnssixb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnssixc) {
            columnssixc = columnssixc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DOJ.toLowerCase().indexOf(columnssixc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchseven', [function () {

    return function (data, columnssevena, columnssevenb, columnssevenc) {
        var output = [];
        if (!!columnssevena && !!columnssevenb && !!columnssevenc) {
            columnssevena = columnssevena.toLowerCase();
            columnssevenb = columnssevenb.toLowerCase();
            columnssevenc = columnssevenc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevena) !== -1 || data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenb) !== -1 || data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnssevena && !!columnssevenb) {
            columnssevena = columnssevena.toLowerCase();
            columnssevenb = columnssevenb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevena) !== -1 || data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnssevenb && !!columnssevenc) {
            columnssevenb = columnssevenb.toLowerCase();
            columnssevenc = columnssevenc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenb) !== -1 || data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnssevenc && !!columnssevena) {
            columnssevenc = columnssevenc.toLowerCase();
            columnssevena = columnssevena.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenc) !== -1 || data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevena) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnssevena) {
            columnssevena = columnssevena.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevena) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnssevenb) {
            columnssevenb = columnssevenb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnssevenc) {
            columnssevenc = columnssevenc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DEPARTMENT_NAME.toLowerCase().indexOf(columnssevenc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearcheight', [function () {

    return function (data, columnseighta, columnseightb, columnseightc) {
        var output = [];
        if (!!columnseighta && !!columnseightb && !!columnseightc) {
            columnseighta = columnseighta.toLowerCase();
            columnseightb = columnseightb.toLowerCase();
            columnseightc = columnseightc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseighta) !== -1 || data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightb) !== -1 || data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnseighta && !!columnseightb) {
            columnseighta = columnseighta.toLowerCase();
            columnseightb = columnseightb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseighta) !== -1 || data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnseightb && !!columnseightc) {
            columnseightb = columnseightb.toLowerCase();
            columnseightc = columnseightc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightb) !== -1 || data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnseightc && !!columnseighta) {
            columnseightc = columnseightc.toLowerCase();
            columnseighta = columnseighta.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightc) !== -1 || data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseighta) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnseighta) {
            columnseighta = columnseighta.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseighta) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnseightb) {
            columnseightb = columnseightb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnseightc) {
            columnseightc = columnseightc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].DESIGNATION_NAME.toLowerCase().indexOf(columnseightc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchnine', [function () {

    return function (data, columnsninea, columnsnineb, columnsninec) {
        var output = [];
        if (!!columnsninea && !!columnsnineb && !!columnsninec) {
            columnsninea = columnsninea.toLowerCase();
            columnsnineb = columnsnineb.toLowerCase();
            columnsninec = columnsninec.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].E_MAIL.toLowerCase().indexOf(columnsninea) !== -1 || data[i].E_MAIL.toLowerCase().indexOf(columnsnineb) !== -1 || data[i].E_MAIL.toLowerCase().indexOf(columnsninec) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsninea && !!columnsnineb) {
            columnsninea = columnsninea.toLowerCase();
            columnsnineb = columnsnineb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].E_MAIL.toLowerCase().indexOf(columnsninea) !== -1 || data[i].E_MAIL.toLowerCase().indexOf(columnsnineb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsnineb && !!columnsninec) {
            columnsnineb = columnsnineb.toLowerCase();
            columnsninec = columnsninec.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].E_MAIL.toLowerCase().indexOf(columnsnineb) !== -1 || data[i].E_MAIL.toLowerCase().indexOf(columnsninec) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnsninec && !!columnsninea) {
            columnsninec = columnsninec.toLowerCase();
            columnsninea = columnsninea.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].E_MAIL.toLowerCase().indexOf(columnsninec) !== -1 || data[i].E_MAIL.toLowerCase().indexOf(columnsninea) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsninea) {
            columnsninea = columnsninea.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].E_MAIL.toLowerCase().indexOf(columnsninea) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsnineb) {
            columnsnineb = columnsnineb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].E_MAIL.toLowerCase().indexOf(columnsnineb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnsninec) {
            columnsninec = columnsninec.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].E_MAIL.toLowerCase().indexOf(columnsninec) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearchten', [function () {

    return function (data, columnstena, columnstenb, columnstenc) {
        var output = [];
        if (!!columnstena && !!columnstenb && !!columnstenc) {
            columnstena = columnstena.toLowerCase();
            columnstenb = columnstenb.toLowerCase();
            columnstenc = columnstenc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstena) !== -1 || data[i].ContactExtNo.toLowerCase().indexOf(columnstenb) !== -1 || data[i].ContactExtNo.toLowerCase().indexOf(columnstenc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnstena && !!columnstenb) {
            columnstena = columnstena.toLowerCase();
            columnstenb = columnstenb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstena) !== -1 || data[i].ContactExtNo.toLowerCase().indexOf(columnstenb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnstenb && !!columnstenc) {
            columnstenb = columnstenb.toLowerCase();
            columnstenc = columnstenc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstenb) !== -1 || data[i].ContactExtNo.toLowerCase().indexOf(columnstenc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnstenc && !!columnstena) {
            columnstenc = columnstenc.toLowerCase();
            columnstena = columnstena.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstenc) !== -1 || data[i].ContactExtNo.toLowerCase().indexOf(columnstena) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnstena) {
            columnstena = columnstena.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstena) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnstenb) {
            columnstenb = columnstenb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstenb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnstenc) {
            columnstenc = columnstenc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].ContactExtNo.toLowerCase().indexOf(columnstenc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);

app.filter('customSearcheleven', [function () {

    return function (data, columnselevena, columnselevenb, columnselevenc) {
        var output = [];
        if (!!columnselevena && !!columnselevenb && !!columnselevenc) {
            columnselevena = columnselevena.toLowerCase();
            columnselevenb = columnselevenb.toLowerCase();
            columnselevenc = columnselevenc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevena) !== -1 || data[i].Reporting_TO.toLowerCase().indexOf(columnselevenb) !== -1 || data[i].Reporting_TO.toLowerCase().indexOf(columnselevenc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnselevena && !!columnselevenb) {
            columnselevena = columnselevena.toLowerCase();
            columnselevenb = columnselevenb.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevena) !== -1 || data[i].Reporting_TO.toLowerCase().indexOf(columnselevenb) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnselevenb && !!columnselevenc) {
            columnselevenb = columnselevenb.toLowerCase();
            columnselevenc = columnselevenc.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevenb) !== -1 || data[i].Reporting_TO.toLowerCase().indexOf(columnselevenc) !== -1) {

                    output.push(data[i]);
                }
            }
        } else if (!!columnselevenc && !!columnselevena) {
            columnselevenc = columnselevenc.toLowerCase();
            columnselevena = columnselevena.toLowerCase();

            for (var i = 0; i < data.length; i++) {

                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevenc) !== -1 || data[i].Reporting_TO.toLowerCase().indexOf(columnselevena) !== -1) {

                    output.push(data[i]);
                }
            }
        }
        else if (!!columnselevena) {
            columnselevena = columnselevena.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevena) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnselevenb) {
            columnselevenb = columnselevenb.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevenb) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else if (!!columnselevenc) {
            columnselevenc = columnselevenc.toLowerCase();
            for (var i = 0; i < data.length; i++) {
                if (data[i].Reporting_TO.toLowerCase().indexOf(columnselevenc) !== -1) {
                    output.push(data[i]);
                }
            }
        }
        else {

            output = data;
        }
        return output;
    }
}]);
