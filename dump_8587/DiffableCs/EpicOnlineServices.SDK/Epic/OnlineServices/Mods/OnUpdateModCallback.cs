namespace Epic.OnlineServices.Mods;

public sealed class OnUpdateModCallback : MulticastDelegate
{

	public OnUpdateModCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateModCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateModCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UpdateModCallbackInfo data) { }

}

