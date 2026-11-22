using Sienar.Plugins.AspNet.MvcWithRazorPages;

// ReSharper disable once CheckNamespace
namespace Sienar.Plugins;

/// <summary>
/// Configures the Sienar application to use MVC and Razor Pages services and middleware
/// </summary>
public class SienarMvcWithRazorPagesPlugin : IPlugin
{
	/// <inheritdoc />
	public void Configure(SienarApplicationBuilder builder)
	{
		builder
			.AddPlugin<SienarAuthorizationPlugin>()
			.AddPlugin<SienarRoutingPlugin>()
			.AddPlugin<SienarStaticAssetsPlugin>()
			.AddPlugin<SienarAntiforgeryPlugin>();

		builder.StartupServices
			.AddWebBuilderConfigurator<BuilderConfigurator>()
			.AddWebApplicationConfigurator<AspNet.RazorPages.AppConfigurator>()
			.AddWebApplicationConfigurator<AspNet.Mvc.AppConfigurator>()
			.AddConfigurator<AspNet.Mvc.MvcBuilderConfigurator, IMvcBuilder>()
			.AddConfigurator<AspNet.Mvc.MvcOptionsConfigurator, MvcOptions>();
	}
}
