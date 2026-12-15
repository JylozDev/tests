namespace Epic.OnlineServices.Lobby;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnHardMuteMemberCallbackInternal : MulticastDelegate
{

	public OnHardMuteMemberCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref HardMuteMemberCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref HardMuteMemberCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref HardMuteMemberCallbackInfoInternal data) { }

}

