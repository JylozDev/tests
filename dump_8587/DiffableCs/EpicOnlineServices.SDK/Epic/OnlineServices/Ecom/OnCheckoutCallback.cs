namespace Epic.OnlineServices.Ecom;

public sealed class OnCheckoutCallback : MulticastDelegate
{

	public OnCheckoutCallback(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(ref CheckoutCallbackInfo data, AsyncCallback callback, object object) { }

	public override void EndInvoke(ref CheckoutCallbackInfo data, IAsyncResult result) { }

	public override void Invoke(ref CheckoutCallbackInfo data) { }

}

