namespace Content;

public interface IComponentInstantiateContent : IInstantiateContent<T>
{

	public IDisposableContent<T> Generate(Transform parent) { }

	public IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null) { }

}

