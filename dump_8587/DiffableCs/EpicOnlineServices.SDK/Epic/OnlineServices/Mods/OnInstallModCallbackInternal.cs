namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnInstallModCallbackInternal : MulticastDelegate
{

	public OnInstallModCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref InstallModCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref InstallModCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref InstallModCallbackInfoInternal data) { }

}

