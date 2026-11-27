using System.Reflection;
using Sienar.Plugins.BlazorStaticSsr;

namespace Sienar.Extensions;

/// <summary>
/// Contains extension methods for the <c>Sienar.Core.Server</c> assembly
/// </summary>
public static class SienarCoreServerExtensions
{
	/// <param name="builder">The Sienar application builder</param>
	extension(SienarApplicationBuilder builder)
	{
		/// <summary>
		/// Builds the final application and returns it
		/// </summary>
		/// <returns>the built application</returns>
		public WebApplication BuildWebApplication()
		{
			var container = builder.StartupServices.BuildServiceProvider();
			var scope = container.CreateScope();
			var sp = scope.ServiceProvider;

			var webAppBuilder = WebApplication.CreateBuilder(builder.StartupArgs);
			webAppBuilder.Services
				.AddSienarCore()
				.AddSienarAspNet();

			var builderConfigurators = sp.GetServices<IConfigurator<WebApplicationBuilder>>();
			foreach (var configurator in builderConfigurators)
			{
				configurator.Configure(webAppBuilder);
			}

			var app = webAppBuilder.Build();

			var hostConfigurators = sp.GetServices<IConfigurator<WebApplication>>();
			foreach (var configurator in hostConfigurators)
			{
				configurator.Configure(app);
			}

			var orderedMiddlewares = new OrderedDictionaryOfLists<IConfigurator<WebApplication>>();
			var appConfigurators = app.Services.GetRequiredService<IEnumerable<IConfigurator<WebApplication>>>();

			foreach (var configurator in appConfigurators)
			{
				var priority = configurator
					.GetType()
					.GetCustomAttribute<OrderAttribute>()?
					.Order ?? 0;
				orderedMiddlewares.Add(
					priority,
					configurator);
			}

			foreach (var middleware in orderedMiddlewares.AggregateOrdered())
			{
				middleware.Configure(app);
			}

			return app;
		}

		/// <summary>
		/// Adds the specified <see cref="BlazorApp"/> type as a Blazor Static SSR app
		/// </summary>
		/// <typeparam name="T">The derived <see cref="BlazorApp"/></typeparam>
		/// <returns>the Sienar application builder</returns>
		public SienarApplicationBuilder AddBlazorStaticSsrApp<T>()
			where T : BlazorApp
		{
			builder.StartupServices
				.AddWebBuilderConfigurator<BlazorAppWebBuilderConfigurator<T>>()
				.AddWebApplicationConfigurator<AppConfigurator<T>>()
				.AddSingleton<T>();

			return builder;
		}
	}

	extension(IServiceCollection sc)
	{
		/// <summary>
		/// Adds a <see cref="WebApplicationBuilder"/> configurator to the service collection
		/// </summary>
		/// <typeparam name="T">The type of the web application builder configurator</typeparam>
		/// <returns></returns>
		public IServiceCollection AddWebBuilderConfigurator<T>()
			where T : class, IConfigurator<WebApplicationBuilder>
			=> sc.AddConfigurator<T, WebApplicationBuilder>();

		/// <summary>
		/// Adds a <see cref="WebApplication"/> configurator to the service collection
		/// </summary>
		/// <typeparam name="T">The type of the web application configurator</typeparam>
		/// <returns></returns>
		public IServiceCollection AddWebApplicationConfigurator<T>()
			where T : class, IConfigurator<WebApplication>
			=> sc.AddConfigurator<T, WebApplication>();

		/// <summary>
		/// Adds services necessary to use Sienar with MVC apps
		/// </summary>
		/// <returns></returns>
		public IServiceCollection AddSienarAspNet()
		{
			return sc
				.AddHttpContextAccessor()
				.AddScoped<IUserAccessor, HttpContextUserAccessor>()
				.AddScoped<IEmailSender, DefaultEmailSender>()
				.AddScoped<IOperationResultMapper, DefaultOperationResultMapper>()
				.AddScoped(typeof(IReadActionOrchestrator<,>), typeof(DefaultReadActionOrchestrator<,>))
				.AddScoped(typeof(IReadAllActionOrchestrator<,>), typeof(DefaultReadAllActionOrchestrator<,>))
				.AddScoped(typeof(ICreateActionOrchestrator<,>), typeof(DefaultCreateActionOrchestrator<,>))
				.AddScoped(typeof(IUpdateActionOrchestrator<,>), typeof(DefaultUpdateActionOrchestrator<,>))
				.AddScoped(typeof(IDeleteActionOrchestrator<>), typeof(DefaultDeleteActionOrchestrator<>))
				.AddScoped(typeof(IGeneralActionOrchestrator<,>), typeof(DefaultGeneralActionOrchestrator<,>))
				.AddScoped(typeof(IStatusActionOrchestrator<>), typeof(DefaultStatusActionOrchestrator<>))
				.AddScoped(typeof(IResultActionOrchestrator<>), typeof(DefaultResultActionOrchestrator<>));
		}
	}
}
