namespace DevToDev.Core.Internal.Networks;

internal interface IRequestBuilder
{

	public IRequestBuilder AppendPathSegment(string segment) { }

	public IRequest Build() { }

	public IRequestBuilder SetContent(BaseRequestContent content) { }

	public IRequestBuilder SetQueryParameter(string key, object value) { }

}

