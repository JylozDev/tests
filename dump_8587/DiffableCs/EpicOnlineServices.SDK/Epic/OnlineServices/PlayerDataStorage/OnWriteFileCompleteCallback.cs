namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnWriteFileCompleteCallback : MulticastDelegate
{

	public OnWriteFileCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref WriteFileCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref WriteFileCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref WriteFileCallbackInfo data) { }

}

