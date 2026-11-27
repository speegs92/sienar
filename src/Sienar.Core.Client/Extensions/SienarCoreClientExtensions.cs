using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Sienar.Extensions;

/// <summary>
/// Contains extension methods for the <c>Sienar.Core.Client</c> assembly
/// </summary>
public static class SienarCoreClientExtensions
{
	/// <param name="builder">The Sienar application builder</param>
	extension(SienarApplicationBuilder builder)
	{
		/// <summary>
		/// Builds the final application and returns it
		/// </summary>
		/// <param name="useDefaultRootComponents">Whether to use the default Sienar root components</param>
		/// <returns>the built application</returns>
		public WebAssemblyHost BuildWasmApplication(bool useDefaultRootComponents = true)
		{
			var container = builder.StartupServices.BuildServiceProvider();
			var scope = container.CreateScope();
			var sp = scope.ServiceProvider;

			var wasmBuilder = WebAssemblyHostBuilder.CreateDefault(builder.StartupArgs);
			wasmBuilder.Services.AddSienarCore();

			var builderConfigurators = sp.GetServices<IConfigurator<WebAssemblyHostBuilder>>();

			foreach (var configurator in builderConfigurators)
			{
				configurator.Configure(wasmBuilder);
			}

			if (useDefaultRootComponents)
			{
				wasmBuilder.RootComponents.Add<SienarRoutes>("#app");
				wasmBuilder.RootComponents.Add<SienarHead>("head::after");
			}

			var app = wasmBuilder.Build();

			var hostConfigurators = sp.GetServices<IConfigurator<WebAssemblyHost>>();

			foreach (var configurator in hostConfigurators)
			{
				configurator.Configure(app);
			}

			return app;
		}
	}
}
