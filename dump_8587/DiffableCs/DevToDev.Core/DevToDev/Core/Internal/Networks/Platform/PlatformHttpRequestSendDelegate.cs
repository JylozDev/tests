namespace DevToDev.Core.Internal.Networks.Platform;

internal sealed class PlatformHttpRequestSendDelegate : MulticastDelegate
{

	public PlatformHttpRequestSendDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(HttpRequest httpRequestMessage, AsyncCallback callback, object object) { }

	public override Task<Response> EndInvoke(IAsyncResult result) { }

	public override Task<Response> Invoke(HttpRequest httpRequestMessage) { }

}

