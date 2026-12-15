namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnSendSessionNativeInviteRequestedCallbackInternal : MulticastDelegate
{

	public OnSendSessionNativeInviteRequestedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref SendSessionNativeInviteRequestedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref SendSessionNativeInviteRequestedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref SendSessionNativeInviteRequestedCallbackInfoInternal data) { }

}

