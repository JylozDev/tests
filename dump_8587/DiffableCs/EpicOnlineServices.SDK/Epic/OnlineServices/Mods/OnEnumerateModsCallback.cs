namespace Epic.OnlineServices.Mods;

public sealed class OnEnumerateModsCallback : MulticastDelegate
{

	public OnEnumerateModsCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref EnumerateModsCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref EnumerateModsCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref EnumerateModsCallbackInfo data) { }

}

