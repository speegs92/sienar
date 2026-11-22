using Sienar.Plugins.AspNet.Authorization;

// ReSharper disable once CheckNamespace
namespace Sienar.Plugins;

/// <summary>
/// Configures the Sienar application to use ASP.NET authorization services and middleware
/// </summary>
public class SienarAuthorizationPlugin : IPlugin
{
	/// <inheritdoc />
	public void Configure(SienarApplicationBuilder builder)
	{
		// Authorization doesn't work without authentication
		builder.AddPlugin<SienarAuthenticationPlugin>();

		builder.StartupServices
			.AddWebBuilderConfigurator<WebBuilderConfigurator>()
			.AddWebApplicationConfigurator<AppConfigurator>();
	}
}
