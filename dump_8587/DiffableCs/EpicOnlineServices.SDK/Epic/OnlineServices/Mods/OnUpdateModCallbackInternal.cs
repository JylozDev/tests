namespace Epic.OnlineServices.Mods;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnUpdateModCallbackInternal : MulticastDelegate
{

	public OnUpdateModCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref UpdateModCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref UpdateModCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref UpdateModCallbackInfoInternal data) { }

}

