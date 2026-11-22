namespace Sienar.Plugins.AspNet.RazorPages;

/// <summary>
/// Configures the host to use ASP.NET Razor Pages
/// </summary>
[Order(StartupSequence.Latest)]
public class AppConfigurator : IConfigurator<WebApplication>
{
	private readonly IEnumerable<IConfigurator<PageActionEndpointConventionBuilder>> _razorPagesConfigurators;

	/// <summary>
	/// Creates a new instance of <c>RazorPagesHostConfigurator</c>
	/// </summary>
	/// <param name="razorPagesConfigurators">The page action endpoint convention builder configurators</param>
	public AppConfigurator(
		IEnumerable<IConfigurator<PageActionEndpointConventionBuilder>> razorPagesConfigurators)
	{
		_razorPagesConfigurators = razorPagesConfigurators;
	}

	/// <inheritdoc />
	public void Configure(WebApplication app)
	{
		var builder = app
			.MapRazorPages()
			.WithStaticAssets();

		foreach (var configurator in _razorPagesConfigurators)
		{
			configurator.Configure(builder);
		}
	}
}
