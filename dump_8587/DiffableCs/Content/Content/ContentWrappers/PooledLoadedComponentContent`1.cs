namespace Content.ContentWrappers;

public class PooledLoadedComponentContent : LoadedContent<GameObject>, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T>
{
	private readonly int _count; //Field offset: 0x0
	private readonly IPoolCallbackReceiver _callbackReceiver; //Field offset: 0x0
	private PoolRegistry _pool; //Field offset: 0x0

	private GameObject ReferenceValue
	{
		private get { } //Length: 67
	}

	public PooledLoadedComponentContent`1(AssetReference reference, int count, IPoolCallbackReceiver callbackReceiver, LoadFlags loadFlags = 0) { }

	protected virtual void AfterLoad() { }

	protected virtual void AfterUnload() { }

	private override void Content.Disposable.IDisposeBehavior<T>.Dispose(IDisposableContent<T> content) { }

	private IDisposableContent<T> CreateDisposableContent(GameObject go) { }

	public override IDisposableContent<T> Generate() { }

	public override IDisposableContent<T> Generate(Transform parent) { }

	public override IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null) { }

	private GameObject get_ReferenceValue() { }

	private IDisposableContent<T> GetOrGenerateItem() { }

	private IDisposableContent<T> GetOrGenerateItem(Transform parent) { }

	private IDisposableContent<T> GetOrGenerateItem(Vector3 position, Quaternion rotation, Transform parent) { }

}

