namespace DevToDev.Core.Internal.Networks.Platform;

internal interface IPlatformHttpClient : IDisposable
{

	public IPlatformHttpRequest CreateRequest(RequestMethod method) { }

}

