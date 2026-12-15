namespace Epic.OnlineServices.Mods;

public sealed class OnUninstallModCallback : MulticastDelegate
{

	public OnUninstallModCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UninstallModCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UninstallModCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref UninstallModCallbackInfo data) { }

}

