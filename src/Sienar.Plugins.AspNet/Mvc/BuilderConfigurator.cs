namespace Sienar.Plugins.AspNet.Mvc;

/// <summary>
/// Configures the application builder to use ASP.NET MVC services
/// </summary>
public class BuilderConfigurator : IConfigurator<WebApplicationBuilder>
{
	private readonly IEnumerable<IConfigurator<MvcOptions>> _mvcOptionsConfigurators;
	private readonly IEnumerable<IConfigurator<IMvcBuilder>> _mvcBuilderConfigurators;

	/// <summary>
	/// Creates a new instance of <c>BuilderConfigurator</c>
	/// </summary>
	/// <param name="mvcOptionsConfigurators">The MVC options configurators</param>
	/// <param name="mvcBuilderConfigurators">The MVC builder configurators</param>
	public BuilderConfigurator(
		IEnumerable<IConfigurator<MvcOptions>> mvcOptionsConfigurators,
		IEnumerable<IConfigurator<IMvcBuilder>> mvcBuilderConfigurators)
	{
		_mvcOptionsConfigurators = mvcOptionsConfigurators;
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

		foreach (var configurator in _mvcBuilderConfigurators)
		{
			configurator.Configure(mvcBuilder);
		}
	}
}
