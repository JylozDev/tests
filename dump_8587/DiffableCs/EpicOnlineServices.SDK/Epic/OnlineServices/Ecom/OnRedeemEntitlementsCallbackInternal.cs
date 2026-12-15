namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnRedeemEntitlementsCallbackInternal : MulticastDelegate
{

	public OnRedeemEntitlementsCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref RedeemEntitlementsCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref RedeemEntitlementsCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref RedeemEntitlementsCallbackInfoInternal data) { }

}

