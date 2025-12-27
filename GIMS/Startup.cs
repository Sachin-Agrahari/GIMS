using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(GIMS.Startup))]
namespace GIMS
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
