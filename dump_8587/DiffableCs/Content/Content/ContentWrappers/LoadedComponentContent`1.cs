namespace Content.ContentWrappers;

public class LoadedComponentContent : LoadedContent<GameObject>, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T>
{

	public LoadedComponentContent`1(AssetReference reference, LoadFlags loadFlags = 0) { }

	protected virtual void AfterLoad() { }

	protected virtual void AfterUnload() { }

	private override void Content.Disposable.IDisposeBehavior<T>.Dispose(IDisposableContent<T> content) { }

	private IDisposableContent<T> CreateDisposableContent(GameObject content) { }

	public override IDisposableContent<T> Generate() { }

	public override IDisposableContent<T> Generate(Transform parent) { }

	public override IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null) { }

}

