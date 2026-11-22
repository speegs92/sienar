namespace Sienar.Plugins.AspNet.Mvc;

/// <summary>
/// Configures the host to use ASP.NET MVC middleware
/// </summary>
[Order(StartupSequence.Latest)]
public class AppConfigurator : IConfigurator<WebApplication>
{
	private readonly IEnumerable<IConfigurator<ControllerActionEndpointConventionBuilder>> _controllerConfigurators;

	/// <summary>
	/// Creates a new instance of <c>MvcHostConfigurator</c>
	/// </summary>
	/// <param name="controllerConfigurators">The controller action endpoint convention builder configurators</param>
	public AppConfigurator(
		IEnumerable<IConfigurator<ControllerActionEndpointConventionBuilder>> controllerConfigurators)
	{
		_controllerConfigurators = controllerConfigurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplication app)
	{
		var builder = app
			.MapControllers()
			.WithStaticAssets();

		foreach (var configurator in _controllerConfigurators)
		{
			configurator.Configure(builder);
		}
	}
}
