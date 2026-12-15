namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnQueryFileListCompleteCallback : MulticastDelegate
{

	public OnQueryFileListCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryFileListCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryFileListCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref QueryFileListCallbackInfo data) { }

}

