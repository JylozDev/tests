namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnCheckoutCallbackInternal : MulticastDelegate
{

	public OnCheckoutCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CheckoutCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CheckoutCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref CheckoutCallbackInfoInternal data) { }

}

