namespace Tripolygon.UModeler.Models;

public abstract class ResourceResolverBase : IResourceResolver
{

	protected ResourceResolverBase() { }

	protected abstract object OnResolve(string resourcePath, Type resourceType) { }

	private override object Tripolygon.UModeler.Models.IResourceResolver.Resolve(string resourcePath, Type resourceType) { }

}

