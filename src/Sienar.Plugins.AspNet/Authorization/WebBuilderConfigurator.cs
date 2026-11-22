using Microsoft.AspNetCore.Authorization;

namespace Sienar.Plugins.AspNet.Authorization;

/// <summary>
/// Configures the application builder to use ASP.NET authorization
/// </summary>
public class WebBuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<AuthorizationOptions>> _optionsConfigurators;

	/// <summary>
	/// Creates a new instance of <c>BuilderConfigurator</c>
	/// </summary>
	/// <param name="optionsConfigurators">The authorization options configurators</param>
	public WebBuilderConfigurator(
		IEnumerable<IConfigurator<AuthorizationOptions>> optionsConfigurators)
		=> _optionsConfigurators = optionsConfigurators;

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		builder.Services.AddAuthorization(o =>
		{
			foreach (var configurator in _optionsConfigurators)
			{
				configurator.Configure(o);
			}
		});
	}
}
