var app = angular.module('ang_ShippedSummary', ['angularUtils.directives.dirPagination', 'angular.filter'])
    .config(['$locationProvider', function ($locationProvider) { $locationProvider.html5Mode({ enabled: true, requireBase: false }); }]);

app.controller('Shippeddata', function ($scope, $http, $window, $filter, $location) {

    $scope.Key_Number = $location.search().Key_Number.trim();
    $scope.host = $location.$$host+":"+$location.$$port;    
    $scope.URL = "";

    $http.get('http://' + $scope.host + '/URL.txt').success(function (data) {
        $scope.URL = data;

        $http.get($scope.URL + "/api/StyleCosting/ShippedSummary?key=" + $scope.Key_Number).success(function (response) {

            $scope.listOfData = response;
            //for (var i = 0; i < response.length; i++) {
            //    $scope.StyleNo = response[i].StyleNo;
              
            //}

        });

    });

});