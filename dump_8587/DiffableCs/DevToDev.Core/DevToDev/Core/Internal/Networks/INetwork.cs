namespace DevToDev.Core.Internal.Networks;

internal interface INetwork : IDisposable
{

	public IRequestBuilder Get(string rootUrl) { }

	public IRequestBuilder Post(string rootUrl) { }

}

