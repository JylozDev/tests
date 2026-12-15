namespace Epic.OnlineServices.Presence;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnJoinGameAcceptedCallbackInternal : MulticastDelegate
{

	public OnJoinGameAcceptedCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref JoinGameAcceptedCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref JoinGameAcceptedCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref JoinGameAcceptedCallbackInfoInternal data) { }

}

