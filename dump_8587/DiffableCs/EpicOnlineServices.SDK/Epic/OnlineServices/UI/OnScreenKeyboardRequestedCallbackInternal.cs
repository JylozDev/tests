namespace Epic.OnlineServices.UI;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnScreenKeyboardRequestedCallbackInternal : MulticastDelegate
{

	public OnScreenKeyboardRequestedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref OnScreenKeyboardRequestedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref OnScreenKeyboardRequestedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref OnScreenKeyboardRequestedCallbackInfoInternal data) { }

}

