namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnShowBlockPlayerCallbackInternal : MulticastDelegate
{

	public OnShowBlockPlayerCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnShowBlockPlayerCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnShowBlockPlayerCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnShowBlockPlayerCallbackInfoInternal data) { }

}

