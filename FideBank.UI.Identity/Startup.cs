using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(FideBank.UI.Identity.Startup))]
namespace FideBank.UI.Identity
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
