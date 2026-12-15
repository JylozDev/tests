namespace Epic.OnlineServices.Mods;

public sealed class OnInstallModCallback : MulticastDelegate
{

	public OnInstallModCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref InstallModCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref InstallModCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref InstallModCallbackInfo data) { }

}

