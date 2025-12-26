using Microsoft.Owin;
using Owin;

[assembly: OwinStartupAttribute(typeof(EzBusLoan.Startup))]
namespace EzBusLoan
{
    public partial class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            ConfigureAuth(app);
        }
    }
}
