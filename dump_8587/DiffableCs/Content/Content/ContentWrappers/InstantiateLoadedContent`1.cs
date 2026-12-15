namespace Content.ContentWrappers;

public class InstantiateLoadedContent : LoadedContent<T>, IInstantiateContent<T>, IDisposeBehavior<T>
{

	public InstantiateLoadedContent`1(AssetReference reference, LoadFlags loadFlags = 0) { }

	protected virtual void AfterLoad() { }

	protected virtual void AfterUnload() { }

	private override void Content.Disposable.IDisposeBehavior<T>.Dispose(IDisposableContent<T> content) { }

	public override IDisposableContent<T> Generate() { }

}

