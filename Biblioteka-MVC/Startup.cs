using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(Biblioteka_MVC.Startup))]
namespace Biblioteka_MVC
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
