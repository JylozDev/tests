namespace Epic.OnlineServices.PlayerDataStorage;

public sealed class OnReadFileDataCallback : MulticastDelegate
{

	public OnReadFileDataCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ReadFileDataCallbackInfo data, AsyncCallback callback, object object) { }

	public override ReadResult EndInvoke(ref ReadFileDataCallbackInfo data, IAsyncResult result) { }

	public override ReadResult Invoke(ref ReadFileDataCallbackInfo data) { }

}

