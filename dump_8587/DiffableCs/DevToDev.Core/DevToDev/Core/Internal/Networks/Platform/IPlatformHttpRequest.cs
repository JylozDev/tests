namespace DevToDev.Core.Internal.Networks.Platform;

internal interface IPlatformHttpRequest
{

	public Task<Response> Send() { }

	public void SetContent(BaseRequestContent content) { }

	public void SetUri(Uri uri) { }

}

