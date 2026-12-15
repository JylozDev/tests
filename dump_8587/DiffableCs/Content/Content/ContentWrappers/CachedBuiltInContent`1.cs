namespace Content.ContentWrappers;

public class CachedBuiltInContent : ILoadedContent, IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T>
{
	private IDisposableContent<T> _disposableContent; //Field offset: 0x0
	private readonly GameObject _prefab; //Field offset: 0x0
	private GameObject _instance; //Field offset: 0x0
	private Transform _instanceTransform; //Field offset: 0x0
	private bool _initVisible; //Field offset: 0x0

	public string Id
	{
		 get { } //Length: 18
	}

	public override bool IsLoaded
	{
		 get { } //Length: 77
	}

	public override float PercentComplete
	{
		 get { } //Length: 99
	}

	public CachedBuiltInContent`1(GameObject prefab) { }

	private IDisposableContent<T> CreateDisposableContent(GameObject content) { }

	public override void Dispose(IDisposableContent<T> content) { }

	public override IDisposableContent<T> Generate() { }

	public override IDisposableContent<T> Generate(Transform parent) { }

	public override IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null) { }

	public string get_Id() { }

	public override bool get_IsLoaded() { }

	public override float get_PercentComplete() { }

	public override Task Load() { }

	public override Task Unload() { }

}

