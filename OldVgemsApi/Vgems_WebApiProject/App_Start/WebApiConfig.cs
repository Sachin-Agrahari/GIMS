using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;

namespace Vgems_WebApi
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Web API configuration and services

            // Web API routes 
            //  config.EnableCors(new EnableCorsAttribute("*", "*", "*"));

            var cors = new EnableCorsAttribute("*", "*", "*"); // Allow all origins, headers, and methods
            config.EnableCors(cors);

            config.MapHttpAttributeRoutes();

        

            // api/Country/WithStates
            config.Routes.MapHttpRoute(
              name: "ControllerAndActionOnly",
              routeTemplate: "api/{controller}/{action}",
              defaults: new { },
              constraints: new { action = @"^[a-zA-Z]+([\s][a-zA-Z]+)*$" });

            config.Routes.MapHttpRoute(
                   name: "DefaultApi",
                   routeTemplate: "api/{controller}/{id}",
                   defaults: new { id = RouteParameter.Optional }

               );

            //config.Routes.MapHttpRoute(
            //   name: "Action",
            //   routeTemplate: "api/{controller}/{action}/{id}"
            //);

            config.Formatters.JsonFormatter.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Include;
            var json = config.Formatters.JsonFormatter;
            json.SerializerSettings.PreserveReferencesHandling = Newtonsoft.Json.PreserveReferencesHandling.Objects;

            json.MaxDepth = 50000000;
            config.Formatters.Remove(config.Formatters.XmlFormatter);


            //var jsonFormatter = config.Formatters.JsonFormatter;
            //jsonFormatter.SerializerSettings.MaxDepth = 256; // Increase depth if needed
            //jsonFormatter.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;

            //// Increase max JSON length if necessary
            //jsonFormatter.MaxDepth = int.MaxValue;

            //// Ensure JSON is used by default
            //config.Formatters.Remove(config.Formatters.XmlFormatter);

            //// Register routes
            //config.MapHttpAttributeRoutes();


        }
    }
}
