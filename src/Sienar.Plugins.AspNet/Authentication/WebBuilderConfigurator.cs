using Microsoft.AspNetCore.Authentication;

namespace Sienar.Plugins.AspNet.Authentication;

/// <summary>
/// Configures the application builder to use ASP.NET authentication
/// </summary>
public class WebBuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<AuthenticationOptions>> _authOptionsConfigurators;
	private readonly IEnumerable<IConfigurator<AuthenticationBuilder>> _authBuilderConfigurators;

	/// <summary>
	/// Creates a new instance of <c>BuilderConfigurator</c>
	/// </summary>
	/// <param name="authOptionsConfigurators">The authentication options configurators</param>
	/// <param name="authBuilderConfigurators">The authentication builder configurators</param>
	public WebBuilderConfigurator(
		IEnumerable<IConfigurator<AuthenticationOptions>> authOptionsConfigurators,
		IEnumerable<IConfigurator<AuthenticationBuilder>> authBuilderConfigurators)
	{
		_authOptionsConfigurators = authOptionsConfigurators;
		_authBuilderConfigurators = authBuilderConfigurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		var authBuilder = builder.Services.AddAuthentication(o =>
		{
			foreach (var configurator in _authOptionsConfigurators)
			{
				configurator.Configure(o);
			}
		});

		foreach (var configurator in _authBuilderConfigurators)
		{
			configurator.Configure(authBuilder);
		}
	}
}
