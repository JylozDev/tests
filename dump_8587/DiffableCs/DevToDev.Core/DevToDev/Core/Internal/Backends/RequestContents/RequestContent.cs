namespace DevToDev.Core.Internal.Backends.RequestContents;

internal sealed class RequestContent : BaseRequestContent
{
	private readonly string jsonContent; //Field offset: 0x18
	private readonly List<RequestHeader> headers; //Field offset: 0x20
	private readonly ICompressor compressor; //Field offset: 0x28

	public virtual IContentData Content
	{
		 get { } //Length: 275
	}

	public virtual string PrettyJson
	{
		 get { } //Length: 5
	}

	public RequestContent(string jsonContent, ICompressor compressor) { }

	public RequestContent(string jsonContent, List<RequestHeader> headers, ICompressor compressor) { }

	public virtual IContentData get_Content() { }

	public virtual string get_PrettyJson() { }

	public virtual List<RequestHeader> GetHeaders() { }

}

