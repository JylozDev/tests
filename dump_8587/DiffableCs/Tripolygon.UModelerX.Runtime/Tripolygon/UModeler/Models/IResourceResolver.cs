namespace Tripolygon.UModeler.Models;

public interface IResourceResolver
{

	public object Resolve(string resourcePath, Type resourceType) { }

}

