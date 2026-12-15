namespace DevToDev.Core.Internal.Networks.TransportClient;

internal interface IHttpTransportClient
{

	public void Dispose() { }

	public Task<Response> SendAsync(HttpRequest request) { }

}

