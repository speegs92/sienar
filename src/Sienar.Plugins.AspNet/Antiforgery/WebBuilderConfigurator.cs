using Microsoft.AspNetCore.Antiforgery;

namespace Sienar.Plugins.AspNet.Antiforgery;

/// <summary>
/// Configures the application builder to use ASP.NET antiforgery
/// </summary>
public class WebBuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<AntiforgeryOptions>> _configurators;

	/// <summary>
	/// Creates a new instance of <c>AntiforgeryPluginBuilderConfigurator</c>
	/// </summary>
	/// <param name="configurators">The registered antiforgery options configurators</param>
	public WebBuilderConfigurator(
		IEnumerable<IConfigurator<AntiforgeryOptions>> configurators)
		=> _configurators = configurators;

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		builder.Services
			.AddScoped<ICsrfTokenRefresher, CsrfTokenRefresher>()
			.AddAntiforgery(o =>
			{
				foreach (var configurator in _configurators)
				{
					configurator.Configure(o);
				}
			});
	}
}
