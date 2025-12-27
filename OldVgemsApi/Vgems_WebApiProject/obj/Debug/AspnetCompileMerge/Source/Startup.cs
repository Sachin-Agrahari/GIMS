using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Owin;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.Jwt;
using Owin;

//[assembly: OwinStartup(typeof(Vgems_WebApi.Startup))]

namespace Vgems_WebApi
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {

            var key = Encoding.UTF8.GetBytes("JWTAuthenticationHIGHsecuredPasswordVVVp1OH7Xzyr");
            //  var key = "JWTAuthenticationHIGHsecuredPasswordVVVp1OH7Xzyr";

           // app.Use<RequestSizeMiddleware>(50 * 1024 * 1024);

            app.UseJwtBearerAuthentication(
               new JwtBearerAuthenticationOptions
               {
                   AuthenticationMode = AuthenticationMode.Active,
                   TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters()
                   {
                       ValidateIssuer = true,
                       ValidateAudience = true,
                       ValidateIssuerSigningKey = true,
                       ValidIssuer = "http://localhost/Vgems_WebApi", //some string, normally web url,  
                       ValidAudience = "http://localhost/Vgems_WebApi",
                       IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key)
                   }
               });

            //app.Use((context, next) =>
            //{
            //    TextWriter output = context.Get<TextWriter>("host.TraceOutput");
            //    return next().ContinueWith(result =>
            //    {
            //        output.WriteLine("Scheme {0} : Method {1} : Path {2} : MS {3}",
            //        context.Request.Scheme, context.Request.Method, context.Request.Path, "");
            //    });
            //});

            //app.Run(async context =>
            //{
            //    await context.Response.WriteAsync( " My First OWIN App");
            //});
        }
    }
}
