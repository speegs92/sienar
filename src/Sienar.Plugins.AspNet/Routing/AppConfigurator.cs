namespace Sienar.Plugins.AspNet.Routing;

/// <summary>
/// Configures the host to use ASP.NET routing middleware
/// </summary>
[Order(StartupSequence.Early)]
public class AppConfigurator : IConfigurator<WebApplication>
{
	/// <inheritdoc />
	public void Configure(WebApplication app)
		=> app.UseRouting();
}
