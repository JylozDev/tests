namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnQueryFileCompleteCallback : MulticastDelegate
{

	public OnQueryFileCompleteCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryFileCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryFileCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref QueryFileCallbackInfo data) { }

}

