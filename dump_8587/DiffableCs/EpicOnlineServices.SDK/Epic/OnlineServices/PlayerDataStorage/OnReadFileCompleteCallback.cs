namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnReadFileCompleteCallback : MulticastDelegate
{

	public OnReadFileCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ReadFileCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ReadFileCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref ReadFileCallbackInfo data) { }

}

