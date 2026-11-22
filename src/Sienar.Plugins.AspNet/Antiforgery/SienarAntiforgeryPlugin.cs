using Microsoft.AspNetCore.Antiforgery;
using Sienar.Plugins.AspNet.Antiforgery;

// ReSharper disable once CheckNamespace
namespace Sienar.Plugins;

/// <summary>
/// Configures the Sienar application to use ASP.NET antiforgery services and middleware
/// </summary>
public class SienarAntiforgeryPlugin : IPlugin
{
	/// <inheritdoc />
	public void Configure(SienarApplicationBuilder builder)
	{
		builder.StartupServices
			.AddWebBuilderConfigurator<WebBuilderConfigurator>()
			.AddWebApplicationConfigurator<AppAntiforgeryMiddlewareConfigurator>()
			.AddWebApplicationConfigurator<AppAntiforgeryCookieMiddlewareConfigurator>()
			.AddConfigurator<ServiceConfigurator, AntiforgeryOptions>();
	}
}
