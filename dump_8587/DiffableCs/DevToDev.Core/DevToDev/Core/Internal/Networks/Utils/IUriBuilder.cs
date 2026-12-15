namespace DevToDev.Core.Internal.Networks.Utils;

internal interface IUriBuilder
{

	public void AppendPathSegment(string pathSegment) { }

	public Uri BuildUri() { }

	public void SetQueryParameter(string key, object value) { }

	public void SetRootUrl(string rootUrl) { }

}

