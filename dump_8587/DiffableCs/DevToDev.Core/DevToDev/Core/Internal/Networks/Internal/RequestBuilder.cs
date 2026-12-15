namespace DevToDev.Core.Internal.Networks.Internal;

internal sealed class RequestBuilder : IRequestBuilder
{
	private readonly IPlatformHttpRequest platformHttpRequest; //Field offset: 0x10
	private readonly IUriBuilder uriBuilder; //Field offset: 0x18

	public RequestBuilder(IPlatformHttpRequest platformHttpRequest, IUriBuilder uriBuilder) { }

	public override IRequestBuilder AppendPathSegment(string segment) { }

	public override IRequest Build() { }

	public override IRequestBuilder SetContent(BaseRequestContent content) { }

	public override IRequestBuilder SetQueryParameter(string key, object value) { }

}

