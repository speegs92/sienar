using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Sienar.Plugins.AspNet.Authentication;

/// <summary>
/// Configures the authentication cookie
/// </summary>
public class AspNetAuthenticationBuilderConfigurator
	: IConfigurator<AuthenticationBuilder>
{
	private readonly IEnumerable<IConfigurator<CookieAuthenticationOptions>> _configurators;

	/// <summary>
	/// Creates a new instance of <c>AuthenticationBuilderConfigurator</c>
	/// </summary>
	/// <param name="configurators">The cookie authentication options configurators</param>
	public AspNetAuthenticationBuilderConfigurator(
		IEnumerable<IConfigurator<CookieAuthenticationOptions>> configurators)
		=> _configurators = configurators;

	/// <inheritdoc />
	public void Configure(AuthenticationBuilder target)
	{
		target.AddCookie(
			CookieAuthenticationDefaults.AuthenticationScheme,
			o =>
			{
				foreach (var configurator in _configurators)
				{
					configurator.Configure(o);
				}
			});
	}
}
