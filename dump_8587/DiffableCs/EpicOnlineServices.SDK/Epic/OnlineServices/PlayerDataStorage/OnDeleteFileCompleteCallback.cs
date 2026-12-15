namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnDeleteFileCompleteCallback : MulticastDelegate
{

	public OnDeleteFileCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref DeleteFileCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref DeleteFileCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref DeleteFileCallbackInfo data) { }

}

