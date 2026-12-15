namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class StreamAttachmentContent : IAttachmentContent
{
	private readonly Stream _stream; //Field offset: 0x10

	public StreamAttachmentContent(Stream stream) { }

	public override Stream GetStream() { }

}

