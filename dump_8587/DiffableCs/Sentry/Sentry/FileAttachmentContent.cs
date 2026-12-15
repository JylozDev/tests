namespace Sentry;

[Nullable(0)]
[NullableContext(1)]
public class FileAttachmentContent : IAttachmentContent
{
	private readonly bool _readFileAsynchronously; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <FilePath>k__BackingField; //Field offset: 0x18

	internal string FilePath
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	public FileAttachmentContent(string filePath) { }

	public FileAttachmentContent(string filePath, bool readFileAsynchronously) { }

	[CompilerGenerated]
	internal string get_FilePath() { }

	public override Stream GetStream() { }

}

