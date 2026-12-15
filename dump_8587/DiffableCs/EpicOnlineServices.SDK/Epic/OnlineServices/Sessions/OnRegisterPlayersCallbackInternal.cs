namespace Epic.OnlineServices.Sessions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRegisterPlayersCallbackInternal : MulticastDelegate
{

	public OnRegisterPlayersCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RegisterPlayersCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RegisterPlayersCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RegisterPlayersCallbackInfoInternal data) { }

}

