namespace Epic.OnlineServices.Sanctions;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryActivePlayerSanctionsCallbackInternal : MulticastDelegate
{

	public OnQueryActivePlayerSanctionsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryActivePlayerSanctionsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryActivePlayerSanctionsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryActivePlayerSanctionsCallbackInfoInternal data) { }

}

