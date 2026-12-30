using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace CreativeMinds.CQSLight.AspNetCore {

	public static class ServiceCollectionExtensions {

		public static IServiceCollection AddAspNetCoreCQS(this IServiceCollection services, params Assembly[] assemblies) {

			services.AddHttpContextAccessor();

			return services.AddCQS(assemblies);
		}
	}
}
