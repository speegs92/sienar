using Microsoft.AspNetCore.Builder;
using Sienar.Ui;

namespace Sienar.Configuration;

/// <summary>
/// Configures the web application to use the provided <see cref="BlazorApp"/>
/// </summary>
/// <typeparam name="T">The type of the blazor app</typeparam>
[Order(StartupSequence.Latest)]
public class BlazorStaticSsrAppConfigurator<T> : IConfigurator<WebApplication>
	where T : BlazorApp
{
	private readonly T _blazorApp;

	/// <summary>
	/// Creates a new instance of <c>BlazorStaticSsrAppConfigurator</c>
	/// </summary>
	/// <param name="blazorApp">The <see cref="BlazorApp"/> instance describing the Blazor application</param>
	public BlazorStaticSsrAppConfigurator(T blazorApp)
	{
		_blazorApp = blazorApp;
	}

	/// <inheritdoc />
	public void Configure(WebApplication webApplication)
	{
		var builder = webApplication.MapRazorComponents<StaticSsrApp<T>>();

		foreach (var assembly in _blazorApp.RoutableAssemblies)
		{
			builder.AddAdditionalAssemblies(assembly);
		}
	}
}
