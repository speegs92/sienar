using Sienar.Plugins.MvcWithRazorPages;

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
			.AddWebApplicationConfigurator<RazorPages.AppConfigurator>()
			.AddWebApplicationConfigurator<Mvc.AppConfigurator>()
			.AddConfigurator<Mvc.MvcBuilderConfigurator, IMvcBuilder>()
			.AddConfigurator<Mvc.MvcOptionsConfigurator, MvcOptions>();
	}
}
