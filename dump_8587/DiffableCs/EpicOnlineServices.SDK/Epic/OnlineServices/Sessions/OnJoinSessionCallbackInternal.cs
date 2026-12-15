namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinSessionCallbackInternal : MulticastDelegate
{

	public OnJoinSessionCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinSessionCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinSessionCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinSessionCallbackInfoInternal data) { }

}

