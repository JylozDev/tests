namespace Content.ContentWrappers;

public class NotInstantiateLoadedContent : LoadedContent<T>, INotInstantiateContent<T>, ILoadedContent
{

	public NotInstantiateLoadedContent`1(AssetReference reference, LoadFlags loadFlags = 0) { }

	protected virtual void AfterLoad() { }

	protected virtual void AfterUnload() { }

}

