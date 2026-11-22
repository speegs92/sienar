using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sienar.Plugins.AspNet.RazorPages;

/// <summary>
/// Configures the application builder to use ASP.NET Razor Pages services
/// </summary>
public class BuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<RazorPagesOptions>> _razorPagesOptionsConfigurators;
	private readonly IEnumerable<IConfigurator<IMvcBuilder>> _mvcBuilderConfigurators;
	/// <summary>
	/// Creates a new instance of <c>BuilderConfigurator</c>
	/// </summary>
	/// <param name="razorPagesOptionsConfigurators">The Razor Pages options configurators</param>
	/// <param name="mvcBuilderConfigurators">The MVC builder configurators</param>
	public BuilderConfigurator(
		IEnumerable<IConfigurator<RazorPagesOptions>> razorPagesOptionsConfigurators,
		IEnumerable<IConfigurator<IMvcBuilder>> mvcBuilderConfigurators)
	{
		_razorPagesOptionsConfigurators = razorPagesOptionsConfigurators;
		_mvcBuilderConfigurators = mvcBuilderConfigurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		var mvcBuilder = builder.Services.AddRazorPages(o =>
		{
			foreach (var configurator in _razorPagesOptionsConfigurators)
			{
				configurator.Configure(o);
			}
		});

		foreach (var configurator in _mvcBuilderConfigurators)
		{
			configurator.Configure(mvcBuilder);
		}
	}
}
