namespace Epic.OnlineServices.Ecom;

[UnmanagedFunctionPointer(CallingConvention::Cdecl (2))]
internal sealed class OnQueryOffersCallbackInternal : MulticastDelegate
{

	public OnQueryOffersCallbackInternal(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref QueryOffersCallbackInfoInternal data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref QueryOffersCallbackInfoInternal data, IAsyncResult result) { }

	public override void Invoke(ref QueryOffersCallbackInfoInternal data) { }

}

