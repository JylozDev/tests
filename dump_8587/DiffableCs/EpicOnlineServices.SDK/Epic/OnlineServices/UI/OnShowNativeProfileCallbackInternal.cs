namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnShowNativeProfileCallbackInternal : MulticastDelegate
{

	public OnShowNativeProfileCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref ShowNativeProfileCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref ShowNativeProfileCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref ShowNativeProfileCallbackInfoInternal data) { }

}

