namespace Epic.OnlineServices.KWS;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryAgeGateCallbackInternal : MulticastDelegate
{

	public OnQueryAgeGateCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryAgeGateCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryAgeGateCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryAgeGateCallbackInfoInternal data) { }

}

