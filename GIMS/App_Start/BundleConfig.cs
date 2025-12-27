using System.Web;
using System.Web.Optimization; 

namespace GIMS
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
           // bundles.Add(new BabelBundle("~/bundles/main").Include("~/React/FirstReactApp.jsx"));

            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js",
                         "~/JS/CommnUserControl/Validation.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            //bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
            //          "~/Scripts/bootstrap.js",
            //          "~/Content/notifire/notij.js",
            //          "~/Content/Validation/valid.js",
            //          //"~/Content/datetimepicker-master/build/jquery.datetimepicker.full.js",
            //          "~/Content/datetimepicker-master/jquery.js",
            //          "~/Content/datetimepicker-master/build/jquery.datetimepicker.full.js",
            //         // "~/Content/datetimepicker-master/jquery.datetimepicker.js",
            //        //  "~/Content/datetimepicker-master/jquery.datetimepicker.min.js",
            //          "~/Scripts/respond.js"));


            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Content/notifire/notij.js",
                      "~/Content/Validation/valid.js",
                      //"~/Content/datetimepicker-master/build/jquery.datetimepicker.full.js",
                      "~/Content/datetimepicker-master/jquery.js",
                      "~/Content/datetimepicker-master/build/jquery.datetimepicker.full.js",
                      // "~/Content/datetimepicker-master/jquery.datetimepicker.js",
                      //  "~/Content/datetimepicker-master/jquery.datetimepicker.min.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new ScriptBundle("~/bundles/select2js").Include(
                         "~/Content/theme/plugins/select2/js/select2.full.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/JSDataTable").Include(
                  "~/Content/DataTable/new/jquery.dataTables.min.js",
                  "~/Content/DataTable/new/dataTables.buttons.min.js",
                  "~/Content/DataTable/new/jszip.min.js",
                  "~/Content/DataTable/new/pdfmake.min.js",
                  "~/Content/DataTable/new/vfs_fonts.js",                
                  "~/Content/DataTable/new/buttons.html5.min.js"));

            bundles.Add(new ScriptBundle("~/bundles/JSModelPopup").Include(
                "~/Content/ModelPopup/jquery.unobtrusive-ajax.js",
                "~/Content/ModelPopup/modaldialog.js"));

            bundles.Add(new ScriptBundle("~/bundles/JSbootstrap5.3").Include(
                "~/bootstrap-5.3.0/js/bootstrap.min.js"));

            bundles.Add(new StyleBundle("~/bundles/select2").Include(
                    "~/Content/theme/plugins/select2/css/select2.min.css"));


            bundles.Add(new StyleBundle("~/bundles/css").Include(
                      "~/Content/bootstrap.css",
                      "~/Content/site.css"));

            bundles.Add(new StyleBundle("~/bundles/bootstrapCss").Include(
                      "~/Content/bootstrap.css"));

            bundles.Add(new StyleBundle("~/bundles/theme").Include(
                      "~/Content/theme/bootstrap/css/bootstrap.min.css",
                      "~/Content/theme/offline/css/font-awesome.min.css",
                      "~/Content/theme/offline/css/font-awesome.css",
                      "~/Content/theme/offline/css/ionicons.min.css",
                      "~/Content/theme/dist/css/AdminLTE.min.css",
                      "~/Content/theme/theme/dist/css/skins/_all-skins.min.css",
                      "~/Content/theme/plugins/iCheck/flat/blue.css",
                      "~/Content/theme/plugins/morris/morris.css",
                      "~/Content/theme/plugins/jvectormap/jquery-jvectormap-1.2.2.css",
                      "~/Content/theme/plugins/datepicker/datepicker3.css",
                      "~/Content/theme/plugins/daterangepicker/daterangepicker-bs3.css",
                      "~/Content/theme/plugins/bootstrap-wysihtml5/bootstrap3-wysihtml5.min.css",
                      "~/Content/datetimepicker-master/jquery.datetimepicker.css",
                      "~/Content/notifire/noti.css",
                      "~/Content/theme/plugins/bootstrap-wysihtml5/bootstrap3-wysihtml5.min.css"));

            bundles.Add(new StyleBundle("~/bundles/DataTable").Include(
                      "~/Content/DataTable/new/dataTables.bootstrap.css",
                      "~/Content/DataTable/new/jquery.dataTables.min.css",
                      "~/Content/DataTable/new/buttons.dataTables.min.css"));

            bundles.Add(new StyleBundle("~/bundles/ModelPopup").Include(
                    "~/Content/ModelPopup/base/jquery.ui.all.css"));

            bundles.Add(new StyleBundle("~/bundles/bootstrap5.3").Include(
                 "~/bootstrap-5.3.0/css/bootstrap.css"));

        }
    }
}
