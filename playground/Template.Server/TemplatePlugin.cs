using Sienar.Plugins;
using Template.Data;
using Template.RazorPages.Configuration;

namespace Template.RazorPages;

public class TemplatePlugin : IPlugin
{
	/// <inheritdoc />
	public void Configure(SienarApplicationBuilder builder)
	{
		builder
			.AddPlugin<SienarMvcWithRazorPagesPlugin>()
			.AddPlugin<SienarIdentityPlugin<AppUser>>()
			.AddBlazorStaticSsrApp<TemplateApp>();
		builder.StartupServices.AddWebBuilderConfigurator<BuilderConfigurator>();
	}
}
