namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnDeleteCacheCompleteCallback : MulticastDelegate
{

	public OnDeleteCacheCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeleteCacheCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeleteCacheCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref DeleteCacheCallbackInfo data) { }

}

