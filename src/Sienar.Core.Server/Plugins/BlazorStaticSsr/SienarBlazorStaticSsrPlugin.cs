using Sienar.Plugins.BlazorStaticSsr;

namespace Sienar.Plugins;

/// <summary>
/// Configures the Sienar application to use ASP.NET Blazor services and middleware
/// </summary>
public class SienarBlazorStaticSsrPlugin : IPlugin
{
	/// <inheritdoc />
	public void Configure(SienarApplicationBuilder builder)
	{
		builder
			.AddPlugin<SienarAuthorizationPlugin>()
			.AddPlugin<SienarRoutingPlugin>()
			.AddPlugin<SienarStaticAssetsPlugin>()
			.AddPlugin<SienarAntiforgeryPlugin>();

		builder.StartupServices.AddWebBuilderConfigurator<WebBuilderConfigurator>();
	}
}
