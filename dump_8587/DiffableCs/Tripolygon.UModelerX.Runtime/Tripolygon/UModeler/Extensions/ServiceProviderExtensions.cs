namespace Tripolygon.UModeler.Extensions;

[Extension]
public static class ServiceProviderExtensions
{

	[Extension]
	public static T GetService(IServiceProvider serviceProvider) { }

	[Extension]
	public static object GetServiceThrowable(IServiceProvider serviceProvider, Type serviceType) { }

	[Extension]
	public static T GetServiceThrowable(IServiceProvider serviceProvider) { }

}

