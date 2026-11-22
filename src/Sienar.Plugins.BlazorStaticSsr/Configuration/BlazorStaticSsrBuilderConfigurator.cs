using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Sienar.Configuration;

/// <summary>
/// Configures the web application builder to configure the provided <see cref="BlazorApp"/> and register it with the runtime DI container
/// </summary>
/// <typeparam name="T">The type of the blazor app</typeparam>
public class BlazorStaticSsrBuilderConfigurator<T> : IConfigurator<WebApplicationBuilder>
	where T : BlazorApp
{
	private readonly T _blazorApp;
	private readonly IEnumerable<IConfigurator<T>> _configurators;

	/// <summary>
	/// Creates a new instance of <c>BlaozrStaticSsrBuilderConfigurator</c>
	/// </summary>
	/// <param name="blazorApp">The <see cref="BlazorApp"/> instance describing the Blazor application</param>
	/// <param name="configurators">The configurators which configure the supplied Blazor app</param>
	public BlazorStaticSsrBuilderConfigurator(
		T blazorApp,
		IEnumerable<IConfigurator<T>> configurators)
	{
		_blazorApp = blazorApp;
		_configurators = configurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		foreach (var configurator in _configurators)
		{
			configurator.Configure(_blazorApp);
		}

		builder.Services.AddSingleton(_blazorApp);
	}
}
