var app = angular.module('ang_OrderSummary', ['angularUtils.directives.dirPagination', 'angular.filter'])
    .config(['$locationProvider', function ($locationProvider) { $locationProvider.html5Mode({ enabled: true, requireBase: false }); }]);

app.controller('Orderdata', function ($scope, $http, $window, $filter, $location) {

    $scope.Key_Number = $location.search().Key_Number.trim();

    $http.get("http://localhost:50229/api/StyleCosting/BindOrderSummary?keyno=" + $scope.Key_Number).success(function (response) {
        for (var i = 0; i < response.length; i++) {
            $scope.TOTAL_QUANTITY = response[i].TOTAL_QUANTITY;
            $scope.STYLENO = response[i].STYLENO;
            $scope.KEY_NUMBER = response[i].KEY_NUMBER;
            $scope.long_description = response[i].long_description;
            $scope.season = response[i].season;
            $scope.AGDesc = response[i].AGDesc;
            $scope.Buyer_Name = response[i].Buyer_Name;
            $scope.brand = response[i].brand;
            $scope.FABRIC = response[i].FABRIC;
            $scope.QUALITY = response[i].QUALITY;
            $scope.Merchant = response[i].Merchant;
            $scope.ProdMerchant = response[i].ProdMerchant;
            $scope.Shipped_Quantity = response[i].Shipped_Quantity;
            $scope.ORDER_DATE1 = response[i].ORDER_DATE1;
            $scope.OrderConfirmTNA = response[i].ORDER_DATE1;
            $scope.DelDate = response[i].Ex_Factory_Date1;
            $scope.Avg_Rate = response[i].Avg_Rate + " " + response[i].Currency_Type + "  " + (response[i].Approx == "0" ? "Cnfmd." : "Approx");
            $scope.Cut_Qty = response[i].TotalCutQty
            $scope.Shipped_Quantity = response[i].TotalShippedQuantity
            $scope.CutPer = response[i].CutPer
            $scope.ShipPer = response[i].ShipPer;
            $scope.ShippedStatus = response[i].ShippedStatus;
            $scope.LeadTime = response[i].LeadTime;
            $scope.AvailableDays = response[i].AvailableDays;
            $scope.Eff = response[i].Eff;
            $scope.IETarget = response[i].IETarget;
            $scope.ProdPremises = response[i].ProdPremises;
            $scope.SpecSheetID = response[i].SpecSheetID;
        }
        
    });

    $http.get("http://localhost:50229/api/StyleCosting/BindOrder_EPD_Fabric_Data?keyno=" + $scope.Key_Number).success(function (response) {

        $scope.Fabricdata = [];

        for (var i = 0; i < response.length; i++) {          
            $scope.Fabricdata.push({ Fabric: response[i].Fabric, Colour: response[i].Color });
        }
    });

    //$scope.EmployeeLink = function (Code, CompanyName) {
    //    var url = "http://localhost:50229/api/StyleCosting/BindOrderSummary?keyno=" + $scope.Key_Number + "";
    //    window.open(url, 'POpEmpDetail', 'width=1300,height=1000,left=100,top=200,resizable=yes,status=no,toolbar=no,menubar=no,location=no,scrollbars=1');
    //}

    //$scope.sort = function (keyname) {
    //    $scope.sortKey = keyname;   //set the sortKey to the param passed
    //    $scope.reverse = !$scope.reverse; //if true make it false and vice versa
    //}

});