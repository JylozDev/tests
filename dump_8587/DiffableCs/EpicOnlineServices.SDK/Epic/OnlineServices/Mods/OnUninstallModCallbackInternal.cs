namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUninstallModCallbackInternal : MulticastDelegate
{

	public OnUninstallModCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UninstallModCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UninstallModCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UninstallModCallbackInfoInternal data) { }

}

