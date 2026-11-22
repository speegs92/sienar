using Microsoft.Extensions.DependencyInjection;

namespace Sienar.Extensions;

/// <summary>
/// Contains extension methods for the <c>Sienar.Plugins.BlazorStaticSsr</c> assembly
/// </summary>
public static class SienarPluginsBlazorStaticSsrExtensions
{
	/// <param name="builder">The Sienar application builder</param>
	extension(SienarApplicationBuilder builder)
	{
		/// <summary>
		/// Adds the specified <see cref="BlazorApp"/> type as a Blazor Static SSR app
		/// </summary>
		/// <typeparam name="T">The derived <see cref="BlazorApp"/></typeparam>
		/// <returns>the Sienar application builder</returns>
		public SienarApplicationBuilder AddBlazorStaticSsrApp<T>()
			where T : BlazorApp
		{
			builder.StartupServices
				.AddWebBuilderConfigurator<BlazorStaticSsrBuilderConfigurator<T>>()
				.AddWebApplicationConfigurator<BlazorStaticSsrAppConfigurator<T>>()
				.AddSingleton<T>();

			return builder;
		}
	}
}
