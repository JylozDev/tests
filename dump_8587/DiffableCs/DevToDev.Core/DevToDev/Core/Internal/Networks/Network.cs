namespace DevToDev.Core.Internal.Networks;

internal sealed class Network : INetwork, IDisposable
{
	private readonly IPlatformHttpClient platformHttpClient; //Field offset: 0x10
	private bool disposed; //Field offset: 0x18

	public Network(IHttpTransportClient httpClient) { }

	public override void Dispose() { }

	private void EnsureNotDisposed() { }

	public override IRequestBuilder Get(string rootUrl) { }

	public override IRequestBuilder Post(string rootUrl) { }

}

