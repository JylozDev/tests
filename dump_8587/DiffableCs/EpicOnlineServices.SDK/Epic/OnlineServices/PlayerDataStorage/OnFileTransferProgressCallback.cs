namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnFileTransferProgressCallback : MulticastDelegate
{

	public OnFileTransferProgressCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref FileTransferProgressCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref FileTransferProgressCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref FileTransferProgressCallbackInfo data) { }

}

