namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class ByteAttachmentContent : IAttachmentContent
{
	[CompilerGenerated]
	private readonly Byte[] <Bytes>k__BackingField; //Field offset: 0x10

	internal Byte[] Bytes
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public ByteAttachmentContent(Byte[] bytes) { }

	[CompilerGenerated]
	internal Byte[] get_Bytes() { }

	public override Stream GetStream() { }

}

