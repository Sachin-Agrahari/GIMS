<%@ Page Language="C#" AutoEventWireup="true" Inherits="Default2" Codebehind="Default2.aspx.cs" %>

<%@ Register assembly="CrystalDecisions.Web, Version=13.0.3500.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" namespace="CrystalDecisions.Web" tagprefix="CR" %>

<!doctype html>
<html lang="en">

<head runat="server">
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0, maximum-scale=1.0, minimum-scale=1.0, user-scalable=no, shrink-to-fit=no" />
    <!-- Begin SEO tag -->
    <title>Infinite Multiple Level Dropdown Menu base on Bootstrap</title>
    <%--    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/js/bootstrap.min.js"></script>--%>

    <script src="/JS/CommnUserControl/jquery-1.12.4.js"></script>
    <script src="/ExportOrder/bootstrap/js/bootstrap.min.js"></script>
    <link href="JS/CommnUserControl/bootstrap.min.css" rel="stylesheet" />

    <script>
        !function (e) {
            var t = {};
            function r(n) {
                if (t[n]) return t[n].exports;
                var o = t[n] = { i: n, l: !1, exports: {} };
                return e[n].call(o.exports, o, o.exports, r), o.l = !0, o.exports
            } r.m = e, r.c = t, r.d = function (e, t, n) { r.o(e, t) || Object.defineProperty(e, t, { enumerable: !0, get: n }) }, r.r = function (e) { "undefined" != typeof Symbol && Symbol.toStringTag && Object.defineProperty(e, Symbol.toStringTag, { value: "Module" }), Object.defineProperty(e, "__esModule", { value: !0 }) }, r.t = function (e, t) { if (1 & t && (e = r(e)), 8 & t) return e; if (4 & t && "object" == typeof e && e && e.__esModule) return e; var n = Object.create(null); if (r.r(n), Object.defineProperty(n, "default", { enumerable: !0, value: e }), 2 & t && "string" != typeof e) for (var o in e) r.d(n, o, function (t) { return e[t] }.bind(null, o)); return n }, r.n = function (e) { var t = e && e.__esModule ? function () { return e.default } : function () { return e }; return r.d(t, "a", t), t }, r.o = function (e, t) { return Object.prototype.hasOwnProperty.call(e, t) }, r.p = "/", r(r.s = 2)
        }([, , function (e, t, r) { e.exports = r(3) }, function (e, t) {
            for (var r = document.querySelectorAll(".sidebar-item.has-sub"), n = function () {
                var e = r[o]; r[o].querySelector(".sidebar-link").addEventListener("click", (function (t) {
                t.preventDefault(); var r = e.querySelector(".submenu");

                style = "background-color: yellowgreen;"

                $('.' + r.attributes[1].nodeValue + '.active').removeClass('active');

                 var CheckVal = r.classList.contains("active");
                $('.' + r.attributes[1].nodeValue + '.active').removeClass('active');
                CheckVal ? r.classList.remove("active") : r.classList.add("active")

                $('li').on('click', function () {
                    $('ul').removeClass('active_li');
                    $(this).add("active_li");
                 });

            }))
            }, o = 0; o < r.length; o++) n();



        }]);

        function Li_Click(Ctrl) {
            $('li').removeClass('active_li');
            $(Ctrl).add("active_li");
        };

    </script>
    <style>
        .active_li {
            background-color: yellowgreen;
        }

        .dropdown-submenu {
            position: relative;
        }

            .dropdown-submenu .dropdown-menu {
                top: 0;
                left: 100%;
                margin-top: -1px;
            }
    </style>

</head>

<body class="">

    <form id="form2" runat="server">
        <div class="dropdown">
            <button class="btn btn-default dropdown-toggle" type="button" data-toggle="dropdown">
                Tutorials
    <span class="caret"></span>
            </button>
            <ul class="dropdown-menu">
                <li><a tabindex="-1" href="#">HTML</a></li>
                <li><a tabindex="-1" href="#">CSS</a></li>
                <li class="dropdown-submenu">
                    <a class="test" tabindex="-1" href="#">New dropdown <span class="caret"></span></a>
                    <ul class="dropdown-menu">
                        <li><a tabindex="-1" href="#">2nd level dropdown</a></li>
                        <li><a tabindex="-1" href="#">2nd level dropdown</a></li>
                        <li class="dropdown-submenu">
                            <a class="test" href="#">Another dropdown <span class="caret"></span></a>
                            <ul class="dropdown-menu">
                                <li><a href="#">3rd level dropdown</a></li>
                                <li><a href="#">3rd level dropdown</a></li>
                            </ul>
                        </li>
                    </ul>
                </li>
            </ul>
        </div>


    <script>
        $(document).ready(function () {
            $('.dropdown-submenu a.test').on("click", function (e) {
                $(this).next('ul').toggle();
                e.stopPropagation();
                e.preventDefault();
            });
        });
    </script>

        <CR:CrystalReportSource ID="CrystalReportSource1" runat="server">
            <Report FileName="CrystalReport1.rpt">
            </Report>
        </CR:CrystalReportSource>
    </form>


    </body>

</html>
