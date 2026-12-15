namespace Framework.Replication.Provider.Data;

public sealed class DictionaryDataProviderAddedHandler : MulticastDelegate
{

	public DictionaryDataProviderAddedHandler`2(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(TKey key, TValue data, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	[NullableContext(1)]
	public override void Invoke(TKey key, TValue data) { }

}

