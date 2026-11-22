using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Components.Endpoints;
using Microsoft.Extensions.DependencyInjection;

namespace Sienar.Plugins.BlazorStaticSsr;

/// <summary>
/// Configures the application builder to use Blazor
/// </summary>
public class WebBuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<RazorComponentsServiceOptions>> _razorComponentServiceOptionsConfigurators;
	private readonly IEnumerable<IConfigurator<IRazorComponentsBuilder>> _razorComponentsBuilderConfigurators;

	/// <summary>
	/// Creates a new instance of <c>WebBuilderConfigurator</c>
	/// </summary>
	/// <param name="razorComponentServiceOptionsConfigurators">The Razor component service options configurators</param>
	/// <param name="razorComponentsBuilderConfigurators">The Razor components builder configurators</param>
	public WebBuilderConfigurator(
		IEnumerable<IConfigurator<RazorComponentsServiceOptions>> razorComponentServiceOptionsConfigurators,
		IEnumerable<IConfigurator<IRazorComponentsBuilder>> razorComponentsBuilderConfigurators)
	{
		_razorComponentServiceOptionsConfigurators = razorComponentServiceOptionsConfigurators;
		_razorComponentsBuilderConfigurators = razorComponentsBuilderConfigurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		var razorComponentsBuilder = builder.Services.AddRazorComponents(o =>
		{
			foreach (var configurator in _razorComponentServiceOptionsConfigurators)
			{
				configurator.Configure(o);
			}
		});

		foreach (var configurator in _razorComponentsBuilderConfigurators)
		{
			configurator.Configure(razorComponentsBuilder);
		}
	}
}
