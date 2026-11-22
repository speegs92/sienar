using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Sienar.Plugins.AspNet.MvcWithRazorPages;

/// <summary>
/// Configures the application builder to use ASP.NET MVC and Razor Pages services
/// </summary>
public class BuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<MvcOptions>> _mvcOptionsConfigurators;
	private readonly IEnumerable<IConfigurator<RazorPagesOptions>> _razorPagesOptionsConfigurators;
	private readonly IEnumerable<IConfigurator<IMvcBuilder>> _mvcBuilderConfigurators;

	/// <summary>
	/// Creates a new instance of <c>BuilderConfigurator</c>
	/// </summary>
	/// <param name="mvcOptionsConfigurators">The MVC options configurators</param>
	/// <param name="razorPagesOptionsConfigurators">The Razor Pages options configurators</param>
	/// <param name="mvcBuilderConfigurators">The MVC builder configurators</param>
	public BuilderConfigurator(
		IEnumerable<IConfigurator<MvcOptions>> mvcOptionsConfigurators, 
		IEnumerable<IConfigurator<RazorPagesOptions>> razorPagesOptionsConfigurators,
		IEnumerable<IConfigurator<IMvcBuilder>> mvcBuilderConfigurators)
	{
		_mvcOptionsConfigurators = mvcOptionsConfigurators;
		_razorPagesOptionsConfigurators = razorPagesOptionsConfigurators;
		_mvcBuilderConfigurators = mvcBuilderConfigurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplicationBuilder builder)
	{
		var mvcBuilder = builder.Services.AddMvc(o =>
		{
			foreach (var configurator in _mvcOptionsConfigurators)
			{
				configurator.Configure(o);
			}
		});

		builder.Services.Configure<RazorPagesOptions>(o =>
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
