namespace Epic.OnlineServices.Connect;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnLinkAccountCallbackInternal : MulticastDelegate
{

	public OnLinkAccountCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref LinkAccountCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref LinkAccountCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref LinkAccountCallbackInfoInternal data) { }

}

