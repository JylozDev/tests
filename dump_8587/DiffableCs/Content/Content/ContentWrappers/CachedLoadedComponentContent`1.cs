namespace Content.ContentWrappers;

public class CachedLoadedComponentContent : LoadedContent<GameObject>, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T>
{
	private IDisposableContent<T> _disposableContent; //Field offset: 0x0
	private GameObject _content; //Field offset: 0x0
	private Transform _contentTransform; //Field offset: 0x0
	private bool _initVisible; //Field offset: 0x0

	public CachedLoadedComponentContent`1(AssetReference reference, LoadFlags flags = 0) { }

	protected virtual void AfterLoad() { }

	protected virtual void AfterUnload() { }

	private override void Content.Disposable.IDisposeBehavior<T>.Dispose(IDisposableContent<T> content) { }

	private IDisposableContent<T> CreateDisposableContent(GameObject content) { }

	public override IDisposableContent<T> Generate() { }

	public override IDisposableContent<T> Generate(Transform parent) { }

	public override IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null) { }

}

